static class CartController
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/change/cart", (MarketplaceDBContext db, HttpRequest req, Change c) =>
        {
            var (user, admin) = AuthService.Current(req);
            if (user == 0) return Results.Unauthorized();

            using var transaction = db.Begin();
            CartService.Set(db, user, c, false);
            transaction.Commit();
            return Results.Ok();
        });
        app.MapPost("/change/move", (MarketplaceDBContext db, HttpRequest req, Change c) =>
        {
            var (user, admin) = AuthService.Current(req);
            if (user == 0) return Results.Unauthorized();

            using var transaction = db.Begin();
            CartService.Set(db, user, c, true);
            transaction.Commit();
            return Results.Ok();
        });
    }
}
