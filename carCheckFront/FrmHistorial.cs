
using carCheckBussines;
using carCheckEntities;
using carCheckServicios;
using System;
using System.Collections.Generic;
using System.Drawing;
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

        public FrmHistorial()
        {
            InitializeComponent();

            ConfigurarTabla();

            Load += FrmHistorial_Load;
        }

        // Configuración visual de la tabla
        private void ConfigurarTabla()
        {
            dgvHistorial.EnableHeadersVisualStyles = false;

            dgvHistorial.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(0, 122, 204);

            dgvHistorial.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvHistorial.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvHistorial.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvHistorial.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(214, 234, 248);

            dgvHistorial.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(52, 73, 94);

            dgvHistorial.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvHistorial.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistorial.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistorial.MultiSelect = false;
            dgvHistorial.ReadOnly = true;
            dgvHistorial.AllowUserToAddRows = false;
        }

        // Carga inicial
        private void FrmHistorial_Load(object sender, EventArgs e)
        {
            CargarVehiculos();
        }

        // Cargar vehículos del usuario actual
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

        // Consultar historial del vehículo seleccionado
        private void CargarHistorial()
        {
            try
            {
                if (cmbVehiculos.SelectedValue == null)
                    return;

                int usuarioId = Sesion.UsuarioActual.Id;

                int vehiculoId = Convert.ToInt32(
                    cmbVehiculos.SelectedValue);

                // Verificar que el vehículo pertenezca al usuario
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

                // Obtener los servicios del usuario
                var servicios =
                    servicioNegocio.ObtenerServiciosPorUsuario(usuarioId);

                // Guardar todos los servicios del vehículo seleccionado
                serviciosVehiculo = servicios
                    .Where(s => s.VehiculoId == vehiculo.Id)
                    .OrderByDescending(s => s.Fecha)
                    .ToList();

                CargarTiposServicio();

                // Mostrar el historial aplicando los filtros actuales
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

        // Cargar los tipos de servicio disponibles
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

        // Aplicar filtros combinados
        private void AplicarFiltros(bool mostrarError = true)
        {
            if (cargandoFiltros)
                return;

            bool usarFechaDesde = dtpDesde.Checked;
            bool usarFechaHasta = dtpHasta.Checked;

            DateTime fechaDesde = dtpDesde.Value.Date;
            DateTime fechaHasta = dtpHasta.Value.Date;

            // Validar rango de fechas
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

            // Partir siempre del historial completo del vehículo
            IEnumerable<Servicio> resultado = serviciosVehiculo;

            // Filtro por tipo de servicio
            if (cmbTipoServicio.SelectedItem != null &&
                cmbTipoServicio.SelectedItem.ToString() != "Todos")
            {
                string tipoSeleccionado =
                    cmbTipoServicio.SelectedItem.ToString();

                resultado = resultado.Where(s =>
                    s.TipoServicio != null &&
                    s.TipoServicio.Nombre == tipoSeleccionado);
            }

            // Filtro desde una fecha
            if (usarFechaDesde)
            {
                resultado = resultado.Where(s =>
                    s.Fecha.Date >= fechaDesde);
            }

            // Filtro hasta una fecha (incluye todo ese día)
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

            // Informar cuando no hay resultados
            lblSinResultados.Visible = historial.Count == 0;

            if (historial.Count == 0)
            {
                lblSinResultados.Text =
                    serviciosVehiculo.Count == 0
                    ? "Este vehículo todavía no tiene servicios registrados."
                    : "No se encontraron servicios con los filtros seleccionados.";
            }
        }

        // Configurar encabezados y formatos de las columnas
        private void ConfigurarColumnas()
        {
            if (dgvHistorial.Columns.Contains("Id"))
                dgvHistorial.Columns["Id"].Visible = false;

            if (dgvHistorial.Columns.Contains("Fecha"))
            {
                dgvHistorial.Columns["Fecha"].HeaderText = "Fecha";
                dgvHistorial.Columns["Fecha"].DefaultCellStyle.Format =
                    "dd/MM/yyyy";
            }

            if (dgvHistorial.Columns.Contains("TipoServicio"))
            {
                dgvHistorial.Columns["TipoServicio"].HeaderText =
                    "Tipo de servicio";
            }

            if (dgvHistorial.Columns.Contains("Kilometraje"))
            {
                dgvHistorial.Columns["Kilometraje"].HeaderText = "Km";
                dgvHistorial.Columns["Kilometraje"]
                    .DefaultCellStyle.Format = "N0";
            }

            if (dgvHistorial.Columns.Contains("Descripcion"))
            {
                dgvHistorial.Columns["Descripcion"].HeaderText =
                    "Descripción";
            }

            if (dgvHistorial.Columns.Contains("Costo"))
            {
                dgvHistorial.Columns["Costo"].HeaderText = "Costo";

                dgvHistorial.Columns["Costo"].DefaultCellStyle.Format =
                    "C2";

                dgvHistorial.Columns["Costo"].DefaultCellStyle
                    .FormatProvider =
                    CultureInfo.GetCultureInfo("es-AR");
            }
        }

        // Cambiar vehículo seleccionado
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

        // Cambiar tipo de servicio
        private void cmbTipoServicio_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        // Cambiar fecha desde
        private void dtpDesde_ValueChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        // Cambiar fecha hasta
        private void dtpHasta_ValueChanged(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        // Cambiar si se utiliza una fecha desde
        private void dtpDesde_CloseUp(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        // Cambiar si se utiliza una fecha hasta
        private void dtpHasta_CloseUp(
            object sender,
            EventArgs e)
        {
            AplicarFiltros();
        }

        // Botón Actualizar
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarHistorial();
        }

        // Limpiar filtros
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

        // Exportar historial completo del vehículo seleccionado
        private void btnExportarPdf_Click(object sender, EventArgs e)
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

                // Validar propiedad del vehículo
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

                // Obtener todos los servicios del usuario
                var servicios =
                    servicioNegocio.ObtenerServiciosPorUsuario(usuarioId);

                // Filtrar solamente por el vehículo.
                // No se aplican los filtros visuales al PDF.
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

                // Generar el PDF con el historial completo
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
