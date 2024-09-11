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
            buttonGuardarCliente = new Button();
            groupBoxFecha = new GroupBox();
            dateTimePickerIngresoCL = new DateTimePicker();
            labelFechaCL = new Label();
            groupBoxClienteContacto = new GroupBox();
            textBoxCorreoCliente = new TextBox();
            labelTelefono = new Label();
            textBoxTel = new TextBox();
            labelCorreoElec = new Label();
            groupBoxDatosEmpresa = new GroupBox();
            label7 = new Label();
            textBoxPuesto = new TextBox();
            label4 = new Label();
            labelAlimentacion = new Label();
            label2 = new Label();
            textBoxEmpresa = new TextBox();
            textBoxRFC = new TextBox();
            label5 = new Label();
            textBoxRSocial = new TextBox();
            labelRazónS = new Label();
            groupBoxCliente = new GroupBox();
            label3 = new Label();
            labelNombreCL = new Label();
            textBoxApellidoCL = new TextBox();
            textBoxNombreCL = new TextBox();
            panel1.SuspendLayout();
            groupBoxFecha.SuspendLayout();
            groupBoxClienteContacto.SuspendLayout();
            groupBoxDatosEmpresa.SuspendLayout();
            groupBoxCliente.SuspendLayout();
            SuspendLayout();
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
            // buttonGuardarCliente
            // 
            buttonGuardarCliente.BackColor = Color.FromArgb(175, 73, 73);
            buttonGuardarCliente.FlatAppearance.BorderSize = 0;
            buttonGuardarCliente.FlatStyle = FlatStyle.Flat;
            buttonGuardarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonGuardarCliente.ForeColor = SystemColors.ControlLightLight;
            buttonGuardarCliente.Image = (Image)resources.GetObject("buttonGuardarCliente.Image");
            buttonGuardarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            buttonGuardarCliente.Location = new Point(431, 526);
            buttonGuardarCliente.Name = "buttonGuardarCliente";
            buttonGuardarCliente.Size = new Size(115, 34);
            buttonGuardarCliente.TabIndex = 192;
            buttonGuardarCliente.Text = "Guardar";
            buttonGuardarCliente.TextAlign = ContentAlignment.MiddleRight;
            buttonGuardarCliente.UseVisualStyleBackColor = false;
            // 
            // groupBoxFecha
            // 
            groupBoxFecha.Controls.Add(dateTimePickerIngresoCL);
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
            // dateTimePickerIngresoCL
            // 
            dateTimePickerIngresoCL.Enabled = false;
            dateTimePickerIngresoCL.Location = new Point(148, 20);
            dateTimePickerIngresoCL.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerIngresoCL.Name = "dateTimePickerIngresoCL";
            dateTimePickerIngresoCL.Size = new Size(353, 27);
            dateTimePickerIngresoCL.TabIndex = 126;
            // 
            // labelFechaCL
            // 
            labelFechaCL.AutoSize = true;
            labelFechaCL.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelFechaCL.Location = new Point(17, 22);
            labelFechaCL.Name = "labelFechaCL";
            labelFechaCL.Size = new Size(123, 18);
            labelFechaCL.TabIndex = 106;
            labelFechaCL.Text = "Fecha de ingreso:";
            // 
            // groupBoxClienteContacto
            // 
            groupBoxClienteContacto.Controls.Add(textBoxCorreoCliente);
            groupBoxClienteContacto.Controls.Add(labelTelefono);
            groupBoxClienteContacto.Controls.Add(textBoxTel);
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
            // textBoxCorreoCliente
            // 
            textBoxCorreoCliente.Location = new Point(153, 58);
            textBoxCorreoCliente.Name = "textBoxCorreoCliente";
            textBoxCorreoCliente.Size = new Size(353, 27);
            textBoxCorreoCliente.TabIndex = 134;
            // 
            // labelTelefono
            // 
            labelTelefono.AutoSize = true;
            labelTelefono.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelTelefono.Location = new Point(71, 24);
            labelTelefono.Name = "labelTelefono";
            labelTelefono.Size = new Size(69, 18);
            labelTelefono.TabIndex = 132;
            labelTelefono.Text = "Teléfono:";
            // 
            // textBoxTel
            // 
            textBoxTel.Location = new Point(153, 20);
            textBoxTel.Name = "textBoxTel";
            textBoxTel.Size = new Size(353, 27);
            textBoxTel.TabIndex = 136;
            // 
            // labelCorreoElec
            // 
            labelCorreoElec.AutoSize = true;
            labelCorreoElec.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCorreoElec.Location = new Point(8, 61);
            labelCorreoElec.Name = "labelCorreoElec";
            labelCorreoElec.Size = new Size(132, 18);
            labelCorreoElec.TabIndex = 133;
            labelCorreoElec.Text = "Correo electrónico:";
            // 
            // groupBoxDatosEmpresa
            // 
            groupBoxDatosEmpresa.Controls.Add(label7);
            groupBoxDatosEmpresa.Controls.Add(textBoxPuesto);
            groupBoxDatosEmpresa.Controls.Add(label4);
            groupBoxDatosEmpresa.Controls.Add(labelAlimentacion);
            groupBoxDatosEmpresa.Controls.Add(label2);
            groupBoxDatosEmpresa.Controls.Add(textBoxEmpresa);
            groupBoxDatosEmpresa.Controls.Add(textBoxRFC);
            groupBoxDatosEmpresa.Controls.Add(label5);
            groupBoxDatosEmpresa.Controls.Add(textBoxRSocial);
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
            label7.Location = new Point(67, 25);
            label7.Name = "label7";
            label7.Size = new Size(73, 18);
            label7.TabIndex = 141;
            label7.Text = "Empresa: ";
            // 
            // textBoxPuesto
            // 
            textBoxPuesto.Enabled = false;
            textBoxPuesto.Location = new Point(150, 91);
            textBoxPuesto.Name = "textBoxPuesto";
            textBoxPuesto.Size = new Size(352, 27);
            textBoxPuesto.TabIndex = 115;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(100, 94);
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
            label2.Location = new Point(83, 57);
            label2.Name = "label2";
            label2.Size = new Size(57, 18);
            label2.TabIndex = 139;
            label2.Text = "Puesto:";
            // 
            // textBoxEmpresa
            // 
            textBoxEmpresa.Location = new Point(150, 22);
            textBoxEmpresa.Name = "textBoxEmpresa";
            textBoxEmpresa.Size = new Size(353, 27);
            textBoxEmpresa.TabIndex = 128;
            // 
            // textBoxRFC
            // 
            textBoxRFC.Location = new Point(150, 53);
            textBoxRFC.Name = "textBoxRFC";
            textBoxRFC.Size = new Size(353, 27);
            textBoxRFC.TabIndex = 129;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(83, 153);
            label5.Name = "label5";
            label5.Size = new Size(0, 16);
            label5.TabIndex = 130;
            // 
            // textBoxRSocial
            // 
            textBoxRSocial.Location = new Point(149, 126);
            textBoxRSocial.Name = "textBoxRSocial";
            textBoxRSocial.Size = new Size(353, 27);
            textBoxRSocial.TabIndex = 135;
            // 
            // labelRazónS
            // 
            labelRazónS.AutoSize = true;
            labelRazónS.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelRazónS.Location = new Point(47, 129);
            labelRazónS.Name = "labelRazónS";
            labelRazónS.Size = new Size(93, 18);
            labelRazónS.TabIndex = 131;
            labelRazónS.Text = "Razón social:";
            // 
            // groupBoxCliente
            // 
            groupBoxCliente.Controls.Add(label3);
            groupBoxCliente.Controls.Add(labelNombreCL);
            groupBoxCliente.Controls.Add(textBoxApellidoCL);
            groupBoxCliente.Controls.Add(textBoxNombreCL);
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
            label3.Location = new Point(75, 56);
            label3.Name = "label3";
            label3.Size = new Size(65, 18);
            label3.TabIndex = 138;
            label3.Text = "Apellido:";
            // 
            // labelNombreCL
            // 
            labelNombreCL.AutoSize = true;
            labelNombreCL.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombreCL.Location = new Point(77, 20);
            labelNombreCL.Name = "labelNombreCL";
            labelNombreCL.Size = new Size(63, 18);
            labelNombreCL.TabIndex = 107;
            labelNombreCL.Text = "Nombre:";
            // 
            // textBoxApellidoCL
            // 
            textBoxApellidoCL.Enabled = false;
            textBoxApellidoCL.Location = new Point(148, 53);
            textBoxApellidoCL.Name = "textBoxApellidoCL";
            textBoxApellidoCL.Size = new Size(353, 27);
            textBoxApellidoCL.TabIndex = 109;
            // 
            // textBoxNombreCL
            // 
            textBoxNombreCL.Enabled = false;
            textBoxNombreCL.Location = new Point(148, 17);
            textBoxNombreCL.Name = "textBoxNombreCL";
            textBoxNombreCL.Size = new Size(353, 27);
            textBoxNombreCL.TabIndex = 127;
            // 
            // FormClienteEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(578, 572);
            Controls.Add(buttonGuardarCliente);
            Controls.Add(groupBoxFecha);
            Controls.Add(groupBoxClienteContacto);
            Controls.Add(groupBoxDatosEmpresa);
            Controls.Add(groupBoxCliente);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormClienteEditar";
            Text = "ApiBee - Editar cliente";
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
        private Button buttonGuardarCliente;
        private GroupBox groupBoxFecha;
        private DateTimePicker dateTimePickerIngresoCL;
        private Label labelFechaCL;
        private GroupBox groupBoxClienteContacto;
        private TextBox textBoxCorreoCliente;
        private Label labelTelefono;
        private TextBox textBoxTel;
        private Label labelCorreoElec;
        private GroupBox groupBoxDatosEmpresa;
        private Label label7;
        private TextBox textBoxPuesto;
        private Label label4;
        private Label labelAlimentacion;
        private Label label2;
        private TextBox textBoxEmpresa;
        private TextBox textBoxRFC;
        private Label label5;
        private TextBox textBoxRSocial;
        private Label labelRazónS;
        private GroupBox groupBoxCliente;
        private Label label3;
        private Label labelNombreCL;
        private TextBox textBoxApellidoCL;
        private TextBox textBoxNombreCL;
    }
}