using AppEstructurasLineales.Estructuras.Interfaces;

namespace AppEstructurasLineales.Estructuras.Dinamica
{
    public class ColaPrioridadDinamica<T> : IColaPrioridad<T>
    {
        private NodoColaPrioridad<T>? _frente;
        private int _cantidad;

        public int Cantidad => _cantidad;

        public int? CapacidadMaxima => null;

        public bool EstaVacia => _frente is null;

        public bool EstaLlena => false;

        public void Encolar(T elemento, int prioridad)
        {
            var nuevo = new NodoColaPrioridad<T>(elemento, prioridad);

            if (_frente is null || prioridad < _frente.Prioridad)
            {
                nuevo.Siguiente = _frente;
                _frente = nuevo;
            }
            else
            {
                NodoColaPrioridad<T> actual = _frente;
                while (actual.Siguiente is not null && actual.Siguiente.Prioridad <= prioridad)
                {
                    actual = actual.Siguiente;
                }

                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }

            _cantidad++;
        }

        public T Desencolar()
        {
            if (_frente is null)
            {
                throw new InvalidOperationException("Subdesbordamiento de cola: la cola de prioridad dinamica esta vacia.");
            }

            T dato = _frente.Dato;
            _frente = _frente.Siguiente;
            _cantidad--;
            return dato;
        }

        public T VerFrente()
        {
            if (_frente is null)
            {
                throw new InvalidOperationException("La cola de prioridad dinamica esta vacia.");
            }

            return _frente.Dato;
        }

        public void Limpiar()
        {
            _frente = null;
            _cantidad = 0;
        }

        public IReadOnlyList<T> ObtenerElementos()
        {
            var resultado = new List<T>(_cantidad);
            NodoColaPrioridad<T>? actual = _frente;
            while (actual is not null)
            {
                resultado.Add(actual.Dato);
                actual = actual.Siguiente;
            }
            return resultado;
        }
    }
}
