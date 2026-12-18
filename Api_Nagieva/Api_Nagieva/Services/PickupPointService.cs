using static Validation;
static class PickupPointService
{
    public static void Save(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        Check(text.Length > 0, "Введите адрес.");
        if (id > 0 && db.Num("SELECT count(*) FROM Orders WHERE point=$0", id) > 0 && db.Num("SELECT name<>$1 FROM Points WHERE id=$0", id, text) > 0)
        {
            db.Run("UPDATE Points SET active=0 WHERE id=$0", id);
            id = 0;
        }
        db.Run("INSERT INTO Points VALUES(nullif($0,0),$1,$2) ON CONFLICT(id) DO UPDATE SET name=$1,active=$2", id, text, c.Active);
    }
}
