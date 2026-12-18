
using carCheckBussines;
using carCheckEntities;
using carCheckServicios;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace carCheckFront
{
    public partial class FrmHistorial : Form
    {
        private readonly ServicioNegocio servicioNegocio =
            new ServicioNegocio();

        private readonly VehiculoNegocio vehiculoNegocio =
            new VehiculoNegocio();

        private List<Servicio> serviciosVehiculo =
            new List<Servicio>();

        private bool cargandoFiltros = false;

        // Paleta CarCheck
        private readonly Color azul =
            Color.FromArgb(0, 122, 204);

        private readonly Color azulOscuro =
            Color.FromArgb(25, 43, 65);

        private readonly Color fondo =
            Color.FromArgb(243, 246, 250);

        private readonly Color texto =
            Color.FromArgb(43, 55, 70);

        private readonly Color secundario =
            Color.FromArgb(125, 137, 150);

        private readonly Color borde =
            Color.FromArgb(225, 231, 238);

        // Paneles visuales
        private Panel panelEncabezado;
        private Panel panelFiltros;
        private Panel panelTabla;
        private Panel panelAcciones;

        public FrmHistorial()
        {
            InitializeComponent();

            ConfigurarDiseno();
            ConfigurarTabla();

            Load += FrmHistorial_Load;
            Resize += FrmHistorial_Resize;
        }

        // =========================================
        // DISEÑO GENERAL
        // =========================================

        private void ConfigurarDiseno()
        {
            Text = "CarCheck - Historial de mantenimiento";

            BackColor = fondo;
            Font = new Font("Segoe UI", 9F);

            MinimumSize = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;

            CrearPaneles();
            OrganizarControles();
            EstilizarControles();

            OrganizarPantalla();

            panelEncabezado.Invalidate();
            panelFiltros.Invalidate();
            panelTabla.Invalidate();
        }

        private void CrearPaneles()
        {
            panelEncabezado = new Panel();
            panelFiltros = new Panel();
            panelTabla = new Panel();
            panelAcciones = new Panel();

            panelEncabezado.BackColor = azulOscuro;
            panelFiltros.BackColor = Color.White;
            panelTabla.BackColor = Color.White;
            panelAcciones.BackColor = fondo;

            panelEncabezado.Paint += PanelEncabezado_Paint;
            panelFiltros.Paint += PanelTarjeta_Paint;
            panelTabla.Paint += PanelTarjeta_Paint;
        }

        private void OrganizarControles()
        {
            // Sacar los controles del formulario.
            Controls.Clear();

            // ENCABEZADO
            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Controls.Add(lblSubtitulo);

            // FILTROS
            panelFiltros.Controls.Add(lblVehiculo);
            panelFiltros.Controls.Add(cmbVehiculos);

            panelFiltros.Controls.Add(lblTipoServicio);
            panelFiltros.Controls.Add(cmbTipoServicio);

            panelFiltros.Controls.Add(lblDesde);
            panelFiltros.Controls.Add(dtpDesde);

            panelFiltros.Controls.Add(lblHasta);
            panelFiltros.Controls.Add(dtpHasta);

            panelFiltros.Controls.Add(btnLimpiarFiltros);

            // TABLA
            panelTabla.Controls.Add(dgvHistorial);
            panelTabla.Controls.Add(lblSinResultados);

            // ACCIONES
            panelAcciones.Controls.Add(btnActualizar);
            panelAcciones.Controls.Add(btnExportarPdf);

            Controls.Add(panelEncabezado);
            Controls.Add(panelFiltros);
            Controls.Add(panelTabla);
            Controls.Add(panelAcciones);
        }

        private void OrganizarPantalla()
        {
            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;

            int margen = 25;
            int anchoTarjeta = ancho - (margen * 2);

            // ENCABEZADO
            panelEncabezado.Location = new Point(0, 0);
            panelEncabezado.Size = new Size(ancho, 90);

            lblTitulo.Location = new Point(28, 13);
            lblSubtitulo.Location = new Point(31, 55);

            // FILTROS
            panelFiltros.Location = new Point(margen, 110);
            panelFiltros.Size = new Size(anchoTarjeta, 145);

            // Primera fila: vehículo
            lblVehiculo.Location = new Point(25, 20);
            cmbVehiculos.Location = new Point(105, 15);
            cmbVehiculos.Size = new Size(400, 30);

            // Segunda fila: filtros
            lblTipoServicio.Location = new Point(25, 91);
            cmbTipoServicio.Location = new Point(130, 85);
            cmbTipoServicio.Size = new Size(185, 30);

            lblDesde.Location = new Point(335, 91);
            dtpDesde.Location = new Point(390, 85);
            dtpDesde.Size = new Size(130, 30);

            lblHasta.Location = new Point(535, 91);
            dtpHasta.Location = new Point(585, 85);
            dtpHasta.Size = new Size(130, 30);

            btnLimpiarFiltros.Location =
                new Point(panelFiltros.Width - 165, 83);

            btnLimpiarFiltros.Size = new Size(140, 36);

            // TABLA
            int tablaY = 275;
            int tablaAlto = alto - 365;

            panelTabla.Location = new Point(margen, tablaY);
            panelTabla.Size = new Size(
                anchoTarjeta,
                Math.Max(220, tablaAlto));

            dgvHistorial.Location = new Point(15, 15);
            dgvHistorial.Size = new Size(
                panelTabla.Width - 30,
                panelTabla.Height - 30);

            // MENSAJE SIN RESULTADOS
            lblSinResultados.Location = new Point(
                30,
                (panelTabla.Height / 2) - 15);

            lblSinResultados.Size = new Size(
                panelTabla.Width - 60,
                35);

            // ACCIONES
            panelAcciones.Location =
                new Point(margen, alto - 75);

            panelAcciones.Size =
                new Size(anchoTarjeta, 55);

            btnActualizar.Location =
                new Point(panelAcciones.Width - 305, 7);

            btnActualizar.Size =
                new Size(135, 40);

            btnExportarPdf.Location =
                new Point(panelAcciones.Width - 155, 7);

            btnExportarPdf.Size =
                new Size(155, 40);
        }

        private void FrmHistorial_Resize(object sender, EventArgs e)
        {
            OrganizarPantalla();
        }

        // =========================================
        // ENCABEZADO Y TARJETAS
        // =========================================

        private void PanelEncabezado_Paint(
            object sender,
            PaintEventArgs e)
        {
            using (LinearGradientBrush brush =
                new LinearGradientBrush(
                    panelEncabezado.ClientRectangle,
                    azulOscuro,
                    Color.FromArgb(35, 65, 92),
                    LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(
                    brush,
                    panelEncabezado.ClientRectangle);
            }

            using (Pen pen = new Pen(azul, 3))
            {
                e.Graphics.DrawLine(
                    pen,
                    0,
                    panelEncabezado.Height - 2,
                    panelEncabezado.Width,
                    panelEncabezado.Height - 2);
            }
        }

        private void PanelTarjeta_Paint(
            object sender,
            PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null)
                return;

            e.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(borde, 1))
            {
                Rectangle rect = new Rectangle(
                    0,
                    0,
                    panel.Width - 1,
                    panel.Height - 1);

                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        // =========================================
        // ESTILOS
        // =========================================

        private void EstilizarControles()
        {
            lblTitulo.Font =
                new Font("Segoe UI", 19F, FontStyle.Bold);

            lblTitulo.ForeColor = Color.White;

            lblSubtitulo.Font =
                new Font("Segoe UI", 9F);

            lblSubtitulo.ForeColor =
                Color.FromArgb(205, 218, 232);

            EstilizarLabel(lblVehiculo);
            EstilizarLabel(lblTipoServicio);
            EstilizarLabel(lblDesde);
            EstilizarLabel(lblHasta);

            EstilizarCombo(cmbVehiculos);
            EstilizarCombo(cmbTipoServicio);

            dtpDesde.Font = new Font("Segoe UI", 9F);
            dtpHasta.Font = new Font("Segoe UI", 9F);

            lblSinResultados.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            lblSinResultados.ForeColor = secundario;
            lblSinResultados.BackColor = Color.White;

            lblSinResultados.BringToFront();

            EstilizarBoton(
                btnLimpiarFiltros,
                Color.FromArgb(52, 73, 94),
                Color.White,
                Color.FromArgb(38, 56, 74));

            EstilizarBoton(
                btnActualizar,
                Color.White,
                texto,
                Color.FromArgb(235, 240, 245),
                true);

            EstilizarBoton(
                btnExportarPdf,
                azul,
                Color.White,
                Color.FromArgb(0, 103, 177));
        }

        private void EstilizarLabel(Label label)
        {
            label.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            label.ForeColor = texto;
        }

        private void EstilizarCombo(ComboBox combo)
        {
            combo.Font =
                new Font("Segoe UI", 10F);

            combo.ForeColor = texto;
            combo.BackColor = Color.White;
            combo.FlatStyle = FlatStyle.Flat;
        }

        private void EstilizarBoton(
            Button boton,
            Color colorFondo,
            Color colorTexto,
            Color colorHover,
            bool conBorde = false)
        {
            boton.FlatStyle = FlatStyle.Flat;

            boton.FlatAppearance.BorderSize =
                conBorde ? 1 : 0;

            boton.FlatAppearance.BorderColor = borde;

            boton.BackColor = colorFondo;
            boton.ForeColor = colorTexto;

            boton.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            boton.Cursor = Cursors.Hand;
            boton.UseVisualStyleBackColor = false;

            boton.MouseEnter -= Boton_MouseEnter;
            boton.MouseLeave -= Boton_MouseLeave;

            boton.MouseEnter += Boton_MouseEnter;
            boton.MouseLeave += Boton_MouseLeave;

            boton.Tag = new object[]
            {
                colorFondo,
                colorHover
            };
        }

        private void Boton_MouseEnter(object sender, EventArgs e)
        {
            Button boton = sender as Button;

            if (boton == null || boton.Tag == null)
                return;

            object[] colores = (object[])boton.Tag;
            boton.BackColor = (Color)colores[1];
        }

        private void Boton_MouseLeave(object sender, EventArgs e)
        {
            Button boton = sender as Button;

            if (boton == null || boton.Tag == null)
                return;

            object[] colores = (object[])boton.Tag;
            boton.BackColor = (Color)colores[0];
        }

        // =========================================
        // TABLA
        // =========================================

        private void ConfigurarTabla()
        {
            dgvHistorial.EnableHeadersVisualStyles = false;

            dgvHistorial.BackgroundColor = Color.White;
            dgvHistorial.BorderStyle = BorderStyle.None;

            dgvHistorial.ColumnHeadersHeight = 42;
            dgvHistorial.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvHistorial.ColumnHeadersDefaultCellStyle.BackColor =
                azulOscuro;

            dgvHistorial.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvHistorial.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvHistorial.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvHistorial.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            dgvHistorial.DefaultCellStyle.ForeColor = texto;

            dgvHistorial.DefaultCellStyle.BackColor =
                Color.White;

            dgvHistorial.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 237, 250);

            dgvHistorial.DefaultCellStyle.SelectionForeColor =
                texto;

            dgvHistorial.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(246, 249, 252);

            dgvHistorial.RowTemplate.Height = 38;

            dgvHistorial.GridColor = borde;

            dgvHistorial.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistorial.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistorial.MultiSelect = false;
            dgvHistorial.ReadOnly = true;

            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AllowUserToResizeRows = false;

            dgvHistorial.RowHeadersVisible = false;
        }

        // =========================================
        // CARGA INICIAL
        // =========================================

        private void FrmHistorial_Load(object sender, EventArgs e)
        {
            CargarVehiculos();
        }

        private void CargarVehiculos()
        {
            try
            {
                if (Sesion.UsuarioActual == null)
                {
                    MessageBox.Show(
                        "No hay una sesión activa.",
                        "CarCheck",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }

                int usuarioId = Sesion.UsuarioActual.Id;

                var vehiculos =
                    vehiculoNegocio.ObtenerVehiculosPorUsuario(usuarioId);

                cmbVehiculos.DataSource = null;

                cmbVehiculos.DisplayMember = "Descripcion";
                cmbVehiculos.ValueMember = "Id";

                var opciones = vehiculos.Select(v => new
                {
                    v.Id,
                    Descripcion = $"{v.Marca} {v.Modelo} - {v.Patente}"
                }).ToList();

                cmbVehiculos.DataSource = opciones;

                if (opciones.Count == 0)
                {
                    dgvHistorial.DataSource = null;

                    lblSinResultados.Visible = true;
                    lblSinResultados.Text =
                        "Todavía no tenés vehículos registrados.";

                    return;
                }

                CargarHistorial();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los vehículos.\n\n" + ex.Message,
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // HISTORIAL DEL VEHÍCULO
        // =========================================

        private void CargarHistorial()
        {
            try
            {
                if (cmbVehiculos.SelectedValue == null)
                    return;

                int usuarioId = Sesion.UsuarioActual.Id;

                int vehiculoId = Convert.ToInt32(
                    cmbVehiculos.SelectedValue);

                var vehiculo =
                    vehiculoNegocio.ObtenerVehiculoPorUsuario(
                        vehiculoId,
                        usuarioId);

                if (vehiculo == null)
                {
                    dgvHistorial.DataSource = null;
                    serviciosVehiculo.Clear();

                    MessageBox.Show(
                        "No tenés autorización para acceder a este vehículo.",
                        "CarCheck",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var servicios =
                    servicioNegocio.ObtenerServiciosPorUsuario(usuarioId);

                serviciosVehiculo = servicios
                    .Where(s => s.VehiculoId == vehiculo.Id)
                    .OrderByDescending(s => s.Fecha)
                    .ToList();

                CargarTiposServicio();

                AplicarFiltros(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar el historial.\n\n" + ex.Message,
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // TIPOS DE SERVICIO
        // =========================================

        private void CargarTiposServicio()
        {
            cargandoFiltros = true;

            try
            {
                cmbTipoServicio.Items.Clear();

                cmbTipoServicio.Items.Add("Todos");

                var tipos = serviciosVehiculo
                    .Where(s => s.TipoServicio != null)
                    .Select(s => s.TipoServicio.Nombre)
                    .Where(nombre => !string.IsNullOrWhiteSpace(nombre))
                    .Distinct()
                    .OrderBy(nombre => nombre)
                    .ToList();

                foreach (var tipo in tipos)
                {
                    cmbTipoServicio.Items.Add(tipo);
                }

                cmbTipoServicio.SelectedIndex = 0;
            }
            finally
            {
                cargandoFiltros = false;
            }
        }

        // =========================================
        // FILTROS
        // =========================================

        private void AplicarFiltros(bool mostrarError = true)
        {
            if (cargandoFiltros)
                return;

            bool usarFechaDesde = dtpDesde.Checked;
            bool usarFechaHasta = dtpHasta.Checked;

            DateTime fechaDesde = dtpDesde.Value.Date;
            DateTime fechaHasta = dtpHasta.Value.Date;

            if (usarFechaDesde &&
                usarFechaHasta &&
                fechaDesde > fechaHasta)
            {
                if (mostrarError)
                {
                    MessageBox.Show(
                        "La fecha inicial no puede ser posterior a la fecha final.",
                        "Rango de fechas inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return;
            }

            IEnumerable<Servicio> resultado = serviciosVehiculo;

            if (cmbTipoServicio.SelectedItem != null &&
                cmbTipoServicio.SelectedItem.ToString() != "Todos")
            {
                string tipoSeleccionado =
                    cmbTipoServicio.SelectedItem.ToString();

                resultado = resultado.Where(s =>
                    s.TipoServicio != null &&
                    s.TipoServicio.Nombre == tipoSeleccionado);
            }

            if (usarFechaDesde)
            {
                resultado = resultado.Where(s =>
                    s.Fecha.Date >= fechaDesde);
            }

            if (usarFechaHasta)
            {
                resultado = resultado.Where(s =>
                    s.Fecha.Date <= fechaHasta);
            }

            var historial = resultado
                .OrderByDescending(s => s.Fecha)
                .Select(s => new
                {
                    s.Id,
                    Fecha = s.Fecha,
                    TipoServicio = s.TipoServicio == null
                        ? "Sin especificar"
                        : s.TipoServicio.Nombre,
                    Kilometraje = s.Kilometraje,
                    Descripcion = string.IsNullOrWhiteSpace(s.Descripcion)
                        ? "Sin descripción"
                        : s.Descripcion,
                    Costo = s.Costo
                })
                .ToList();

            dgvHistorial.DataSource = historial;

            ConfigurarColumnas();

            lblSinResultados.Visible = historial.Count == 0;

            if (historial.Count == 0)
            {
                lblSinResultados.Text =
                    serviciosVehiculo.Count == 0
                    ? "Este vehículo todavía no tiene servicios registrados."
                    : "No se encontraron servicios con los filtros seleccionados.";
            }
        }

        // =========================================
        // COLUMNAS DE LA TABLA
        // =========================================

        private void ConfigurarColumnas()
        {
            if (dgvHistorial.Columns.Contains("Id"))
                dgvHistorial.Columns["Id"].Visible = false;

            if (dgvHistorial.Columns.Contains("Fecha"))
            {
                dgvHistorial.Columns["Fecha"].HeaderText = "Fecha";

                dgvHistorial.Columns["Fecha"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";

                dgvHistorial.Columns["Fecha"].FillWeight = 75;
            }

            if (dgvHistorial.Columns.Contains("TipoServicio"))
            {
                dgvHistorial.Columns["TipoServicio"].HeaderText =
                    "Tipo de servicio";

                dgvHistorial.Columns["TipoServicio"].FillWeight = 115;
            }

            if (dgvHistorial.Columns.Contains("Kilometraje"))
            {
                dgvHistorial.Columns["Kilometraje"].HeaderText = "Km";

                dgvHistorial.Columns["Kilometraje"]
                    .DefaultCellStyle.Format = "N0";

                dgvHistorial.Columns["Kilometraje"].FillWeight = 75;
            }

            if (dgvHistorial.Columns.Contains("Descripcion"))
            {
                dgvHistorial.Columns["Descripcion"].HeaderText =
                    "Descripción";

                dgvHistorial.Columns["Descripcion"].FillWeight = 180;
            }

            if (dgvHistorial.Columns.Contains("Costo"))
            {
                dgvHistorial.Columns["Costo"].HeaderText = "Costo";

                dgvHistorial.Columns["Costo"]
                    .DefaultCellStyle.Format = "C2";

                dgvHistorial.Columns["Costo"]
                    .DefaultCellStyle.FormatProvider =
                    CultureInfo.GetCultureInfo("es-AR");

                dgvHistorial.Columns["Costo"].FillWeight = 90;
            }
        }

        // =========================================
        // EVENTOS DE FILTROS
        // =========================================

        private void cmbVehiculos_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (cmbVehiculos.SelectedValue != null &&
                cmbVehiculos.SelectedValue is int)
            {
                CargarHistorial();
            }
        }

        private void cmbTipoServicio_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        private void dtpDesde_ValueChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        private void dtpHasta_ValueChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        private void dtpDesde_CloseUp(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        private void dtpHasta_CloseUp(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        // =========================================
        // ACTUALIZAR
        // =========================================

        private void btnActualizar_Click(
            object sender,
            EventArgs e)
        {
            CargarHistorial();
        }

        // =========================================
        // LIMPIAR FILTROS
        // =========================================

        private void btnLimpiarFiltros_Click(
            object sender,
            EventArgs e)
        {
            cargandoFiltros = true;

            try
            {
                cmbTipoServicio.SelectedIndex = 0;

                dtpDesde.Checked = false;
                dtpHasta.Checked = false;
            }
            finally
            {
                cargandoFiltros = false;
            }

            AplicarFiltros(false);
        }

        // =========================================
        // EXPORTAR PDF
        // =========================================

        private void btnExportarPdf_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (cmbVehiculos.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Seleccioná un vehículo para exportar su historial.",
                        "CarCheck",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                int usuarioId = Sesion.UsuarioActual.Id;

                int vehiculoId = Convert.ToInt32(
                    cmbVehiculos.SelectedValue);

                var vehiculo =
                    vehiculoNegocio.ObtenerVehiculoPorUsuario(
                        vehiculoId,
                        usuarioId);

                if (vehiculo == null)
                {
                    MessageBox.Show(
                        "No tenés autorización para acceder a este vehículo.",
                        "CarCheck",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var servicios =
                    servicioNegocio.ObtenerServiciosPorUsuario(usuarioId);

                // El PDF conserva el historial completo del vehículo.
                var historialVehiculo = servicios
                    .Where(s => s.VehiculoId == vehiculo.Id)
                    .OrderByDescending(s => s.Fecha)
                    .ToList();

                using SaveFileDialog dialogo = new SaveFileDialog
                {
                    Title = "Exportar historial de mantenimiento",
                    Filter = "Archivo PDF (*.pdf)|*.pdf",
                    FileName = $"Historial_{vehiculo.Patente}.pdf",
                    DefaultExt = "pdf",
                    AddExtension = true,
                    OverwritePrompt = true
                };

                if (dialogo.ShowDialog() != DialogResult.OK)
                    return;

                ReporteHistorialPdf.Generar(
                    vehiculo,
                    historialVehiculo,
                    dialogo.FileName);

                MessageBox.Show(
                    "El historial se exportó correctamente.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo exportar el PDF.\n\n" + ex.Message,
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
