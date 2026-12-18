
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

using carCheckBussines;
using carCheckEntities;
using carCheckServicios;

namespace carCheckFront
{
    public partial class FrmServicios : Form
    {
        private readonly VehiculoNegocio vehiculoNegocio =
            new VehiculoNegocio();

        private readonly ServicioNegocio servicioNegocio =
            new ServicioNegocio();

        private readonly TipoServicioNegocio tipoServicioNegocio =
            new TipoServicioNegocio();

        private int? servicioId;

        // Paleta visual CarCheck
        private readonly Color azul =
            Color.FromArgb(0, 122, 204);

        private readonly Color azulOscuro =
            Color.FromArgb(25, 43, 65);

        private readonly Color fondo =
            Color.FromArgb(243, 246, 250);

        private readonly Color texto =
            Color.FromArgb(43, 55, 70);

        private readonly Color textoSecundario =
            Color.FromArgb(125, 137, 150);

        private readonly Color borde =
            Color.FromArgb(225, 231, 238);

        private Label labelSubtitulo;

        public FrmServicios(int? servicioId = null)
        {
            InitializeComponent();

            this.servicioId = servicioId;

            // Eventos visuales
            panel1.Paint += Panel1_Paint;
            panel2.Paint += Panel2_Paint;

            Resize += FrmServicios_Resize;

            // Mantener el evento de carga
            Load += FrmServicios_Load;

            CrearSubtitulo();
            ConfigurarDiseno();
        }

        // -----------------------------------------
        // DISEÑO GENERAL
        // -----------------------------------------

        private void ConfigurarDiseno()
        {
            Text = "CarCheck - Servicios";
            BackColor = fondo;
            Font = new Font("Segoe UI", 9F);

            panel1.Height = 82;
            panel1.BackColor = azulOscuro;

            labelTitulo.Location = new Point(25, 12);
            labelTitulo.Font =
                new Font("Segoe UI", 17F, FontStyle.Bold);

            labelTitulo.ForeColor = Color.White;

            btnVolver.Location =
                new Point(panel1.Width - 120, 20);

            btnVolver.Size = new Size(100, 38);
            btnVolver.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            EstilizarBoton(
                btnVolver,
                Color.White,
                azulOscuro,
                Color.FromArgb(230, 237, 245));

            panel2.BackColor = Color.White;
            panel2.Size = new Size(770, 480);

            EstilizarCampos();
            EstilizarBotones();

            CentrarPanel();

            panel1.Invalidate();
            panel2.Invalidate();
        }

        private void CrearSubtitulo()
        {
            labelSubtitulo = new Label();

            labelSubtitulo.AutoSize = true;
            labelSubtitulo.Font =
                new Font("Segoe UI", 9F);

            labelSubtitulo.ForeColor =
                Color.FromArgb(205, 218, 232);

            labelSubtitulo.Location =
                new Point(28, 48);

            labelSubtitulo.Text =
                "Registrá y administrá el mantenimiento de tus vehículos";

            panel1.Controls.Add(labelSubtitulo);
        }

        private void CentrarPanel()
        {
            panel2.Location = new Point(
                Math.Max(25, (ClientSize.Width - panel2.Width) / 2),
                105);
        }

        private void FrmServicios_Resize(object sender, EventArgs e)
        {
            CentrarPanel();
            panel1.Invalidate();
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush =
                new LinearGradientBrush(
                    panel1.ClientRectangle,
                    azulOscuro,
                    Color.FromArgb(35, 65, 92),
                    LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(
                    brush,
                    panel1.ClientRectangle);
            }

            using (Pen pen = new Pen(azul, 3))
            {
                e.Graphics.DrawLine(
                    pen,
                    0,
                    panel1.Height - 2,
                    panel1.Width,
                    panel1.Height - 2);
            }
        }

