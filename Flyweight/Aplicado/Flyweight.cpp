// Patrón Flyweight: un bosque con miles de árboles que COMPARTEN sus datos pesados.
//
// Estado intrínseco (compartido, no cambia): nombre, color y textura del tipo de árbol.
// Estado extrínseco (propio de cada árbol): su posición x, y.

#include <iostream>
#include <map>
#include <memory>
#include <string>
#include <vector>

using namespace std;

// Flyweight: los datos pesados que se comparten entre muchos árboles
class TipoArbol {
public:
    TipoArbol(const string& nombre, const string& color, const string& textura)
        : nombre(nombre), color(color), textura(textura) {}

    void dibujar(int x, int y) const {
        cout << "  " << nombre << " (" << color << ") en (" << x << ", " << y << ")" << endl;
    }

    const string& getNombre() const { return nombre; }

private:
    string nombre;
    string color;
    string textura;   // imagina que aquí hay varios MB de imagen
};

// Fábrica de flyweights: si el tipo ya existe lo reutiliza, si no lo crea una sola vez
class FabricaTiposArbol {
public:
    shared_ptr<TipoArbol> obtenerTipo(const string& nombre, const string& color, const string& textura) {
        string clave = nombre + "|" + color + "|" + textura;
        auto encontrado = tipos.find(clave);
        if (encontrado != tipos.end()) {
            return encontrado->second;
        }
        cout << "  [Fábrica] Creando tipo nuevo: " << nombre << endl;
        auto nuevo = make_shared<TipoArbol>(nombre, color, textura);
        tipos[clave] = nuevo;
        return nuevo;
    }

    size_t cantidadDeTipos() const { return tipos.size(); }

private:
    map<string, shared_ptr<TipoArbol>> tipos;
};

// Contexto: cada árbol solo guarda su posición y una referencia al tipo compartido
class Arbol {
public:
    Arbol(int x, int y, shared_ptr<TipoArbol> tipo) : x(x), y(y), tipo(tipo) {}

    void dibujar() const { tipo->dibujar(x, y); }

private:
    int x;
    int y;
    shared_ptr<TipoArbol> tipo;
};

// Cliente: el bosque planta árboles pidiéndole los tipos a la fábrica
class Bosque {
public:
    void plantar(int x, int y, const string& nombre, const string& color, const string& textura) {
        arboles.emplace_back(x, y, fabrica.obtenerTipo(nombre, color, textura));
    }

    void dibujarPrimeros(size_t cantidad) const {
        for (size_t i = 0; i < cantidad && i < arboles.size(); i++) {
            arboles[i].dibujar();
        }
    }

    size_t cantidadDeArboles() const { return arboles.size(); }
    size_t cantidadDeTipos() const { return fabrica.cantidadDeTipos(); }

private:
    vector<Arbol> arboles;
    FabricaTiposArbol fabrica;
};

int main() {
    Bosque bosque;

    cout << "=== Plantando 10,000 árboles ===" << endl;
    for (int i = 0; i < 10000; i++) {
        int x = (i * 37) % 500;
        int y = (i * 91) % 500;
        if (i % 3 == 0) {
            bosque.plantar(x, y, "Pino", "Verde oscuro", "pino.png");
        } else if (i % 3 == 1) {
            bosque.plantar(x, y, "Roble", "Verde", "roble.png");
        } else {
            bosque.plantar(x, y, "Cerezo", "Rosa", "cerezo.png");
        }
    }

    cout << "\n=== Primeros 5 árboles ===" << endl;
    bosque.dibujarPrimeros(5);

    cout << "\n=== Resultado ===" << endl;
    cout << "Árboles plantados: " << bosque.cantidadDeArboles() << endl;
    cout << "Tipos de árbol en memoria (compartidos): " << bosque.cantidadDeTipos() << endl;
    cout << "Sin Flyweight habría " << bosque.cantidadDeArboles()
         << " copias de nombre, color y textura; con Flyweight solo "
         << bosque.cantidadDeTipos() << "." << endl;

    return 0;
}
