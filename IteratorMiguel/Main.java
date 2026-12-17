package Exposicion2;
public class Main {
    public static void main(String[] args) {
        
        Discografia miDiscografia = new Discografia();

        miDiscografia.agregarCancion(new Cancion("Durch den Monsun", "Schrei", 2005));
        miDiscografia.agregarCancion(new Cancion("Monsoon", "Scream", 2007));
        miDiscografia.agregarCancion(new Cancion("Ready, Set, Go!", "Scream", 2007));
        miDiscografia.agregarCancion(new Cancion("Automatic", "Humanoid", 2009));
        miDiscografia.agregarCancion(new Cancion("World Behind My Wall", "Humanoid", 2009));
        miDiscografia.agregarCancion(new Cancion("Run, Run, Run", "Kings of Suburbia", 2014));
        miDiscografia.agregarCancion(new Cancion("Something New", "Dream Machine", 2017));

        System.out.println("Playlist de Tokio Hotel");
        Iterador miIterador = miDiscografia.crearIterador();

        while (miIterador.tieneSiguiente()) {
            Cancion miCancion = miIterador.siguiente();
            miCancion.reproducir();
        }

        System.out.println("Se terminó la playlist");


    } 
}