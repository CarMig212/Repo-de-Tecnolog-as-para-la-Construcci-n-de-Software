public interface ICasaBuilder
{
    ICasaBuilder ConPisos(int pisos);
    ICasaBuilder ConColor(string color);
    ICasaBuilder ConMaterial();
    ICasaBuilder ConTecho();
    ICasaBuilder ConGarage();
    ICasaBuilder ConJardin();
    ICasaBuilder ConAlberca();
    Casa Build();
}
