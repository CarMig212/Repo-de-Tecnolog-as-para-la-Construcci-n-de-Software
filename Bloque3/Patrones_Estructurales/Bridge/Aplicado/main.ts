import { Tv } from "./Tv";
import { Radio } from "./Radio";
import { ControlRemoto } from "./ControlRemoto";
import { ControlAvanzado } from "./ControlAvanzado";

// Cualquier control funciona con cualquier dispositivo:
// 2 controles x 2 dispositivos sin crear 4 clases (ControlTv, ControlRadio, ...)
console.log("=== Control básico + Televisión ===");
const controlTv = new ControlRemoto(new Tv());
controlTv.botonEncendido();
controlTv.subirVolumen();
controlTv.botonEncendido();

console.log("\n=== Control avanzado + Radio ===");
const controlRadio = new ControlAvanzado(new Radio());
controlRadio.botonEncendido();
controlRadio.bajarVolumen();
controlRadio.silenciar();

console.log("\n=== Control avanzado + Televisión ===");
const avanzadoTv = new ControlAvanzado(new Tv());
avanzadoTv.botonEncendido();
avanzadoTv.subirVolumen();
avanzadoTv.silenciar();
