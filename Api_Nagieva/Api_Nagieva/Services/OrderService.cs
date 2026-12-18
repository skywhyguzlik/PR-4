using static Validation;
static class OrderService
{
    public static void Buy(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        var items = id == 0 ? db.Read("SELECT product,qty FROM Cart WHERE user=$0", r => new Item(r.GetInt32(0), r.GetInt32(1)), user) : [new Item(id, 1)];
        Check(items.Length > 0, "Корзина пуста.");
        long total = 0;
        foreach (var item in items)
        {
            Check(db.Run("UPDATE Products SET stock=stock-$0 WHERE id=$1 AND active AND stock>=$0", item.Qty, item.Product) == 1, "Товар закончился или недоступен.");
            total += (long)item.Qty * db.Num("SELECT price FROM Products WHERE id=$0", item.Product);
            Check(total <= int.MaxValue, "Сумма заказа слишком велика.");
        }
        Check(c.Qty == total, "Цена изменилась. Обновите каталог.");
        if (c.Point == 0) Check(total > Rules.DeliveryThreshold && text.Length is > 0 and <= 300, "Укажите адрес. Доставка доступна при сумме больше 600 ₽.");
        else Check(db.Num("SELECT active FROM Points WHERE id=$0", c.Point) == 1, "Выберите действующий ПВЗ.");
        db.Run("INSERT INTO Orders VALUES(NULL,$0,$1,nullif($2,0),$3,$4,$5)", user, DateTime.UtcNow.ToString("O"), c.Point, c.Point == 0 ? text : null, Rules.Statuses[0], total);
        int order = db.Num("SELECT last_insert_rowid()");
        foreach (var item in items)
            db.Run("INSERT INTO Lines SELECT $0,id,name,$1,price FROM Products WHERE id=$2", order, item.Qty, item.Product);
        if (id == 0) db.Run("DELETE FROM Cart WHERE user=$0", user);
    }

    public static void SetStatus(MarketplaceDBContext db, int user, Change c)
    {
        int id = c.Id;
        string text = c.Text?.Trim() ?? "";
        Check(Rules.Statuses.Contains(text), "Неизвестный статус.");
        Check(db.Run("UPDATE Orders SET status=$0 WHERE id=$1 AND status NOT IN ('Получен','Отменён')", text, id) == 1, "Заказ уже закрыт.");
        if (text == "Отменён") db.Run("UPDATE Products SET stock=stock+l.qty FROM Lines l WHERE l.purchase=$0 AND Products.id=l.product", id);
    }
}
