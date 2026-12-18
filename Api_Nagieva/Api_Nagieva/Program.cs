using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<MarketplaceDBContext>();
var app = builder.Build();
var hasher = new PasswordHasher<string>();
MarketplaceDBContext.EnsureDatabase();
using (var db = new MarketplaceDBContext())
{
    using var tx = db.Begin();
    db.Run(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "schema.sql")));
    if (db.Num("SELECT count(*) FROM dbo.Categories WITH (UPDLOCK,HOLDLOCK)") == 0)
        db.Run(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "seed.sql")));
    var password = Environment.GetEnvironmentVariable("MARKET_ADMIN");
    if (app.Configuration.GetValue<bool>("demo"))
    {
        password = Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
        Console.WriteLine($"Demo login: admin   Password: {password}");
    }
    if (password is { Length: >= 8 }) db.Run("""
        UPDATE dbo.Users WITH (UPDLOCK,HOLDLOCK) SET hash=@p0 WHERE login=N'admin' AND admin=1;
        IF @@ROWCOUNT=0 INSERT INTO dbo.Users(login,hash,admin) VALUES(N'admin',@p0,1);
        """, hasher.HashPassword("admin", password));
    tx.Commit();
}
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (InvalidOperationException e) { ctx.Response.StatusCode = 400; await ctx.Response.WriteAsync(e.Message); }
    catch (SqlException e) when (e.Number is 2628 or 8152)
    {
        ctx.Response.StatusCode = 400; await ctx.Response.WriteAsync("Превышена длина поля.");
    }
    catch (SqlException e) when (e.Number is 2601 or 2627 or 547)
    {
        ctx.Response.StatusCode = 409; await ctx.Response.WriteAsync("Повтор записи или неверная ссылка на объект.");
    }
});
AuthController.Map(app);
ProductsController.Map(app);
CartController.Map(app);
FavoritesController.Map(app);
ReviewsController.Map(app);
OrdersController.Map(app);
PickupPointsController.Map(app);
CategoriesController.Map(app);
app.Urls.Add($"http://127.0.0.1:{app.Configuration.GetValue<int>("MarketPort", 5184)}");
var clientPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
    "../../../../WPF_Nagieva/bin/Debug/net9.0-windows/WPF_Nagieva.exe"));
if (app.Configuration.GetValue<bool>("demo") && File.Exists(clientPath))
{
    await app.StartAsync();
    using var client = System.Diagnostics.Process.Start(clientPath)!;
    await client.WaitForExitAsync();
    await app.StopAsync();
}
else await app.RunAsync();
