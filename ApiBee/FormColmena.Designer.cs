namespace ApiBee
{
    partial class FormColmena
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormColmena));
            labelAlza = new Label();
            labelReina = new Label();
            labelCapacidadC = new Label();
            labelApiario = new Label();
            labelCreacionC = new Label();
            rbSiReina = new RadioButton();
            rbNoReina = new RadioButton();
            rbNoAlza = new RadioButton();
            rbSiAlza = new RadioButton();
            dtpCreacionCo = new DateTimePicker();
            panel1 = new Panel();
            labelRegistrarP = new Label();
            groupBox1 = new GroupBox();
            btnAgregarColmena = new Button();
            btnBuscarApiario = new Button();
            txtNombreApiario = new TextBox();
            txtIdApiario = new TextBox();
            cbxEstadoCo = new ComboBox();
            labelEstado = new Label();
            cbxOrigenCo = new ComboBox();
            label1 = new Label();
            nudBastidoresCo = new NumericUpDown();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            btnGuardarCo = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBastidoresCo).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // labelAlza
            // 
            labelAlza.AutoSize = true;
            labelAlza.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelAlza.Location = new Point(13, 27);
            labelAlza.Name = "labelAlza";
            labelAlza.Size = new Size(47, 22);
            labelAlza.TabIndex = 89;
            labelAlza.Text = "Alza:";
            // 
            // labelReina
            // 
            labelReina.AccessibleDescription = "";
            labelReina.AutoSize = true;
            labelReina.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelReina.Location = new Point(6, 27);
            labelReina.Name = "labelReina";
            labelReina.Size = new Size(107, 22);
            labelReina.TabIndex = 87;
            labelReina.Text = "Abeja Reina:";
            // 
            // labelCapacidadC
            // 
            labelCapacidadC.AutoSize = true;
            labelCapacidadC.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCapacidadC.Location = new Point(74, 203);
            labelCapacidadC.Name = "labelCapacidadC";
            labelCapacidadC.Size = new Size(99, 22);
            labelCapacidadC.TabIndex = 80;
            labelCapacidadC.Text = "Bastidores:";
            // 
            // labelApiario
            // 
            labelApiario.AutoSize = true;
            labelApiario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelApiario.Location = new Point(102, 81);
            labelApiario.Name = "labelApiario";
            labelApiario.Size = new Size(69, 22);
            labelApiario.TabIndex = 79;
            labelApiario.Text = "Apiario:";
            // 
            // labelCreacionC
            // 
            labelCreacionC.AutoSize = true;
            labelCreacionC.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCreacionC.Location = new Point(19, 35);
            labelCreacionC.Name = "labelCreacionC";
            labelCreacionC.Size = new Size(156, 22);
            labelCreacionC.TabIndex = 78;
            labelCreacionC.Text = "Fecha de creación:";
            // 
            // rbSiReina
            // 
            rbSiReina.AutoSize = true;
            rbSiReina.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            rbSiReina.Location = new Point(130, 27);
            rbSiReina.Name = "rbSiReina";
            rbSiReina.Size = new Size(43, 24);
            rbSiReina.TabIndex = 94;
            rbSiReina.TabStop = true;
            rbSiReina.Text = "Si";
            rbSiReina.UseVisualStyleBackColor = true;
            rbSiReina.CheckedChanged += rbSiReina_CheckedChanged;
            // 
            // rbNoReina
            // 
            rbNoReina.AutoSize = true;
            rbNoReina.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            rbNoReina.Location = new Point(235, 27);
            rbNoReina.Name = "rbNoReina";
            rbNoReina.Size = new Size(49, 24);
            rbNoReina.TabIndex = 95;
            rbNoReina.TabStop = true;
            rbNoReina.Text = "No";
            rbNoReina.UseVisualStyleBackColor = true;
            rbNoReina.CheckedChanged += rbNoReina_CheckedChanged;
            // 
            // rbNoAlza
            // 
            rbNoAlza.AutoSize = true;
            rbNoAlza.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            rbNoAlza.Location = new Point(185, 27);
            rbNoAlza.Name = "rbNoAlza";
            rbNoAlza.Size = new Size(49, 24);
            rbNoAlza.TabIndex = 97;
            rbNoAlza.TabStop = true;
            rbNoAlza.Text = "No";
            rbNoAlza.UseVisualStyleBackColor = true;
            rbNoAlza.CheckedChanged += rbNoAlza_CheckedChanged;
            // 
            // rbSiAlza
            // 
            rbSiAlza.AutoSize = true;
            rbSiAlza.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            rbSiAlza.Location = new Point(79, 27);
            rbSiAlza.Name = "rbSiAlza";
            rbSiAlza.Size = new Size(43, 24);
            rbSiAlza.TabIndex = 96;
            rbSiAlza.TabStop = true;
            rbSiAlza.Text = "Si";
            rbSiAlza.UseVisualStyleBackColor = true;
            rbSiAlza.CheckedChanged += rbSiAlza_CheckedChanged;
            // 
            // dtpCreacionCo
            // 
            dtpCreacionCo.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dtpCreacionCo.Location = new Point(171, 29);
            dtpCreacionCo.MaxDate = new DateTime(2024, 10, 23, 18, 46, 44, 0);
            dtpCreacionCo.Name = "dtpCreacionCo";
            dtpCreacionCo.Size = new Size(372, 32);
            dtpCreacionCo.TabIndex = 104;
            dtpCreacionCo.Value = new DateTime(2024, 10, 23, 0, 0, 0, 0);
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(166, 81, 73);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(712, 83);
            panel1.TabIndex = 175;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(712, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "AGREGAR COLMENA";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAgregarColmena);
            groupBox1.Controls.Add(btnBuscarApiario);
            groupBox1.Controls.Add(txtNombreApiario);
            groupBox1.Controls.Add(txtIdApiario);
            groupBox1.Controls.Add(cbxEstadoCo);
            groupBox1.Controls.Add(labelEstado);
            groupBox1.Controls.Add(cbxOrigenCo);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(nudBastidoresCo);
            groupBox1.Controls.Add(labelCreacionC);
            groupBox1.Controls.Add(labelApiario);
            groupBox1.Controls.Add(dtpCreacionCo);
            groupBox1.Controls.Add(labelCapacidadC);
            groupBox1.Location = new Point(29, 89);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(651, 244);
            groupBox1.TabIndex = 176;
            groupBox1.TabStop = false;
            // 
            // btnAgregarColmena
            // 
            btnAgregarColmena.BackColor = Color.FromArgb(166, 81, 73);
            btnAgregarColmena.FlatAppearance.BorderSize = 0;
            btnAgregarColmena.FlatStyle = FlatStyle.Flat;
            btnAgregarColmena.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnAgregarColmena.ForeColor = SystemColors.ControlLightLight;
            btnAgregarColmena.Image = Properties.Resources.agregarLogo;
            btnAgregarColmena.Location = new Point(600, 71);
            btnAgregarColmena.Margin = new Padding(3, 4, 3, 4);
            btnAgregarColmena.Name = "btnAgregarColmena";
            btnAgregarColmena.Size = new Size(45, 32);
            btnAgregarColmena.TabIndex = 188;
            btnAgregarColmena.UseVisualStyleBackColor = false;
            btnAgregarColmena.Click += btnAgregarColmena_Click;
            // 
            // btnBuscarApiario
            // 
            btnBuscarApiario.BackColor = Color.FromArgb(166, 81, 73);
            btnBuscarApiario.FlatAppearance.BorderSize = 0;
            btnBuscarApiario.FlatStyle = FlatStyle.Flat;
            btnBuscarApiario.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnBuscarApiario.ForeColor = SystemColors.ControlLightLight;
            btnBuscarApiario.Image = Properties.Resources.buscarIco;
            btnBuscarApiario.Location = new Point(549, 71);
            btnBuscarApiario.Margin = new Padding(3, 4, 3, 4);
            btnBuscarApiario.Name = "btnBuscarApiario";
            btnBuscarApiario.Size = new Size(45, 32);
            btnBuscarApiario.TabIndex = 187;
            btnBuscarApiario.UseVisualStyleBackColor = false;
            btnBuscarApiario.Click += btnBuscarApiario_Click;
            // 
            // txtNombreApiario
            // 
            txtNombreApiario.Enabled = false;
            txtNombreApiario.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtNombreApiario.Location = new Point(252, 71);
            txtNombreApiario.Margin = new Padding(3, 4, 3, 4);
            txtNombreApiario.MaxLength = 50;
            txtNombreApiario.Name = "txtNombreApiario";
            txtNombreApiario.Size = new Size(291, 32);
            txtNombreApiario.TabIndex = 187;
            // 
            // txtIdApiario
            // 
            txtIdApiario.Enabled = false;
            txtIdApiario.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtIdApiario.Location = new Point(172, 71);
            txtIdApiario.Margin = new Padding(3, 4, 3, 4);
            txtIdApiario.MaxLength = 50;
            txtIdApiario.Name = "txtIdApiario";
            txtIdApiario.Size = new Size(74, 32);
            txtIdApiario.TabIndex = 186;
            // 
            // cbxEstadoCo
            // 
            cbxEstadoCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEstadoCo.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cbxEstadoCo.FormattingEnabled = true;
            cbxEstadoCo.Items.AddRange(new object[] { "Viva" });
            cbxEstadoCo.Location = new Point(171, 160);
            cbxEstadoCo.Name = "cbxEstadoCo";
            cbxEstadoCo.Size = new Size(372, 28);
            cbxEstadoCo.TabIndex = 181;
            // 
            // labelEstado
            // 
            labelEstado.AutoSize = true;
            labelEstado.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelEstado.Location = new Point(103, 163);
            labelEstado.Name = "labelEstado";
            labelEstado.Size = new Size(70, 22);
            labelEstado.TabIndex = 180;
            labelEstado.Text = "Estado:";
            // 
            // cbxOrigenCo
            // 
            cbxOrigenCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrigenCo.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cbxOrigenCo.FormattingEnabled = true;
            cbxOrigenCo.Items.AddRange(new object[] { "División", "Retiro", "Añadido" });
            cbxOrigenCo.Location = new Point(171, 119);
            cbxOrigenCo.Name = "cbxOrigenCo";
            cbxOrigenCo.Size = new Size(372, 28);
            cbxOrigenCo.TabIndex = 107;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(101, 123);
            label1.Name = "label1";
            label1.Size = new Size(70, 22);
            label1.TabIndex = 106;
            label1.Text = "Origen: ";
            // 
            // nudBastidoresCo
            // 
            nudBastidoresCo.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudBastidoresCo.Location = new Point(171, 200);
            nudBastidoresCo.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudBastidoresCo.Name = "nudBastidoresCo";
            nudBastidoresCo.Size = new Size(373, 32);
            nudBastidoresCo.TabIndex = 105;
            nudBastidoresCo.KeyPress += nudBastidoresCo_KeyPress;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbSiReina);
            groupBox2.Controls.Add(labelReina);
            groupBox2.Controls.Add(rbNoReina);
            groupBox2.Location = new Point(29, 341);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(329, 69);
            groupBox2.TabIndex = 177;
            groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(labelAlza);
            groupBox3.Controls.Add(rbSiAlza);
            groupBox3.Controls.Add(rbNoAlza);
            groupBox3.Location = new Point(389, 341);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(291, 69);
            groupBox3.TabIndex = 178;
            groupBox3.TabStop = false;
            // 
            // btnGuardarCo
            // 
            btnGuardarCo.BackColor = Color.FromArgb(166, 81, 73);
            btnGuardarCo.FlatAppearance.BorderSize = 0;
            btnGuardarCo.FlatStyle = FlatStyle.Flat;
            btnGuardarCo.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarCo.ForeColor = SystemColors.ControlLightLight;
            btnGuardarCo.Image = (Image)resources.GetObject("btnGuardarCo.Image");
            btnGuardarCo.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarCo.Location = new Point(549, 430);
            btnGuardarCo.Margin = new Padding(3, 4, 3, 4);
            btnGuardarCo.Name = "btnGuardarCo";
            btnGuardarCo.Size = new Size(131, 45);
            btnGuardarCo.TabIndex = 182;
            btnGuardarCo.Text = "Guardar";
            btnGuardarCo.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarCo.UseVisualStyleBackColor = false;
            btnGuardarCo.Click += btnGuardarCo_Click;
            // 
            // FormColmena
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(712, 507);
            Controls.Add(btnGuardarCo);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormColmena";
            Text = "ApiBee - Agregar colmena";
            FormClosing += FormColmena_FormClosing;
            Load += FormColmena_Load;
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBastidoresCo).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label labelAlza;
        private Label labelReina;
        private TextBox textBoxCapacidadC;
        private Label labelCapacidadC;
        private Label labelApiario;
        private Label labelCreacionC;
        private RadioButton rbSiReina;
        private RadioButton rbNoReina;
        private RadioButton rbNoAlza;
        private RadioButton rbSiAlza;
        private DateTimePicker dtpCreacionCo;
        private Panel panel1;
        private Label labelRegistrarP;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private NumericUpDown nudBastidoresCo;
        private Label labelEstado;
        private ComboBox cbxOrigenCo;
        private Label label1;
        private ComboBox cbxEstadoCo;
        private Button btnGuardarCo;
        private TextBox txtNombreApiario;
        private TextBox txtIdApiario;
        private Button btnBuscarApiario;
        private Button btnAgregarColmena;
    }
}