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
            cbxApiarioCo = new ComboBox();
            dtpCreacionCo = new DateTimePicker();
            panel1 = new Panel();
            labelRegistrarP = new Label();
            groupBox1 = new GroupBox();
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
            labelAlza.Location = new Point(11, 20);
            labelAlza.Name = "labelAlza";
            labelAlza.Size = new Size(39, 18);
            labelAlza.TabIndex = 89;
            labelAlza.Text = "Alza:";
            // 
            // labelReina
            // 
            labelReina.AccessibleDescription = "";
            labelReina.AutoSize = true;
            labelReina.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelReina.Location = new Point(5, 20);
            labelReina.Name = "labelReina";
            labelReina.Size = new Size(90, 18);
            labelReina.TabIndex = 87;
            labelReina.Text = "Abeja Reina:";
            // 
            // labelCapacidadC
            // 
            labelCapacidadC.AutoSize = true;
            labelCapacidadC.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCapacidadC.Location = new Point(65, 152);
            labelCapacidadC.Name = "labelCapacidadC";
            labelCapacidadC.Size = new Size(82, 18);
            labelCapacidadC.TabIndex = 80;
            labelCapacidadC.Text = "Bastidores:";
            // 
            // labelApiario
            // 
            labelApiario.AutoSize = true;
            labelApiario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelApiario.Location = new Point(89, 61);
            labelApiario.Name = "labelApiario";
            labelApiario.Size = new Size(58, 18);
            labelApiario.TabIndex = 79;
            labelApiario.Text = "Apiario:";
            // 
            // labelCreacionC
            // 
            labelCreacionC.AutoSize = true;
            labelCreacionC.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCreacionC.Location = new Point(17, 26);
            labelCreacionC.Name = "labelCreacionC";
            labelCreacionC.Size = new Size(130, 18);
            labelCreacionC.TabIndex = 78;
            labelCreacionC.Text = "Fecha de creación:";
            // 
            // rbSiReina
            // 
            rbSiReina.AutoSize = true;
            rbSiReina.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            rbSiReina.Location = new Point(114, 20);
            rbSiReina.Margin = new Padding(3, 2, 3, 2);
            rbSiReina.Name = "rbSiReina";
            rbSiReina.Size = new Size(36, 20);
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
            rbNoReina.Location = new Point(206, 20);
            rbNoReina.Margin = new Padding(3, 2, 3, 2);
            rbNoReina.Name = "rbNoReina";
            rbNoReina.Size = new Size(41, 20);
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
            rbNoAlza.Location = new Point(162, 20);
            rbNoAlza.Margin = new Padding(3, 2, 3, 2);
            rbNoAlza.Name = "rbNoAlza";
            rbNoAlza.Size = new Size(41, 20);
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
            rbSiAlza.Location = new Point(69, 20);
            rbSiAlza.Margin = new Padding(3, 2, 3, 2);
            rbSiAlza.Name = "rbSiAlza";
            rbSiAlza.Size = new Size(36, 20);
            rbSiAlza.TabIndex = 96;
            rbSiAlza.TabStop = true;
            rbSiAlza.Text = "Si";
            rbSiAlza.UseVisualStyleBackColor = true;
            rbSiAlza.CheckedChanged += rbSiAlza_CheckedChanged;
            // 
            // cbxApiarioCo
            // 
            cbxApiarioCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxApiarioCo.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cbxApiarioCo.FormattingEnabled = true;
            cbxApiarioCo.Location = new Point(150, 58);
            cbxApiarioCo.Margin = new Padding(3, 2, 3, 2);
            cbxApiarioCo.Name = "cbxApiarioCo";
            cbxApiarioCo.Size = new Size(326, 24);
            cbxApiarioCo.TabIndex = 103;
            // 
            // dtpCreacionCo
            // 
            dtpCreacionCo.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dtpCreacionCo.Location = new Point(150, 22);
            dtpCreacionCo.Margin = new Padding(3, 2, 3, 2);
            dtpCreacionCo.MaxDate = new DateTime(2024, 10, 23, 18, 46, 44, 0);
            dtpCreacionCo.Name = "dtpCreacionCo";
            dtpCreacionCo.Size = new Size(326, 27);
            dtpCreacionCo.TabIndex = 104;
            dtpCreacionCo.Value = new DateTime(2024, 10, 23, 0, 0, 0, 0);
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(559, 62);
            panel1.TabIndex = 175;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(559, 62);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "AGREGAR COLMENA";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbxEstadoCo);
            groupBox1.Controls.Add(labelEstado);
            groupBox1.Controls.Add(cbxOrigenCo);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(nudBastidoresCo);
            groupBox1.Controls.Add(labelCreacionC);
            groupBox1.Controls.Add(labelApiario);
            groupBox1.Controls.Add(dtpCreacionCo);
            groupBox1.Controls.Add(labelCapacidadC);
            groupBox1.Controls.Add(cbxApiarioCo);
            groupBox1.Location = new Point(25, 67);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(504, 183);
            groupBox1.TabIndex = 176;
            groupBox1.TabStop = false;
            // 
            // cbxEstadoCo
            // 
            cbxEstadoCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEstadoCo.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cbxEstadoCo.FormattingEnabled = true;
            cbxEstadoCo.Items.AddRange(new object[] { "Eliminada", "Viva" });
            cbxEstadoCo.Location = new Point(150, 120);
            cbxEstadoCo.Margin = new Padding(3, 2, 3, 2);
            cbxEstadoCo.Name = "cbxEstadoCo";
            cbxEstadoCo.Size = new Size(326, 24);
            cbxEstadoCo.TabIndex = 181;
            // 
            // labelEstado
            // 
            labelEstado.AutoSize = true;
            labelEstado.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelEstado.Location = new Point(90, 122);
            labelEstado.Name = "labelEstado";
            labelEstado.Size = new Size(57, 18);
            labelEstado.TabIndex = 180;
            labelEstado.Text = "Estado:";
            // 
            // cbxOrigenCo
            // 
            cbxOrigenCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrigenCo.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cbxOrigenCo.FormattingEnabled = true;
            cbxOrigenCo.Items.AddRange(new object[] { "Division", "Retiro", "Añadido" });
            cbxOrigenCo.Location = new Point(150, 89);
            cbxOrigenCo.Margin = new Padding(3, 2, 3, 2);
            cbxOrigenCo.Name = "cbxOrigenCo";
            cbxOrigenCo.Size = new Size(326, 24);
            cbxOrigenCo.TabIndex = 107;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(88, 92);
            label1.Name = "label1";
            label1.Size = new Size(59, 18);
            label1.TabIndex = 106;
            label1.Text = "Origen: ";
            // 
            // nudBastidoresCo
            // 
            nudBastidoresCo.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudBastidoresCo.Location = new Point(150, 150);
            nudBastidoresCo.Margin = new Padding(3, 2, 3, 2);
            nudBastidoresCo.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            nudBastidoresCo.Name = "nudBastidoresCo";
            nudBastidoresCo.Size = new Size(326, 27);
            nudBastidoresCo.TabIndex = 105;

            nudBastidoresCo.KeyPress += nudBastidoresCo_KeyPress;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbSiReina);
            groupBox2.Controls.Add(labelReina);
            groupBox2.Controls.Add(rbNoReina);
            groupBox2.Location = new Point(25, 256);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(260, 52);
            groupBox2.TabIndex = 177;
            groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(labelAlza);
            groupBox3.Controls.Add(rbSiAlza);
            groupBox3.Controls.Add(rbNoAlza);
            groupBox3.Location = new Point(290, 256);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(239, 52);
            groupBox3.TabIndex = 178;
            groupBox3.TabStop = false;
            // 
            // btnGuardarCo
            // 
            btnGuardarCo.BackColor = Color.FromArgb(175, 73, 73);
            btnGuardarCo.FlatAppearance.BorderSize = 0;
            btnGuardarCo.FlatStyle = FlatStyle.Flat;
            btnGuardarCo.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarCo.ForeColor = SystemColors.ControlLightLight;
            btnGuardarCo.Image = (Image)resources.GetObject("btnGuardarCo.Image");
            btnGuardarCo.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarCo.Location = new Point(414, 334);
            btnGuardarCo.Name = "btnGuardarCo";
            btnGuardarCo.Size = new Size(115, 34);
            btnGuardarCo.TabIndex = 182;
            btnGuardarCo.Text = "Guardar";
            btnGuardarCo.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarCo.UseVisualStyleBackColor = false;
            btnGuardarCo.Click += btnGuardarCo_Click;
            // 
            // FormColmena
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(559, 380);
            Controls.Add(btnGuardarCo);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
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
        private ComboBox cbxApiarioCo;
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
    }
}