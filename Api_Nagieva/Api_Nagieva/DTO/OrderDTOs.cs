public record Line(int Product, string Title, int Qty, int Price);
public record Purchase(int Id, string Login, DateTime Created, string Destination, string Status, int Total, Line[] Lines);
