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
            cbxClienteRt = new ComboBox();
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
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(472, 62);
            panel1.TabIndex = 177;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Anchor = AnchorStyles.Top;
            labelRegistrarP.AutoSize = true;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(153, 20);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(166, 26);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "EDITAR RETIRO";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nudNumEnjambresRt
            // 
            nudNumEnjambresRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudNumEnjambresRt.Location = new Point(178, 190);
            nudNumEnjambresRt.Margin = new Padding(3, 2, 3, 2);
            nudNumEnjambresRt.Name = "nudNumEnjambresRt";
            nudNumEnjambresRt.Size = new Size(269, 27);
            nudNumEnjambresRt.TabIndex = 198;
            // 
            // cbxEstadoRt
            // 
            cbxEstadoRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cbxEstadoRt.FormattingEnabled = true;
            cbxEstadoRt.Location = new Point(178, 308);
            cbxEstadoRt.Margin = new Padding(3, 2, 3, 2);
            cbxEstadoRt.Name = "cbxEstadoRt";
            cbxEstadoRt.Size = new Size(269, 24);
            cbxEstadoRt.TabIndex = 196;
            // 
            // dtpFechaRt
            // 
            dtpFechaRt.Enabled = false;
            dtpFechaRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dtpFechaRt.Location = new Point(178, 76);
            dtpFechaRt.Margin = new Padding(3, 2, 3, 2);
            dtpFechaRt.Name = "dtpFechaRt";
            dtpFechaRt.Size = new Size(269, 27);
            dtpFechaRt.TabIndex = 195;
            // 
            // cbxClienteRt
            // 
            cbxClienteRt.Enabled = false;
            cbxClienteRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cbxClienteRt.FormattingEnabled = true;
            cbxClienteRt.Location = new Point(178, 112);
            cbxClienteRt.Margin = new Padding(3, 2, 3, 2);
            cbxClienteRt.Name = "cbxClienteRt";
            cbxClienteRt.Size = new Size(269, 24);
            cbxClienteRt.TabIndex = 194;
            // 
            // labelEstadoRetiro
            // 
            labelEstadoRetiro.AutoSize = true;
            labelEstadoRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelEstadoRetiro.Location = new Point(118, 311);
            labelEstadoRetiro.Name = "labelEstadoRetiro";
            labelEstadoRetiro.Size = new Size(57, 18);
            labelEstadoRetiro.TabIndex = 189;
            labelEstadoRetiro.Text = "Estado:";
            // 
            // txtAvanceRt
            // 
            txtAvanceRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtAvanceRt.Location = new Point(178, 268);
            txtAvanceRt.Name = "txtAvanceRt";
            txtAvanceRt.Size = new Size(269, 27);
            txtAvanceRt.TabIndex = 188;
            // 
            // txtEstructuraRt
            // 
            txtEstructuraRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtEstructuraRt.Location = new Point(178, 227);
            txtEstructuraRt.Name = "txtEstructuraRt";
            txtEstructuraRt.Size = new Size(269, 27);
            txtEstructuraRt.TabIndex = 187;
            // 
            // labelAvanceRetiro
            // 
            labelAvanceRetiro.AutoSize = true;
            labelAvanceRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelAvanceRetiro.Location = new Point(54, 274);
            labelAvanceRetiro.Name = "labelAvanceRetiro";
            labelAvanceRetiro.Size = new Size(121, 18);
            labelAvanceRetiro.TabIndex = 186;
            labelAvanceRetiro.Text = "Grado de avance:";
            // 
            // labelEstructuraRetiro
            // 
            labelEstructuraRetiro.AutoSize = true;
            labelEstructuraRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelEstructuraRetiro.Location = new Point(96, 233);
            labelEstructuraRetiro.Name = "labelEstructuraRetiro";
            labelEstructuraRetiro.Size = new Size(79, 18);
            labelEstructuraRetiro.TabIndex = 185;
            labelEstructuraRetiro.Text = "Estructura:";
            // 
            // labelNumEnjamRetiro
            // 
            labelNumEnjamRetiro.AutoSize = true;
            labelNumEnjamRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNumEnjamRetiro.Location = new Point(20, 196);
            labelNumEnjamRetiro.Name = "labelNumEnjamRetiro";
            labelNumEnjamRetiro.Size = new Size(155, 18);
            labelNumEnjamRetiro.TabIndex = 184;
            labelNumEnjamRetiro.Text = "Número de enjambres:";
            // 
            // txtLugarRt
            // 
            txtLugarRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtLugarRt.Location = new Point(178, 149);
            txtLugarRt.Name = "txtLugarRt";
            txtLugarRt.Size = new Size(269, 27);
            txtLugarRt.TabIndex = 183;
            // 
            // labelLugarRetiro
            // 
            labelLugarRetiro.AutoSize = true;
            labelLugarRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelLugarRetiro.Location = new Point(126, 155);
            labelLugarRetiro.Name = "labelLugarRetiro";
            labelLugarRetiro.Size = new Size(49, 18);
            labelLugarRetiro.TabIndex = 182;
            labelLugarRetiro.Text = "Lugar:";
            // 
            // labelClienteRetiro
            // 
            labelClienteRetiro.AutoSize = true;
            labelClienteRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelClienteRetiro.Location = new Point(116, 115);
            labelClienteRetiro.Name = "labelClienteRetiro";
            labelClienteRetiro.Size = new Size(59, 18);
            labelClienteRetiro.TabIndex = 181;
            labelClienteRetiro.Text = "Cliente:";
            // 
            // labelFechaRetiro
            // 
            labelFechaRetiro.AutoSize = true;
            labelFechaRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelFechaRetiro.Location = new Point(65, 80);
            labelFechaRetiro.Name = "labelFechaRetiro";
            labelFechaRetiro.Size = new Size(110, 18);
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
            btnGuardarRt.Location = new Point(332, 431);
            btnGuardarRt.Name = "btnGuardarRt";
            btnGuardarRt.Size = new Size(115, 33);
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
            groupBox2.Location = new Point(220, 334);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(229, 82);
            groupBox2.TabIndex = 203;
            groupBox2.TabStop = false;
            // 
            // nudMontoRt
            // 
            nudMontoRt.DecimalPlaces = 2;
            nudMontoRt.Enabled = false;
            nudMontoRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudMontoRt.Location = new Point(115, 22);
            nudMontoRt.Margin = new Padding(3, 2, 3, 2);
            nudMontoRt.Name = "nudMontoRt";
            nudMontoRt.Size = new Size(85, 27);
            nudMontoRt.TabIndex = 178;
            // 
            // labelMontoRetiro
            // 
            labelMontoRetiro.AutoSize = true;
            labelMontoRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelMontoRetiro.Location = new Point(58, 27);
            labelMontoRetiro.Name = "labelMontoRetiro";
            labelMontoRetiro.Size = new Size(54, 18);
            labelMontoRetiro.TabIndex = 123;
            labelMontoRetiro.Text = "Monto:";
            // 
            // labelExtraRetiro
            // 
            labelExtraRetiro.AutoSize = true;
            labelExtraRetiro.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelExtraRetiro.Location = new Point(21, 54);
            labelExtraRetiro.Name = "labelExtraRetiro";
            labelExtraRetiro.Size = new Size(91, 18);
            labelExtraRetiro.TabIndex = 124;
            labelExtraRetiro.Text = "Monto extra:";
            // 
            // nudMontoExtraRt
            // 
            nudMontoExtraRt.DecimalPlaces = 2;
            nudMontoExtraRt.Enabled = false;
            nudMontoExtraRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            nudMontoExtraRt.Location = new Point(115, 49);
            nudMontoExtraRt.Margin = new Padding(3, 2, 3, 2);
            nudMontoExtraRt.Name = "nudMontoExtraRt";
            nudMontoExtraRt.Size = new Size(85, 27);
            nudMontoExtraRt.TabIndex = 179;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkCobradoRt);
            groupBox1.Controls.Add(chkFacturaRt);
            groupBox1.Location = new Point(15, 334);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(187, 82);
            groupBox1.TabIndex = 202;
            groupBox1.TabStop = false;
            // 
            // chkCobradoRt
            // 
            chkCobradoRt.AutoSize = true;
            chkCobradoRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            chkCobradoRt.Location = new Point(28, 25);
            chkCobradoRt.Margin = new Padding(3, 2, 3, 2);
            chkCobradoRt.Name = "chkCobradoRt";
            chkCobradoRt.Size = new Size(85, 20);
            chkCobradoRt.TabIndex = 128;
            chkCobradoRt.Text = "COBRADO";
            chkCobradoRt.UseVisualStyleBackColor = true;
            // 
            // chkFacturaRt
            // 
            chkFacturaRt.AutoSize = true;
            chkFacturaRt.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            chkFacturaRt.Location = new Point(28, 51);
            chkFacturaRt.Margin = new Padding(3, 2, 3, 2);
            chkFacturaRt.Name = "chkFacturaRt";
            chkFacturaRt.Size = new Size(82, 20);
            chkFacturaRt.TabIndex = 129;
            chkFacturaRt.Text = "FACTURA";
            chkFacturaRt.UseVisualStyleBackColor = true;
            // 
            // FormRetiroEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(472, 476);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnGuardarRt);
            Controls.Add(nudNumEnjambresRt);
            Controls.Add(cbxEstadoRt);
            Controls.Add(dtpFechaRt);
            Controls.Add(cbxClienteRt);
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
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FormRetiroEditar";
            Text = "ApiBee - Editar retiro";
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
        private ComboBox cbxClienteRt;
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
    }
}