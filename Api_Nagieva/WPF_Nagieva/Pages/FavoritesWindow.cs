using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Nagieva;
public partial class MainWindow
{
    void Favorites()
    {
        Page("Избранное");
        if (data.Favorites.Length == 0) Add(T("Добавьте понравившиеся товары из каталога."));
        foreach (var id in data.Favorites)
        {
            var p = Find(id);
            var row = Row(Go(p.Name, () => Details(p)), T(Money(p.Price)), B("Убрать", () => Change("favorite", new(id), Favorites)));
            if (Available(p)) row.Children.Add(B("Перенести в корзину", () => Change("move", new(id), Favorites)));
            else row.Children.Add(T("Нет в продаже"));
            Add(Card(row));
        }
    }
}
