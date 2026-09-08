#include "Contenedor.cpp"
#include <initializer_list>
#include <ostream>
#include <stdexcept>

template <typename T>
class MiVector: public Contenedor<T> {
public:
  explicit MiVector( size_t capacidadInicial = 0)
  : datos( capacidadInicial ? new T[capacidadInicial] : nullptr ),
  tam(0), cap(capacidadInicial) {};

  MiVector( std::initializer_list<T> lista ): MiVector( lista.size() ) {
    for(const auto elem: lista) agregar(elem);
  }

  ~MiVector() override { delete[] datos; }

  bool vacio() const override {
    return tam == 0;
  }

  size_t tamano() const override {
    return tam;
  }

  void agregar ( const T& x ) override {
    if (tam == cap) reservar( cap == 0 ? 1: cap*2);
    datos[tam++] = x; 
  }

  const T& obtener(size_t i) override {
    if(i >= tam) throw std::out_of_range("Obtener: Fuera de rango");
    return datos[i];
  }

  void quitar( size_t i) override {
    if( i >= tam) throw std:: out_of_range("Quitar: Fuera de rango");
    for(int j = i; j < tam; j++) datos[j] = datos[j + 1];
    tam--;
  }

  const T& operator()( size_t i) { return obtener(i); }
  const T& operator[]( size_t i) { return obtener(i); }


  size_t tam;
  size_t cap;
  T* datos;


private:
  void reservar( size_t nuevaCap ){
    T* nuevos = new T[nuevaCap];
    for(int i = 0; i < tam; i++) nuevos[i] = datos[i];
    delete[] datos;
    datos = nuevos;
    cap = nuevaCap;
  }


  
};