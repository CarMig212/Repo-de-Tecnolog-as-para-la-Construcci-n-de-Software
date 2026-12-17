import { Dispositivo } from "./Dispositivo";

// Implementación concreta
export class Tv implements Dispositivo {
    private encendida = false;
    private volumenActual = 10;

    encender(): void {
        this.encendida = true;
        console.log("  La televisión está encendida");
    }

    apagar(): void {
        this.encendida = false;
        console.log("  Apagando la televisión");
    }

    estaEncendido(): boolean {
        return this.encendida;
    }

    getVolumen(): number {
        return this.volumenActual;
    }

    cambiarVolumen(volumen: number): void {
        this.volumenActual = Math.max(0, Math.min(100, volumen));
        console.log(`  Volumen de la televisión: ${this.volumenActual}`);
    }

    getNombre(): string {
        return "Televisión";
    }
}
