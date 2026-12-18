static class Validation
{
    public static void Check(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
}
