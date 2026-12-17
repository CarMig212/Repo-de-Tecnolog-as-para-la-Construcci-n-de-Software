import { ControlRemoto } from "./ControlRemoto";

// Abstracción refinada: agrega funciones sin tocar a los dispositivos
export class ControlAvanzado extends ControlRemoto {
    silenciar(): void {
        console.log(`  Silenciando ${this.dispositivo.getNombre()}`);
        this.dispositivo.cambiarVolumen(0);
    }
}
