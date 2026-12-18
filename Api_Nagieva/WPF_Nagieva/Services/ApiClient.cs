using System.Net.Http;
using System.Net.Http.Json;
namespace WPF_Nagieva;
sealed class ApiClient
{
    readonly HttpClient http = new() { BaseAddress = new Uri("http://127.0.0.1:5184/"), Timeout = TimeSpan.FromSeconds(10) };
    public async Task<HttpResponseMessage> Post(string url, object value)
    {
        var response = await http.PostAsJsonAsync(url, value);
        if (!response.IsSuccessStatusCode)
        {
            string msg = await response.Content.ReadAsStringAsync();
            throw new Exception(msg.Length is > 0 and < 300 ? msg : "Действие недоступно. Проверьте вход и данные.");
        }
        return response;
    }

    public async Task<State> Load() => (await http.GetFromJsonAsync<State>("state"))!;
    public void SetSession(Session? session) =>
        http.DefaultRequestHeaders.Authorization = session == null ? null : new("Bearer", session.Token);
}
