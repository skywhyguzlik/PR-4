using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Nagieva;
public partial class MainWindow
{
    void Manage()
    {
        Page("Управление магазином");
        Add(Row(Go("Добавить товар", () => Edit(null)), Go("Все заказы", Orders)), T("Изменить товар или удалить отзыв можно в карточке товара."));
        void Section(string title, string action, Entry[] values)
        {
            Add(T(title, 21));
            foreach (var e in values.Prepend(new Entry(0, "")))
            {
                var name = Input(e.Name, 340);
                var on = new CheckBox { Content = "Действует", IsChecked = e.Active, VerticalAlignment = VerticalAlignment.Center };
                var line = Row(name, B(e.Id == 0 ? "Добавить" : "Сохранить", () => Change(action, new(e.Id, Text: name.Text, Active: on.IsChecked == true), Manage)));
                if (action == "point") line.Children.Add(on);
                Add(line);
            }
        }
        Section("Категории", "category", data.Categories);
        Section("Пункты выдачи", "point", data.Points);
    }
    void Edit(Product? p)
    {
        Page(p == null ? "Новый товар" : "Изменение товара");
        var name = Input(p?.Name ?? "", 340); var desc = Input(p?.Description ?? "", 530);
        var price = Input(((p?.Price ?? 0) / 100m).ToString(), 120);
        var stock = Input((p?.Stock ?? 0).ToString(), 100); var pack = Input((p?.Pack ?? 1).ToString(), 90);
        var cats = Pick(data.Categories);
        var photos = Pick(new[] { "apple.jpg", "banana.jpg", "orange.jpg", "pineapple.jpg" });
        if (p != null) { cats.SelectedItem = data.Categories.First(c => c.Id == p.Category); photos.SelectedItem = p.Photo; }
        var active = new CheckBox { Content = "В продаже", IsChecked = p?.Active ?? true, Margin = new Thickness(9) };
        var preview = Photo((string)photos.SelectedItem);
        photos.SelectionChanged += (_, _) => preview.Source = Photo((string)photos.SelectedItem).Source;
        Add(Card(Row(T("Название"), name), Row(T("Описание"), desc), Row(T("Категория"), cats, T("Фото"), photos), preview,
            Row(T("Цена, ₽"), price, T("На складе"), stock, T("В упаковке"), pack), active,
            Row(B("Сохранить товар", async () =>
            {
                if (!decimal.TryParse(price.Text, out var rub) || rub <= 0 || rub > 21474836 || rub * 100 != decimal.Truncate(rub * 100)
                   || !int.TryParse(stock.Text, out int n) || !int.TryParse(pack.Text, out int count))
                    throw new Exception("Проверьте цену, остаток и размер упаковки.");
                await api.Post("product", new Product(p?.Id ?? 0, name.Text, desc.Text, ((Entry)cats.SelectedItem).Id,
                    (string)photos.SelectedItem, (int)(rub * 100), n, count, active.IsChecked == true));
                await Refresh(); Catalog();
            }))));
    }
}
