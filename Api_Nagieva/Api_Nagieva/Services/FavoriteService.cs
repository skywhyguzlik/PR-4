using static Validation;
static class FavoriteService
{
    public static void Toggle(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        if (db.Run("DELETE FROM Favorites WHERE user=$0 AND product=$1", user, id) == 0)
            db.Run("INSERT INTO Favorites VALUES($0,$1)", user, id);
    }
}