        private void Panel2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(borde, 1))
            {
                Rectangle rect = new Rectangle(
                    0,
                    0,
                    panel2.Width - 1,
                    panel2.Height - 1);

                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        // -----------------------------------------
        // ESTILO DE CAMPOS
        // -----------------------------------------

        private void EstilizarCampos()
        {
            EstilizarLabel(labelVehiculo);
            EstilizarLabel(labelTipoServicio);
            EstilizarLabel(labelFecha);
            EstilizarLabel(labelKilometraje);
            EstilizarLabel(labelCosto);
            EstilizarLabel(labelDescripcion);

            EstilizarCombo(cbmVehiculo);
            EstilizarCombo(cbmTipoServicio);

            EstilizarTextBox(txtKilometraje);
            EstilizarTextBox(txtCosto);
            EstilizarTextBox(txtDescripcion);

            dtpFecha.Font =
                new Font("Segoe UI", 10F);

            dtpFecha.CalendarTitleBackColor = azul;
            dtpFecha.CalendarTitleForeColor = Color.White;
            dtpFecha.CalendarMonthBackground = Color.White;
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

            combo.BackColor = Color.White;
            combo.ForeColor = texto;
            combo.FlatStyle = FlatStyle.Flat;
        }

        private void EstilizarTextBox(TextBox txt)
        {
            txt.Font =
                new Font("Segoe UI", 10F);

            txt.BackColor = Color.White;
            txt.ForeColor = texto;
            txt.BorderStyle = BorderStyle.FixedSingle;
        }

        // -----------------------------------------
        // ESTILO DE BOTONES
        // -----------------------------------------

        private void EstilizarBotones()
        {
            EstilizarBoton(
                btnGuardar,
                azul,
                Color.White,
                Color.FromArgb(0, 103, 177));

            EstilizarBoton(
                btnCancelar,
                Color.White,
                texto,
                Color.FromArgb(240, 244, 248));

            EstilizarBoton(
                btnVolver,
                Color.White,
                texto,
                Color.FromArgb(230, 237, 245));
        }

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

            boton.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            boton.Cursor = Cursors.Hand;
            boton.UseVisualStyleBackColor = false;

            // Evitar registrar repetidamente los eventos.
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

        // -----------------------------------------
        // CARGA INICIAL
        // -----------------------------------------

        private void FrmServicios_Load(object sender, EventArgs e)
        {
            CargarVehiculos();
            CargarTiposServicio();

            if (servicioId.HasValue)
            {
                CargarServicioParaModificar();
            }

            CentrarPanel();
        }

        private void CargarVehiculos()
        {
            int usuarioId = Sesion.UsuarioActual.Id;

            cbmVehiculo.DataSource = null;

            cbmVehiculo.DataSource =
                vehiculoNegocio.ObtenerVehiculosPorUsuario(usuarioId);

            cbmVehiculo.DisplayMember = "Patente";
            cbmVehiculo.ValueMember = "Id";
            cbmVehiculo.SelectedIndex = -1;
        }

        private void CargarTiposServicio()
        {
            cbmTipoServicio.DataSource = null;

            cbmTipoServicio.DataSource =
                tipoServicioNegocio.ObtenerTodos();

            cbmTipoServicio.DisplayMember = "Nombre";
            cbmTipoServicio.ValueMember = "Id";
            cbmTipoServicio.SelectedIndex = -1;
        }

        // -----------------------------------------
        // MODIFICAR SERVICIO
        // -----------------------------------------

        private void CargarServicioParaModificar()
        {
            Servicio servicio =
                servicioNegocio.ObtenerPorId(servicioId.Value);

            if (servicio == null)
            {
                MessageBox.Show(
                    "No se encontró el servicio seleccionado.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            cbmVehiculo.SelectedValue =
                servicio.VehiculoId;

            cbmTipoServicio.SelectedValue =
                servicio.TipoServicioId;

            dtpFecha.Value =
                servicio.Fecha;

            txtKilometraje.Text =
                servicio.Kilometraje.ToString();

            txtCosto.Text =
                servicio.Costo.ToString("N0");

            txtDescripcion.Text =
                servicio.Descripcion;

            labelTitulo.Text =
                "Modificar servicio técnico";

            labelSubtitulo.Text =
                "Actualizá la información del mantenimiento registrado";

            btnGuardar.Text =
                "✓  Guardar cambios";

            Text = "CarCheck - Modificar servicio";
        }

        // -----------------------------------------
        // EVENTOS AUXILIARES
        // -----------------------------------------

        private void cbmVehiculo_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
        }

        private void panel1_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        private void txtKilometraje_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private void txtCosto_Leave(
            object sender,
            EventArgs e)
        {
            if (decimal.TryParse(
                txtCosto.Text,
                out decimal costo))
            {
                txtCosto.Text = costo.ToString("N0");
            }
        }

        // -----------------------------------------
        // GUARDAR SERVICIO
        // -----------------------------------------

        private void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            // VALIDAR VEHÍCULO

            if (cbmVehiculo.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Debe seleccionar un vehículo.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // VALIDAR TIPO DE SERVICIO

            if (cbmTipoServicio.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Debe seleccionar un tipo de servicio.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // VALIDAR KILOMETRAJE

            if (!int.TryParse(
                txtKilometraje.Text,
                out int kilometraje))
            {
                MessageBox.Show(
                    "Debe ingresar un kilometraje válido.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (kilometraje < 0)
            {
                MessageBox.Show(
                    "El kilometraje no puede ser negativo.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // VALIDAR COSTO

            string textoCosto = txtCosto.Text
                .Replace(".", "")
                .Replace(",", ".");

            if (!decimal.TryParse(
                textoCosto,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal costo))
            {
                MessageBox.Show(
                    "Ingrese un costo válido.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (costo < 0)
            {
                MessageBox.Show(
                    "El costo no puede ser negativo.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // CREAR OBJETO SERVICIO

            Servicio servicio = new Servicio
            {
                VehiculoId =
                    Convert.ToInt32(cbmVehiculo.SelectedValue),

                TipoServicioId =
                    Convert.ToInt32(cbmTipoServicio.SelectedValue),

                Fecha =
                    dtpFecha.Value,

                Kilometraje =
                    kilometraje,

                Costo =
                    costo,

                Descripcion =
                    txtDescripcion.Text.Trim()
            };

            // MODIFICAR SERVICIO

            if (servicioId.HasValue)
            {
                servicio.Id = servicioId.Value;

                if (servicioNegocio.ModificarServicio(
                    servicio,
                    out string mensaje))
                {
                    MessageBox.Show(
                        mensaje,
                        "CarCheck",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        mensaje,
                        "CarCheck",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                return;
            }

            // REGISTRAR NUEVO SERVICIO

            if (servicioNegocio.RegistrarServicio(
                servicio,
                out string mensajeRegistro))
            {
                MessageBox.Show(
                    mensajeRegistro,
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            else
            {
                MessageBox.Show(
                    mensajeRegistro,
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // -----------------------------------------
        // CANCELAR
        // -----------------------------------------

        private void btnCancelar_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}
