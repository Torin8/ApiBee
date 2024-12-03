namespace ApiBee
{
    partial class FormRetiroEditar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRetiroEditar));
            panel1 = new Panel();
            labelRegistrarP = new Label();
            nudNumEnjambresRt = new NumericUpDown();
            cbxEstadoRt = new ComboBox();
            dtpFechaRt = new DateTimePicker();
            labelEstadoRetiro = new Label();
            txtAvanceRt = new TextBox();
            txtEstructuraRt = new TextBox();
            labelAvanceRetiro = new Label();
            labelEstructuraRetiro = new Label();
            labelNumEnjamRetiro = new Label();
            txtLugarRt = new TextBox();
            labelLugarRetiro = new Label();
            labelClienteRetiro = new Label();
            labelFechaRetiro = new Label();
            btnGuardarRt = new Button();
            groupBox2 = new GroupBox();
            nudMontoRt = new NumericUpDown();
            labelMontoRetiro = new Label();
            labelExtraRetiro = new Label();
            nudMontoExtraRt = new NumericUpDown();
            groupBox1 = new GroupBox();
            chkCobradoRt = new CheckBox();
            chkFacturaRt = new CheckBox();
            txtNombreCliente = new TextBox();
            txtIdCliente = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudNumEnjambresRt).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMontoRt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMontoExtraRt).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(662, 83);
            panel1.TabIndex = 177;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Anchor = AnchorStyles.Top;
            labelRegistrarP.AutoSize = true;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(237, 27);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(201, 33);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "EDITAR RETIRO";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nudNumEnjambresRt
            // 
            nudNumEnjambresRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudNumEnjambresRt.Location = new Point(242, 253);
            nudNumEnjambresRt.Name = "nudNumEnjambresRt";
            nudNumEnjambresRt.Size = new Size(382, 32);
            nudNumEnjambresRt.TabIndex = 198;
            // 
            // cbxEstadoRt
            // 
            cbxEstadoRt.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxEstadoRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cbxEstadoRt.FormattingEnabled = true;
            cbxEstadoRt.Items.AddRange(new object[] { "Retirado", "No retirado" });
            cbxEstadoRt.Location = new Point(242, 411);
            cbxEstadoRt.Name = "cbxEstadoRt";
            cbxEstadoRt.Size = new Size(382, 28);
            cbxEstadoRt.TabIndex = 196;
            // 
            // dtpFechaRt
            // 
            dtpFechaRt.Enabled = false;
            dtpFechaRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dtpFechaRt.Location = new Point(242, 101);
            dtpFechaRt.Name = "dtpFechaRt";
            dtpFechaRt.Size = new Size(382, 32);
            dtpFechaRt.TabIndex = 195;
            // 
            // labelEstadoRetiro
            // 
            labelEstadoRetiro.AutoSize = true;
            labelEstadoRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelEstadoRetiro.Location = new Point(160, 415);
            labelEstadoRetiro.Name = "labelEstadoRetiro";
            labelEstadoRetiro.Size = new Size(70, 22);
            labelEstadoRetiro.TabIndex = 189;
            labelEstadoRetiro.Text = "Estado:";
            // 
            // txtAvanceRt
            // 
            txtAvanceRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtAvanceRt.Location = new Point(242, 357);
            txtAvanceRt.Margin = new Padding(3, 4, 3, 4);
            txtAvanceRt.Name = "txtAvanceRt";
            txtAvanceRt.Size = new Size(382, 32);
            txtAvanceRt.TabIndex = 188;
            // 
            // txtEstructuraRt
            // 
            txtEstructuraRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtEstructuraRt.Location = new Point(242, 303);
            txtEstructuraRt.Margin = new Padding(3, 4, 3, 4);
            txtEstructuraRt.Name = "txtEstructuraRt";
            txtEstructuraRt.Size = new Size(382, 32);
            txtEstructuraRt.TabIndex = 187;
            // 
            // labelAvanceRetiro
            // 
            labelAvanceRetiro.AutoSize = true;
            labelAvanceRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelAvanceRetiro.Location = new Point(87, 365);
            labelAvanceRetiro.Name = "labelAvanceRetiro";
            labelAvanceRetiro.Size = new Size(145, 22);
            labelAvanceRetiro.TabIndex = 186;
            labelAvanceRetiro.Text = "Grado de avance:";
            // 
            // labelEstructuraRetiro
            // 
            labelEstructuraRetiro.AutoSize = true;
            labelEstructuraRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelEstructuraRetiro.Location = new Point(135, 311);
            labelEstructuraRetiro.Name = "labelEstructuraRetiro";
            labelEstructuraRetiro.Size = new Size(97, 22);
            labelEstructuraRetiro.TabIndex = 185;
            labelEstructuraRetiro.Text = "Estructura:";
            // 
            // labelNumEnjamRetiro
            // 
            labelNumEnjamRetiro.AutoSize = true;
            labelNumEnjamRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNumEnjamRetiro.Location = new Point(48, 261);
            labelNumEnjamRetiro.Name = "labelNumEnjamRetiro";
            labelNumEnjamRetiro.Size = new Size(189, 22);
            labelNumEnjamRetiro.TabIndex = 184;
            labelNumEnjamRetiro.Text = "Número de enjambres:";
            // 
            // txtLugarRt
            // 
            txtLugarRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtLugarRt.Location = new Point(242, 199);
            txtLugarRt.Margin = new Padding(3, 4, 3, 4);
            txtLugarRt.Name = "txtLugarRt";
            txtLugarRt.Size = new Size(382, 32);
            txtLugarRt.TabIndex = 183;
            // 
            // labelLugarRetiro
            // 
            labelLugarRetiro.AutoSize = true;
            labelLugarRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelLugarRetiro.Location = new Point(169, 207);
            labelLugarRetiro.Name = "labelLugarRetiro";
            labelLugarRetiro.Size = new Size(59, 22);
            labelLugarRetiro.TabIndex = 182;
            labelLugarRetiro.Text = "Lugar:";
            // 
            // labelClienteRetiro
            // 
            labelClienteRetiro.AutoSize = true;
            labelClienteRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelClienteRetiro.Location = new Point(158, 153);
            labelClienteRetiro.Name = "labelClienteRetiro";
            labelClienteRetiro.Size = new Size(69, 22);
            labelClienteRetiro.TabIndex = 181;
            labelClienteRetiro.Text = "Cliente:";
            // 
            // labelFechaRetiro
            // 
            labelFechaRetiro.AutoSize = true;
            labelFechaRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelFechaRetiro.Location = new Point(99, 107);
            labelFechaRetiro.Name = "labelFechaRetiro";
            labelFechaRetiro.Size = new Size(131, 22);
            labelFechaRetiro.TabIndex = 180;
            labelFechaRetiro.Text = "Fecha de retiro:";
            // 
            // btnGuardarRt
            // 
            btnGuardarRt.BackColor = Color.FromArgb(175, 73, 73);
            btnGuardarRt.FlatAppearance.BorderSize = 0;
            btnGuardarRt.FlatStyle = FlatStyle.Flat;
            btnGuardarRt.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarRt.ForeColor = SystemColors.ControlLightLight;
            btnGuardarRt.Image = (Image)resources.GetObject("btnGuardarRt.Image");
            btnGuardarRt.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarRt.Location = new Point(493, 573);
            btnGuardarRt.Margin = new Padding(3, 4, 3, 4);
            btnGuardarRt.Name = "btnGuardarRt";
            btnGuardarRt.Size = new Size(131, 44);
            btnGuardarRt.TabIndex = 201;
            btnGuardarRt.Text = "Guardar";
            btnGuardarRt.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarRt.UseVisualStyleBackColor = false;
            btnGuardarRt.Click += btnGuardarRt_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(nudMontoRt);
            groupBox2.Controls.Add(labelMontoRetiro);
            groupBox2.Controls.Add(labelExtraRetiro);
            groupBox2.Controls.Add(nudMontoExtraRt);
            groupBox2.Location = new Point(362, 445);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(262, 109);
            groupBox2.TabIndex = 203;
            groupBox2.TabStop = false;
            // 
            // nudMontoRt
            // 
            nudMontoRt.DecimalPlaces = 2;
            nudMontoRt.Enabled = false;
            nudMontoRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudMontoRt.Location = new Point(131, 29);
            nudMontoRt.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudMontoRt.Name = "nudMontoRt";
            nudMontoRt.Size = new Size(97, 32);
            nudMontoRt.TabIndex = 178;
            nudMontoRt.ValueChanged += nudMontoRt_ValueChanged;
            // 
            // labelMontoRetiro
            // 
            labelMontoRetiro.AutoSize = true;
            labelMontoRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelMontoRetiro.Location = new Point(66, 36);
            labelMontoRetiro.Name = "labelMontoRetiro";
            labelMontoRetiro.Size = new Size(67, 22);
            labelMontoRetiro.TabIndex = 123;
            labelMontoRetiro.Text = "Monto:";
            // 
            // labelExtraRetiro
            // 
            labelExtraRetiro.AutoSize = true;
            labelExtraRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelExtraRetiro.Location = new Point(24, 72);
            labelExtraRetiro.Name = "labelExtraRetiro";
            labelExtraRetiro.Size = new Size(110, 22);
            labelExtraRetiro.TabIndex = 124;
            labelExtraRetiro.Text = "Monto extra:";
            // 
            // nudMontoExtraRt
            // 
            nudMontoExtraRt.DecimalPlaces = 2;
            nudMontoExtraRt.Enabled = false;
            nudMontoExtraRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudMontoExtraRt.Location = new Point(131, 65);
            nudMontoExtraRt.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudMontoExtraRt.Name = "nudMontoExtraRt";
            nudMontoExtraRt.Size = new Size(97, 32);
            nudMontoExtraRt.TabIndex = 179;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkCobradoRt);
            groupBox1.Controls.Add(chkFacturaRt);
            groupBox1.Location = new Point(113, 445);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(214, 109);
            groupBox1.TabIndex = 202;
            groupBox1.TabStop = false;
            // 
            // chkCobradoRt
            // 
            chkCobradoRt.AutoSize = true;
            chkCobradoRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            chkCobradoRt.Location = new Point(32, 33);
            chkCobradoRt.Name = "chkCobradoRt";
            chkCobradoRt.Size = new Size(104, 24);
            chkCobradoRt.TabIndex = 128;
            chkCobradoRt.Text = "COBRADO";
            chkCobradoRt.UseVisualStyleBackColor = true;
            chkCobradoRt.CheckedChanged += chkCobradoRt_CheckedChanged;
            // 
            // chkFacturaRt
            // 
            chkFacturaRt.AutoSize = true;
            chkFacturaRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            chkFacturaRt.Location = new Point(32, 68);
            chkFacturaRt.Name = "chkFacturaRt";
            chkFacturaRt.Size = new Size(99, 24);
            chkFacturaRt.TabIndex = 129;
            chkFacturaRt.Text = "FACTURA";
            chkFacturaRt.UseVisualStyleBackColor = true;
            chkFacturaRt.CheckedChanged += chkFacturaRt_CheckedChanged;
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Enabled = false;
            txtNombreCliente.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtNombreCliente.Location = new Point(333, 149);
            txtNombreCliente.Margin = new Padding(3, 4, 3, 4);
            txtNombreCliente.MaxLength = 50;
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(291, 32);
            txtNombreCliente.TabIndex = 205;
            // 
            // txtIdCliente
            // 
            txtIdCliente.Enabled = false;
            txtIdCliente.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtIdCliente.Location = new Point(242, 149);
            txtIdCliente.Margin = new Padding(3, 4, 3, 4);
            txtIdCliente.MaxLength = 50;
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.Size = new Size(85, 32);
            txtIdCliente.TabIndex = 204;
            // 
            // FormRetiroEditar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(662, 634);
            Controls.Add(txtNombreCliente);
            Controls.Add(txtIdCliente);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnGuardarRt);
            Controls.Add(nudNumEnjambresRt);
            Controls.Add(cbxEstadoRt);
            Controls.Add(dtpFechaRt);
            Controls.Add(labelEstadoRetiro);
            Controls.Add(txtAvanceRt);
            Controls.Add(txtEstructuraRt);
            Controls.Add(labelAvanceRetiro);
            Controls.Add(labelEstructuraRetiro);
            Controls.Add(labelNumEnjamRetiro);
            Controls.Add(txtLugarRt);
            Controls.Add(labelLugarRetiro);
            Controls.Add(labelClienteRetiro);
            Controls.Add(labelFechaRetiro);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormRetiroEditar";
            Text = "ApiBee - Editar retiro";
            FormClosing += FormRetiroEditar_FormClosing;
            Load += FormRetiroEditar_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudNumEnjambresRt).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMontoRt).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMontoExtraRt).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label labelRegistrarP;
        private NumericUpDown nudNumEnjambresRt;
        private ComboBox cbxEstadoRt;
        private DateTimePicker dtpFechaRt;
        private Label labelEstadoRetiro;
        private TextBox txtAvanceRt;
        private TextBox txtEstructuraRt;
        private Label labelAvanceRetiro;
        private Label labelEstructuraRetiro;
        private Label labelNumEnjamRetiro;
        private TextBox txtLugarRt;
        private Label labelLugarRetiro;
        private Label labelClienteRetiro;
        private Label labelFechaRetiro;
        private Button btnGuardarRt;
        private GroupBox groupBox2;
        private NumericUpDown nudMontoRt;
        private Label labelMontoRetiro;
        private Label labelExtraRetiro;
        private NumericUpDown nudMontoExtraRt;
        private GroupBox groupBox1;
        private CheckBox chkCobradoRt;
        private CheckBox chkFacturaRt;
        private TextBox txtNombreCliente;
        private TextBox txtIdCliente;
    }
}