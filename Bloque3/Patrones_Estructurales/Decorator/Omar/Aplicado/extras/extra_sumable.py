from extras.extra_taco import ExtraTaco


class ExtraSumable(ExtraTaco):
    """Decorador para los extras que solo suman: la regla vive aquí UNA vez.
    Cada ingrediente solo declara sus datos en NOMBRE, PRECIO y CALORIAS."""

    NOMBRE = ""
    PRECIO = 0.0
    CALORIAS = 0

    def descripcion(self) -> str:
        return self._taco.descripcion() + " + " + self.NOMBRE

    def precio(self) -> float:
        return self._taco.precio() + self.PRECIO

    def calorias(self) -> int:
        return self._taco.calorias() + self.CALORIAS
