// Componente: lo que tienen en común un producto suelto y una caja con productos
public interface IComponente
{
    string Name { get; }
    decimal CalculatePrice();
    void Display(int ident = 0);
}
