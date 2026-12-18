static class CategoriesController
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/change/category", (MarketplaceDBContext db, HttpRequest req, Change c) =>
        {
            var (user, admin) = AuthService.Current(req);
            if (user == 0) return Results.Unauthorized();
            if (!admin) return Results.StatusCode(403);
            using var transaction = db.Begin();
            CategoryService.Save(db, user, c);
            transaction.Commit();
            return Results.Ok();
        });
    }
}
