using Microsoft.Data.Sqlite;

sealed class MarketplaceDBContext : IDisposable
{
    readonly SqliteConnection db = new(Environment.GetEnvironmentVariable("MARKET_DB") ?? "Data Source=market.db;Foreign Keys=True");
    public MarketplaceDBContext() => db.Open();
    public void Dispose() => db.Dispose();
    public SqliteTransaction Begin() => db.BeginTransaction();
    SqliteCommand Command(string sql, object?[] args)
    {
        var cmd = db.CreateCommand();
        cmd.CommandText = sql;
        for (int i = 0; i < args.Length; i++) cmd.Parameters.AddWithValue("$" + i, args[i] ?? DBNull.Value);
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
    public T[] Read<T>(string sql, Func<SqliteDataReader, T> map, params object?[] args)
    {
        using var c = Command(sql, args);
        using var r = c.ExecuteReader();
        var rows = new List<T>();
        while (r.Read()) rows.Add(map(r));
        return rows.ToArray();
    }
    public State View(int user, bool admin)
    {
        var categories = Read("SELECT id,name FROM Categories", r => new Entry(r.GetInt32(0), r.GetString(1)));
        var points = Read("SELECT * FROM Points WHERE active OR $0", r => new Entry(r.GetInt32(0), r.GetString(1), r.GetBoolean(2)), admin);
        var products = Read("""
          SELECT p.*,coalesce(avg(r.stars),0) FROM Products p
          LEFT JOIN Reviews r ON r.product=p.id GROUP BY p.id ORDER BY p.id
          """, r => new Product(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3), r.GetString(4),
            r.GetInt32(5), r.GetInt32(6), r.GetInt32(7), r.GetBoolean(8), r.GetDouble(9)));
        var reviews = Read("SELECT r.id,product,login,stars,body FROM Reviews r JOIN Users u ON u.id=r.user ORDER BY r.id DESC",
            r => new Review(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetInt32(3), r.GetString(4)));
        var cart = Read("SELECT product,qty FROM Cart WHERE user=$0", r => new Item(r.GetInt32(0), r.GetInt32(1)), user);
        var favorites = Read("SELECT product FROM Favorites WHERE user=$0", r => r.GetInt32(0), user);
        var lines = Read("SELECT l.* FROM Lines l JOIN Orders o ON o.id=l.purchase WHERE o.user=$0 OR $1",
            r => (Id: r.GetInt32(0), Value: new Line(r.GetInt32(1), r.GetString(2), r.GetInt32(3), r.GetInt32(4))), user, admin)
            .ToLookup(x => x.Id, x => x.Value);
        var orders = Read("""
          SELECT o.id,login,created,coalesce('ПВЗ • '||p.name,'Доставка • '||address),status,total
          FROM Orders o JOIN Users u ON u.id=o.user LEFT JOIN Points p ON p.id=o.point
          WHERE o.user=$0 OR $1 ORDER BY o.id DESC
          """, r => new Purchase(r.GetInt32(0), r.GetString(1), r.GetDateTime(2), r.GetString(3), r.GetString(4),
             r.GetInt32(5), lines[r.GetInt32(0)].ToArray()), user, admin);
        return new(categories, points, products, reviews, cart, favorites, orders);
    }
}
