namespace ApiBee
{
    partial class FormCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCliente));
            labelAlimentacion = new Label();
            txtRFC = new TextBox();
            txtApellidoCL = new TextBox();
            labelNombreCL = new Label();
            labelFechaCL = new Label();
            txtNombreCL = new TextBox();
            txtEmpresa = new TextBox();
            txtPuesto = new TextBox();
            txtTel = new TextBox();
            txtRSocial = new TextBox();
            txtCorrElec = new TextBox();
            labelCorreoElec = new Label();
            labelTelefono = new Label();
            labelRazónS = new Label();
            label5 = new Label();
            dtpIngresoCL = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            label7 = new Label();
            groupBoxCliente = new GroupBox();
            groupBoxDatosEmpresa = new GroupBox();
            groupBoxClienteContacto = new GroupBox();
            groupBoxFecha = new GroupBox();
            panel1 = new Panel();
            labelRegistrarP = new Label();
            btnGuardarCL = new Button();
            groupBoxCliente.SuspendLayout();
            groupBoxDatosEmpresa.SuspendLayout();
            groupBoxClienteContacto.SuspendLayout();
            groupBoxFecha.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // labelAlimentacion
            // 
            labelAlimentacion.AutoSize = true;
            labelAlimentacion.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            labelAlimentacion.Location = new Point(82, 147);
            labelAlimentacion.Name = "labelAlimentacion";
            labelAlimentacion.Size = new Size(0, 19);
            labelAlimentacion.TabIndex = 122;
            // 
            // txtRFC
            // 
            txtRFC.Location = new Point(149, 131);
            txtRFC.MaxLength = 13;
            txtRFC.Name = "txtRFC";
            txtRFC.Size = new Size(352, 27);
            txtRFC.TabIndex = 115;
            txtRFC.KeyPress += txtRFC_KeyPress;
            // 
            // txtApellidoCL
            // 
            txtApellidoCL.Location = new Point(148, 53);
            txtApellidoCL.MaxLength = 50;
            txtApellidoCL.Name = "txtApellidoCL";
            txtApellidoCL.Size = new Size(353, 27);
            txtApellidoCL.TabIndex = 109;
            // 
            // labelNombreCL
            // 
            labelNombreCL.AutoSize = true;
            labelNombreCL.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombreCL.Location = new Point(77, 21);
            labelNombreCL.Name = "labelNombreCL";
            labelNombreCL.Size = new Size(63, 18);
            labelNombreCL.TabIndex = 107;
            labelNombreCL.Text = "Nombre:";
            // 
            // labelFechaCL
            // 
            labelFechaCL.AutoSize = true;
            labelFechaCL.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelFechaCL.Location = new Point(17, 23);
            labelFechaCL.Name = "labelFechaCL";
            labelFechaCL.Size = new Size(123, 18);
            labelFechaCL.TabIndex = 106;
            labelFechaCL.Text = "Fecha de ingreso:";
            // 
            // txtNombreCL
            // 
            txtNombreCL.Location = new Point(148, 17);
            txtNombreCL.MaxLength = 50;
            txtNombreCL.Name = "txtNombreCL";
            txtNombreCL.Size = new Size(353, 27);
            txtNombreCL.TabIndex = 127;
            // 
            // txtEmpresa
            // 
            txtEmpresa.Location = new Point(149, 35);
            txtEmpresa.MaxLength = 100;
            txtEmpresa.Name = "txtEmpresa";
            txtEmpresa.Size = new Size(353, 27);
            txtEmpresa.TabIndex = 128;
            txtEmpresa.TextChanged += txtEmpresa_TextChanged;
            // 
            // txtPuesto
            // 
            txtPuesto.Location = new Point(149, 66);
            txtPuesto.MaxLength = 50;
            txtPuesto.Name = "txtPuesto";
            txtPuesto.Size = new Size(353, 27);
            txtPuesto.TabIndex = 129;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(153, 20);
            txtTel.MaxLength = 10;
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(353, 27);
            txtTel.TabIndex = 136;
            txtTel.KeyPress += txtTel_KeyPress;
            // 
            // txtRSocial
            // 
            txtRSocial.Location = new Point(149, 97);
            txtRSocial.MaxLength = 50;
            txtRSocial.Name = "txtRSocial";
            txtRSocial.Size = new Size(353, 27);
            txtRSocial.TabIndex = 135;
            // 
            // txtCorrElec
            // 
            txtCorrElec.Location = new Point(153, 58);
            txtCorrElec.MaxLength = 120;
            txtCorrElec.Name = "txtCorrElec";
            txtCorrElec.Size = new Size(353, 27);
            txtCorrElec.TabIndex = 134;
            // 
            // labelCorreoElec
            // 
            labelCorreoElec.AutoSize = true;
            labelCorreoElec.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCorreoElec.Location = new Point(8, 62);
            labelCorreoElec.Name = "labelCorreoElec";
            labelCorreoElec.Size = new Size(132, 18);
            labelCorreoElec.TabIndex = 133;
            labelCorreoElec.Text = "Correo electrónico:";
            // 
            // labelTelefono
            // 
            labelTelefono.AutoSize = true;
            labelTelefono.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelTelefono.Location = new Point(71, 25);
            labelTelefono.Name = "labelTelefono";
            labelTelefono.Size = new Size(69, 18);
            labelTelefono.TabIndex = 132;
            labelTelefono.Text = "Teléfono:";
            // 
            // labelRazónS
            // 
            labelRazónS.AutoSize = true;
            labelRazónS.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelRazónS.Location = new Point(47, 98);
            labelRazónS.Name = "labelRazónS";
            labelRazónS.Size = new Size(93, 18);
            labelRazónS.TabIndex = 131;
            labelRazónS.Text = "Razón social:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(83, 154);
            label5.Name = "label5";
            label5.Size = new Size(0, 16);
            label5.TabIndex = 130;
            // 
            // dtpIngresoCL
            // 
            dtpIngresoCL.Location = new Point(148, 20);
            dtpIngresoCL.Margin = new Padding(3, 2, 3, 2);
            dtpIngresoCL.MaxDate = new DateTime(2024, 10, 23, 11, 31, 55, 0);
            dtpIngresoCL.Name = "dtpIngresoCL";
            dtpIngresoCL.Size = new Size(353, 27);
            dtpIngresoCL.TabIndex = 126;
            dtpIngresoCL.Value = new DateTime(2024, 10, 23, 0, 0, 0, 0);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(75, 57);
            label3.Name = "label3";
            label3.Size = new Size(65, 18);
            label3.TabIndex = 138;
            label3.Text = "Apellido:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(82, 71);
            label2.Name = "label2";
            label2.Size = new Size(57, 18);
            label2.TabIndex = 139;
            label2.Text = "Puesto:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(99, 131);
            label4.Name = "label4";
            label4.Size = new Size(40, 18);
            label4.TabIndex = 140;
            label4.Text = "RFC:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(70, 44);
            label7.Name = "label7";
            label7.Size = new Size(73, 18);
            label7.TabIndex = 141;
            label7.Text = "Empresa: ";
            // 
            // groupBoxCliente
            // 
            groupBoxCliente.Controls.Add(label3);
            groupBoxCliente.Controls.Add(labelNombreCL);
            groupBoxCliente.Controls.Add(txtApellidoCL);
            groupBoxCliente.Controls.Add(txtNombreCL);
            groupBoxCliente.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxCliente.Location = new Point(33, 141);
            groupBoxCliente.Margin = new Padding(3, 2, 3, 2);
            groupBoxCliente.Name = "groupBoxCliente";
            groupBoxCliente.Padding = new Padding(3, 2, 3, 2);
            groupBoxCliente.Size = new Size(514, 84);
            groupBoxCliente.TabIndex = 142;
            groupBoxCliente.TabStop = false;
            groupBoxCliente.Text = "Cliente";
            // 
            // groupBoxDatosEmpresa
            // 
            groupBoxDatosEmpresa.Controls.Add(label7);
            groupBoxDatosEmpresa.Controls.Add(txtRFC);
            groupBoxDatosEmpresa.Controls.Add(label4);
            groupBoxDatosEmpresa.Controls.Add(labelAlimentacion);
            groupBoxDatosEmpresa.Controls.Add(label2);
            groupBoxDatosEmpresa.Controls.Add(txtEmpresa);
            groupBoxDatosEmpresa.Controls.Add(txtPuesto);
            groupBoxDatosEmpresa.Controls.Add(label5);
            groupBoxDatosEmpresa.Controls.Add(txtRSocial);
            groupBoxDatosEmpresa.Controls.Add(labelRazónS);
            groupBoxDatosEmpresa.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxDatosEmpresa.Location = new Point(32, 230);
            groupBoxDatosEmpresa.Margin = new Padding(3, 2, 3, 2);
            groupBoxDatosEmpresa.Name = "groupBoxDatosEmpresa";
            groupBoxDatosEmpresa.Padding = new Padding(3, 2, 3, 2);
            groupBoxDatosEmpresa.Size = new Size(514, 177);
            groupBoxDatosEmpresa.TabIndex = 143;
            groupBoxDatosEmpresa.TabStop = false;
            groupBoxDatosEmpresa.Text = "Datos de la empresa";
            // 
            // groupBoxClienteContacto
            // 
            groupBoxClienteContacto.Controls.Add(txtCorrElec);
            groupBoxClienteContacto.Controls.Add(labelTelefono);
            groupBoxClienteContacto.Controls.Add(txtTel);
            groupBoxClienteContacto.Controls.Add(labelCorreoElec);
            groupBoxClienteContacto.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxClienteContacto.Location = new Point(33, 411);
            groupBoxClienteContacto.Margin = new Padding(3, 2, 3, 2);
            groupBoxClienteContacto.Name = "groupBoxClienteContacto";
            groupBoxClienteContacto.Padding = new Padding(3, 2, 3, 2);
            groupBoxClienteContacto.Size = new Size(514, 97);
            groupBoxClienteContacto.TabIndex = 144;
            groupBoxClienteContacto.TabStop = false;
            groupBoxClienteContacto.Text = "Información de contacto";
            // 
            // groupBoxFecha
            // 
            groupBoxFecha.Controls.Add(dtpIngresoCL);
            groupBoxFecha.Controls.Add(labelFechaCL);
            groupBoxFecha.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxFecha.Location = new Point(33, 80);
            groupBoxFecha.Margin = new Padding(3, 2, 3, 2);
            groupBoxFecha.Name = "groupBoxFecha";
            groupBoxFecha.Padding = new Padding(3, 2, 3, 2);
            groupBoxFecha.Size = new Size(513, 57);
            groupBoxFecha.TabIndex = 145;
            groupBoxFecha.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(578, 62);
            panel1.TabIndex = 175;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(578, 62);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "REGISTRAR CLIENTE";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGuardarCL
            // 
            btnGuardarCL.BackColor = Color.FromArgb(175, 73, 73);
            btnGuardarCL.FlatAppearance.BorderSize = 0;
            btnGuardarCL.FlatStyle = FlatStyle.Flat;
            btnGuardarCL.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarCL.ForeColor = SystemColors.ControlLightLight;
            btnGuardarCL.Image = (Image)resources.GetObject("btnGuardarCL.Image");
            btnGuardarCL.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarCL.Location = new Point(431, 526);
            btnGuardarCL.Name = "btnGuardarCL";
            btnGuardarCL.Size = new Size(115, 34);
            btnGuardarCL.TabIndex = 187;
            btnGuardarCL.Text = "Guardar";
            btnGuardarCL.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarCL.UseVisualStyleBackColor = false;
            btnGuardarCL.Click += btnGuardarCL_Click;
            // 
            // FormCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(578, 572);
            Controls.Add(btnGuardarCL);
            Controls.Add(panel1);
            Controls.Add(groupBoxFecha);
            Controls.Add(groupBoxClienteContacto);
            Controls.Add(groupBoxDatosEmpresa);
            Controls.Add(groupBoxCliente);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApiBee - Registrar cliente";
            FormClosing += FormCliente_FormClosing;
            Load += FormCliente_Load;
            groupBoxCliente.ResumeLayout(false);
            groupBoxCliente.PerformLayout();
            groupBoxDatosEmpresa.ResumeLayout(false);
            groupBoxDatosEmpresa.PerformLayout();
            groupBoxClienteContacto.ResumeLayout(false);
            groupBoxClienteContacto.PerformLayout();
            groupBoxFecha.ResumeLayout(false);
            groupBoxFecha.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ComboBox comboBoxApiario;
        private DateTimePicker dateTimePickerRevision;
        private DateTimePicker dateTimePickerAlimentacion;
        private Label labelAlimentacion;
        private RadioButton radioButtonNoA;
        private RadioButton radioButtonSiA;
        private RadioButton radioButtonNoR;
        private RadioButton radioButtonSiR;
        private TextBox txtRFC;
        private Label labelEstado;
        private Label labelAlza;
        private Label labelReina;
        private TextBox txtApellidoCL;
        private Label labelCapacidad;
        private Label labelNombreCL;
        private Label labelFechaCL;
        private TextBox txtNombreCL;
        private TextBox txtEmpresa;
        private TextBox txtPuesto;
        private TextBox txtTel;
        private TextBox txtRSocial;
        private TextBox txtCorrElec;
        private Label labelCorreoElec;
        private Label labelTelefono;
        private Label labelRazónS;
        private Label label5;
        private DateTimePicker dtpIngresoCL;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label label7;
        private GroupBox groupBoxCliente;
        private GroupBox groupBoxDatosEmpresa;
        private GroupBox groupBoxClienteContacto;
        private GroupBox groupBoxFecha;
        private Panel panel1;
        private Label labelRegistrarP;
        private Button btnGuardarCL;
    }
}