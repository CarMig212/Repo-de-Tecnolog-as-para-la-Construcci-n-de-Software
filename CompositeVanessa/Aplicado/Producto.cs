// Hoja: un producto suelto, no contiene a nadie
public class Producto : IComponente
{
    private readonly decimal _price;
    public string Name { get; }

    public Producto(string name, decimal price)
    {
        Name = name;
        _price = price;
    }

    public decimal CalculatePrice() => _price;

    public void Display(int ident = 0)
    {
        Console.WriteLine(new string('-', ident) + $" {Name} ${_price}");
    }
}
