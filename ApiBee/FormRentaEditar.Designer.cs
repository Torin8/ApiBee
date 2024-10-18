namespace ApiBee
{
    partial class FormRentaEditar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRentaEditar));
            panel1 = new Panel();
            labelRegistrarP = new Label();
            btnGuardarRe = new Button();
            groupBoxFechasRenta = new GroupBox();
            dtpSalidaRe = new DateTimePicker();
            label12 = new Label();
            label11 = new Label();
            dtpEntradaRe = new DateTimePicker();
            groupBoxGeneralRenta = new GroupBox();
            chkFacturaRe = new CheckBox();
            chkCobradoRe = new CheckBox();
            nudMontoRe = new NumericUpDown();
            labelCliente = new Label();
            labelLugar = new Label();
            cbxClienteRe = new ComboBox();
            txtLugarRe = new TextBox();
            txtCultivoRe = new TextBox();
            labelCultivo = new Label();
            labelMonto = new Label();
            panel1.SuspendLayout();
            groupBoxFechasRenta.SuspendLayout();
            groupBoxGeneralRenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMontoRe).BeginInit();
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
            panel1.Size = new Size(548, 62);
            panel1.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(548, 62);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "EDITAR RENTA";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGuardarRe
            // 
            btnGuardarRe.BackColor = Color.FromArgb(175, 73, 73);
            btnGuardarRe.FlatAppearance.BorderSize = 0;
            btnGuardarRe.FlatStyle = FlatStyle.Flat;
            btnGuardarRe.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarRe.ForeColor = SystemColors.ControlLightLight;
            btnGuardarRe.Image = (Image)resources.GetObject("btnGuardarRe.Image");
            btnGuardarRe.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarRe.Location = new Point(400, 460);
            btnGuardarRe.Name = "btnGuardarRe";
            btnGuardarRe.Size = new Size(115, 37);
            btnGuardarRe.TabIndex = 186;
            btnGuardarRe.Text = "Guardar";
            btnGuardarRe.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarRe.UseVisualStyleBackColor = false;
            btnGuardarRe.Click += btnGuardarRe_Click;
            // 
            // groupBoxFechasRenta
            // 
            groupBoxFechasRenta.Controls.Add(dtpSalidaRe);
            groupBoxFechasRenta.Controls.Add(label12);
            groupBoxFechasRenta.Controls.Add(label11);
            groupBoxFechasRenta.Controls.Add(dtpEntradaRe);
            groupBoxFechasRenta.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxFechasRenta.Location = new Point(38, 335);
            groupBoxFechasRenta.Margin = new Padding(3, 2, 3, 2);
            groupBoxFechasRenta.Name = "groupBoxFechasRenta";
            groupBoxFechasRenta.Padding = new Padding(3, 2, 3, 2);
            groupBoxFechasRenta.Size = new Size(477, 94);
            groupBoxFechasRenta.TabIndex = 185;
            groupBoxFechasRenta.TabStop = false;
            groupBoxFechasRenta.Text = "Fechas";
            // 
            // dtpSalidaRe
            // 
            dtpSalidaRe.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dtpSalidaRe.Location = new Point(128, 56);
            dtpSalidaRe.Margin = new Padding(3, 2, 3, 2);
            dtpSalidaRe.Name = "dtpSalidaRe";
            dtpSalidaRe.Size = new Size(322, 27);
            dtpSalidaRe.TabIndex = 115;
            dtpSalidaRe.Value = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label12.Location = new Point(61, 28);
            label12.Name = "label12";
            label12.Size = new Size(63, 18);
            label12.TabIndex = 112;
            label12.Text = "Entrada:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(71, 62);
            label11.Name = "label11";
            label11.Size = new Size(53, 18);
            label11.TabIndex = 113;
            label11.Text = "Salida:";
            // 
            // dtpEntradaRe
            // 
            dtpEntradaRe.Enabled = false;
            dtpEntradaRe.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dtpEntradaRe.Location = new Point(128, 22);
            dtpEntradaRe.Margin = new Padding(3, 2, 3, 2);
            dtpEntradaRe.Name = "dtpEntradaRe";
            dtpEntradaRe.Size = new Size(322, 27);
            dtpEntradaRe.TabIndex = 114;
            dtpEntradaRe.Value = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            // 
            // groupBoxGeneralRenta
            // 
            groupBoxGeneralRenta.Controls.Add(chkFacturaRe);
            groupBoxGeneralRenta.Controls.Add(chkCobradoRe);
            groupBoxGeneralRenta.Controls.Add(nudMontoRe);
            groupBoxGeneralRenta.Controls.Add(labelCliente);
            groupBoxGeneralRenta.Controls.Add(labelLugar);
            groupBoxGeneralRenta.Controls.Add(cbxClienteRe);
            groupBoxGeneralRenta.Controls.Add(txtLugarRe);
            groupBoxGeneralRenta.Controls.Add(txtCultivoRe);
            groupBoxGeneralRenta.Controls.Add(labelCultivo);
            groupBoxGeneralRenta.Controls.Add(labelMonto);
            groupBoxGeneralRenta.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxGeneralRenta.Location = new Point(38, 74);
            groupBoxGeneralRenta.Margin = new Padding(3, 2, 3, 2);
            groupBoxGeneralRenta.Name = "groupBoxGeneralRenta";
            groupBoxGeneralRenta.Padding = new Padding(3, 2, 3, 2);
            groupBoxGeneralRenta.Size = new Size(477, 241);
            groupBoxGeneralRenta.TabIndex = 184;
            groupBoxGeneralRenta.TabStop = false;
            groupBoxGeneralRenta.Text = "Información general";
            // 
            // chkFacturaRe
            // 
            chkFacturaRe.AutoSize = true;
            chkFacturaRe.Enabled = false;
            chkFacturaRe.Location = new Point(359, 202);
            chkFacturaRe.Name = "chkFacturaRe";
            chkFacturaRe.Size = new Size(91, 22);
            chkFacturaRe.TabIndex = 116;
            chkFacturaRe.Text = "FACTURA";
            chkFacturaRe.UseVisualStyleBackColor = true;
            // 
            // chkCobradoRe
            // 
            chkCobradoRe.AutoSize = true;
            chkCobradoRe.Location = new Point(149, 202);
            chkCobradoRe.Name = "chkCobradoRe";
            chkCobradoRe.Size = new Size(95, 22);
            chkCobradoRe.TabIndex = 115;
            chkCobradoRe.Text = "COBRADO";
            chkCobradoRe.UseVisualStyleBackColor = true;
            // 
            // nudMontoRe
            // 
            nudMontoRe.Location = new Point(147, 150);
            nudMontoRe.Margin = new Padding(3, 2, 3, 2);
            nudMontoRe.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            nudMontoRe.Name = "nudMontoRe";
            nudMontoRe.Size = new Size(303, 29);
            nudMontoRe.TabIndex = 113;
            // 
            // labelCliente
            // 
            labelCliente.AutoSize = true;
            labelCliente.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCliente.Location = new Point(85, 27);
            labelCliente.Name = "labelCliente";
            labelCliente.Size = new Size(59, 18);
            labelCliente.TabIndex = 81;
            labelCliente.Text = "Cliente:";
            // 
            // labelLugar
            // 
            labelLugar.AutoSize = true;
            labelLugar.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelLugar.Location = new Point(95, 72);
            labelLugar.Name = "labelLugar";
            labelLugar.Size = new Size(49, 18);
            labelLugar.TabIndex = 82;
            labelLugar.Text = "Lugar:";
            // 
            // cbxClienteRe
            // 
            cbxClienteRe.Enabled = false;
            cbxClienteRe.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cbxClienteRe.FormattingEnabled = true;
            cbxClienteRe.Location = new Point(147, 23);
            cbxClienteRe.Margin = new Padding(3, 2, 3, 2);
            cbxClienteRe.Name = "cbxClienteRe";
            cbxClienteRe.Size = new Size(303, 24);
            cbxClienteRe.TabIndex = 112;
            // 
            // txtLugarRe
            // 
            txtLugarRe.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtLugarRe.Location = new Point(147, 66);
            txtLugarRe.MaxLength = 50;
            txtLugarRe.Name = "txtLugarRe";
            txtLugarRe.Size = new Size(303, 27);
            txtLugarRe.TabIndex = 85;
            // 
            // txtCultivoRe
            // 
            txtCultivoRe.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtCultivoRe.Location = new Point(147, 105);
            txtCultivoRe.MaxLength = 20;
            txtCultivoRe.Name = "txtCultivoRe";
            txtCultivoRe.Size = new Size(304, 27);
            txtCultivoRe.TabIndex = 94;
            txtCultivoRe.KeyPress += txtCultivoRe_KeyPress;
            // 
            // labelCultivo
            // 
            labelCultivo.AutoSize = true;
            labelCultivo.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCultivo.Location = new Point(86, 111);
            labelCultivo.Name = "labelCultivo";
            labelCultivo.Size = new Size(58, 18);
            labelCultivo.TabIndex = 88;
            labelCultivo.Text = "Cultivo:";
            // 
            // labelMonto
            // 
            labelMonto.AutoSize = true;
            labelMonto.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelMonto.Location = new Point(25, 158);
            labelMonto.Name = "labelMonto";
            labelMonto.Size = new Size(119, 18);
            labelMonto.TabIndex = 90;
            labelMonto.Text = "Monto adquirido:";
            // 
            // FormRentaEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(548, 509);
            Controls.Add(btnGuardarRe);
            Controls.Add(groupBoxFechasRenta);
            Controls.Add(groupBoxGeneralRenta);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FormRentaEditar";
            Text = "ApiBee - Editar renta";
            FormClosing += FormRentaEditar_FormClosing;
            Load += FormRentaEditar_Load;
            panel1.ResumeLayout(false);
            groupBoxFechasRenta.ResumeLayout(false);
            groupBoxFechasRenta.PerformLayout();
            groupBoxGeneralRenta.ResumeLayout(false);
            groupBoxGeneralRenta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMontoRe).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label labelRegistrarP;
        private Button btnGuardarRe;
        private GroupBox groupBoxFechasRenta;
        private DateTimePicker dtpSalidaRe;
        private Label label12;
        private Label label11;
        private DateTimePicker dtpEntradaRe;
        private GroupBox groupBoxGeneralRenta;
        private NumericUpDown nudMontoRe;
        private Label labelCliente;
        private Label labelLugar;
        private ComboBox cbxClienteRe;
        private TextBox txtLugarRe;
        private TextBox txtCultivoRe;
        private Label labelCultivo;
        private Label labelMonto;
        private CheckBox chkFacturaRe;
        private CheckBox chkCobradoRe;
    }
}