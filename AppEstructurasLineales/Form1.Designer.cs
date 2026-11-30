namespace AppEstructurasLineales
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblSubtituloApp = new Label();
            lblTituloApp = new Label();
            pnlContenido = new Panel();
            tlpVuelosPrincipal = new TableLayoutPanel();
            tlpVuelosConfig = new TableLayoutPanel();
            lblMemoriaVuelos = new Label();
            cmbMemoriaVuelos = new ComboBox();
            lblCapacidadVuelos = new Label();
            nudCapacidadVuelos = new NumericUpDown();
            btnReiniciarVuelos = new Button();
            btnPrecargarDatos = new Button();
            tlpVuelosRegistro = new TableLayoutPanel();
            lblCodigoVuelo = new Label();
            txtCodigoVuelo = new TextBox();
            lblAerolinea = new Label();
            txtAerolinea = new TextBox();
            lblOperacion = new Label();
            cmbOperacion = new ComboBox();
            lblPrioridad = new Label();
            cmbPrioridad = new ComboBox();
            btnRegistrarVuelo = new Button();
            btnDespacharVuelo = new Button();
            pnlVuelosEstado = new Panel();
            lblEstadoVuelos = new Label();
            lblUltimoDespachado = new Label();
            lblProximoVuelo = new Label();
            tlpVuelosListas = new TableLayoutPanel();
            pnlColaEspera = new Panel();
            lstColaVuelos = new ListBox();
            lblTituloColaEspera = new Label();
            pnlDespachados = new Panel();
            lstDespachados = new ListBox();
            lblTituloDespachados = new Label();

            pnlHeader.SuspendLayout();
            pnlContenido.SuspendLayout();
            tlpVuelosPrincipal.SuspendLayout();
            tlpVuelosConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacidadVuelos).BeginInit();
            tlpVuelosRegistro.SuspendLayout();
            pnlVuelosEstado.SuspendLayout();
            tlpVuelosListas.SuspendLayout();
            pnlColaEspera.SuspendLayout();
            pnlDespachados.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = Color.Gainsboro;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblSubtituloApp);
            pnlHeader.Controls.Add(lblTituloApp);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(16, 10, 16, 10);
            pnlHeader.Size = new Size(1084, 64);
            pnlHeader.TabIndex = 0;

            lblTituloApp.AutoSize = true;
            lblTituloApp.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloApp.ForeColor = Color.Black;
            lblTituloApp.Location = new Point(16, 10);
            lblTituloApp.Name = "lblTituloApp";
            lblTituloApp.Size = new Size(415, 25);
            lblTituloApp.TabIndex = 0;
            lblTituloApp.Text = "Sistema de Despacho de Aviones";

            lblSubtituloApp.AutoSize = true;
            lblSubtituloApp.Font = new Font("Segoe UI", 9.5F);
            lblSubtituloApp.ForeColor = Color.DimGray;
            lblSubtituloApp.Location = new Point(16, 37);
            lblSubtituloApp.Name = "lblSubtituloApp";
            lblSubtituloApp.Size = new Size(420, 17);
            lblSubtituloApp.TabIndex = 1;
            lblSubtituloApp.Text = "Simulacion de control de trafico aereo mediante Colas de Prioridad";

            pnlContenido.BackColor = SystemColors.Control;
            pnlContenido.Controls.Add(tlpVuelosPrincipal);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 64);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(14);
            pnlContenido.Size = new Size(1084, 577);
            pnlContenido.TabIndex = 1;

            tlpVuelosPrincipal.ColumnCount = 1;
            tlpVuelosPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpVuelosPrincipal.Controls.Add(tlpVuelosConfig, 0, 0);
            tlpVuelosPrincipal.Controls.Add(tlpVuelosRegistro, 0, 1);
            tlpVuelosPrincipal.Controls.Add(pnlVuelosEstado, 0, 2);
            tlpVuelosPrincipal.Controls.Add(tlpVuelosListas, 0, 3);
            tlpVuelosPrincipal.Dock = DockStyle.Fill;
            tlpVuelosPrincipal.Location = new Point(14, 14);
            tlpVuelosPrincipal.Name = "tlpVuelosPrincipal";
            tlpVuelosPrincipal.RowCount = 4;
            tlpVuelosPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpVuelosPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            tlpVuelosPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tlpVuelosPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpVuelosPrincipal.Size = new Size(1056, 549);
            tlpVuelosPrincipal.TabIndex = 0;

            tlpVuelosConfig.BackColor = Color.White;
            tlpVuelosConfig.ColumnCount = 7;
            tlpVuelosConfig.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpVuelosConfig.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 215F));
            tlpVuelosConfig.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpVuelosConfig.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpVuelosConfig.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpVuelosConfig.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpVuelosConfig.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpVuelosConfig.Controls.Add(lblMemoriaVuelos, 0, 0);
            tlpVuelosConfig.Controls.Add(cmbMemoriaVuelos, 1, 0);
            tlpVuelosConfig.Controls.Add(lblCapacidadVuelos, 2, 0);
            tlpVuelosConfig.Controls.Add(nudCapacidadVuelos, 3, 0);
            tlpVuelosConfig.Controls.Add(btnReiniciarVuelos, 4, 0);
            tlpVuelosConfig.Controls.Add(btnPrecargarDatos, 5, 0);
            tlpVuelosConfig.Dock = DockStyle.Fill;
            tlpVuelosConfig.Location = new Point(3, 3);
            tlpVuelosConfig.Name = "tlpVuelosConfig";
            tlpVuelosConfig.Padding = new Padding(8, 6, 8, 6);
            tlpVuelosConfig.RowCount = 1;
            tlpVuelosConfig.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpVuelosConfig.Size = new Size(1050, 42);
            tlpVuelosConfig.TabIndex = 0;

            lblMemoriaVuelos.Anchor = AnchorStyles.Left;
            lblMemoriaVuelos.AutoSize = true;
            lblMemoriaVuelos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblMemoriaVuelos.ForeColor = Color.Black;
            lblMemoriaVuelos.Location = new Point(11, 12);
            lblMemoriaVuelos.Name = "lblMemoriaVuelos";
            lblMemoriaVuelos.Size = new Size(115, 17);
            lblMemoriaVuelos.TabIndex = 0;
            lblMemoriaVuelos.Text = "Tipo de Memoria:";

            cmbMemoriaVuelos.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbMemoriaVuelos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMemoriaVuelos.Font = new Font("Segoe UI", 9.5F);
            cmbMemoriaVuelos.FormattingEnabled = true;
            cmbMemoriaVuelos.Items.AddRange(new object[] { "Dinamica (Lista Enlazada)", "Estatica (Arreglo)" });
            cmbMemoriaVuelos.Location = new Point(132, 8);
            cmbMemoriaVuelos.Name = "cmbMemoriaVuelos";
            cmbMemoriaVuelos.Size = new Size(209, 24);
            cmbMemoriaVuelos.TabIndex = 1;
            cmbMemoriaVuelos.SelectedIndexChanged += cmbMemoriaVuelos_SelectedIndexChanged;

            lblCapacidadVuelos.Anchor = AnchorStyles.Left;
            lblCapacidadVuelos.AutoSize = true;
            lblCapacidadVuelos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCapacidadVuelos.ForeColor = Color.Black;
            lblCapacidadVuelos.Location = new Point(347, 12);
            lblCapacidadVuelos.Name = "lblCapacidadVuelos";
            lblCapacidadVuelos.Size = new Size(76, 17);
            lblCapacidadVuelos.TabIndex = 2;
            lblCapacidadVuelos.Text = "Capacidad:";

            nudCapacidadVuelos.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudCapacidadVuelos.Enabled = false;
            nudCapacidadVuelos.Font = new Font("Segoe UI", 9.5F);
            nudCapacidadVuelos.Location = new Point(429, 8);
            nudCapacidadVuelos.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCapacidadVuelos.Name = "nudCapacidadVuelos";
            nudCapacidadVuelos.Size = new Size(84, 24);
            nudCapacidadVuelos.TabIndex = 3;
            nudCapacidadVuelos.Value = new decimal(new int[] { 10, 0, 0, 0 });

            btnReiniciarVuelos.Anchor = AnchorStyles.Left;
            btnReiniciarVuelos.BackColor = SystemColors.ControlLight;
            btnReiniciarVuelos.FlatStyle = FlatStyle.Standard;
            btnReiniciarVuelos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReiniciarVuelos.ForeColor = Color.Black;
            btnReiniciarVuelos.Location = new Point(519, 7);
            btnReiniciarVuelos.Name = "btnReiniciarVuelos";
            btnReiniciarVuelos.Size = new Size(155, 28);
            btnReiniciarVuelos.TabIndex = 4;
            btnReiniciarVuelos.Text = "Aplicar y Reiniciar";
            btnReiniciarVuelos.UseVisualStyleBackColor = true;
            btnReiniciarVuelos.Click += btnReiniciarVuelos_Click;

            btnPrecargarDatos.Anchor = AnchorStyles.Left;
            btnPrecargarDatos.BackColor = SystemColors.ControlLight;
            btnPrecargarDatos.FlatStyle = FlatStyle.Standard;
            btnPrecargarDatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrecargarDatos.ForeColor = Color.Black;
            btnPrecargarDatos.Location = new Point(680, 7);
            btnPrecargarDatos.Name = "btnPrecargarDatos";
            btnPrecargarDatos.Size = new Size(145, 28);
            btnPrecargarDatos.TabIndex = 5;
            btnPrecargarDatos.Text = "Precargar Datos";
            btnPrecargarDatos.UseVisualStyleBackColor = true;
            btnPrecargarDatos.Click += btnPrecargarDatos_Click;

            tlpVuelosRegistro.BackColor = Color.White;
            tlpVuelosRegistro.ColumnCount = 10;
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tlpVuelosRegistro.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
            tlpVuelosRegistro.Controls.Add(lblCodigoVuelo, 0, 0);
            tlpVuelosRegistro.Controls.Add(txtCodigoVuelo, 1, 0);
            tlpVuelosRegistro.Controls.Add(lblAerolinea, 2, 0);
            tlpVuelosRegistro.Controls.Add(txtAerolinea, 3, 0);
            tlpVuelosRegistro.Controls.Add(lblOperacion, 4, 0);
            tlpVuelosRegistro.Controls.Add(cmbOperacion, 5, 0);
            tlpVuelosRegistro.Controls.Add(lblPrioridad, 6, 0);
            tlpVuelosRegistro.Controls.Add(cmbPrioridad, 7, 0);
            tlpVuelosRegistro.Controls.Add(btnRegistrarVuelo, 8, 0);
            tlpVuelosRegistro.Controls.Add(btnDespacharVuelo, 9, 0);
            tlpVuelosRegistro.Dock = DockStyle.Fill;
            tlpVuelosRegistro.Location = new Point(3, 51);
            tlpVuelosRegistro.Name = "tlpVuelosRegistro";
            tlpVuelosRegistro.Padding = new Padding(8, 8, 8, 8);
            tlpVuelosRegistro.RowCount = 1;
            tlpVuelosRegistro.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpVuelosRegistro.Size = new Size(1050, 48);
            tlpVuelosRegistro.TabIndex = 1;

            lblCodigoVuelo.Anchor = AnchorStyles.Left;
            lblCodigoVuelo.AutoSize = true;
            lblCodigoVuelo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCodigoVuelo.ForeColor = Color.Black;
            lblCodigoVuelo.Location = new Point(11, 15);
            lblCodigoVuelo.Name = "lblCodigoVuelo";
            lblCodigoVuelo.Size = new Size(56, 17);
            lblCodigoVuelo.TabIndex = 0;
            lblCodigoVuelo.Text = "Codigo:";

            txtCodigoVuelo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCodigoVuelo.Font = new Font("Segoe UI", 9.5F);
            txtCodigoVuelo.Location = new Point(73, 12);
            txtCodigoVuelo.Name = "txtCodigoVuelo";
            txtCodigoVuelo.PlaceholderText = "AM-402";
            txtCodigoVuelo.Size = new Size(105, 24);
            txtCodigoVuelo.TabIndex = 1;

            lblAerolinea.Anchor = AnchorStyles.Left;
            lblAerolinea.AutoSize = true;
            lblAerolinea.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAerolinea.ForeColor = Color.Black;
            lblAerolinea.Location = new Point(184, 15);
            lblAerolinea.Name = "lblAerolinea";
            lblAerolinea.Size = new Size(71, 17);
            lblAerolinea.TabIndex = 2;
            lblAerolinea.Text = "Aerolinea:";

            txtAerolinea.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAerolinea.Font = new Font("Segoe UI", 9.5F);
            txtAerolinea.Location = new Point(261, 12);
            txtAerolinea.Name = "txtAerolinea";
            txtAerolinea.PlaceholderText = "Aeromexico";
            txtAerolinea.Size = new Size(127, 24);
            txtAerolinea.TabIndex = 3;

            lblOperacion.Anchor = AnchorStyles.Left;
            lblOperacion.AutoSize = true;
            lblOperacion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOperacion.ForeColor = Color.Black;
            lblOperacion.Location = new Point(394, 15);
            lblOperacion.Name = "lblOperacion";
            lblOperacion.Size = new Size(76, 17);
            lblOperacion.TabIndex = 4;
            lblOperacion.Text = "Operacion:";

            cmbOperacion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbOperacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOperacion.Font = new Font("Segoe UI", 9.5F);
            cmbOperacion.FormattingEnabled = true;
            cmbOperacion.Items.AddRange(new object[] { "Despegue", "Aterrizaje" });
            cmbOperacion.Location = new Point(476, 12);
            cmbOperacion.Name = "cmbOperacion";
            cmbOperacion.Size = new Size(83, 24);
            cmbOperacion.TabIndex = 5;

            lblPrioridad.Anchor = AnchorStyles.Left;
            lblPrioridad.AutoSize = true;
            lblPrioridad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPrioridad.ForeColor = Color.Black;
            lblPrioridad.Location = new Point(565, 15);
            lblPrioridad.Name = "lblPrioridad";
            lblPrioridad.Size = new Size(69, 17);
            lblPrioridad.TabIndex = 6;
            lblPrioridad.Text = "Prioridad:";

            cmbPrioridad.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPrioridad.Font = new Font("Segoe UI", 9.5F);
            cmbPrioridad.FormattingEnabled = true;
            cmbPrioridad.Items.AddRange(new object[] { "1 - Emergencia", "2 - Prioritario", "3 - Regular", "4 - Carga" });
            cmbPrioridad.Location = new Point(640, 12);
            cmbPrioridad.Name = "cmbPrioridad";
            cmbPrioridad.Size = new Size(105, 24);
            cmbPrioridad.TabIndex = 7;

            btnRegistrarVuelo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnRegistrarVuelo.BackColor = SystemColors.ControlLight;
            btnRegistrarVuelo.FlatStyle = FlatStyle.Standard;
            btnRegistrarVuelo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegistrarVuelo.ForeColor = Color.Black;
            btnRegistrarVuelo.Location = new Point(751, 9);
            btnRegistrarVuelo.Name = "btnRegistrarVuelo";
            btnRegistrarVuelo.Size = new Size(134, 30);
            btnRegistrarVuelo.TabIndex = 8;
            btnRegistrarVuelo.Text = "Registrar Vuelo";
            btnRegistrarVuelo.UseVisualStyleBackColor = true;
            btnRegistrarVuelo.Click += btnRegistrarVuelo_Click;

            btnDespacharVuelo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnDespacharVuelo.BackColor = SystemColors.ControlLight;
            btnDespacharVuelo.Enabled = false;
            btnDespacharVuelo.FlatStyle = FlatStyle.Standard;
            btnDespacharVuelo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDespacharVuelo.ForeColor = Color.Black;
            btnDespacharVuelo.Location = new Point(891, 9);
            btnDespacharVuelo.Name = "btnDespacharVuelo";
            btnDespacharVuelo.Size = new Size(148, 30);
            btnDespacharVuelo.TabIndex = 9;
            btnDespacharVuelo.Text = "Despachar Siguiente";
            btnDespacharVuelo.UseVisualStyleBackColor = true;
            btnDespacharVuelo.Click += btnDespacharVuelo_Click;

            pnlVuelosEstado.BackColor = Color.WhiteSmoke;
            pnlVuelosEstado.BorderStyle = BorderStyle.FixedSingle;
            pnlVuelosEstado.Controls.Add(lblEstadoVuelos);
            pnlVuelosEstado.Controls.Add(lblUltimoDespachado);
            pnlVuelosEstado.Controls.Add(lblProximoVuelo);
            pnlVuelosEstado.Dock = DockStyle.Fill;
            pnlVuelosEstado.Location = new Point(3, 105);
            pnlVuelosEstado.Name = "pnlVuelosEstado";
            pnlVuelosEstado.Padding = new Padding(10, 6, 10, 6);
            pnlVuelosEstado.Size = new Size(1050, 62);
            pnlVuelosEstado.TabIndex = 2;

            lblProximoVuelo.AutoSize = true;
            lblProximoVuelo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblProximoVuelo.ForeColor = Color.Black;
            lblProximoVuelo.Location = new Point(10, 6);
            lblProximoVuelo.Name = "lblProximoVuelo";
            lblProximoVuelo.Size = new Size(216, 17);
            lblProximoVuelo.TabIndex = 0;
            lblProximoVuelo.Text = "Proximo a despachar: Ninguno";

            lblUltimoDespachado.AutoSize = true;
            lblUltimoDespachado.Font = new Font("Segoe UI", 9F);
            lblUltimoDespachado.ForeColor = Color.DimGray;
            lblUltimoDespachado.Location = new Point(10, 26);
            lblUltimoDespachado.Name = "lblUltimoDespachado";
            lblUltimoDespachado.Size = new Size(187, 15);
            lblUltimoDespachado.TabIndex = 1;
            lblUltimoDespachado.Text = "Ultimo despachado: Ninguno";

            lblEstadoVuelos.AutoSize = true;
            lblEstadoVuelos.Font = new Font("Segoe UI", 9F);
            lblEstadoVuelos.ForeColor = Color.DimGray;
            lblEstadoVuelos.Location = new Point(10, 44);
            lblEstadoVuelos.Name = "lblEstadoVuelos";
            lblEstadoVuelos.Size = new Size(268, 15);
            lblEstadoVuelos.TabIndex = 2;
            lblEstadoVuelos.Text = "Memoria: Dinamica | En espera: 0 | Despachados: 0";

            tlpVuelosListas.ColumnCount = 2;
            tlpVuelosListas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpVuelosListas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpVuelosListas.Controls.Add(pnlColaEspera, 0, 0);
            tlpVuelosListas.Controls.Add(pnlDespachados, 1, 0);
            tlpVuelosListas.Dock = DockStyle.Fill;
            tlpVuelosListas.Location = new Point(3, 173);
            tlpVuelosListas.Name = "tlpVuelosListas";
            tlpVuelosListas.RowCount = 1;
            tlpVuelosListas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpVuelosListas.Size = new Size(1050, 373);
            tlpVuelosListas.TabIndex = 3;

            pnlColaEspera.BackColor = Color.White;
            pnlColaEspera.Controls.Add(lstColaVuelos);
            pnlColaEspera.Controls.Add(lblTituloColaEspera);
            pnlColaEspera.Dock = DockStyle.Fill;
            pnlColaEspera.Location = new Point(3, 3);
            pnlColaEspera.Name = "pnlColaEspera";
            pnlColaEspera.Padding = new Padding(8);
            pnlColaEspera.Size = new Size(571, 367);
            pnlColaEspera.TabIndex = 0;

            lblTituloColaEspera.Dock = DockStyle.Top;
            lblTituloColaEspera.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloColaEspera.ForeColor = Color.Black;
            lblTituloColaEspera.Location = new Point(8, 8);
            lblTituloColaEspera.Name = "lblTituloColaEspera";
            lblTituloColaEspera.Size = new Size(555, 26);
            lblTituloColaEspera.TabIndex = 0;
            lblTituloColaEspera.Text = "Cola de Espera Ordenada por Prioridad";

            lstColaVuelos.BorderStyle = BorderStyle.FixedSingle;
            lstColaVuelos.Dock = DockStyle.Fill;
            lstColaVuelos.Font = new Font("Consolas", 9.5F);
            lstColaVuelos.FormattingEnabled = true;
            lstColaVuelos.ItemHeight = 15;
            lstColaVuelos.Location = new Point(8, 34);
            lstColaVuelos.Name = "lstColaVuelos";
            lstColaVuelos.Size = new Size(555, 325);
            lstColaVuelos.TabIndex = 1;

            pnlDespachados.BackColor = Color.White;
            pnlDespachados.Controls.Add(lstDespachados);
            pnlDespachados.Controls.Add(lblTituloDespachados);
            pnlDespachados.Dock = DockStyle.Fill;
            pnlDespachados.Location = new Point(580, 3);
            pnlDespachados.Name = "pnlDespachados";
            pnlDespachados.Padding = new Padding(8);
            pnlDespachados.Size = new Size(467, 367);
            pnlDespachados.TabIndex = 1;

            lblTituloDespachados.Dock = DockStyle.Top;
            lblTituloDespachados.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloDespachados.ForeColor = Color.Black;
            lblTituloDespachados.Location = new Point(8, 8);
            lblTituloDespachados.Name = "lblTituloDespachados";
            lblTituloDespachados.Size = new Size(451, 26);
            lblTituloDespachados.TabIndex = 0;
            lblTituloDespachados.Text = "Historial de Vuelos Despachados";

            lstDespachados.BorderStyle = BorderStyle.FixedSingle;
            lstDespachados.Dock = DockStyle.Fill;
            lstDespachados.Font = new Font("Consolas", 9.5F);
            lstDespachados.FormattingEnabled = true;
            lstDespachados.ItemHeight = 15;
            lstDespachados.Location = new Point(8, 34);
            lstDespachados.Name = "lstDespachados";
            lstDespachados.Size = new Size(451, 325);
            lstDespachados.TabIndex = 1;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 641);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(940, 580);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Despacho de Aviones - Colas de Prioridad";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContenido.ResumeLayout(false);
            tlpVuelosPrincipal.ResumeLayout(false);
            tlpVuelosConfig.ResumeLayout(false);
            tlpVuelosConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacidadVuelos).EndInit();
            tlpVuelosRegistro.ResumeLayout(false);
            tlpVuelosRegistro.PerformLayout();
            pnlVuelosEstado.ResumeLayout(false);
            pnlVuelosEstado.PerformLayout();
            tlpVuelosListas.ResumeLayout(false);
            pnlColaEspera.ResumeLayout(false);
            pnlDespachados.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTituloApp;
        private Label lblSubtituloApp;
        private Panel pnlContenido;
        private TableLayoutPanel tlpVuelosPrincipal;
        private TableLayoutPanel tlpVuelosConfig;
        private Label lblMemoriaVuelos;
        private ComboBox cmbMemoriaVuelos;
        private Label lblCapacidadVuelos;
        private NumericUpDown nudCapacidadVuelos;
        private Button btnReiniciarVuelos;
        private Button btnPrecargarDatos;
        private TableLayoutPanel tlpVuelosRegistro;
        private Label lblCodigoVuelo;
        private TextBox txtCodigoVuelo;
        private Label lblAerolinea;
        private TextBox txtAerolinea;
        private Label lblOperacion;
        private ComboBox cmbOperacion;
        private Label lblPrioridad;
        private ComboBox cmbPrioridad;
        private Button btnRegistrarVuelo;
        private Button btnDespacharVuelo;
        private Panel pnlVuelosEstado;
        private Label lblProximoVuelo;
        private Label lblUltimoDespachado;
        private Label lblEstadoVuelos;
        private TableLayoutPanel tlpVuelosListas;
        private Panel pnlColaEspera;
        private Label lblTituloColaEspera;
        private ListBox lstColaVuelos;
        private Panel pnlDespachados;
        private Label lblTituloDespachados;
        private ListBox lstDespachados;
    }
}
