// Builder de casas modernas: concreto y techo de losa plana
public class CasaBuilderModerna : ICasaBuilder
{
    private Casa _casa = new Casa();

    public ICasaBuilder ConPisos(int pisos)
    {
        _casa.Pisos = pisos;
        return this;
    }

    public ICasaBuilder ConColor(string color)
    {
        _casa.Color = color;
        return this;
    }

    public ICasaBuilder ConMaterial()
    {
        _casa.Material = "Concreto";
        return this;
    }

    public ICasaBuilder ConTecho()
    {
        _casa.TieneTecho = true;
        _casa.TipoTecho = "losa plana";
        return this;
    }

    public ICasaBuilder ConGarage()
    {
        _casa.TieneGarage = true;
        return this;
    }

    public ICasaBuilder ConJardin()
    {
        _casa.TieneJardin = true;
        return this;
    }

    public ICasaBuilder ConAlberca()
    {
        _casa.TieneAlberca = true;
        return this;
    }

    public Casa Build()
    {
        Casa terminada = _casa;
        _casa = new Casa();     // se reinicia para poder construir otra casa
        return terminada;
    }
}
