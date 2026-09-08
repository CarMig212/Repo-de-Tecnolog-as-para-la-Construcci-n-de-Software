package Exposicion1;
public class Zombie extends MobHostil {

    public Zombie() {
        super("Zombie", 20);
    }

    @Override
    void atacar() {
        System.out.println("El Zombie va hacia a ti y te golpea con las manos.");
    }
}