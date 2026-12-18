using static Validation;
static class OrderService
{
    public static void Buy(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        var items = id == 0 ? db.Read("SELECT product,qty FROM dbo.Cart WITH (UPDLOCK,HOLDLOCK) WHERE userId=@p0 ORDER BY product", r => new Item(r.GetInt32(0), r.GetInt32(1)), user) : [new Item(id, 1)];
        Check(items.Length > 0, "Корзина пуста.");
        long total = 0;
        foreach (var item in items)
        {
            Check(db.Run("UPDATE dbo.Products SET stock=stock-@p0 WHERE id=@p1 AND active=1 AND stock>=@p0", item.Qty, item.Product) == 1, "Товар закончился или недоступен.");
            total += (long)item.Qty * db.Num("SELECT price FROM dbo.Products WHERE id=@p0", item.Product);
            Check(total <= int.MaxValue, "Сумма заказа слишком велика.");
        }
        Check(c.Qty == total, "Цена изменилась. Обновите каталог.");
        if (c.Point == 0) Check(total > Rules.DeliveryThreshold && text.Length is > 0 and <= 300, "Укажите адрес. Доставка доступна при сумме больше 600 ₽.");
        else Check(db.Num("SELECT active FROM dbo.Points WHERE id=@p0", c.Point) == 1, "Выберите действующий ПВЗ.");
        int order = db.Num("""
            INSERT INTO dbo.Orders(userId,point,address,status,total)
            OUTPUT INSERTED.id VALUES(@p0,nullif(@p1,0),@p2,@p3,@p4)
            """, user, c.Point, c.Point == 0 ? text : null, Rules.Statuses[0], total);
        foreach (var item in items)
            db.Run("INSERT INTO dbo.Lines SELECT @p0,id,name,@p1,price FROM dbo.Products WHERE id=@p2", order, item.Qty, item.Product);
        if (id == 0) db.Run("DELETE FROM dbo.Cart WHERE userId=@p0", user);
    }

    public static void SetStatus(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        Check(Rules.Statuses.Contains(text), "Неизвестный статус.");
        Check(db.Run("UPDATE dbo.Orders SET status=@p0 WHERE id=@p1 AND status NOT IN (N'Получен',N'Отменён')", text, id) == 1, "Заказ уже закрыт.");
        if (text == "Отменён") db.Run("UPDATE p SET stock=p.stock+l.qty FROM dbo.Products p JOIN dbo.Lines l ON p.id=l.product WHERE l.purchase=@p0", id);
    }
}
