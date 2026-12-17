package Exposicion2;
public class Discografia implements ColeccionCanciones{
    private Cancion[] canciones = new Cancion[10];
    private int total = 0;

    public void agregarCancion(Cancion cancion) {
        if (total < canciones.length) {
            canciones[total] = cancion;
            total++;
        } else {
            System.out.println("Ya no caben más canciones en la discografía");
        }
    }

    public int getTotal() { return total;}
    public Cancion getCancion(int posicion) { return canciones[posicion];}

    @Override
    public Iterador crearIterador() { return new IteradorDiscografia(this);}
}