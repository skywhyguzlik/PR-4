static class AuthController
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/auth/{mode}", AuthService.Login);
        app.MapPost("/logout", (HttpRequest req) => { AuthService.Logout(req); return Results.Ok(); });
    }
}
