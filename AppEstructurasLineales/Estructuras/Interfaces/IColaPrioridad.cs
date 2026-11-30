namespace AppEstructurasLineales.Estructuras.Interfaces
{
    public interface IColaPrioridad<T>
    {
        int Cantidad { get; }
        int? CapacidadMaxima { get; }
        bool EstaVacia { get; }
        bool EstaLlena { get; }
        void Encolar(T elemento, int prioridad);
        T Desencolar();
        T VerFrente();
        void Limpiar();
        IReadOnlyList<T> ObtenerElementos();
    }
}
