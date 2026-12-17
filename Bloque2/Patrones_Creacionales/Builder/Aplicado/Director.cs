public class Director
{
    private readonly ICasaBuilder _builder;

    public Director(ICasaBuilder builder)
    {
        _builder = builder;
    }

    public Casa ConstruirCasaBasica()
    {
        return _builder
            .ConPisos(1)
            .ConColor("Verde Menta")
            .ConMaterial()
            .ConTecho()
            .Build();
    }

    public Casa ConstruirCasaModerna()
    {
        return _builder
            .ConPisos(4)
            .ConColor("Blanco Ostion")
            .ConMaterial()
            .ConTecho()
            .ConJardin()
            .ConAlberca()
            .Build();
    }

    public Casa ConstruirCasaDeLujo()
    {
        return _builder
            .ConPisos(3)
            .ConColor("Azul Rey")
            .ConMaterial()
            .ConTecho()
            .ConGarage()
            .ConJardin()
            .ConAlberca()
            .Build();
    }
}
