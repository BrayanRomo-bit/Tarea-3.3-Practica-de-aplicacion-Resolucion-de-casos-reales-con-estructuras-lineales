namespace AppEstructurasLineales.Modelos
{
    public sealed class Vuelo
    {
        public string Codigo { get; }
        public string Aerolinea { get; }
        public string TipoOperacion { get; }
        public NivelPrioridad Prioridad { get; }
        public DateTime HoraRegistro { get; }

        public Vuelo(string codigo, string aerolinea, string tipoOperacion, NivelPrioridad prioridad)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                throw new ArgumentException("El codigo de vuelo es obligatorio.", nameof(codigo));
            }

            if (string.IsNullOrWhiteSpace(aerolinea))
            {
                throw new ArgumentException("La aerolinea es obligatoria.", nameof(aerolinea));
            }

            Codigo = codigo.Trim().ToUpperInvariant();
            Aerolinea = aerolinea.Trim();
            TipoOperacion = string.IsNullOrWhiteSpace(tipoOperacion) ? "Despegue" : tipoOperacion.Trim();
            Prioridad = prioridad;
            HoraRegistro = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[P{(int)Prioridad} - {Prioridad}] {Codigo} | {Aerolinea} | {TipoOperacion} ({HoraRegistro:HH:mm:ss})";
        }
    }
}
