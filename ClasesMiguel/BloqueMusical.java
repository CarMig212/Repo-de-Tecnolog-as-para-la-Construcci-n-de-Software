package Exposicion1;
public class BloqueMusical implements ActivablePorRedstone{
    @Override
    public void activar() { System.out.println("Bloque recibe señal y reproduce música");}
    @Override
    public void desactivar() { System.out.println("Bloque recibe señal y deja de reproducir música");}
}