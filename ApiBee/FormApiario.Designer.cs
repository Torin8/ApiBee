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
            nudDecesos = new NumericUpDown();
            labelDecesos = new Label();
            nudCapacidadAp = new NumericUpDown();
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            btnGuardarAp = new Button();
            groupBoxGeneralApiarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDecesos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacidadAp).BeginInit();
            panelTitulo.SuspendLayout();
            SuspendLayout();
            // 
            // txtUbicacionAp
            // 
            txtUbicacionAp.Location = new Point(158, 93);
            txtUbicacionAp.MaxLength = 50;
            txtUbicacionAp.Name = "txtUbicacionAp";
            txtUbicacionAp.Size = new Size(272, 27);
            txtUbicacionAp.TabIndex = 69;
            // 
            // labelCapacidadA
            // 
            labelCapacidadA.AutoSize = true;
            labelCapacidadA.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCapacidadA.Location = new Point(65, 136);
            labelCapacidadA.Name = "labelCapacidadA";
            labelCapacidadA.Size = new Size(81, 18);
            labelCapacidadA.TabIndex = 68;
            labelCapacidadA.Text = "Capacidad:";
            // 
            // labelUbicacion
            // 
            labelUbicacion.AutoSize = true;
            labelUbicacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelUbicacion.Location = new Point(70, 97);
            labelUbicacion.Name = "labelUbicacion";
            labelUbicacion.Size = new Size(76, 18);
            labelUbicacion.TabIndex = 67;
            labelUbicacion.Text = "Ubicación:";
            // 
            // labelCreacion
            // 
            labelCreacion.AutoSize = true;
            labelCreacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCreacion.Location = new Point(16, 21);
            labelCreacion.Name = "labelCreacion";
            labelCreacion.Size = new Size(130, 18);
            labelCreacion.TabIndex = 66;
            labelCreacion.Text = "Fecha de creación:";
            // 
            // rbNoRenta
            // 
            rbNoRenta.AutoSize = true;
            rbNoRenta.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            rbNoRenta.Location = new Point(277, 208);
            rbNoRenta.Margin = new Padding(3, 2, 3, 2);
            rbNoRenta.Name = "rbNoRenta";
            rbNoRenta.Size = new Size(41, 20);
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
            rbSiRenta.Location = new Point(158, 208);
            rbSiRenta.Margin = new Padding(3, 2, 3, 2);
            rbSiRenta.Name = "rbSiRenta";
            rbSiRenta.Size = new Size(36, 20);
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
            labelRentado.Location = new Point(80, 208);
            labelRentado.Name = "labelRentado";
            labelRentado.Size = new Size(66, 18);
            labelRentado.TabIndex = 96;
            labelRentado.Text = "Rentado:";
            // 
            // dtpCreacionAp
            // 
            dtpCreacionAp.Location = new Point(158, 16);
            dtpCreacionAp.Margin = new Padding(3, 2, 3, 2);
            dtpCreacionAp.MaxDate = new DateTime(2150, 12, 25, 23, 59, 59, 999);
            dtpCreacionAp.Name = "dtpCreacionAp";
            dtpCreacionAp.Size = new Size(272, 27);
            dtpCreacionAp.TabIndex = 106;
            dtpCreacionAp.Value = new DateTime(2024, 10, 14, 0, 0, 0, 0);
            // 
            // txtNombreAp
            // 
            txtNombreAp.Location = new Point(158, 54);
            txtNombreAp.MaxLength = 50;
            txtNombreAp.Name = "txtNombreAp";
            txtNombreAp.Size = new Size(272, 27);
            txtNombreAp.TabIndex = 108;
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombre.Location = new Point(83, 57);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(63, 18);
            labelNombre.TabIndex = 107;
            labelNombre.Text = "Nombre:";
            // 
            // groupBoxGeneralApiarios
            // 
            groupBoxGeneralApiarios.Controls.Add(dtpCreacionAp);
            groupBoxGeneralApiarios.Controls.Add(labelCreacion);
            groupBoxGeneralApiarios.Controls.Add(nudDecesos);
            groupBoxGeneralApiarios.Controls.Add(labelDecesos);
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
            groupBoxGeneralApiarios.Location = new Point(24, 78);
            groupBoxGeneralApiarios.Margin = new Padding(3, 2, 3, 2);
            groupBoxGeneralApiarios.Name = "groupBoxGeneralApiarios";
            groupBoxGeneralApiarios.Padding = new Padding(3, 2, 3, 2);
            groupBoxGeneralApiarios.Size = new Size(441, 244);
            groupBoxGeneralApiarios.TabIndex = 115;
            groupBoxGeneralApiarios.TabStop = false;
            // 
            // nudDecesos
            // 
            nudDecesos.Enabled = false;
            nudDecesos.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudDecesos.Location = new Point(158, 171);
            nudDecesos.Margin = new Padding(3, 2, 3, 2);
            nudDecesos.Name = "nudDecesos";
            nudDecesos.Size = new Size(271, 27);
            nudDecesos.TabIndex = 178;
            // 
            // labelDecesos
            // 
            labelDecesos.AutoSize = true;
            labelDecesos.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelDecesos.Location = new Point(79, 172);
            labelDecesos.Name = "labelDecesos";
            labelDecesos.Size = new Size(67, 18);
            labelDecesos.TabIndex = 177;
            labelDecesos.Text = "Decesos:";
            // 
            // nudCapacidadAp
            // 
            nudCapacidadAp.Location = new Point(158, 133);
            nudCapacidadAp.Margin = new Padding(3, 2, 3, 2);
            nudCapacidadAp.Name = "nudCapacidadAp";
            nudCapacidadAp.Size = new Size(271, 27);
            nudCapacidadAp.TabIndex = 109;
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(135, 66, 58);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Margin = new Padding(3, 2, 3, 2);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(487, 62);
            panelTitulo.TabIndex = 175;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(487, 62);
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
            btnGuardarAp.Location = new Point(350, 344);
            btnGuardarAp.Name = "btnGuardarAp";
            btnGuardarAp.Size = new Size(115, 31);
            btnGuardarAp.TabIndex = 183;
            btnGuardarAp.Text = "Guardar";
            btnGuardarAp.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarAp.UseVisualStyleBackColor = false;
            btnGuardarAp.Click += buttonGuardarApiario_Click;
            // 
            // FormApiario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(487, 398);
            Controls.Add(btnGuardarAp);
            Controls.Add(panelTitulo);
            Controls.Add(groupBoxGeneralApiarios);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FormApiario";
            Text = "ApiBee - Agregar apiario";
            FormClosing += FormApiario_FormClosing;
            Load += FormApiario_Load;
            groupBoxGeneralApiarios.ResumeLayout(false);
            groupBoxGeneralApiarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDecesos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacidadAp).EndInit();
            panelTitulo.ResumeLayout(false);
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
        private NumericUpDown nudDecesos;
        private Label labelDecesos;
        private Button btnGuardarAp;
    }
}