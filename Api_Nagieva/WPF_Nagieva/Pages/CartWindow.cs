using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Nagieva;
public partial class MainWindow
{
    long Total() => data.Cart.Sum(i => (long)i.Qty * Find(i.Product).Price);
    void Cart()
    {
        Page("Корзина");
        if (data.Cart.Length == 0) { Add(T("Корзина пуста.")); return; }
        bool ready = true;
        foreach (var i in data.Cart)
        {
            var p = Find(i.Product);
            Task Set(int n) => Change("cart", new(p.Id, n), Cart);
            var row = Row(Go(p.Name, () => Details(p)), T(Money(p.Price)), B("−", () => Set(i.Qty - 1)), T(i.Qty.ToString()),
                B("+", () => Set(i.Qty + 1)), T("= " + Money((long)p.Price * i.Qty)), B("Удалить", () => Set(0)));
            if (!Available(p) || i.Qty > p.Stock) { ready = false; row.Children.Add(T("Недостаточно товара")); }
            Add(Card(row));
        }
        Add(T("Итого   " + Money(Total()), 22));
        if (ready) Add(Row(Go("Оформить все товары", () => Checkout(0))));
    }
}
