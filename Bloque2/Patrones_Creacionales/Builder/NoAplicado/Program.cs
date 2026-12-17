// Sin Builder: "constructor telescópico". Un constructor por cada combinación
// y uno gigante con muchos bool que no se entienden al leer la llamada.
public class Casa
{
    public int Pisos { get; set; }
    public string Color { get; set; }
    public bool TieneTecho { get; set; }
    public bool TieneGarage { get; set; }
    public bool TieneAlberca { get; set; }
    public bool TieneJardin { get; set; }

    public Casa(int pisos)
        : this(pisos, "Blanco") { }

    public Casa(int pisos, string color)
        : this(pisos, color, true, false, false, false) { }

    public Casa(int pisos, string color, bool techo, bool garage, bool alberca, bool jardin)
    {
        Pisos = pisos;
        Color = color;
        TieneTecho = techo;
        TieneGarage = garage;
        TieneAlberca = alberca;
        TieneJardin = jardin;
    }

    public void Mostrar()
    {
        Console.WriteLine($"{Pisos} piso(s), color {Color} | techo: {TieneTecho}, garage: {TieneGarage}, alberca: {TieneAlberca}, jardín: {TieneJardin}");
    }
}

public class Program
{
    public static void Main()
    {
        Casa sencilla = new Casa(1);
        Casa pintada = new Casa(2, "Azul");

        // ¿Qué significa cada true/false? Hay que ir a ver el constructor...
        Casa completa = new Casa(3, "Gris", true, false, true, true);

        sencilla.Mostrar();
        pintada.Mostrar();
        completa.Mostrar();
    }
}
