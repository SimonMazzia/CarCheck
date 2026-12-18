
using carCheckBussines;
using carCheckEntities;
using carCheckServicios;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace carCheckFront
{
    public partial class FrmDashboard : Form
    {
        private readonly VehiculoNegocio vehiculoNegocio =
            new VehiculoNegocio();

        private readonly ServicioNegocio servicioNegocio =
            new ServicioNegocio();

        private List<Vehiculo> vehiculos = new List<Vehiculo>();
        private List<Servicio> servicios = new List<Servicio>();

        // Paleta profesional CarCheck
        private readonly Color azulOscuro = Color.FromArgb(25, 43, 65);
        private readonly Color azul = Color.FromArgb(0, 122, 204);
        private readonly Color fondo = Color.FromArgb(243, 246, 250);
        private readonly Color blanco = Color.White;
        private readonly Color texto = Color.FromArgb(43, 55, 70);
        private readonly Color textoSecundario = Color.FromArgb(125, 137, 150);
        private readonly Color borde = Color.FromArgb(228, 233, 239);
        private readonly Color verde = Color.FromArgb(35, 160, 115);
        private readonly Color naranja = Color.FromArgb(230, 151, 54);

        public FrmDashboard()
        {
            InitializeComponent();

            Load += FrmDashboard_Load;

            // Apariencia general
            BackColor = fondo;
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            AplicarEstiloVisual();
            CargarDatos();
            ConfigurarGrillas();
        }

        // ==========================================
        // DISEÑO GENERAL
        // ==========================================

        private void AplicarEstiloVisual()
        {
            BackColor = fondo;

            // Encabezado
            panelDashboardTop.BackColor = azulOscuro;
            panelDashboardTop.Invalidate();

            lblLogo.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblLogo.ForeColor = blanco;

            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(195, 210, 225);

            lblBienvenida.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBienvenida.ForeColor = blanco;

            // Tarjetas de indicadores
            EstilizarTarjeta(panelVehiculos, azul);
            EstilizarTarjeta(panelServicios, verde);
            EstilizarTarjeta(panelRecientes, naranja);

            EstilizarTituloTarjeta(lblTituloVehiculos);
            EstilizarTituloTarjeta(lblTituloServicios);
            EstilizarTituloTarjeta(lblTituloRecientes);

            EstilizarNumero(lblCantidadVehiculos, azul);
            EstilizarNumero(lblCantidadServicios, verde);
            EstilizarNumero(lblCantidadPendientes, naranja);

            lblDescripcionVehiculos.ForeColor = textoSecundario;
            lblDescripcionServicios.ForeColor = textoSecundario;
            lblDescripcionRecientes.ForeColor = textoSecundario;

            lblDescripcionVehiculos.Font = new Font("Segoe UI", 8.5F);
            lblDescripcionServicios.Font = new Font("Segoe UI", 8.5F);
            lblDescripcionRecientes.Font = new Font("Segoe UI", 8.5F);

            // Panel de accesos rápidos
            EstilizarContenedor(panelAcciones);

            lblTituloAcciones.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTituloAcciones.ForeColor = texto;

            // Paneles de tablas
            EstilizarContenedor(panelListaVehiculos);
            EstilizarContenedor(panelListaServicios);

            lblTituloListaVehiculos.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            lblTituloListaServicios.Font =
                new Font("Segoe UI", 11F, FontStyle.Bold);

            lblTituloListaVehiculos.ForeColor = texto;
            lblTituloListaServicios.ForeColor = texto;

            // Botones
            EstilizarBoton(
                btnActualizar,
                blanco,
                azul,
                Color.FromArgb(230, 241, 250)
            );

            EstilizarBoton(
                btnVehiculos,
                azul,
                blanco,
                Color.FromArgb(0, 96, 165)
            );

            EstilizarBoton(
                btnServicios,
                azulOscuro,
                blanco,
                Color.FromArgb(43, 65, 91)
            );
        }

        // ==========================================
        // TARJETAS
        // ==========================================

        private void EstilizarTarjeta(Panel panel, Color acento)
        {
            panel.BackColor = blanco;
            panel.BorderStyle = BorderStyle.None;

            panel.Paint += (sender, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(
                    0, 0,
                    panel.Width - 1,
                    panel.Height - 1
                );

                using (Pen pen = new Pen(borde, 1))
                {
                    g.DrawRectangle(pen, rect);
                }

                using (SolidBrush brush = new SolidBrush(acento))
                {
                    g.FillRectangle(
                        brush,
                        new Rectangle(0, 0, 5, panel.Height)
                    );
                }
            };

            panel.Invalidate();
        }

        private void EstilizarTituloTarjeta(Label label)
        {
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label.ForeColor = texto;
        }

        private void EstilizarNumero(Label label, Color color)
        {
            label.Font = new Font("Segoe UI", 29F, FontStyle.Bold);
            label.ForeColor = color;
        }

        // ==========================================
        // CONTENEDORES
        // ==========================================

        private void EstilizarContenedor(Panel panel)
        {
            panel.BackColor = blanco;
            panel.BorderStyle = BorderStyle.None;

            panel.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(
                    0, 0,
                    panel.Width - 1,
                    panel.Height - 1
                );

                using (Pen pen = new Pen(borde, 1))
                {
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };

            panel.Invalidate();
        }

        // ==========================================
        // BOTONES
        // ==========================================

        private void EstilizarBoton(
            Button boton,
            Color colorFondo,
            Color colorTexto,
            Color colorHover)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;

            boton.BackColor = colorFondo;
            boton.ForeColor = colorTexto;

            boton.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Bold
            );

            boton.Cursor = Cursors.Hand;

            boton.FlatAppearance.MouseOverBackColor = colorHover;
            boton.FlatAppearance.MouseDownBackColor = colorHover;
        }

        // ==========================================
        // CARGA DE INFORMACIÓN
        // ==========================================

        private void CargarDatos()
        {
            int usuarioId = Sesion.UsuarioActual.Id;

            lblBienvenida.Text =
                $"Hola de nuevo, {Sesion.UsuarioActual.NombreUsuario}";

            vehiculos =
                vehiculoNegocio.ObtenerVehiculosPorUsuario(usuarioId);

            lblCantidadVehiculos.Text = vehiculos.Count.ToString();

            servicios =
                servicioNegocio.ObtenerServiciosPorUsuario(usuarioId);

            lblCantidadServicios.Text = servicios.Count.ToString();

            int serviciosRecientes = servicios.Count(s =>
                s.Fecha.Date >= DateTime.Today.AddDays(-30));

            lblCantidadPendientes.Text =
                serviciosRecientes.ToString();

            CargarVehiculos();
            CargarServicios();
        }

        private void CargarVehiculos()
        {
            var datos = vehiculos.Select(v => new
            {
                Patente = v.Patente,
                Marca = v.Marca,
                Modelo = v.Modelo,
                Año = v.Anio,
                Kilometraje = v.Kilometraje
            }).ToList();

            dgvVehiculos.DataSource = null;
            dgvVehiculos.DataSource = datos;

            if (dgvVehiculos.Columns["Patente"] != null)
                dgvVehiculos.Columns["Patente"].HeaderText = "Patente";

            if (dgvVehiculos.Columns["Marca"] != null)
                dgvVehiculos.Columns["Marca"].HeaderText = "Marca";

            if (dgvVehiculos.Columns["Modelo"] != null)
                dgvVehiculos.Columns["Modelo"].HeaderText = "Modelo";

            if (dgvVehiculos.Columns["Año"] != null)
                dgvVehiculos.Columns["Año"].HeaderText = "Año";

            if (dgvVehiculos.Columns["Kilometraje"] != null)
            {
                dgvVehiculos.Columns["Kilometraje"].HeaderText =
                    "Kilometraje";

                dgvVehiculos.Columns["Kilometraje"]
                    .DefaultCellStyle.Format = "N0";
            }
        }

        private void CargarServicios()
        {
            var datos = servicios
                .OrderByDescending(s => s.Fecha)
                .Take(8)
                .Select(s => new
                {
                    Fecha = s.Fecha,
                    Patente = s.Vehiculo != null
                        ? s.Vehiculo.Patente : "",
                    TipoServicio = s.TipoServicio != null
                        ? s.TipoServicio.Nombre : "",
                    Kilometraje = s.Kilometraje,
                    Costo = s.Costo
                }).ToList();

            dgvServicios.DataSource = null;
            dgvServicios.DataSource = datos;

            if (dgvServicios.Columns["Fecha"] != null)
            {
                dgvServicios.Columns["Fecha"].HeaderText = "Fecha";
                dgvServicios.Columns["Fecha"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvServicios.Columns["Patente"] != null)
                dgvServicios.Columns["Patente"].HeaderText = "Patente";

            if (dgvServicios.Columns["TipoServicio"] != null)
                dgvServicios.Columns["TipoServicio"].HeaderText =
                    "Tipo de servicio";

            if (dgvServicios.Columns["Kilometraje"] != null)
            {
                dgvServicios.Columns["Kilometraje"].HeaderText =
                    "Kilometraje";

                dgvServicios.Columns["Kilometraje"]
                    .DefaultCellStyle.Format = "N0";
            }

            if (dgvServicios.Columns["Costo"] != null)
            {
                dgvServicios.Columns["Costo"].HeaderText = "Costo";

                dgvServicios.Columns["Costo"]
                    .DefaultCellStyle.Format = "N0";
            }
        }

        // ==========================================
        // ESTILO DE TABLAS
        // ==========================================

        private void ConfigurarGrillas()
        {
            ConfigurarGrilla(dgvVehiculos);
            ConfigurarGrilla(dgvServicios);
        }

        private void ConfigurarGrilla(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = true;
            dgv.ReadOnly = true;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;

            dgv.BackgroundColor = blanco;
            dgv.BorderStyle = BorderStyle.None;

            dgv.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgv.GridColor = borde;
            dgv.EnableHeadersVisualStyles = false;

            // Encabezados
            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                azulOscuro;

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                blanco;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            dgv.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgv.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 5, 0);

            dgv.ColumnHeadersHeight = 42;

            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Celdas
            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            dgv.DefaultCellStyle.ForeColor = texto;
            dgv.DefaultCellStyle.BackColor = blanco;

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(224, 239, 251);

            dgv.DefaultCellStyle.SelectionForeColor = texto;

            dgv.DefaultCellStyle.Padding =
                new Padding(10, 0, 5, 0);

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 249, 252);

            dgv.RowTemplate.Height = 39;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ClearSelection();
        }

        // ==========================================
        // EVENTOS DE BOTONES
        // ==========================================

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            frmVehiculos formulario = new frmVehiculos();
            formulario.ShowDialog();

            CargarDatos();
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            FrmNuevoServicio formulario = new FrmNuevoServicio();
            formulario.ShowDialog();

            CargarDatos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarDatos();

            MessageBox.Show(
                "La información fue actualizada.",
                "CarCheck",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ==========================================
        // ENCABEZADO
        // ==========================================

        private void panelDashboardTop_Paint(
            object sender,
            PaintEventArgs e)
        {
            if (panelDashboardTop.Width <= 0 ||
                panelDashboardTop.Height <= 0)
                return;

            Rectangle rect = panelDashboardTop.ClientRectangle;

            using (LinearGradientBrush brush =
                new LinearGradientBrush(
                    rect,
                    azulOscuro,
                    Color.FromArgb(0, 91, 155),
                    LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            // Línea inferior decorativa
            using (Pen pen = new Pen(
                Color.FromArgb(0, 150, 220), 3))
            {
                e.Graphics.DrawLine(
                    pen,
                    0,
                    panelDashboardTop.Height - 2,
                    panelDashboardTop.Width,
                    panelDashboardTop.Height - 2
                );
            }
        }

        private void lblSubtitulo_Click(object sender, EventArgs e)
        {
        }
    }
}
