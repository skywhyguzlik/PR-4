using static Validation;
static class PickupPointService
{
    public static void Save(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        Check(text.Length > 0, "Введите адрес.");
        if (id > 0 && db.Num("SELECT count(*) FROM dbo.Orders WHERE point=@p0", id) > 0 && db.Num("SELECT COUNT(*) FROM dbo.Points WHERE id=@p0 AND name<>@p1", id, text) > 0)
        {
            db.Run("UPDATE dbo.Points SET active=0 WHERE id=@p0", id);
            id = 0;
        }
        db.Run("IF @p0=0 INSERT INTO dbo.Points(name,active) VALUES(@p1,@p2); ELSE UPDATE dbo.Points SET name=@p1,active=@p2 WHERE id=@p0", id, text, c.Active);
    }
}
