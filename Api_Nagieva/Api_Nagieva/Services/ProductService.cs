using static Validation;
static class ProductService
{
    public static void Save(MarketplaceDBContext db, Product p)
    {
        Check(!string.IsNullOrWhiteSpace(p.Name) && !string.IsNullOrWhiteSpace(p.Description) &&
            p.Stock >= 0 && p.Pack > 0 && p.Price > 0 && p.Photo is "apple.jpg" or "banana.jpg" or "orange.jpg" or "pineapple.jpg", "Проверьте поля товара.");
        db.Run("""
            IF @p0=0 INSERT INTO dbo.Products(name,description,category,photo,price,stock,pack,active) VALUES(@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8)
            ELSE UPDATE dbo.Products SET name=@p1,description=@p2,category=@p3,photo=@p4,price=@p5,stock=@p6,pack=@p7,active=@p8 WHERE id=@p0
            """, p.Id, p.Name.Trim(), p.Description, p.Category, p.Photo, p.Price, p.Stock, p.Pack, p.Active);
    }
}
