// Compuesto: una caja puede tener productos u otras cajas, y se trata igual que un producto
public class Box : IComponente
{
    private readonly List<IComponente> _children = new();
    public string Name { get; }

    public Box(string name) => Name = name;

    public void Add(IComponente componente) => _children.Add(componente);
    public void Remove(IComponente componente) => _children.Remove(componente);

    public decimal CalculatePrice() => _children.Sum(child => child.CalculatePrice());

    public void Display(int ident = 0)
    {
        Console.WriteLine(new string('-', ident) + $" + [caja] {Name} (${CalculatePrice()})");
        foreach (var child in _children)
        {
            child.Display(ident + 2);
        }
    }
}
