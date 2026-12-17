import { Dispositivo } from "./Dispositivo";

// Implementación concreta
export class Radio implements Dispositivo {
    private encendido = false;
    private volumenActual = 30;

    encender(): void {
        this.encendido = true;
        console.log("  El radio está encendido");
    }

    apagar(): void {
        this.encendido = false;
        console.log("  Apagando el radio");
    }

    estaEncendido(): boolean {
        return this.encendido;
    }

    getVolumen(): number {
        return this.volumenActual;
    }

    cambiarVolumen(volumen: number): void {
        this.volumenActual = Math.max(0, Math.min(100, volumen));
        console.log(`  Volumen del radio: ${this.volumenActual}`);
    }

    getNombre(): string {
        return "Radio";
    }
}
