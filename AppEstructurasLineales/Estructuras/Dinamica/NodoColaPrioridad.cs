namespace AppEstructurasLineales.Estructuras.Dinamica
{
    internal sealed class NodoColaPrioridad<T>
    {
        public T Dato { get; }
        public int Prioridad { get; }
        public NodoColaPrioridad<T>? Siguiente { get; set; }

        public NodoColaPrioridad(T dato, int prioridad, NodoColaPrioridad<T>? siguiente = null)
        {
            Dato = dato;
            Prioridad = prioridad;
            Siguiente = siguiente;
        }
    }
}
