using static Validation;
static class CategoryService
{
    public static void Save(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        Check(text.Length > 0, "Введите категорию.");
        db.Run("INSERT INTO Categories VALUES(nullif($0,0),$1) ON CONFLICT(id) DO UPDATE SET name=$1", id, text);
    }
}
