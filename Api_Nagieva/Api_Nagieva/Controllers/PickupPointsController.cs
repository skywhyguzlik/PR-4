static class PickupPointsController
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/change/point", (MarketplaceDBContext db, HttpRequest req, Change c) =>
        {
            var (user, admin) = AuthService.Current(req);
            if (user == 0) return Results.Unauthorized();
            if (!admin) return Results.StatusCode(403);
            using var transaction = db.Begin();
            PickupPointService.Save(db, user, c);
            transaction.Commit();
            return Results.Ok();
        });
    }
}
