namespace ApiBee
{
    partial class FormApiarioEditar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormApiarioEditar));
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            btnApiario = new Button();
            groupBoxGeneralApiarios = new GroupBox();
            dtpCreacionAp = new DateTimePicker();
            labelCreacion = new Label();
            nudDecesos = new NumericUpDown();
            labelDecesos = new Label();
            nudCapacidadAp = new NumericUpDown();
            labelNombre = new Label();
            labelUbicacion = new Label();
            txtNombreAp = new TextBox();
            labelCapacidadA = new Label();
            txtUbicacionAp = new TextBox();
            rbNoRenta = new RadioButton();
            rbSiRenta = new RadioButton();
            labelRentado = new Label();
            panelTitulo.SuspendLayout();
            groupBoxGeneralApiarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDecesos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacidadAp).BeginInit();
            SuspendLayout();
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(135, 66, 58);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(581, 83);
            panelTitulo.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(581, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "EDITAR APIARIO";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnApiario
            // 
            btnApiario.BackColor = Color.FromArgb(175, 73, 73);
            btnApiario.FlatAppearance.BorderSize = 0;
            btnApiario.FlatStyle = FlatStyle.Flat;
            btnApiario.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnApiario.ForeColor = SystemColors.ControlLightLight;
            btnApiario.Image = (Image)resources.GetObject("btnApiario.Image");
            btnApiario.ImageAlign = ContentAlignment.MiddleLeft;
            btnApiario.Location = new Point(441, 481);
            btnApiario.Margin = new Padding(3, 4, 3, 4);
            btnApiario.Name = "btnApiario";
            btnApiario.Size = new Size(128, 34);
            btnApiario.TabIndex = 185;
            btnApiario.Text = "Guardar";
            btnApiario.TextAlign = ContentAlignment.MiddleRight;
            btnApiario.UseVisualStyleBackColor = false;
            btnApiario.Click += btnApiario_Click;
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
            groupBoxGeneralApiarios.Location = new Point(27, 104);
            groupBoxGeneralApiarios.Name = "groupBoxGeneralApiarios";
            groupBoxGeneralApiarios.Size = new Size(527, 326);
            groupBoxGeneralApiarios.TabIndex = 184;
            groupBoxGeneralApiarios.TabStop = false;
            // 
            // dtpCreacionAp
            // 
            dtpCreacionAp.Enabled = false;
            dtpCreacionAp.Location = new Point(180, 22);
            dtpCreacionAp.Name = "dtpCreacionAp";
            dtpCreacionAp.Size = new Size(324, 27);
            dtpCreacionAp.TabIndex = 106;
            dtpCreacionAp.Value = new DateTime(2024, 10, 23, 0, 0, 0, 0);
            // 
            // labelCreacion
            // 
            labelCreacion.AutoSize = true;
            labelCreacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCreacion.Location = new Point(28, 28);
            labelCreacion.Name = "labelCreacion";
            labelCreacion.Size = new Size(130, 18);
            labelCreacion.TabIndex = 66;
            labelCreacion.Text = "Fecha de creación:";
            // 
            // nudDecesos
            // 
            nudDecesos.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudDecesos.Location = new Point(180, 228);
            nudDecesos.Name = "nudDecesos";
            nudDecesos.Size = new Size(324, 27);
            nudDecesos.TabIndex = 178;
            // 
            // labelDecesos
            // 
            labelDecesos.AutoSize = true;
            labelDecesos.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelDecesos.Location = new Point(91, 230);
            labelDecesos.Name = "labelDecesos";
            labelDecesos.Size = new Size(67, 18);
            labelDecesos.TabIndex = 177;
            labelDecesos.Text = "Decesos:";
            // 
            // nudCapacidadAp
            // 
            nudCapacidadAp.Location = new Point(180, 177);
            nudCapacidadAp.Name = "nudCapacidadAp";
            nudCapacidadAp.Size = new Size(324, 27);
            nudCapacidadAp.TabIndex = 109;
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombre.Location = new Point(95, 76);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(63, 18);
            labelNombre.TabIndex = 107;
            labelNombre.Text = "Nombre:";
            // 
            // labelUbicacion
            // 
            labelUbicacion.AutoSize = true;
            labelUbicacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelUbicacion.Location = new Point(82, 129);
            labelUbicacion.Name = "labelUbicacion";
            labelUbicacion.Size = new Size(76, 18);
            labelUbicacion.TabIndex = 67;
            labelUbicacion.Text = "Ubicación:";
            // 
            // txtNombreAp
            // 
            txtNombreAp.Location = new Point(180, 72);
            txtNombreAp.Margin = new Padding(3, 4, 3, 4);
            txtNombreAp.MaxLength = 50;
            txtNombreAp.Name = "txtNombreAp";
            txtNombreAp.Size = new Size(324, 27);
            txtNombreAp.TabIndex = 108;
            // 
            // labelCapacidadA
            // 
            labelCapacidadA.AutoSize = true;
            labelCapacidadA.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCapacidadA.Location = new Point(77, 181);
            labelCapacidadA.Name = "labelCapacidadA";
            labelCapacidadA.Size = new Size(81, 18);
            labelCapacidadA.TabIndex = 68;
            labelCapacidadA.Text = "Capacidad:";
            // 
            // txtUbicacionAp
            // 
            txtUbicacionAp.Location = new Point(180, 124);
            txtUbicacionAp.Margin = new Padding(3, 4, 3, 4);
            txtUbicacionAp.MaxLength = 50;
            txtUbicacionAp.Name = "txtUbicacionAp";
            txtUbicacionAp.Size = new Size(324, 27);
            txtUbicacionAp.TabIndex = 69;
            // 
            // rbNoRenta
            // 
            rbNoRenta.AutoSize = true;
            rbNoRenta.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            rbNoRenta.Location = new Point(317, 278);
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
            rbSiRenta.Location = new Point(181, 278);
            rbSiRenta.Name = "rbSiRenta";
            rbSiRenta.Size = new Size(36, 20);
            rbSiRenta.TabIndex = 97;
            rbSiRenta.TabStop = true;
            rbSiRenta.Text = "Si";
            rbSiRenta.UseVisualStyleBackColor = true;
            rbSiRenta.CheckedChanged += rbSiRenta_CheckedChanged;
            // 
            // labelRentado
            // 
            labelRentado.AutoSize = true;
            labelRentado.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelRentado.Location = new Point(92, 278);
            labelRentado.Name = "labelRentado";
            labelRentado.Size = new Size(66, 18);
            labelRentado.TabIndex = 96;
            labelRentado.Text = "Rentado:";
            // 
            // FormApiarioEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(581, 545);
            Controls.Add(btnApiario);
            Controls.Add(groupBoxGeneralApiarios);
            Controls.Add(panelTitulo);
            Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormApiarioEditar";
            Text = "ApiBee - Editar apiario";
            FormClosing += FormApiarioEditar_FormClosing;
            Load += FormApiarioEditar_Load;
            panelTitulo.ResumeLayout(false);
            groupBoxGeneralApiarios.ResumeLayout(false);
            groupBoxGeneralApiarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDecesos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacidadAp).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTitulo;
        private Label labelRegistrarP;
        private Button btnApiario;
        private GroupBox groupBoxGeneralApiarios;
        private DateTimePicker dtpCreacionAp;
        private Label labelCreacion;
        private NumericUpDown nudDecesos;
        private Label labelDecesos;
        private NumericUpDown nudCapacidadAp;
        private Label labelNombre;
        private Label labelUbicacion;
        private TextBox txtNombreAp;
        private Label labelCapacidadA;
        private TextBox txtUbicacionAp;
        private RadioButton rbNoRenta;
        private RadioButton rbSiRenta;
        private Label labelRentado;
    }
}