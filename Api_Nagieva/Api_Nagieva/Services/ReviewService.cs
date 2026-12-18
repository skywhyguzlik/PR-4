using static Validation;
static class ReviewService
{
    public static void Save(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        Check(c.Qty is >= 1 and <= 5 && text.Length is > 0 and <= 1000, "Введите оценку и отзыв до 1000 символов.");
        db.Run("""
          INSERT INTO Reviews(user,product,stars,body) VALUES($0,$1,$2,$3)
          ON CONFLICT(user,product) DO UPDATE SET stars=$2,body=$3
          """, user, id, c.Qty, text);
    }

    public static void Delete(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        db.Run("DELETE FROM Reviews WHERE id=$0", id);
    }
}
