# Diagrama de clases · Decorator (Taquería El Patrón)

```mermaid
---
title: Patrón Decorator - Taquería El Patrón
---
classDiagram
    class Taco {
        <<abstract>>
        +descripcion()* str
        +precio()* float
        +calorias()* int
    }
    class TacoBase {
        +NOMBRE: str$
        +PRECIO: float$
        +CALORIAS: int$
        +descripcion() str
        +precio() float
        +calorias() int
    }
    class TacoPastor {
        NOMBRE = "Taco de pastor"
        PRECIO = 18.0
        CALORIAS = 180
    }
    class TacoSuadero {
        NOMBRE = "Taco de suadero"
        PRECIO = 20.0
        CALORIAS = 210
    }
    class TacoBistec {
        NOMBRE = "Taco de bistec"
        PRECIO = 22.0
        CALORIAS = 200
    }
    class ExtraTaco {
        #_taco: Taco
        +__init__(taco: Taco)
        +descripcion() str
        +precio() float
        +calorias() int
    }
    class ExtraSumable {
        +NOMBRE: str$
        +PRECIO: float$
        +CALORIAS: int$
        +descripcion() str
        +precio() float
        +calorias() int
    }
    class ConQueso {
        NOMBRE = "queso"
        PRECIO = 7
        CALORIAS = 90
    }
    class ConGuacamole {
        NOMBRE = "guacamole"
        PRECIO = 10
        CALORIAS = 80
    }
    class ConPina {
        NOMBRE = "piña"
        PRECIO = 3
        CALORIAS = 15
    }
    class ConSalsaHabanera {
        NOMBRE = "salsa habanera"
        PRECIO = 2
        CALORIAS = 5
    }
    class ParaLlevar {
        +descripcion() str
        +precio() float
    }
    class DescuentoEstudiante {
        +descripcion() str
        +precio() float
    }
    class Pedido {
        -_cliente: str
        -_tacos: list~Taco~
        +__init__(cliente: str)
        +agregar(taco: Taco) None
        +esta_vacio() bool
        +aplicar_descuento_estudiante() None
        +total() float
        +imprimir_ticket() None
    }
    class Taqueria {
        -_menu_tacos: dict
        -_menu_extras: dict
        +__init__()
        +atender() None
        -_armar_taco() Taco
    }
    class main {
        <<módulo>>
        +main() None
    }

    Taco <|-- TacoBase
    TacoBase <|-- TacoPastor
    TacoBase <|-- TacoSuadero
    TacoBase <|-- TacoBistec
    Taco <|-- ExtraTaco
    ExtraTaco o--> "1" Taco : envuelve
    ExtraTaco <|-- ExtraSumable
    ExtraSumable <|-- ConQueso
    ExtraSumable <|-- ConGuacamole
    ExtraSumable <|-- ConPina
    ExtraSumable <|-- ConSalsaHabanera
    ExtraTaco <|-- ParaLlevar
    ExtraTaco <|-- DescuentoEstudiante
    Pedido o--> "0..*" Taco : contiene
    Pedido ..> DescuentoEstudiante : crea
    Taqueria ..> Pedido : crea
    Taqueria ..> Taco : arma y envuelve
    main ..> Taqueria : crea y usa
```

## Cómo leerlo

| Símbolo | Significado |
|---|---|
| `<<abstract>>` y métodos con `*` | Clase abstracta y métodos abstractos (`ABC` y `@abstractmethod`) |
| `+` / `-` / `#` | Público / privado / protegido (en Python, `_` al inicio indica "interno") |
| `$` (subrayado) | Atributo de clase: lo comparten todos los objetos de esa clase |
| Flecha con triángulo hueco | Herencia: "es un" |
| Flecha con rombo hueco | Agregación: "tiene un" |
| Flecha punteada | Dependencia: "usa" o "crea" |

**Lo importante del patrón:** `ExtraTaco` **hereda** de `Taco` (es un Taco) y al mismo tiempo **tiene** un `Taco` adentro (`_taco`). Esa doble relación entre las mismas dos clases es la firma del Decorator.

`Taqueria._armar_taco()` devuelve `Taco | None` (un taco, o nada si la opción no fue válida).

**Sin repetir código (DRY):** la regla "un taco responde con sus datos" vive una sola vez en `TacoBase`, y la regla "un extra suma lo suyo al taco de adentro" vive una sola vez en `ExtraSumable`. Los tacos y los extras que solo suman únicamente declaran sus datos (`NOMBRE`, `PRECIO`, `CALORIAS`).

`ParaLlevar` y `DescuentoEstudiante` se comportan distinto, así que heredan directo de `ExtraTaco` con su propia lógica. No sobrescriben `calorias()`: usan la versión de `ExtraTaco`, que solo le pasa la pregunta al taco de adentro.
