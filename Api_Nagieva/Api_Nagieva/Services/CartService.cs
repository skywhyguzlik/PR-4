using static Validation;
static class CartService
{
    public static void Set(MarketplaceDBContext db, int user, Change c, bool move)
    {
        int id = c.Id;
        int qty = move ? 1 + db.Num("SELECT qty FROM Cart WHERE user=$0 AND product=$1", user, id) : c.Qty;
        if (qty == 0) db.Run("DELETE FROM Cart WHERE user=$0 AND product=$1", user, id);
        else
        {
            Check(qty > 0 && qty <= db.Num("SELECT stock FROM Products WHERE id=$0 AND active", id), "Недостаточно товара на складе.");
            db.Run("INSERT OR REPLACE INTO Cart VALUES($0,$1,$2)", user, id, qty);
            if (move) db.Run("DELETE FROM Favorites WHERE user=$0 AND product=$1", user, id);
        }
    }
}
