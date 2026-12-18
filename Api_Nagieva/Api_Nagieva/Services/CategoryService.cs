using static Validation;
static class CategoryService
{
    public static void Save(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        Check(text.Length > 0, "Введите категорию.");
        db.Run("IF @p0=0 INSERT INTO dbo.Categories(name) VALUES(@p1); ELSE UPDATE dbo.Categories SET name=@p1 WHERE id=@p0", id, text);
    }
}
