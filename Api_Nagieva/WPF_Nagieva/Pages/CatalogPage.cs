using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Nagieva;
public partial class MainWindow
{
    static Image Photo(string name) => new() { Height = 145, Source = new BitmapImage(new Uri(System.IO.Path.Combine(AppContext.BaseDirectory, "Images", name))) };
    Product Find(int id) => data.Products.First(p => p.Id == id);
    int Qty(int id) => data.Cart.FirstOrDefault(x => x.Product == id)?.Qty ?? 0;
    void Catalog()
    {
        Page("Свежие фрукты");
        var search = Input(); var min = Input("", 85); var max = Input("", 85);
        var categories = Pick(data.Categories.Prepend(new Entry(0, "Все категории")));
        var grid = Row();
        void Filter()
        {
            grid.Children.Clear();
            if (!decimal.TryParse(min.Text == "" ? "0" : min.Text, out var low) || !decimal.TryParse(max.Text == "" ? "2147483647" : max.Text, out var high))
            {
                grid.Children.Add(T("Введите цену в рублях.")); return;
            }
            foreach (var p in data.Products.Where(p => p.Name.Contains(search.Text.Trim(), StringComparison.OrdinalIgnoreCase)
                && (categories.SelectedIndex == 0 || p.Category == ((Entry)categories.SelectedItem).Id) && p.Price / 100m >= low && p.Price / 100m <= high))
            {
                var card = Card(Photo(p.Photo), T(p.Name, 19), T($"{Money(p.Price)}   ·   {p.Pack} шт.   ·   {Rating(p)}"),
                    Row(Go("Подробнее", () => Details(p)), T(Available(p) ? $"Остаток {p.Stock}" : "Нет в продаже")));
                card.Width = 314; grid.Children.Add(card);
            }
            if (grid.Children.Count == 0) grid.Children.Add(T("Ничего не найдено. Измените условия поиска."));
        }
        Add(Row(T("Поиск"), search, categories, T("От"), min, T("до"), max, T("₽")), grid);
        foreach (var box in new[] { search, min, max }) box.TextChanged += (_, _) => Filter();
        categories.SelectionChanged += (_, _) => Filter(); Filter();
    }
    static string Rating(Product p) => p.Rating == 0 ? "Нет оценок" : $"★ {p.Rating:0.0}";
    static bool Available(Product p) => p.Active && p.Stock > 0;
}
