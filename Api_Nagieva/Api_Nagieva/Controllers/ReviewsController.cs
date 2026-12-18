static class ReviewsController
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/change/review", (MarketplaceDBContext db, HttpRequest req, Change c) =>
        {
            var (user, admin) = AuthService.Current(req);
            if (user == 0) return Results.Unauthorized();

            using var transaction = db.Begin();
            ReviewService.Save(db, user, c);
            transaction.Commit();
            return Results.Ok();
        });
        app.MapPost("/change/moderate", (MarketplaceDBContext db, HttpRequest req, Change c) =>
        {
            var (user, admin) = AuthService.Current(req);
            if (user == 0) return Results.Unauthorized();
            if (!admin) return Results.StatusCode(403);
            using var transaction = db.Begin();
            ReviewService.Delete(db, user, c);
            transaction.Commit();
            return Results.Ok();
        });
    }
}
