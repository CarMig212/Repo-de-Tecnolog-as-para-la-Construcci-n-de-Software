public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Casa personalizada (sin Director) ===");
        Casa personalizada = new CasaBuilder()
            .ConPisos(2)
            .ConColor("Terracota")
            .ConMaterial()
            .ConTecho()
            .ConGarage()
            .Build();
        personalizada.Mostrar();

        Director directorTradicional = new Director(new CasaBuilder());
        Director directorModerno = new Director(new CasaBuilderModerna());

        Console.WriteLine("\n=== Casa básica (Director + builder tradicional) ===");
        directorTradicional.ConstruirCasaBasica().Mostrar();

        Console.WriteLine("\n=== Casa moderna (Director + builder moderno) ===");
        directorModerno.ConstruirCasaModerna().Mostrar();

        Console.WriteLine("\n=== Casa de lujo (mismos pasos, distinto builder) ===");
        directorTradicional.ConstruirCasaDeLujo().Mostrar();
        directorModerno.ConstruirCasaDeLujo().Mostrar();
    }
}
