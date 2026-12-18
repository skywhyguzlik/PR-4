using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using static Validation;
static class AuthService
{
    static readonly ConcurrentDictionary<string, (int Id, bool Admin, DateTime Until)> sessions = new ConcurrentDictionary<string, (int Id, bool Admin, DateTime Until)>();
    static readonly PasswordHasher<string> hasher = new PasswordHasher<string>();
    static string Token(HttpRequest request) => request.Headers.Authorization.ToString() is string h && h.StartsWith("Bearer ") ? h[7..] : "";
    public static (int Id, bool Admin) Current(HttpRequest req)
    {
        if (sessions.TryGetValue(Token(req), out var s) && s.Until > DateTime.UtcNow) return (s.Id, s.Admin);
        return (0, false);
    }
    public static void Logout(HttpRequest req) => sessions.TryRemove(Token(req), out _);
    public static IResult Login(string mode, Auth input, MarketplaceDBContext db)
    {
        string login = input.Login?.Trim().ToLowerInvariant() ?? "";
        Check(login.Length is >= 3 and <= 32 && input.Password is { Length: >= 8 and <= 128 }, "Логин 3–32 символа, пароль 8–128.");
        if (mode == "register")
        {
            Check(input.Password == input.Repeat, "Пароли не совпадают.");
            Check(login != "admin", "Логин занят.");
            db.Run("INSERT INTO dbo.Users(login,hash) VALUES(@p0,@p1)", login, hasher.HashPassword(login, input.Password!));
        }
        else Check(mode == "login", "Неизвестный режим.");
        var row = db.Read("SELECT id,hash,admin FROM dbo.Users WHERE login=@p0", r => (Id: r.GetInt32(0), Hash: r.GetString(1), Admin: r.GetBoolean(2)), login).SingleOrDefault();
        if (row.Id == 0 || hasher.VerifyHashedPassword(login, row.Hash, input.Password!) == PasswordVerificationResult.Failed)
            return Results.Text("Неверный логин или пароль.", statusCode: 401);
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        sessions[token] = (row.Id, row.Admin, DateTime.UtcNow.AddHours(8));
        return Results.Ok(new Session(token, login, row.Admin));
    }
}
