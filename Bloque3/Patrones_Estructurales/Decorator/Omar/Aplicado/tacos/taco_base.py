from taco import Taco


class TacoBase(Taco):
    """Componente concreto base: la regla de los tacos vive aquí UNA vez.
    Cada taco solo declara sus datos en NOMBRE, PRECIO y CALORIAS."""

    NOMBRE = ""
    PRECIO = 0.0
    CALORIAS = 0

    def descripcion(self) -> str:
        return self.NOMBRE

    def precio(self) -> float:
        return self.PRECIO

    def calorias(self) -> int:
        return self.CALORIAS
