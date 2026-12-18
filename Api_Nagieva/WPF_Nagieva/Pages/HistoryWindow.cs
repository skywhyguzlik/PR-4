using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Nagieva;
public partial class MainWindow
{
    void Orders()
    {
        Page(Admin ? "Все заказы" : "История заказов");
        var sort = Pick(new[] { "Сначала новые", "Сначала старые" });
        var list = new StackPanel();
        Add(Row(sort, B("Обновить", async () => { await Refresh(); Orders(); })), list);
        void Display()
        {
            list.Children.Clear();
            if (data.Orders.Length == 0) list.Children.Add(T("Заказов пока нет."));
            foreach (var o in sort.SelectedIndex == 0 ? data.Orders.AsEnumerable() : data.Orders.Reverse())
            {
                var info = new StackPanel();
                foreach (var line in o.Lines) info.Children.Add(T($"{line.Title}   •   {line.Qty} × {Money(line.Price)} = {Money((long)line.Qty * line.Price)}"));
                info.Children.Add(T(o.Destination));
                if (Admin && o.Status is not ("Отменён" or "Получен"))
                {
                    var status = Pick(Rules.Statuses, Array.IndexOf(Rules.Statuses, o.Status));
                    info.Children.Add(Row(status, B("Сохранить статус", () => Change("status", new(o.Id, Text: (string)status.SelectedItem), Orders))));
                }
                list.Children.Add(Card(new Expander { Header = T($"№ {o.Id}   {o.Created.ToLocalTime():dd.MM.yyyy HH:mm}   •   {o.Login}   •   {Money(o.Total)}   •   {o.Status}", 17), Content = info }));
            }
        }
        sort.SelectionChanged += (_, _) => Display(); Display();
    }
}
