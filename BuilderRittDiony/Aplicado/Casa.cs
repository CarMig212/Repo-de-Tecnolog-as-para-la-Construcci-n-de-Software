public class Casa
{
    public int Pisos { get; set; }
    public string Color { get; set; } = "";
    public string Material { get; set; } = "";
    public bool TieneTecho { get; set; }
    public string TipoTecho { get; set; } = "";
    public bool TieneGarage { get; set; }
    public bool TieneJardin { get; set; }
    public bool TieneAlberca { get; set; }

    public void Mostrar()
    {
        Console.WriteLine("Mi casa tiene: ");
        Console.WriteLine($"  {Pisos} piso(s), es de color {Color}");
        Console.WriteLine($"  Es de {Material}");
        Console.WriteLine(TieneTecho ? $"  Techo de tipo {TipoTecho}" : "  No tiene techo");
        Console.WriteLine($"  {(TieneGarage ? "Tiene" : "No tiene")} garage");
        Console.WriteLine($"  {(TieneJardin ? "Tiene" : "No tiene")} jardín");
        Console.WriteLine($"  {(TieneAlberca ? "Tiene" : "No tiene")} alberca");
    }
}
