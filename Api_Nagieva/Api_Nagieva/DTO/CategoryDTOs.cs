public record Entry(int Id, string Name, bool Active = true)
{
    public override string ToString() => Name;
}
