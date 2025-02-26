namespace ApiBee
{
    partial class FormApiario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormApiario));
            txtUbicacionAp = new TextBox();
            labelCapacidadA = new Label();
            labelUbicacion = new Label();
            labelCreacion = new Label();
            rbNoRenta = new RadioButton();
            rbSiRenta = new RadioButton();
            labelRentado = new Label();
            dtpCreacionAp = new DateTimePicker();
            txtNombreAp = new TextBox();
            labelNombre = new Label();
            groupBoxGeneralApiarios = new GroupBox();
            nudCapacidadAp = new NumericUpDown();
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            btnGuardarAp = new Button();
            groupBoxFechasRenta = new GroupBox();
            dtpSalidaRe = new DateTimePicker();
            label12 = new Label();
            label11 = new Label();
            dtpEntradaRe = new DateTimePicker();
            groupBoxRenta = new GroupBox();
            btnAgregarCliente = new Button();
            btnBuscarCliente = new Button();
            txtNombreCliente = new TextBox();
            txtIdCliente = new TextBox();
            chkFacturaRe = new CheckBox();
            chkCobradoRe = new CheckBox();
            nudMontoRe = new NumericUpDown();
            labelCliente = new Label();
            txtCultivoRe = new TextBox();
            labelCultivo = new Label();
            labelMonto = new Label();
            groupBoxGeneralApiarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacidadAp).BeginInit();
            panelTitulo.SuspendLayout();
            groupBoxFechasRenta.SuspendLayout();
            groupBoxRenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMontoRe).BeginInit();
            SuspendLayout();
            // 
            // txtUbicacionAp
            // 
            txtUbicacionAp.Location = new Point(181, 124);
            txtUbicacionAp.Margin = new Padding(3, 4, 3, 4);
            txtUbicacionAp.MaxLength = 50;
            txtUbicacionAp.Name = "txtUbicacionAp";
            txtUbicacionAp.Size = new Size(310, 32);
            txtUbicacionAp.TabIndex = 69;
            // 
            // labelCapacidadA
            // 
            labelCapacidadA.AutoSize = true;
            labelCapacidadA.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCapacidadA.Location = new Point(76, 181);
            labelCapacidadA.Name = "labelCapacidadA";
            labelCapacidadA.Size = new Size(97, 22);
            labelCapacidadA.TabIndex = 68;
            labelCapacidadA.Text = "Capacidad:";
            // 
            // labelUbicacion
            // 
            labelUbicacion.AutoSize = true;
            labelUbicacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelUbicacion.Location = new Point(80, 129);
            labelUbicacion.Name = "labelUbicacion";
            labelUbicacion.Size = new Size(93, 22);
            labelUbicacion.TabIndex = 67;
            labelUbicacion.Text = "Ubicación:";
            // 
            // labelCreacion
            // 
            labelCreacion.AutoSize = true;
            labelCreacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCreacion.Location = new Point(18, 28);
            labelCreacion.Name = "labelCreacion";
            labelCreacion.Size = new Size(156, 22);
            labelCreacion.TabIndex = 66;
            labelCreacion.Text = "Fecha de creación:";
            // 
            // rbNoRenta
            // 
            rbNoRenta.AutoSize = true;
            rbNoRenta.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            rbNoRenta.Location = new Point(311, 232);
            rbNoRenta.Name = "rbNoRenta";
            rbNoRenta.Size = new Size(49, 24);
            rbNoRenta.TabIndex = 98;
            rbNoRenta.TabStop = true;
            rbNoRenta.Text = "No";
            rbNoRenta.UseVisualStyleBackColor = true;
            rbNoRenta.CheckedChanged += rbNoRenta_CheckedChanged;
            // 
            // rbSiRenta
            // 
            rbSiRenta.AutoSize = true;
            rbSiRenta.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            rbSiRenta.Location = new Point(181, 232);
            rbSiRenta.Name = "rbSiRenta";
            rbSiRenta.Size = new Size(43, 24);
            rbSiRenta.TabIndex = 97;
            rbSiRenta.TabStop = true;
            rbSiRenta.Text = "Si";
            rbSiRenta.UseVisualStyleBackColor = true;
            rbSiRenta.CheckedChanged += rbSiRenta_CheckedChanged;
            rbSiRenta.Click += radioButton2_CheckedChanged;
            // 
            // labelRentado
            // 
            labelRentado.AutoSize = true;
            labelRentado.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelRentado.Location = new Point(93, 232);
            labelRentado.Name = "labelRentado";
            labelRentado.Size = new Size(80, 22);
            labelRentado.TabIndex = 96;
            labelRentado.Text = "Rentado:";
            // 
            // dtpCreacionAp
            // 
            dtpCreacionAp.Location = new Point(181, 21);
            dtpCreacionAp.MaxDate = new DateTime(2150, 12, 25, 23, 59, 59, 999);
            dtpCreacionAp.Name = "dtpCreacionAp";
            dtpCreacionAp.Size = new Size(310, 32);
            dtpCreacionAp.TabIndex = 106;
            dtpCreacionAp.Value = new DateTime(2024, 10, 14, 0, 0, 0, 0);
            // 
            // txtNombreAp
            // 
            txtNombreAp.Location = new Point(181, 72);
            txtNombreAp.Margin = new Padding(3, 4, 3, 4);
            txtNombreAp.MaxLength = 50;
            txtNombreAp.Name = "txtNombreAp";
            txtNombreAp.Size = new Size(310, 32);
            txtNombreAp.TabIndex = 108;
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombre.Location = new Point(95, 76);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(78, 22);
            labelNombre.TabIndex = 107;
            labelNombre.Text = "Nombre:";
            // 
            // groupBoxGeneralApiarios
            // 
            groupBoxGeneralApiarios.Controls.Add(dtpCreacionAp);
            groupBoxGeneralApiarios.Controls.Add(labelCreacion);
            groupBoxGeneralApiarios.Controls.Add(nudCapacidadAp);
            groupBoxGeneralApiarios.Controls.Add(labelNombre);
            groupBoxGeneralApiarios.Controls.Add(labelUbicacion);
            groupBoxGeneralApiarios.Controls.Add(txtNombreAp);
            groupBoxGeneralApiarios.Controls.Add(labelCapacidadA);
            groupBoxGeneralApiarios.Controls.Add(txtUbicacionAp);
            groupBoxGeneralApiarios.Controls.Add(rbNoRenta);
            groupBoxGeneralApiarios.Controls.Add(rbSiRenta);
            groupBoxGeneralApiarios.Controls.Add(labelRentado);
            groupBoxGeneralApiarios.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxGeneralApiarios.Location = new Point(27, 104);
            groupBoxGeneralApiarios.Name = "groupBoxGeneralApiarios";
            groupBoxGeneralApiarios.Size = new Size(504, 325);
            groupBoxGeneralApiarios.TabIndex = 115;
            groupBoxGeneralApiarios.TabStop = false;
            groupBoxGeneralApiarios.Text = "Información del apiario";
            // 
            // nudCapacidadAp
            // 
            nudCapacidadAp.Location = new Point(181, 177);
            nudCapacidadAp.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCapacidadAp.Name = "nudCapacidadAp";
            nudCapacidadAp.Size = new Size(310, 32);
            nudCapacidadAp.TabIndex = 109;
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(135, 66, 58);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(1218, 83);
            panelTitulo.TabIndex = 175;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(1218, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "AGREGAR APIARIO";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGuardarAp
            // 
            btnGuardarAp.BackColor = Color.FromArgb(175, 73, 73);
            btnGuardarAp.FlatAppearance.BorderSize = 0;
            btnGuardarAp.FlatStyle = FlatStyle.Flat;
            btnGuardarAp.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarAp.ForeColor = SystemColors.ControlLightLight;
            btnGuardarAp.Image = (Image)resources.GetObject("btnGuardarAp.Image");
            btnGuardarAp.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarAp.Location = new Point(1046, 576);
            btnGuardarAp.Margin = new Padding(3, 4, 3, 4);
            btnGuardarAp.Name = "btnGuardarAp";
            btnGuardarAp.Size = new Size(131, 41);
            btnGuardarAp.TabIndex = 183;
            btnGuardarAp.Text = "Guardar";
            btnGuardarAp.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarAp.UseVisualStyleBackColor = false;
            btnGuardarAp.Click += buttonGuardarApiario_Click;
            // 
            // groupBoxFechasRenta
            // 
            groupBoxFechasRenta.Controls.Add(dtpSalidaRe);
            groupBoxFechasRenta.Controls.Add(label12);
            groupBoxFechasRenta.Controls.Add(label11);
            groupBoxFechasRenta.Controls.Add(dtpEntradaRe);
            groupBoxFechasRenta.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxFechasRenta.Location = new Point(27, 435);
            groupBoxFechasRenta.Name = "groupBoxFechasRenta";
            groupBoxFechasRenta.Size = new Size(1150, 125);
            groupBoxFechasRenta.TabIndex = 188;
            groupBoxFechasRenta.TabStop = false;
            groupBoxFechasRenta.Text = "Fechas";
            groupBoxFechasRenta.Visible = false;
            // 
            // dtpSalidaRe
            // 
            dtpSalidaRe.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dtpSalidaRe.Location = new Point(430, 80);
            dtpSalidaRe.Name = "dtpSalidaRe";
            dtpSalidaRe.Size = new Size(367, 32);
            dtpSalidaRe.TabIndex = 115;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label12.Location = new Point(355, 41);
            label12.Name = "label12";
            label12.Size = new Size(76, 22);
            label12.TabIndex = 112;
            label12.Text = "Entrada:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(366, 86);
            label11.Name = "label11";
            label11.Size = new Size(62, 22);
            label11.TabIndex = 113;
            label11.Text = "Salida:";
            // 
            // dtpEntradaRe
            // 
            dtpEntradaRe.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dtpEntradaRe.Location = new Point(430, 34);
            dtpEntradaRe.Name = "dtpEntradaRe";
            dtpEntradaRe.Size = new Size(367, 32);
            dtpEntradaRe.TabIndex = 114;
            // 
            // groupBoxRenta
            // 
            groupBoxRenta.Controls.Add(btnAgregarCliente);
            groupBoxRenta.Controls.Add(btnBuscarCliente);
            groupBoxRenta.Controls.Add(txtNombreCliente);
            groupBoxRenta.Controls.Add(txtIdCliente);
            groupBoxRenta.Controls.Add(chkFacturaRe);
            groupBoxRenta.Controls.Add(chkCobradoRe);
            groupBoxRenta.Controls.Add(nudMontoRe);
            groupBoxRenta.Controls.Add(labelCliente);
            groupBoxRenta.Controls.Add(txtCultivoRe);
            groupBoxRenta.Controls.Add(labelCultivo);
            groupBoxRenta.Controls.Add(labelMonto);
            groupBoxRenta.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxRenta.Location = new Point(548, 104);
            groupBoxRenta.Name = "groupBoxRenta";
            groupBoxRenta.Size = new Size(629, 325);
            groupBoxRenta.TabIndex = 187;
            groupBoxRenta.TabStop = false;
            groupBoxRenta.Text = "Información de la renta";
            groupBoxRenta.Visible = false;
            // 
            // btnAgregarCliente
            // 
            btnAgregarCliente.BackColor = Color.FromArgb(175, 73, 73);
            btnAgregarCliente.FlatAppearance.BorderSize = 0;
            btnAgregarCliente.FlatStyle = FlatStyle.Flat;
            btnAgregarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnAgregarCliente.ForeColor = SystemColors.ControlLightLight;
            btnAgregarCliente.Image = Properties.Resources.agregarLogo;
            btnAgregarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            btnAgregarCliente.Location = new Point(567, 69);
            btnAgregarCliente.Margin = new Padding(3, 4, 3, 4);
            btnAgregarCliente.Name = "btnAgregarCliente";
            btnAgregarCliente.Size = new Size(41, 32);
            btnAgregarCliente.TabIndex = 190;
            btnAgregarCliente.UseVisualStyleBackColor = false;
            btnAgregarCliente.Visible = false;
            btnAgregarCliente.Click += btnAgregarCliente_Click;
            // 
            // btnBuscarCliente
            // 
            btnBuscarCliente.BackColor = Color.FromArgb(175, 73, 73);
            btnBuscarCliente.FlatAppearance.BorderSize = 0;
            btnBuscarCliente.FlatStyle = FlatStyle.Flat;
            btnBuscarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnBuscarCliente.ForeColor = SystemColors.ControlLightLight;
            btnBuscarCliente.Image = (Image)resources.GetObject("btnBuscarCliente.Image");
            btnBuscarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscarCliente.Location = new Point(520, 69);
            btnBuscarCliente.Margin = new Padding(3, 4, 3, 4);
            btnBuscarCliente.Name = "btnBuscarCliente";
            btnBuscarCliente.Size = new Size(41, 32);
            btnBuscarCliente.TabIndex = 189;
            btnBuscarCliente.UseVisualStyleBackColor = false;
            btnBuscarCliente.Visible = false;
            btnBuscarCliente.Click += btnBuscarCliente_Click;
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Enabled = false;
            txtNombreCliente.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtNombreCliente.Location = new Point(235, 69);
            txtNombreCliente.Margin = new Padding(3, 4, 3, 4);
            txtNombreCliente.MaxLength = 50;
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(279, 32);
            txtNombreCliente.TabIndex = 187;
            // 
            // txtIdCliente
            // 
            txtIdCliente.Enabled = false;
            txtIdCliente.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtIdCliente.Location = new Point(168, 69);
            txtIdCliente.Margin = new Padding(3, 4, 3, 4);
            txtIdCliente.MaxLength = 50;
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.Size = new Size(61, 32);
            txtIdCliente.TabIndex = 186;
            // 
            // chkFacturaRe
            // 
            chkFacturaRe.AutoSize = true;
            chkFacturaRe.Enabled = false;
            chkFacturaRe.Location = new Point(404, 257);
            chkFacturaRe.Margin = new Padding(3, 4, 3, 4);
            chkFacturaRe.Name = "chkFacturaRe";
            chkFacturaRe.Size = new Size(110, 26);
            chkFacturaRe.TabIndex = 118;
            chkFacturaRe.Text = "FACTURA";
            chkFacturaRe.UseVisualStyleBackColor = true;
            chkFacturaRe.CheckedChanged += chkFacturaRe_CheckedChanged;
            // 
            // chkCobradoRe
            // 
            chkCobradoRe.AutoSize = true;
            chkCobradoRe.Location = new Point(161, 257);
            chkCobradoRe.Margin = new Padding(3, 4, 3, 4);
            chkCobradoRe.Name = "chkCobradoRe";
            chkCobradoRe.Size = new Size(115, 26);
            chkCobradoRe.TabIndex = 117;
            chkCobradoRe.Text = "COBRADO";
            chkCobradoRe.UseVisualStyleBackColor = true;
            chkCobradoRe.CheckedChanged += chkCobradoRe_CheckedChanged;
            // 
            // nudMontoRe
            // 
            nudMontoRe.DecimalPlaces = 2;
            nudMontoRe.Location = new Point(168, 181);
            nudMontoRe.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudMontoRe.Name = "nudMontoRe";
            nudMontoRe.Size = new Size(346, 35);
            nudMontoRe.TabIndex = 113;
            // 
            // labelCliente
            // 
            labelCliente.AutoSize = true;
            labelCliente.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCliente.Location = new Point(92, 72);
            labelCliente.Name = "labelCliente";
            labelCliente.Size = new Size(69, 22);
            labelCliente.TabIndex = 81;
            labelCliente.Text = "Cliente:";
            // 
            // txtCultivoRe
            // 
            txtCultivoRe.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtCultivoRe.Location = new Point(168, 124);
            txtCultivoRe.Margin = new Padding(3, 4, 3, 4);
            txtCultivoRe.MaxLength = 20;
            txtCultivoRe.Name = "txtCultivoRe";
            txtCultivoRe.Size = new Size(346, 32);
            txtCultivoRe.TabIndex = 94;
            // 
            // labelCultivo
            // 
            labelCultivo.AutoSize = true;
            labelCultivo.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCultivo.Location = new Point(93, 129);
            labelCultivo.Name = "labelCultivo";
            labelCultivo.Size = new Size(69, 22);
            labelCultivo.TabIndex = 88;
            labelCultivo.Text = "Cultivo:";
            // 
            // labelMonto
            // 
            labelMonto.AutoSize = true;
            labelMonto.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelMonto.Location = new Point(16, 187);
            labelMonto.Name = "labelMonto";
            labelMonto.Size = new Size(145, 22);
            labelMonto.TabIndex = 90;
            labelMonto.Text = "Monto adquirido:";
            // 
            // FormApiario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1218, 639);
            Controls.Add(groupBoxFechasRenta);
            Controls.Add(groupBoxRenta);
            Controls.Add(btnGuardarAp);
            Controls.Add(panelTitulo);
            Controls.Add(groupBoxGeneralApiarios);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormApiario";
            Text = "ApiBee - Agregar apiario";
            FormClosing += FormApiario_FormClosing;
            Load += FormApiario_Load;
            groupBoxGeneralApiarios.ResumeLayout(false);
            groupBoxGeneralApiarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacidadAp).EndInit();
            panelTitulo.ResumeLayout(false);
            groupBoxFechasRenta.ResumeLayout(false);
            groupBoxFechasRenta.PerformLayout();
            groupBoxRenta.ResumeLayout(false);
            groupBoxRenta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMontoRe).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtUbicacionAp;
        private Label labelCapacidadA;
        private Label labelUbicacion;
        private Label labelCreacion;
        private Label label1;
        private RadioButton rbNoRenta;
        private RadioButton rbSiRenta;
        private Label labelRentado;
        private DateTimePicker dtpCreacionAp;
        private TextBox txtNombreAp;
        private Label labelNombre;
        private GroupBox groupBoxGeneralApiarios;
        private Panel panelTitulo;
        private Label labelRegistrarP;
        private NumericUpDown nudCapacidadAp;
        private Button btnGuardarAp;
        private GroupBox groupBoxFechasRenta;
        private DateTimePicker dtpSalidaRe;
        private Label label12;
        private Label label11;
        private DateTimePicker dtpEntradaRe;
        private GroupBox groupBoxRenta;
        private CheckBox chkFacturaRe;
        private CheckBox chkCobradoRe;
        private NumericUpDown nudMontoRe;
        private Label labelCliente;
        private TextBox txtCultivoRe;
        private Label labelCultivo;
        private Label labelMonto;
        private TextBox txtNombreCliente;
        private TextBox txtIdCliente;
        private Button btnBuscarCliente;
        private Button btnAgregarCliente;
    }
}