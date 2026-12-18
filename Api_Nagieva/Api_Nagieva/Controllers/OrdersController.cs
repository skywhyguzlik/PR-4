static class OrdersController
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/change/buy", (MarketplaceDBContext db, HttpRequest req, Change c) =>
        {
            var (user, admin) = AuthService.Current(req);
            if (user == 0) return Results.Unauthorized();

            using var transaction = db.Begin();
            OrderService.Buy(db, user, c);
            transaction.Commit();
            return Results.Ok();
        });
        app.MapPost("/change/status", (MarketplaceDBContext db, HttpRequest req, Change c) =>
        {
            var (user, admin) = AuthService.Current(req);
            if (user == 0) return Results.Unauthorized();
            if (!admin) return Results.StatusCode(403);
            using var transaction = db.Begin();
            OrderService.SetStatus(db, user, c);
            transaction.Commit();
            return Results.Ok();
        });
    }
}
