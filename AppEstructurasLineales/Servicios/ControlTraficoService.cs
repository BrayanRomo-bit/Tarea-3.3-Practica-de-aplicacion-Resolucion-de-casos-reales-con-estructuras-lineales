using AppEstructurasLineales.Estructuras.Dinamica;
using AppEstructurasLineales.Estructuras.Estatica;
using AppEstructurasLineales.Estructuras.Interfaces;
using AppEstructurasLineales.Modelos;

namespace AppEstructurasLineales.Servicios
{
    public class ControlTraficoService
    {
        private IColaPrioridad<Vuelo> _colaVuelos;
        private readonly List<Vuelo> _historialDespachados;

        public TipoMemoria TipoMemoriaActual { get; private set; }
        public int CapacidadConfigurada { get; private set; }
        public Vuelo? UltimoVueloDespachado { get; private set; }

        public int CantidadEnEspera => _colaVuelos.Cantidad;
        public bool HayVuelosEnEspera => !_colaVuelos.EstaVacia;
        public IReadOnlyList<Vuelo> HistorialDespachados => _historialDespachados;

        public ControlTraficoService(TipoMemoria tipoMemoria = TipoMemoria.Dinamica, int capacidad = 10)
        {
            _colaVuelos = CrearCola(tipoMemoria, capacidad);
            _historialDespachados = new List<Vuelo>();
            TipoMemoriaActual = tipoMemoria;
            CapacidadConfigurada = capacidad;
        }

        public void Reiniciar(TipoMemoria tipoMemoria, int capacidad = 10)
        {
            _colaVuelos = CrearCola(tipoMemoria, capacidad);
            _historialDespachados.Clear();
            TipoMemoriaActual = tipoMemoria;
            CapacidadConfigurada = capacidad;
            UltimoVueloDespachado = null;
        }

        public Vuelo RegistrarVuelo(string codigo, string aerolinea, string tipoOperacion, NivelPrioridad prioridad)
        {
            var vuelo = new Vuelo(codigo, aerolinea, tipoOperacion, prioridad);
            _colaVuelos.Encolar(vuelo, (int)prioridad);
            return vuelo;
        }

        public Vuelo DespacharSiguiente()
        {
            if (!HayVuelosEnEspera)
            {
                throw new InvalidOperationException("No hay vuelos en espera para despachar.");
            }

            Vuelo despachado = _colaVuelos.Desencolar();
            UltimoVueloDespachado = despachado;
            _historialDespachados.Insert(0, despachado);
            return despachado;
        }

        public Vuelo? ObtenerProximoVuelo()
        {
            return HayVuelosEnEspera ? _colaVuelos.VerFrente() : null;
        }

        public IReadOnlyList<Vuelo> ObtenerColaEspera()
        {
            return _colaVuelos.ObtenerElementos();
        }

        public void PrecargarDatos()
        {
            RegistrarVuelo("VB-104", "VivaAerobus", "Despegue", NivelPrioridad.Regular);
            RegistrarVuelo("FX-880", "FedEx Cargo", "Despegue", NivelPrioridad.Carga);
            RegistrarVuelo("DL-215", "Delta", "Aterrizaje", NivelPrioridad.Prioritario);
            RegistrarVuelo("AM-911", "Aeromexico", "Aterrizaje", NivelPrioridad.Emergencia);
            RegistrarVuelo("Y4-302", "Volaris", "Despegue", NivelPrioridad.Prioritario);
        }

        private static IColaPrioridad<Vuelo> CrearCola(TipoMemoria tipoMemoria, int capacidad)
        {
            return tipoMemoria == TipoMemoria.Estatica
                ? new ColaPrioridadEstatica<Vuelo>(capacidad)
                : new ColaPrioridadDinamica<Vuelo>();
        }
    }
}
