using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Nagieva;
public partial class MainWindow
{
    void Details(Product p)
    {
        Page(p.Name);
        var buttons = Row();
        void Reload() => Details(Find(p.Id));
        if (me == null) buttons.Children.Add(Go("Войти для покупки", Login));
        else
        {
            if (Available(p))
            {
                buttons.Children.Add(B("В корзину", () => Change("cart", new(p.Id, Qty(p.Id) + 1), Reload)));
                buttons.Children.Add(Go("Купить сейчас", () => Checkout(p.Id)));
            }
            buttons.Children.Add(B(data.Favorites.Contains(p.Id) ? "Из избранного" : "В избранное", () => Change("favorite", new(p.Id), Reload)));
        }
        if (Admin) buttons.Children.Add(Go("Редактировать", () => Edit(p)));
        Add(Card(Photo(p.Photo), T(p.Description, 18), T($"{data.Categories.First(c => c.Id == p.Category)}   •   {Money(p.Price)}   •   {p.Pack} шт. в упаковке   •   Остаток {p.Stock}   •   " + (Available(p) ? "В продаже" : "Недоступно")), buttons), T("Отзывы   ·   " + Rating(p), 21));
        if (me != null)
        {
            var stars = Pick(new[] { 5, 4, 3, 2, 1 }, 0, 75); var review = Input("", 400);
            Add(Row(T("Оценка"), stars, review, B("Сохранить отзыв", () => Change("review", new(p.Id, (int)stars.SelectedItem, review.Text), Reload))));
        }
        foreach (var r in data.Reviews.Where(x => x.Product == p.Id))
        {
            var line = Row(T($"{r.Author}   ★ {r.Stars}"));
            if (Admin) line.Children.Add(B("Удалить", () => Change("moderate", new(r.Id), Reload)));
            Add(Card(line, T(r.Body)));
        }
    }
}
