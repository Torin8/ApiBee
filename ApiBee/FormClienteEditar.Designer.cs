namespace ApiBee
{
    partial class FormClienteEditar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormClienteEditar));
            panel1 = new Panel();
            labelRegistrarP = new Label();
            btnGuardarCL = new Button();
            groupBoxFecha = new GroupBox();
            dtpIngresoCL = new DateTimePicker();
            labelFechaCL = new Label();
            groupBoxClienteContacto = new GroupBox();
            txtCorrElec = new TextBox();
            labelTelefono = new Label();
            txtTel = new TextBox();
            labelCorreoElec = new Label();
            groupBoxDatosEmpresa = new GroupBox();
            label7 = new Label();
            txtRFC = new TextBox();
            label4 = new Label();
            labelAlimentacion = new Label();
            label2 = new Label();
            txtEmpresa = new TextBox();
            txtPuesto = new TextBox();
            label5 = new Label();
            txtRSocial = new TextBox();
            labelRazónS = new Label();
            groupBoxCliente = new GroupBox();
            label3 = new Label();
            labelNombreCL = new Label();
            txtApellidoCL = new TextBox();
            txtNombreCL = new TextBox();
            panel1.SuspendLayout();
            groupBoxFecha.SuspendLayout();
            groupBoxClienteContacto.SuspendLayout();
            groupBoxDatosEmpresa.SuspendLayout();
            groupBoxCliente.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(166, 81, 73);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(578, 62);
            panel1.TabIndex = 176;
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
            labelRegistrarP.Text = "EDITAR CLIENTE";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGuardarCL
            // 
            btnGuardarCL.BackColor = Color.FromArgb(166, 81, 73);
            btnGuardarCL.FlatAppearance.BorderSize = 0;
            btnGuardarCL.FlatStyle = FlatStyle.Flat;
            btnGuardarCL.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarCL.ForeColor = SystemColors.ControlLightLight;
            btnGuardarCL.Image = (Image)resources.GetObject("btnGuardarCL.Image");
            btnGuardarCL.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarCL.Location = new Point(431, 526);
            btnGuardarCL.Name = "btnGuardarCL";
            btnGuardarCL.Size = new Size(115, 34);
            btnGuardarCL.TabIndex = 192;
            btnGuardarCL.Text = "Guardar";
            btnGuardarCL.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarCL.UseVisualStyleBackColor = false;
            btnGuardarCL.Click += btnGuardarCL_Click;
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
            groupBoxFecha.TabIndex = 191;
            groupBoxFecha.TabStop = false;
            // 
            // dtpIngresoCL
            // 
            dtpIngresoCL.Enabled = false;
            dtpIngresoCL.Location = new Point(148, 20);
            dtpIngresoCL.Margin = new Padding(3, 2, 3, 2);
            dtpIngresoCL.Name = "dtpIngresoCL";
            dtpIngresoCL.Size = new Size(353, 27);
            dtpIngresoCL.TabIndex = 126;
            // 
            // labelFechaCL
            // 
            labelFechaCL.AutoSize = true;
            labelFechaCL.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelFechaCL.Location = new Point(22, 24);
            labelFechaCL.Name = "labelFechaCL";
            labelFechaCL.Size = new Size(123, 18);
            labelFechaCL.TabIndex = 106;
            labelFechaCL.Text = "Fecha de ingreso:";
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
            groupBoxClienteContacto.TabIndex = 190;
            groupBoxClienteContacto.TabStop = false;
            groupBoxClienteContacto.Text = "Información de contacto";
            // 
            // txtCorrElec
            // 
            txtCorrElec.Location = new Point(151, 58);
            txtCorrElec.MaxLength = 120;
            txtCorrElec.Name = "txtCorrElec";
            txtCorrElec.Size = new Size(353, 27);
            txtCorrElec.TabIndex = 134;
            // 
            // labelTelefono
            // 
            labelTelefono.AutoSize = true;
            labelTelefono.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelTelefono.Location = new Point(76, 26);
            labelTelefono.Name = "labelTelefono";
            labelTelefono.Size = new Size(69, 18);
            labelTelefono.TabIndex = 132;
            labelTelefono.Text = "Teléfono:";
            // 
            // txtTel
            // 
            txtTel.Location = new Point(151, 20);
            txtTel.MaxLength = 10;
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(353, 27);
            txtTel.TabIndex = 136;
            txtTel.KeyPress += txtTel_KeyPress;
            // 
            // labelCorreoElec
            // 
            labelCorreoElec.AutoSize = true;
            labelCorreoElec.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCorreoElec.Location = new Point(13, 63);
            labelCorreoElec.Name = "labelCorreoElec";
            labelCorreoElec.Size = new Size(132, 18);
            labelCorreoElec.TabIndex = 133;
            labelCorreoElec.Text = "Correo electrónico:";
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
            groupBoxDatosEmpresa.TabIndex = 189;
            groupBoxDatosEmpresa.TabStop = false;
            groupBoxDatosEmpresa.Text = "Datos de la empresa";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(72, 27);
            label7.Name = "label7";
            label7.Size = new Size(73, 18);
            label7.TabIndex = 141;
            label7.Text = "Empresa: ";
            // 
            // txtRFC
            // 
            txtRFC.Enabled = false;
            txtRFC.Location = new Point(150, 91);
            txtRFC.MaxLength = 13;
            txtRFC.Name = "txtRFC";
            txtRFC.Size = new Size(352, 27);
            txtRFC.TabIndex = 115;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(105, 96);
            label4.Name = "label4";
            label4.Size = new Size(40, 18);
            label4.TabIndex = 140;
            label4.Text = "RFC:";
            // 
            // labelAlimentacion
            // 
            labelAlimentacion.AutoSize = true;
            labelAlimentacion.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            labelAlimentacion.Location = new Point(83, 133);
            labelAlimentacion.Name = "labelAlimentacion";
            labelAlimentacion.Size = new Size(0, 19);
            labelAlimentacion.TabIndex = 122;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(88, 59);
            label2.Name = "label2";
            label2.Size = new Size(57, 18);
            label2.TabIndex = 139;
            label2.Text = "Puesto:";
            // 
            // txtEmpresa
            // 
            txtEmpresa.Location = new Point(150, 22);
            txtEmpresa.MaxLength = 100;
            txtEmpresa.Name = "txtEmpresa";
            txtEmpresa.Size = new Size(353, 27);
            txtEmpresa.TabIndex = 128;
            // 
            // txtPuesto
            // 
            txtPuesto.Location = new Point(150, 53);
            txtPuesto.MaxLength = 50;
            txtPuesto.Name = "txtPuesto";
            txtPuesto.Size = new Size(353, 27);
            txtPuesto.TabIndex = 129;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(83, 153);
            label5.Name = "label5";
            label5.Size = new Size(0, 16);
            label5.TabIndex = 130;
            // 
            // txtRSocial
            // 
            txtRSocial.Location = new Point(149, 126);
            txtRSocial.MaxLength = 50;
            txtRSocial.Name = "txtRSocial";
            txtRSocial.Size = new Size(353, 27);
            txtRSocial.TabIndex = 135;
            // 
            // labelRazónS
            // 
            labelRazónS.AutoSize = true;
            labelRazónS.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelRazónS.Location = new Point(52, 131);
            labelRazónS.Name = "labelRazónS";
            labelRazónS.Size = new Size(93, 18);
            labelRazónS.TabIndex = 131;
            labelRazónS.Text = "Razón social:";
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
            groupBoxCliente.TabIndex = 188;
            groupBoxCliente.TabStop = false;
            groupBoxCliente.Text = "Cliente";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(80, 58);
            label3.Name = "label3";
            label3.Size = new Size(65, 18);
            label3.TabIndex = 138;
            label3.Text = "Apellido:";
            // 
            // labelNombreCL
            // 
            labelNombreCL.AutoSize = true;
            labelNombreCL.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombreCL.Location = new Point(82, 22);
            labelNombreCL.Name = "labelNombreCL";
            labelNombreCL.Size = new Size(63, 18);
            labelNombreCL.TabIndex = 107;
            labelNombreCL.Text = "Nombre:";
            // 
            // txtApellidoCL
            // 
            txtApellidoCL.Location = new Point(148, 53);
            txtApellidoCL.MaxLength = 50;
            txtApellidoCL.Name = "txtApellidoCL";
            txtApellidoCL.Size = new Size(353, 27);
            txtApellidoCL.TabIndex = 109;
            // 
            // txtNombreCL
            // 
            txtNombreCL.Location = new Point(148, 17);
            txtNombreCL.MaxLength = 50;
            txtNombreCL.Name = "txtNombreCL";
            txtNombreCL.Size = new Size(353, 27);
            txtNombreCL.TabIndex = 127;
            // 
            // FormClienteEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(578, 572);
            Controls.Add(btnGuardarCL);
            Controls.Add(groupBoxFecha);
            Controls.Add(groupBoxClienteContacto);
            Controls.Add(groupBoxDatosEmpresa);
            Controls.Add(groupBoxCliente);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormClienteEditar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApiBee - Editar cliente";
            FormClosing += FormClienteEditar_FormClosing;
            FormClosed += FormClienteEditar_FormClosed;
            Load += FormClienteEditar_Load;
            panel1.ResumeLayout(false);
            groupBoxFecha.ResumeLayout(false);
            groupBoxFecha.PerformLayout();
            groupBoxClienteContacto.ResumeLayout(false);
            groupBoxClienteContacto.PerformLayout();
            groupBoxDatosEmpresa.ResumeLayout(false);
            groupBoxDatosEmpresa.PerformLayout();
            groupBoxCliente.ResumeLayout(false);
            groupBoxCliente.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label labelRegistrarP;
        private Button btnGuardarCL;
        private GroupBox groupBoxFecha;
        private DateTimePicker dtpIngresoCL;
        private Label labelFechaCL;
        private GroupBox groupBoxClienteContacto;
        private TextBox txtCorrElec;
        private Label labelTelefono;
        private TextBox txtTel;
        private Label labelCorreoElec;
        private GroupBox groupBoxDatosEmpresa;
        private Label label7;
        private TextBox txtRFC;
        private Label label4;
        private Label labelAlimentacion;
        private Label label2;
        private TextBox txtEmpresa;
        private TextBox txtPuesto;
        private Label label5;
        private TextBox txtRSocial;
        private Label labelRazónS;
        private GroupBox groupBoxCliente;
        private Label label3;
        private Label labelNombreCL;
        private TextBox txtApellidoCL;
        private TextBox txtNombreCL;
    }
}