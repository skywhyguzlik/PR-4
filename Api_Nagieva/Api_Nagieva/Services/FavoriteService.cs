using static Validation;
static class FavoriteService
{
    public static void Toggle(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        if (db.Run("DELETE FROM dbo.Favorites WHERE userId=@p0 AND product=@p1", user, id) == 0)
            db.Run("INSERT INTO dbo.Favorites VALUES(@p0,@p1)", user, id);
    }
}
