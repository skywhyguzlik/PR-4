using static Validation;
static class ReviewService
{
    public static void Save(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        Check(c.Qty is >= 1 and <= 5 && text.Length is > 0 and <= 1000, "Введите оценку и отзыв до 1000 символов.");
        db.Run("""
          UPDATE dbo.Reviews WITH (UPDLOCK,HOLDLOCK) SET stars=@p2,body=@p3 WHERE userId=@p0 AND product=@p1;
          IF @@ROWCOUNT=0 INSERT INTO dbo.Reviews(userId,product,stars,body) VALUES(@p0,@p1,@p2,@p3)
          """, user, id, c.Qty, text);
    }

    public static void Delete(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        db.Run("DELETE FROM dbo.Reviews WHERE id=@p0", id);
    }
}
