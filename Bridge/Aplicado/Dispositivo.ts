// Implementación (Implementor): lo que cualquier dispositivo sabe hacer
export interface Dispositivo {
    encender(): void;
    apagar(): void;
    estaEncendido(): boolean;
    getVolumen(): number;
    cambiarVolumen(volumen: number): void;
    getNombre(): string;
}
