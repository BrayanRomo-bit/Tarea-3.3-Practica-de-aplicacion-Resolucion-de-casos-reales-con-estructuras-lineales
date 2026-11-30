using AppEstructurasLineales.Modelos;
using AppEstructurasLineales.Servicios;

namespace AppEstructurasLineales
{
    public partial class Form1 : Form
    {
        private readonly ControlTraficoService _controlTraficoService;

        public Form1()
        {
            InitializeComponent();
            _controlTraficoService = new ControlTraficoService(TipoMemoria.Dinamica);
            InicializarControles();
            ActualizarVistaVuelos();
        }

        private void InicializarControles()
        {
            cmbMemoriaVuelos.SelectedIndex = 0;
            cmbOperacion.SelectedIndex = 0;
            cmbPrioridad.SelectedIndex = 2;
        }

        private void cmbMemoriaVuelos_SelectedIndexChanged(object? sender, EventArgs e)
        {
            nudCapacidadVuelos.Enabled = cmbMemoriaVuelos.SelectedIndex == 1;
        }

        private void btnReiniciarVuelos_Click(object? sender, EventArgs e)
        {
            TipoMemoria tipo = cmbMemoriaVuelos.SelectedIndex == 1 ? TipoMemoria.Estatica : TipoMemoria.Dinamica;
            int capacidad = (int)nudCapacidadVuelos.Value;
            _controlTraficoService.Reiniciar(tipo, capacidad);
            ActualizarVistaVuelos();
        }

        private void btnPrecargarDatos_Click(object? sender, EventArgs e)
        {
            try
            {
                _controlTraficoService.PrecargarDatos();
                ActualizarVistaVuelos();
            }
            catch (Exception ex)
            {
                ActualizarVistaVuelos();
                MessageBox.Show(ex.Message, "Aviso de Control de Trafico", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRegistrarVuelo_Click(object? sender, EventArgs e)
        {
            try
            {
                string operacion = cmbOperacion.SelectedItem?.ToString() ?? "Despegue";
                NivelPrioridad prioridad = (NivelPrioridad)(cmbPrioridad.SelectedIndex + 1);
                _controlTraficoService.RegistrarVuelo(txtCodigoVuelo.Text, txtAerolinea.Text, operacion, prioridad);
                txtCodigoVuelo.Clear();
                txtAerolinea.Clear();
                txtCodigoVuelo.Focus();
                ActualizarVistaVuelos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso de Control de Trafico", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDespacharVuelo_Click(object? sender, EventArgs e)
        {
            try
            {
                _controlTraficoService.DespacharSiguiente();
                ActualizarVistaVuelos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso de Control de Trafico", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ActualizarVistaVuelos()
        {
            Vuelo? proximo = _controlTraficoService.ObtenerProximoVuelo();
            lblProximoVuelo.Text = proximo is null
                ? "Proximo a despachar: Ninguno"
                : $"Proximo a despachar: {proximo}";

            lblUltimoDespachado.Text = _controlTraficoService.UltimoVueloDespachado is null
                ? "Ultimo despachado: Ninguno"
                : $"Ultimo despachado: {_controlTraficoService.UltimoVueloDespachado}";

            string memoriaTexto = _controlTraficoService.TipoMemoriaActual == TipoMemoria.Estatica
                ? $"Estatica (Capacidad {_controlTraficoService.CapacidadConfigurada})"
                : "Dinamica";

            lblEstadoVuelos.Text = $"Memoria: {memoriaTexto} | En espera: {_controlTraficoService.CantidadEnEspera} | Despachados: {_controlTraficoService.HistorialDespachados.Count}";

            btnDespacharVuelo.Enabled = _controlTraficoService.HayVuelosEnEspera;

            lstColaVuelos.BeginUpdate();
            lstColaVuelos.Items.Clear();
            foreach (Vuelo vuelo in _controlTraficoService.ObtenerColaEspera())
            {
                lstColaVuelos.Items.Add(vuelo.ToString());
            }
            lstColaVuelos.EndUpdate();

            lstDespachados.BeginUpdate();
            lstDespachados.Items.Clear();
            foreach (Vuelo vuelo in _controlTraficoService.HistorialDespachados)
            {
                lstDespachados.Items.Add(vuelo.ToString());
            }
            lstDespachados.EndUpdate();
        }
    }
}
