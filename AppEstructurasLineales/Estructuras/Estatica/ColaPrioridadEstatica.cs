using AppEstructurasLineales.Estructuras.Interfaces;

namespace AppEstructurasLineales.Estructuras.Estatica
{
    public class ColaPrioridadEstatica<T> : IColaPrioridad<T>
    {
        private readonly (T Dato, int Prioridad)[] _elementos;
        private int _cantidad;

        public ColaPrioridadEstatica(int capacidadMaxima = 10)
        {
            if (capacidadMaxima <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacidadMaxima), "La capacidad maxima debe ser mayor que cero.");
            }

            _elementos = new (T, int)[capacidadMaxima];
            _cantidad = 0;
        }

        public int Cantidad => _cantidad;

        public int? CapacidadMaxima => _elementos.Length;

        public bool EstaVacia => _cantidad == 0;

        public bool EstaLlena => _cantidad == _elementos.Length;

        public void Encolar(T elemento, int prioridad)
        {
            if (EstaLlena)
            {
                throw new InvalidOperationException("Desbordamiento de cola: la cola de prioridad estatica esta llena.");
            }

            int i = _cantidad - 1;
            while (i >= 0 && _elementos[i].Prioridad > prioridad)
            {
                _elementos[i + 1] = _elementos[i];
                i--;
            }

            _elementos[i + 1] = (elemento, prioridad);
            _cantidad++;
        }

        public T Desencolar()
        {
            if (EstaVacia)
            {
                throw new InvalidOperationException("Subdesbordamiento de cola: la cola de prioridad estatica esta vacia.");
            }

            T frente = _elementos[0].Dato;
            for (int i = 1; i < _cantidad; i++)
            {
                _elementos[i - 1] = _elementos[i];
            }

            _cantidad--;
            _elementos[_cantidad] = default;
            return frente;
        }

        public T VerFrente()
        {
            if (EstaVacia)
            {
                throw new InvalidOperationException("La cola de prioridad estatica esta vacia.");
            }

            return _elementos[0].Dato;
        }

        public void Limpiar()
        {
            Array.Clear(_elementos, 0, _cantidad);
            _cantidad = 0;
        }

        public IReadOnlyList<T> ObtenerElementos()
        {
            var resultado = new List<T>(_cantidad);
            for (int i = 0; i < _cantidad; i++)
            {
                resultado.Add(_elementos[i].Dato);
            }
            return resultado;
        }
    }
}
