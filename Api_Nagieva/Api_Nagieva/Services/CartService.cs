using static Validation;
static class CartService
{
    public static void Set(MarketplaceDBContext db, int user, Change c, bool move)
    {
        int id = c.Id;
        int qty = move ? 1 + db.Num("SELECT qty FROM dbo.Cart WHERE userId=@p0 AND product=@p1", user, id) : c.Qty;
        if (qty == 0) db.Run("DELETE FROM dbo.Cart WHERE userId=@p0 AND product=@p1", user, id);
        else
        {
            Check(qty > 0 && qty <= db.Num("SELECT stock FROM dbo.Products WHERE id=@p0 AND active=1", id), "Недостаточно товара на складе.");
            db.Run("UPDATE dbo.Cart WITH (UPDLOCK,HOLDLOCK) SET qty=@p2 WHERE userId=@p0 AND product=@p1; IF @@ROWCOUNT=0 INSERT INTO dbo.Cart VALUES(@p0,@p1,@p2)", user, id, qty);
            if (move) db.Run("DELETE FROM dbo.Favorites WHERE userId=@p0 AND product=@p1", user, id);
        }
    }
}
