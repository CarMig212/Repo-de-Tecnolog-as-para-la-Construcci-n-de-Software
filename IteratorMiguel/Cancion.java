package Exposicion2;
public class Cancion {
    String titulo;
    String album;
    int anio;

public Cancion(String titulo, String album, int anio) {
    this.titulo = titulo;
    this.album = album;
    this.anio = anio;
}

public void reproducir() {
    System.out.println("Reproduciendo: " + titulo + " del álbum " + album + " (" + anio + ")");
}

}