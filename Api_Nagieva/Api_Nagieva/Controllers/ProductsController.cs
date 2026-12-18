static class ProductsController
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/state", (MarketplaceDBContext db, HttpRequest req) =>
        {
            var u = AuthService.Current(req);
            return db.View(u.Id, u.Admin);
        });
        app.MapPost("/product", (MarketplaceDBContext db, HttpRequest req, Product p) =>
        {
            if (!AuthService.Current(req).Admin) return Results.StatusCode(403);
            ProductService.Save(db, p);
            return Results.Ok();
        });
    }
}
