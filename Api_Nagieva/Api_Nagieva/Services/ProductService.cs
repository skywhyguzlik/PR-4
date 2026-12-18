using static Validation;
static class ProductService
{
    public static void Save(MarketplaceDBContext db, Product p)
    {
        Check(!string.IsNullOrWhiteSpace(p.Name) && !string.IsNullOrWhiteSpace(p.Description) &&
            p.Stock >= 0 && p.Pack > 0 && p.Price > 0 && p.Photo is "apple.jpg" or "banana.jpg" or "orange.jpg" or "pineapple.jpg", "Проверьте поля товара.");
        db.Run("""
            INSERT INTO Products VALUES(nullif($0,0),$1,$2,$3,$4,$5,$6,$7,$8)
            ON CONFLICT(id) DO UPDATE SET name=$1,description=$2,category=$3,photo=$4,price=$5,stock=$6,pack=$7,active=$8
            """, p.Id, p.Name.Trim(), p.Description, p.Category, p.Photo, p.Price, p.Stock, p.Pack, p.Active);
    }
}
