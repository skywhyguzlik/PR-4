using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Nagieva;
public partial class MainWindow
{
    void Login()
    {
        Page("Личный кабинет");
        var name = Input();
        PasswordBox pass = new() { Width = 230, Padding = new Thickness(8) }, repeat = new() { Width = 230, Padding = new Thickness(8) };
        async Task Enter(string mode)
        {
            var response = await api.Post("auth/" + mode, new Auth(name.Text, pass.Password, repeat.Password));
            me = await response.Content.ReadFromJsonAsync<Session>();
            api.SetSession(me);
            await Refresh(); Catalog();
        }
        Add(Card(T("Логин"), name, T("Пароль · от 8 символов"), Row(pass, B("Войти", () => Enter("login"))),
            T("Для регистрации повторите пароль"), Row(repeat, B("Создать аккаунт", () => Enter("register")))));
    }
}
