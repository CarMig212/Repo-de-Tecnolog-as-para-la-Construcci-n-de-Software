package Exposicion2;
public class IteradorDiscografia implements Iterador{
    private Discografia discografia;
    private int posicion = 0;

    public IteradorDiscografia(Discografia discografia) {
        this.discografia = discografia;
    }

    @Override
    public boolean tieneSiguiente() { return posicion < discografia.getTotal();}
    @Override
    public Cancion siguiente() { return discografia.getCancion(posicion++);}
}