
namespace carCheckFront
{
    partial class FrmHistorial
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            lblTitulo = new System.Windows.Forms.Label();
            lblSubtitulo = new System.Windows.Forms.Label();
            lblVehiculo = new System.Windows.Forms.Label();
            cmbVehiculos = new System.Windows.Forms.ComboBox();

            lblTipoServicio = new System.Windows.Forms.Label();
            cmbTipoServicio = new System.Windows.Forms.ComboBox();

            lblDesde = new System.Windows.Forms.Label();
            dtpDesde = new System.Windows.Forms.DateTimePicker();

            lblHasta = new System.Windows.Forms.Label();
            dtpHasta = new System.Windows.Forms.DateTimePicker();

            dgvHistorial = new System.Windows.Forms.DataGridView();
            lblSinResultados = new System.Windows.Forms.Label();

            btnExportarPdf = new System.Windows.Forms.Button();
            btnActualizar = new System.Windows.Forms.Button();
            btnLimpiarFiltros = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(dgvHistorial)).BeginInit();
            SuspendLayout();

            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font(
                "Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor =
                System.Drawing.Color.FromArgb(52, 73, 94);
            lblTitulo.Location = new System.Drawing.Point(25, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(300, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Historial de mantenimiento";

            // lblSubtitulo
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            lblSubtitulo.Location = new System.Drawing.Point(28, 55);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new System.Drawing.Size(320, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text =
                "Consultá y filtrá los servicios de tus vehículos.";

            // lblVehiculo
            lblVehiculo.AutoSize = true;
            lblVehiculo.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblVehiculo.ForeColor =
                System.Drawing.Color.FromArgb(52, 73, 94);
            lblVehiculo.Location = new System.Drawing.Point(28, 88);
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.Size = new System.Drawing.Size(55, 15);
            lblVehiculo.TabIndex = 2;
            lblVehiculo.Text = "Vehículo:";

            // cmbVehiculos
            cmbVehiculos.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbVehiculos.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            cmbVehiculos.FormattingEnabled = true;
            cmbVehiculos.Location =
                new System.Drawing.Point(95, 83);
            cmbVehiculos.Name = "cmbVehiculos";
            cmbVehiculos.Size =
                new System.Drawing.Size(300, 25);
            cmbVehiculos.TabIndex = 3;
            cmbVehiculos.SelectedIndexChanged +=
                new System.EventHandler(cmbVehiculos_SelectedIndexChanged);

            // lblTipoServicio
            lblTipoServicio.AutoSize = true;
            lblTipoServicio.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblTipoServicio.ForeColor =
                System.Drawing.Color.FromArgb(52, 73, 94);
            lblTipoServicio.Location =
                new System.Drawing.Point(28, 130);
            lblTipoServicio.Name = "lblTipoServicio";
            lblTipoServicio.Size =
                new System.Drawing.Size(100, 15);
            lblTipoServicio.TabIndex = 4;
            lblTipoServicio.Text = "Tipo de servicio:";

            // cmbTipoServicio
            cmbTipoServicio.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTipoServicio.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            cmbTipoServicio.FormattingEnabled = true;
            cmbTipoServicio.Location =
                new System.Drawing.Point(135, 125);
            cmbTipoServicio.Name = "cmbTipoServicio";
            cmbTipoServicio.Size =
                new System.Drawing.Size(190, 23);
            cmbTipoServicio.TabIndex = 5;
            cmbTipoServicio.SelectedIndexChanged +=
                new System.EventHandler(
                    cmbTipoServicio_SelectedIndexChanged);

            // lblDesde
            lblDesde.AutoSize = true;
            lblDesde.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDesde.ForeColor =
                System.Drawing.Color.FromArgb(52, 73, 94);
            lblDesde.Location =
                new System.Drawing.Point(345, 130);
            lblDesde.Name = "lblDesde";
            lblDesde.Size =
                new System.Drawing.Size(42, 15);
            lblDesde.TabIndex = 6;
            lblDesde.Text = "Desde:";

            // dtpDesde
            dtpDesde.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDesde.ShowCheckBox = true;
            dtpDesde.Checked = false;
            dtpDesde.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            dtpDesde.Location =
                new System.Drawing.Point(395, 125);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size =
                new System.Drawing.Size(125, 23);
            dtpDesde.TabIndex = 7;
            dtpDesde.ValueChanged +=
                new System.EventHandler(dtpDesde_ValueChanged);
            dtpDesde.CloseUp +=
                new System.EventHandler(dtpDesde_CloseUp);

            // lblHasta
            lblHasta.AutoSize = true;
            lblHasta.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblHasta.ForeColor =
                System.Drawing.Color.FromArgb(52, 73, 94);
            lblHasta.Location =
                new System.Drawing.Point(540, 130);
            lblHasta.Name = "lblHasta";
            lblHasta.Size =
                new System.Drawing.Size(40, 15);
            lblHasta.TabIndex = 8;
            lblHasta.Text = "Hasta:";

            // dtpHasta
            dtpHasta.Format =
                System.Windows.Forms.DateTimePickerFormat.Short;
            dtpHasta.ShowCheckBox = true;
            dtpHasta.Checked = false;
            dtpHasta.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            dtpHasta.Location =
                new System.Drawing.Point(590, 125);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size =
                new System.Drawing.Size(125, 23);
            dtpHasta.TabIndex = 9;
            dtpHasta.ValueChanged +=
                new System.EventHandler(dtpHasta_ValueChanged);
            dtpHasta.CloseUp +=
                new System.EventHandler(dtpHasta_CloseUp);

            // btnLimpiarFiltros
            btnLimpiarFiltros.BackColor =
                System.Drawing.Color.FromArgb(52, 73, 94);
            btnLimpiarFiltros.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            btnLimpiarFiltros.FlatAppearance.BorderSize = 0;
            btnLimpiarFiltros.Font = new System.Drawing.Font(
                "Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnLimpiarFiltros.ForeColor =
                System.Drawing.Color.White;
            btnLimpiarFiltros.Location =
                new System.Drawing.Point(735, 121);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size =
                new System.Drawing.Size(137, 30);
            btnLimpiarFiltros.TabIndex = 10;
            btnLimpiarFiltros.Text = "Limpiar filtros";
            btnLimpiarFiltros.UseVisualStyleBackColor = false;
            btnLimpiarFiltros.Click +=
                new System.EventHandler(btnLimpiarFiltros_Click);

            // dgvHistorial
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    (((System.Windows.Forms.AnchorStyles.Top
                    | System.Windows.Forms.AnchorStyles.Bottom)
                    | System.Windows.Forms.AnchorStyles.Left)
                    | System.Windows.Forms.AnchorStyles.Right)));
            dgvHistorial.BackgroundColor =
                System.Drawing.Color.White;
            dgvHistorial.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            dgvHistorial.ColumnHeadersHeight = 35;
            dgvHistorial.Location =
                new System.Drawing.Point(28, 170);
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.RowTemplate.Height = 30;
            dgvHistorial.Size =
                new System.Drawing.Size(844, 315);
            dgvHistorial.TabIndex = 11;

            // lblSinResultados
            lblSinResultados.Anchor =
                System.Windows.Forms.AnchorStyles.Top;
            lblSinResultados.AutoSize = false;
            lblSinResultados.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            lblSinResultados.ForeColor =
                System.Drawing.Color.Gray;
            lblSinResultados.Location =
                new System.Drawing.Point(150, 300);
            lblSinResultados.Name = "lblSinResultados";
            lblSinResultados.Size =
                new System.Drawing.Size(600, 30);
            lblSinResultados.TabIndex = 12;
            lblSinResultados.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;
            lblSinResultados.Text =
                "No se encontraron servicios.";
            lblSinResultados.Visible = false;

            // btnActualizar
            btnActualizar.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Right;
            btnActualizar.BackColor =
                System.Drawing.Color.FromArgb(52, 73, 94);
            btnActualizar.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnActualizar.ForeColor =
                System.Drawing.Color.White;
            btnActualizar.Location =
                new System.Drawing.Point(570, 505);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size =
                new System.Drawing.Size(135, 38);
            btnActualizar.TabIndex = 13;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click +=
                new System.EventHandler(btnActualizar_Click);

            // btnExportarPdf
            btnExportarPdf.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Right;
            btnExportarPdf.BackColor =
                System.Drawing.Color.FromArgb(0, 122, 204);
            btnExportarPdf.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            btnExportarPdf.FlatAppearance.BorderSize = 0;
            btnExportarPdf.Font = new System.Drawing.Font(
                "Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btnExportarPdf.ForeColor =
                System.Drawing.Color.White;
            btnExportarPdf.Location =
                new System.Drawing.Point(720, 505);
            btnExportarPdf.Name = "btnExportarPdf";
            btnExportarPdf.Size =
                new System.Drawing.Size(152, 38);
            btnExportarPdf.TabIndex = 14;
            btnExportarPdf.Text = "Exportar PDF";
            btnExportarPdf.UseVisualStyleBackColor = false;
            btnExportarPdf.Click +=
                new System.EventHandler(btnExportarPdf_Click);

            // FrmHistorial
            AutoScaleDimensions =
                new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            BackColor =
                System.Drawing.Color.FromArgb(239, 244, 250);
            ClientSize =
                new System.Drawing.Size(900, 570);

            Controls.Add(btnExportarPdf);
            Controls.Add(btnActualizar);
            Controls.Add(lblSinResultados);
            Controls.Add(dgvHistorial);
            Controls.Add(btnLimpiarFiltros);
            Controls.Add(dtpHasta);
            Controls.Add(lblHasta);
            Controls.Add(dtpDesde);
            Controls.Add(lblDesde);
            Controls.Add(cmbTipoServicio);
            Controls.Add(lblTipoServicio);
            Controls.Add(cmbVehiculos);
            Controls.Add(lblVehiculo);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);

            Name = "FrmHistorial";
            Text = "Historial de mantenimiento";

            ((System.ComponentModel.ISupportInitialize)(dgvHistorial)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblVehiculo;
        private System.Windows.Forms.ComboBox cmbVehiculos;

        private System.Windows.Forms.Label lblTipoServicio;
        private System.Windows.Forms.ComboBox cmbTipoServicio;

        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;

        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;

        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.Label lblSinResultados;

        private System.Windows.Forms.Button btnExportarPdf;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnLimpiarFiltros;
    }
}
