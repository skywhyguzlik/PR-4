using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<MarketplaceDBContext>();
var app = builder.Build();
var hasher = new PasswordHasher<string>();
using (var db = new MarketplaceDBContext())
{
    using var tx = db.Begin();
    db.Run(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "schema.sql")));
    if (db.Num("SELECT count(*) FROM Categories") == 0)
        db.Run(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "seed.sql")));
    var password = Environment.GetEnvironmentVariable("MARKET_ADMIN");
    if (app.Configuration.GetValue<bool>("demo"))
    {
        password = Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
        Console.WriteLine($"Demo login: admin   Password: {password}");
    }
    if (password is { Length: >= 8 }) db.Run("""
        INSERT INTO Users(login,hash,admin) VALUES('admin',$0,1)
        ON CONFLICT(login) DO UPDATE SET hash=excluded.hash WHERE Users.admin=1
        """, hasher.HashPassword("admin", password));
    tx.Commit();
}
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (InvalidOperationException e) { ctx.Response.StatusCode = 400; await ctx.Response.WriteAsync(e.Message); }
    catch (SqliteException e) when (e.SqliteErrorCode == 19)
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
app.Urls.Add("http://127.0.0.1:5184");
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
