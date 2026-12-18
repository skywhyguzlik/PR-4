using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Nagieva;
public partial class MainWindow
{
    void Checkout(int id)
    {
        long total = id == 0 ? Total() : Find(id).Price;
        Page("Получение заказа   ·   " + Money(total));
        if (id != 0) Add(T(Find(id).Name + " × 1"));
        else foreach (var i in data.Cart) Add(T($"{Find(i.Product).Name} × {i.Qty}"));
        var options = data.Points.Where(x => x.Active).ToList();
        if (total > Rules.DeliveryThreshold) options.Add(new(0, "Доставка по адресу"));
        var point = Pick(options, options.Count == 0 ? -1 : 0, 350);
        var address = Input("", 390);
        var field = Row(T("Адрес доставки"), address);
        void Toggle() => field.Visibility = point.SelectedItem is Entry { Id: 0 } ? Visibility.Visible : Visibility.Collapsed;
        Toggle(); point.SelectionChanged += (_, _) => Toggle();
        Add(Card(T("Выберите пункт выдачи. Доставка доступна при сумме больше 600 ₽."), point, field,
            Row(B("Подтвердить заказ", async () =>
            {
                if (point.SelectedItem is not Entry e) throw new Exception("Нет действующих ПВЗ.");
                await Change("buy", new(id, checked((int)total), e.Id == 0 ? address.Text : "", e.Id), Orders);
            }))));
    }
}
