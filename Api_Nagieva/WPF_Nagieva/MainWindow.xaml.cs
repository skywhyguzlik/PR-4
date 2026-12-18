using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Nagieva;
public partial class MainWindow : Window
{
    readonly ApiClient api = new();
    State data = null!;
    Session? me;
    bool Admin => me?.Admin == true;
    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await Safe(async () => { await Refresh(); Catalog(); });
    }
    async Task Safe(Func<Task> action)
    {
        try { IsEnabled = false; await action(); }
        catch (Exception e)
        {
            MessageBox.Show(e is HttpRequestException ? "Запустите сервер и повторите попытку." : e.Message, "Долька");
            if (data == null) Nav.Children.Add(B("Повторить подключение", async () => { await Refresh(); Catalog(); }));
        }
        finally { IsEnabled = true; }
    }
    async Task Refresh() => data = await api.Load();
    async Task Change(string action, Change c, Action next)
    {
        await api.Post("change/" + action, c); await Refresh(); next();
    }
    static string Money(long n) => (n / 100m).ToString("0.##") + " ₽";
    static TextBlock T(string s, int size = 15) => new() { Text = s, FontSize = size, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(5), VerticalAlignment = VerticalAlignment.Center };
    Button B(string s, Func<Task> f)
    {
        var b = new Button { Content = s };
        b.Click += async (_, _) => await Safe(f); return b;
    }
    Button Go(string s, Action f) => B(s, () => { f(); return Task.CompletedTask; });
    static TextBox Input(string value = "", int width = 230) => new() { Text = value, Width = width, HorizontalAlignment = HorizontalAlignment.Left };
    static ComboBox Pick<TValue>(IEnumerable<TValue> values, int index = 0, int width = 210) => new() { ItemsSource = values, SelectedIndex = index, Width = width, HorizontalAlignment = HorizontalAlignment.Left };
    static WrapPanel Row(params UIElement[] controls)
    {
        var panel = new WrapPanel();
        foreach (var c in controls) panel.Children.Add(c);
        return panel;
    }
    static Border Card(params UIElement[] controls)
    {
        var panel = new StackPanel();
        foreach (var c in controls) panel.Children.Add(c);
        return new Border { Child = panel, Padding = new Thickness(13), Background = Brushes.White, CornerRadius = new CornerRadius(14), Margin = new Thickness(5) };
    }
    void Add(params UIElement[] items) { foreach (var item in items) Body.Children.Add(item); }
    void Page(string title)
    {
        TitleText.Text = title; Body.Children.Clear(); Scroll.ScrollToTop(); Nav.Children.Clear();
        Nav.Children.Add(T("● Долька   ", 23));
        Nav.Children.Add(B("Каталог", async () => { await Refresh(); Catalog(); }));
        if (me == null) Nav.Children.Add(Go("Вход и регистрация", Login));
        else
        {
            Nav.Children.Add(Go("Избранное", Favorites));
            Nav.Children.Add(Go($"Корзина · {data.Cart.Sum(i => (long)i.Qty)}", Cart));
            Nav.Children.Add(Go("Заказы", Orders));
            if (Admin) Nav.Children.Add(Go("Управление", Manage));
            Nav.Children.Add(B("Выйти · " + me.Login, async () =>
            {
                await api.Post("logout", new { }); me = null; api.SetSession(null); await Refresh(); Catalog();
            }));
        }
    }
}
