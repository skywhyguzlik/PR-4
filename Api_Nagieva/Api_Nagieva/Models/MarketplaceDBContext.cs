using Microsoft.Data.SqlClient;

sealed class MarketplaceDBContext : IDisposable
{
    static string ConnectionString => Environment.GetEnvironmentVariable("MARKET_DB") ??
        @"Server=.\SQLEXPRESS;Database=PR4_Market;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
    readonly SqlConnection db = new(ConnectionString);
    SqlTransaction? transaction;

    public static void EnsureDatabase()
    {
        var settings = new SqlConnectionStringBuilder(ConnectionString);
        var name = settings.InitialCatalog;
        if (string.IsNullOrWhiteSpace(name) || name.Length > 128 ||
            new[] { "master", "model", "msdb", "tempdb" }.Contains(name.Trim(), StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException("Укажите отдельную базу магазина в MARKET_DB.");
        settings.InitialCatalog = "master";
        using var master = new SqlConnection(settings.ConnectionString);
        master.Open();
        using var cmd = master.CreateCommand();
        cmd.CommandText = """
            IF DB_ID(@name) IS NULL
            BEGIN
                DECLARE @sql nvarchar(300) = N'CREATE DATABASE ' + QUOTENAME(@name);
                EXEC(@sql);
            END
            """;
        cmd.Parameters.AddWithValue("@name", name);
        cmd.ExecuteNonQuery();
    }

    public MarketplaceDBContext() => db.Open();
    public void Dispose() => db.Dispose();
    public SqlTransaction Begin() => transaction = db.BeginTransaction();
    SqlCommand Command(string sql, object?[] args)
    {
        var cmd = db.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = sql;
        for (int i = 0; i < args.Length; i++) cmd.Parameters.AddWithValue("@p" + i, args[i] ?? DBNull.Value);
        return cmd;
    }
    public int Run(string sql, params object?[] args)
    {
        using var c = Command(sql, args);
        return c.ExecuteNonQuery();
    }
    public int Num(string sql, params object?[] args)
    {
        using var c = Command(sql, args);
        return Convert.ToInt32(c.ExecuteScalar());
    }
    public T[] Read<T>(string sql, Func<SqlDataReader, T> map, params object?[] args)
    {
        using var c = Command(sql, args);
        using var r = c.ExecuteReader();
        var rows = new List<T>();
        while (r.Read()) rows.Add(map(r));
        return rows.ToArray();
    }
    public State View(int user, bool admin)
    {
        var categories = Read("SELECT id,name FROM dbo.Categories", r => new Entry(r.GetInt32(0), r.GetString(1)));
        var points = Read("SELECT * FROM dbo.Points WHERE active=1 OR @p0=1", r => new Entry(r.GetInt32(0), r.GetString(1), r.GetBoolean(2)), admin);
        var products = Read("""
          SELECT p.*,COALESCE((SELECT AVG(CAST(r.stars AS float)) FROM dbo.Reviews r WHERE r.product=p.id),0.0)
          FROM dbo.Products p ORDER BY p.id
          """, r => new Product(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3), r.GetString(4),
            r.GetInt32(5), r.GetInt32(6), r.GetInt32(7), r.GetBoolean(8), r.GetDouble(9)));
        var reviews = Read("SELECT r.id,product,login,stars,body FROM dbo.Reviews r JOIN dbo.Users u ON u.id=r.userId ORDER BY r.id DESC",
            r => new Review(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetInt32(3), r.GetString(4)));
        var cart = Read("SELECT product,qty FROM dbo.Cart WHERE userId=@p0", r => new Item(r.GetInt32(0), r.GetInt32(1)), user);
        var favorites = Read("SELECT product FROM dbo.Favorites WHERE userId=@p0", r => r.GetInt32(0), user);
        var lines = Read("SELECT l.* FROM dbo.Lines l JOIN dbo.Orders o ON o.id=l.purchase WHERE o.userId=@p0 OR @p1=1",
            r => (Id: r.GetInt32(0), Value: new Line(r.GetInt32(1), r.GetString(2), r.GetInt32(3), r.GetInt32(4))), user, admin)
            .ToLookup(x => x.Id, x => x.Value);
        var orders = Read("""
          SELECT o.id,login,created,coalesce(N'ПВЗ • '+p.name,N'Доставка • '+address),status,total
          FROM dbo.Orders o JOIN dbo.Users u ON u.id=o.userId LEFT JOIN dbo.Points p ON p.id=o.point
          WHERE o.userId=@p0 OR @p1=1 ORDER BY o.id DESC
          """, r => new Purchase(r.GetInt32(0), r.GetString(1), DateTime.SpecifyKind(r.GetDateTime(2), DateTimeKind.Utc), r.GetString(3), r.GetString(4),
             r.GetInt32(5), lines[r.GetInt32(0)].ToArray()), user, admin);
        return new(categories, points, products, reviews, cart, favorites, orders);
    }
}
