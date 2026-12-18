
using carCheckBussines;
using carCheckEntities;
using carCheckServicios;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace carCheckFront
{
    public partial class frmVehiculos : Form
    {
        private readonly VehiculoNegocio vehiculoNegocio =
            new VehiculoNegocio();

        private int vehiculosSeleccionadoId = 0;

        // Paleta visual CarCheck
        private readonly Color azul =
            Color.FromArgb(0, 122, 204);

        private readonly Color azulOscuro =
            Color.FromArgb(25, 43, 65);

        private readonly Color azulHover =
            Color.FromArgb(0, 96, 165);

        private readonly Color fondo =
            Color.FromArgb(243, 246, 250);

        private readonly Color blanco =
            Color.White;

        private readonly Color texto =
            Color.FromArgb(43, 55, 70);

        private readonly Color textoSecundario =
            Color.FromArgb(125, 137, 150);

        private readonly Color borde =
            Color.FromArgb(228, 233, 239);

        private readonly Color rojo =
            Color.FromArgb(192, 57, 43);

        private readonly Color verde =
            Color.FromArgb(35, 160, 115);

        public frmVehiculos()
        {
            InitializeComponent();

            // El evento Load ya está registrado en el Designer.
            // Evitamos ejecutarlo dos veces.

            panelTop.Paint += panelTop_Paint;
            panelFormulario.Paint += panelFormulario_Paint;
            panelTabla.Paint += panelTabla_Paint;

            BackColor = fondo;
            Font = new Font("Segoe UI", 9F);
            DoubleBuffered = true;
        }

        private void frmVehiculos_Load(object sender, EventArgs e)
        {
            EstilizarFormulario();
            EstilizarTabla();
            ConfigurarAutoComplete();
            CargarVehiculos();
        }

        // =========================================================
        // ESTILO GENERAL
        // =========================================================

        private void EstilizarFormulario()
        {
            BackColor = fondo;

            // Encabezado
            panelTop.BackColor = azulOscuro;

            label1.Font =
                new Font("Segoe UI", 22F, FontStyle.Bold);

            label1.ForeColor = blanco;

            lblSubtitulo.Font =
                new Font("Segoe UI", 9.5F);

            lblSubtitulo.ForeColor =
                Color.FromArgb(195, 210, 225);

            // Panel del formulario
            panelFormulario.BackColor = blanco;

            lblTituloFormulario.Font =
                new Font("Segoe UI", 12F, FontStyle.Bold);

            lblTituloFormulario.ForeColor = texto;

            lblAyuda.Font =
                new Font("Segoe UI", 8.5F);

            lblAyuda.ForeColor = textoSecundario;

            // Etiquetas
            EstilizarLabel(lblMarca);
            EstilizarLabel(lblModelo);
            EstilizarLabel(lblPatente);
            EstilizarLabel(lblAño);
            EstilizarLabel(lblKilometraje);

            // Campos
            EstilizarTextBox(txtMarca);
            EstilizarTextBox(txtModelo);
            EstilizarTextBox(txtPatente);

            EstilizarNumericUpDown(numericUpDownAnio);
            EstilizarNumericUpDown(numericUpDownKm);

            // Botones
            EstilizarBoton(
                btnAgregar,
                azul,
                blanco,
                azulHover
            );

            EstilizarBoton(
                btnModificar,
                azulOscuro,
                blanco,
                Color.FromArgb(43, 65, 91)
            );

            EstilizarBoton(
                btnEliminar,
                rojo,
                blanco,
                Color.FromArgb(155, 42, 32)
            );

            EstilizarBoton(
                btnLimpiar,
                Color.FromArgb(108, 117, 125),
                blanco,
                Color.FromArgb(85, 94, 102)
            );

            // Tabla
            lblTituloTabla.Font =
                new Font("Segoe UI", 12F, FontStyle.Bold);

            lblTituloTabla.ForeColor = texto;

            panelFormulario.Invalidate();
            panelTabla.Invalidate();
            panelTop.Invalidate();
        }

        // =========================================================
        // ETIQUETAS
        // =========================================================

        private void EstilizarLabel(Label label)
        {
            label.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            label.ForeColor = texto;
        }

        // =========================================================
        // CAMPOS DE TEXTO
        // =========================================================

        private void EstilizarTextBox(TextBox textBox)
        {
            textBox.Font =
                new Font("Segoe UI", 10F);

            textBox.BackColor = blanco;
            textBox.ForeColor = texto;

            textBox.BorderStyle =
                BorderStyle.FixedSingle;
        }

        private void EstilizarNumericUpDown(NumericUpDown numeric)
        {
            numeric.Font =
                new Font("Segoe UI", 10F);

            numeric.BackColor = blanco;
            numeric.ForeColor = texto;

            numeric.BorderStyle =
                BorderStyle.FixedSingle;
        }

        // =========================================================
        // BOTONES
        // =========================================================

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
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            boton.Cursor = Cursors.Hand;

            boton.FlatAppearance.MouseOverBackColor =
                colorHover;

            boton.FlatAppearance.MouseDownBackColor =
                colorHover;
        }

        // =========================================================
        // DISEÑO DE PANELES
        // =========================================================

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {
            if (panelTop.Width <= 0 || panelTop.Height <= 0)
                return;

            Rectangle rect = panelTop.ClientRectangle;

            using (LinearGradientBrush brush =
                new LinearGradientBrush(
                    rect,
                    azulOscuro,
                    Color.FromArgb(0, 91, 155),
                    LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            using (Pen pen = new Pen(
                Color.FromArgb(0, 150, 220), 3))
            {
                e.Graphics.DrawLine(
                    pen,
                    0,
                    panelTop.Height - 2,
                    panelTop.Width,
                    panelTop.Height - 2
                );
            }
        }

        private void panelFormulario_Paint(
            object sender,
            PaintEventArgs e)
        {
            DibujarBordePanel(panelFormulario, e);
        }

        private void panelTabla_Paint(
            object sender,
            PaintEventArgs e)
        {
            // El panel mantiene el fondo general.
            // La tabla queda visualmente separada.
        }

        private void DibujarBordePanel(
            Panel panel,
            PaintEventArgs e)
        {
            if (panel.Width <= 0 || panel.Height <= 0)
                return;

            Rectangle rect = new Rectangle(
                0,
                0,
                panel.Width - 1,
                panel.Height - 1
            );

            using (Pen pen = new Pen(borde, 1))
            {
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        // =========================================================
        // VEHICULOS
        // =========================================================

        private void CargarVehiculos()
        {
            int usuarioId = Sesion.UsuarioActual.Id;

            dgvVehiculos.DataSource = null;

            dgvVehiculos.DataSource =
                vehiculoNegocio.ObtenerVehiculosPorUsuario(usuarioId);

            if (dgvVehiculos.Columns["Id"] != null)
                dgvVehiculos.Columns["Id"].Visible = false;

            if (dgvVehiculos.Columns["UsuarioId"] != null)
                dgvVehiculos.Columns["UsuarioId"].Visible = false;

            if (dgvVehiculos.Columns["Usuario"] != null)
                dgvVehiculos.Columns["Usuario"].Visible = false;

            ConfigurarColumnas();
        }

        private void ConfigurarColumnas()
        {
            if (dgvVehiculos.Columns["Marca"] != null)
                dgvVehiculos.Columns["Marca"].HeaderText = "Marca";

            if (dgvVehiculos.Columns["Modelo"] != null)
                dgvVehiculos.Columns["Modelo"].HeaderText = "Modelo";

            if (dgvVehiculos.Columns["Anio"] != null)
                dgvVehiculos.Columns["Anio"].HeaderText = "Año";

            if (dgvVehiculos.Columns["Patente"] != null)
                dgvVehiculos.Columns["Patente"].HeaderText = "Patente";

            if (dgvVehiculos.Columns["Kilometraje"] != null)
            {
                dgvVehiculos.Columns["Kilometraje"].HeaderText =
                    "Kilometraje";

                dgvVehiculos.Columns["Kilometraje"]
                    .DefaultCellStyle.Format = "N0";
            }
        }

        // =========================================================
        // AGREGAR
        // =========================================================

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            Vehiculo vehiculo = new Vehiculo()
            {
                Marca = txtMarca.Text.Trim(),

                Modelo = txtModelo.Text.Trim(),

                Patente = txtPatente.Text.Trim().ToUpper(),

                Anio = (int)numericUpDownAnio.Value,

                Kilometraje = (int)numericUpDownKm.Value,

                UsuarioId = Sesion.UsuarioActual.Id
            };

            bool ok = vehiculoNegocio.RegistrarVehiculo(
                vehiculo,
                out string mensaje
            );

            MessageBox.Show(
                mensaje,
                "CarCheck",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );

            if (ok)
            {
                CargarVehiculos();
                LimpiarCampos();
                vehiculosSeleccionadoId = 0;
            }
        }

        // =========================================================
        // MODIFICAR
        // =========================================================

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (vehiculosSeleccionadoId == 0)
            {
                MessageBox.Show(
                    "Seleccioná un vehículo para modificar.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!ValidarCampos())
                return;

            Vehiculo vehiculo = new Vehiculo()
            {
                Id = vehiculosSeleccionadoId,

                Marca = txtMarca.Text.Trim(),

                Modelo = txtModelo.Text.Trim(),

                Patente = txtPatente.Text.Trim().ToUpper(),

                Anio = (int)numericUpDownAnio.Value,

                Kilometraje = (int)numericUpDownKm.Value,

                UsuarioId = Sesion.UsuarioActual.Id
            };

            bool ok = vehiculoNegocio.ModificarVehiculo(
                vehiculo,
                out string mensaje
            );

            MessageBox.Show(
                mensaje,
                "CarCheck",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );

            if (ok)
            {
                CargarVehiculos();
                LimpiarCampos();
                vehiculosSeleccionadoId = 0;
            }
        }

        // =========================================================
        // ELIMINAR
        // =========================================================

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (vehiculosSeleccionadoId == 0)
            {
                MessageBox.Show(
                    "Seleccioná un vehículo para eliminar.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro de que querés eliminar este vehículo?",
                "Eliminar vehículo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resultado != DialogResult.Yes)
                return;

            bool ok = vehiculoNegocio.EliminarVehiculo(
                vehiculosSeleccionadoId,
                out string mensaje
            );

            MessageBox.Show(
                mensaje,
                "CarCheck",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );

            if (ok)
            {
                CargarVehiculos();
                LimpiarCampos();
                vehiculosSeleccionadoId = 0;
            }
        }

        // =========================================================
        // SELECCIONAR VEHICULO
        // =========================================================

        private void dgvVehiculos_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvVehiculos.Rows[e.RowIndex];

            vehiculosSeleccionadoId =
                Convert.ToInt32(fila.Cells["Id"].Value);

            txtMarca.Text =
                fila.Cells["Marca"].Value?.ToString() ?? "";

            txtModelo.Text =
                fila.Cells["Modelo"].Value?.ToString() ?? "";

            txtPatente.Text =
                fila.Cells["Patente"].Value?.ToString() ?? "";

            numericUpDownAnio.Value =
                Convert.ToDecimal(fila.Cells["Anio"].Value);

            numericUpDownKm.Value =
                Convert.ToDecimal(fila.Cells["Kilometraje"].Value);
        }

        // =========================================================
        // LIMPIAR
        // =========================================================

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();

            vehiculosSeleccionadoId = 0;

            dgvVehiculos.ClearSelection();

            txtMarca.Focus();
        }

        private void LimpiarCampos()
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtPatente.Clear();

            numericUpDownAnio.Value = DateTime.Now.Year;

            numericUpDownKm.Value = numericUpDownKm.Minimum;
        }

        // =========================================================
        // VALIDACIONES
        // =========================================================

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show(
                    "Ingresá la marca del vehículo.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtMarca.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                MessageBox.Show(
                    "Ingresá el modelo del vehículo.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtModelo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPatente.Text))
            {
                MessageBox.Show(
                    "Ingresá la patente del vehículo.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtPatente.Focus();
                return false;
            }

            if (numericUpDownAnio.Value <= 0)
            {
                MessageBox.Show(
                    "Ingresá un año válido.",
                    "CarCheck",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                numericUpDownAnio.Focus();
                return false;
            }

            return true;
        }

        // =========================================================
        // AUTOCOMPLETE MARCAS
        // =========================================================

        private void ConfigurarAutoComplete()
        {
            AutoCompleteStringCollection marcas =
                new AutoCompleteStringCollection();

            marcas.AddRange(new string[]
            {
                "Audi",
                "Alfa Romeo",
                "Aston Martin",
                "BMW",
                "Bentley",
                "Bugatti",
                "Chevrolet",
                "Citroen",
                "Dodge",
                "Ferrari",
                "Fiat",
                "Ford",
                "Honda",
                "Hyundai",
                "Jeep",
                "Kia",
                "Lamborghini",
                "Mazda",
                "Mercedes-Benz",
                "Nissan",
                "Peugeot",
                "Porsche",
                "Renault",
                "Toyota",
                "Volkswagen",
                "Volvo"
            });

            txtMarca.AutoCompleteMode =
                AutoCompleteMode.SuggestAppend;

            txtMarca.AutoCompleteSource =
                AutoCompleteSource.CustomSource;

            txtMarca.AutoCompleteCustomSource = marcas;
        }

        // =========================================================
        // ESTILO TABLA
        // =========================================================

        private void EstilizarTabla()
        {
            dgvVehiculos.AutoGenerateColumns = true;

            dgvVehiculos.BorderStyle = BorderStyle.None;

            dgvVehiculos.EnableHeadersVisualStyles = false;

            dgvVehiculos.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            // Encabezados
            dgvVehiculos.ColumnHeadersDefaultCellStyle.BackColor =
                azulOscuro;

            dgvVehiculos.ColumnHeadersDefaultCellStyle.ForeColor =
                blanco;

            dgvVehiculos.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            dgvVehiculos.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvVehiculos.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 5, 0);

            dgvVehiculos.ColumnHeadersHeight = 42;

            dgvVehiculos.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Celdas
            dgvVehiculos.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);

            dgvVehiculos.DefaultCellStyle.ForeColor = texto;

            dgvVehiculos.DefaultCellStyle.BackColor = blanco;

            dgvVehiculos.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(224, 239, 251);

            dgvVehiculos.DefaultCellStyle.SelectionForeColor = texto;

            dgvVehiculos.DefaultCellStyle.Padding =
                new Padding(10, 0, 5, 0);

            dgvVehiculos.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 249, 252);

            dgvVehiculos.GridColor = borde;

            dgvVehiculos.BackgroundColor = blanco;

            dgvVehiculos.RowHeadersVisible = false;

            dgvVehiculos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvVehiculos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvVehiculos.MultiSelect = false;

            dgvVehiculos.ReadOnly = true;

            dgvVehiculos.AllowUserToAddRows = false;

            dgvVehiculos.AllowUserToDeleteRows = false;

            dgvVehiculos.AllowUserToResizeRows = false;

            dgvVehiculos.RowTemplate.Height = 40;

            dgvVehiculos.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvVehiculos.ClearSelection();
        }

        // Evento conservado porque está asociado desde el Designer.
        private void txtMarca_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
