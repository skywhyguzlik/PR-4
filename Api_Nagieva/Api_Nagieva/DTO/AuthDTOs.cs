public record Auth(string Login, string Password, string Repeat = "");
public record Session(string Token, string Login, bool Admin);
