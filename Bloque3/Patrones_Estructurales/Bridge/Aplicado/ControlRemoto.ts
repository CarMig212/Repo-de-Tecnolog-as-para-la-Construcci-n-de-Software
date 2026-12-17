import { Dispositivo } from "./Dispositivo";

// Abstracción: el control NO sabe qué dispositivo maneja, solo usa la interfaz.
// El "puente" es el atributo dispositivo.
export class ControlRemoto {
    protected dispositivo: Dispositivo;

    constructor(dispositivo: Dispositivo) {
        this.dispositivo = dispositivo;
    }

    botonEncendido(): void {
        if (this.dispositivo.estaEncendido()) {
            this.dispositivo.apagar();
        } else {
            this.dispositivo.encender();
        }
    }

    subirVolumen(): void {
        this.dispositivo.cambiarVolumen(this.dispositivo.getVolumen() + 10);
    }

    bajarVolumen(): void {
        this.dispositivo.cambiarVolumen(this.dispositivo.getVolumen() - 10);
    }
}
