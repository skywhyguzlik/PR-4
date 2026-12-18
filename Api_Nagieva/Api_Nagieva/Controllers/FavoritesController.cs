static class FavoritesController
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/change/favorite", (MarketplaceDBContext db, HttpRequest req, Change c) =>
        {
            var (user, admin) = AuthService.Current(req);
            if (user == 0) return Results.Unauthorized();

            using var transaction = db.Begin();
            FavoriteService.Toggle(db, user, c);
            transaction.Commit();
            return Results.Ok();
        });
    }
}
