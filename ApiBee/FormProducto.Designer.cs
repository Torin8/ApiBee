namespace ApiBee
{
    partial class FormProducto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormProducto));
            txtNombrePr = new TextBox();
            labelPreciounitario = new Label();
            label6 = new Label();
            labelNombreP = new Label();
            labelRegistrarP = new Label();
            labelFormatoP = new Label();
            labelUnidadP = new Label();
            cbxFormatoPr = new ComboBox();
            groupBox2 = new GroupBox();
            nudPrecioPr = new NumericUpDown();
            nudCantidadPr = new NumericUpDown();
            label1 = new Label();
            cbxUnidadPr = new ComboBox();
            panel1 = new Panel();
            btnGuardarPr = new Button();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecioPr).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadPr).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtNombrePr
            // 
            txtNombrePr.Location = new Point(139, 23);
            txtNombrePr.MaxLength = 50;
            txtNombrePr.Name = "txtNombrePr";
            txtNombrePr.Size = new Size(272, 27);
            txtNombrePr.TabIndex = 152;
            // 
            // labelPreciounitario
            // 
            labelPreciounitario.AutoSize = true;
            labelPreciounitario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelPreciounitario.Location = new Point(29, 136);
            labelPreciounitario.Name = "labelPreciounitario";
            labelPreciounitario.Size = new Size(107, 18);
            labelPreciounitario.TabIndex = 145;
            labelPreciounitario.Text = "Precio unitario:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(53, 213);
            label6.Name = "label6";
            label6.Size = new Size(0, 16);
            label6.TabIndex = 143;
            // 
            // labelNombreP
            // 
            labelNombreP.AutoSize = true;
            labelNombreP.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombreP.Location = new Point(73, 26);
            labelNombreP.Name = "labelNombreP";
            labelNombreP.Size = new Size(63, 18);
            labelNombreP.TabIndex = 139;
            labelNombreP.Text = "Nombre:";
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(540, 62);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "REGISTRAR PRODUCTO";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelFormatoP
            // 
            labelFormatoP.AutoSize = true;
            labelFormatoP.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelFormatoP.Location = new Point(70, 54);
            labelFormatoP.Name = "labelFormatoP";
            labelFormatoP.Size = new Size(66, 18);
            labelFormatoP.TabIndex = 162;
            labelFormatoP.Text = "Formato:";
            // 
            // labelUnidadP
            // 
            labelUnidadP.AutoSize = true;
            labelUnidadP.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelUnidadP.Location = new Point(78, 79);
            labelUnidadP.Name = "labelUnidadP";
            labelUnidadP.Size = new Size(58, 18);
            labelUnidadP.TabIndex = 164;
            labelUnidadP.Text = "Unidad:";
            // 
            // cbxFormatoPr
            // 
            cbxFormatoPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxFormatoPr.FormattingEnabled = true;
            cbxFormatoPr.Items.AddRange(new object[] { "Chico", "Grande", "Mediano", "Organismo", "Unidad" });
            cbxFormatoPr.Location = new Point(139, 52);
            cbxFormatoPr.Margin = new Padding(3, 2, 3, 2);
            cbxFormatoPr.Name = "cbxFormatoPr";
            cbxFormatoPr.Size = new Size(272, 24);
            cbxFormatoPr.TabIndex = 166;
            cbxFormatoPr.SelectedIndexChanged += cbxFormatoPr_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(nudPrecioPr);
            groupBox2.Controls.Add(nudCantidadPr);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(cbxFormatoPr);
            groupBox2.Controls.Add(labelPreciounitario);
            groupBox2.Controls.Add(cbxUnidadPr);
            groupBox2.Controls.Add(labelFormatoP);
            groupBox2.Controls.Add(txtNombrePr);
            groupBox2.Controls.Add(labelUnidadP);
            groupBox2.Controls.Add(labelNombreP);
            groupBox2.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox2.Location = new Point(51, 75);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(443, 176);
            groupBox2.TabIndex = 172;
            groupBox2.TabStop = false;
            // 
            // nudPrecioPr
            // 
            nudPrecioPr.DecimalPlaces = 2;
            nudPrecioPr.Location = new Point(139, 133);
            nudPrecioPr.Margin = new Padding(3, 2, 3, 2);
            nudPrecioPr.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudPrecioPr.Name = "nudPrecioPr";
            nudPrecioPr.Size = new Size(271, 27);
            nudPrecioPr.TabIndex = 176;
            // 
            // nudCantidadPr
            // 
            nudCantidadPr.DecimalPlaces = 2;
            nudCantidadPr.Location = new Point(139, 104);
            nudCantidadPr.Margin = new Padding(3, 2, 3, 2);
            nudCantidadPr.Name = "nudCantidadPr";
            nudCantidadPr.Size = new Size(271, 27);
            nudCantidadPr.TabIndex = 175;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(65, 106);
            label1.Name = "label1";
            label1.Size = new Size(71, 18);
            label1.TabIndex = 175;
            label1.Text = "Cantidad:";
            // 
            // cbxUnidadPr
            // 
            cbxUnidadPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxUnidadPr.FormattingEnabled = true;
            cbxUnidadPr.Location = new Point(139, 78);
            cbxUnidadPr.Margin = new Padding(3, 2, 3, 2);
            cbxUnidadPr.Name = "cbxUnidadPr";
            cbxUnidadPr.Size = new Size(272, 24);
            cbxUnidadPr.TabIndex = 174;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Location = new Point(-1, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(540, 62);
            panel1.TabIndex = 174;
            // 
            // btnGuardarPr
            // 
            btnGuardarPr.BackColor = Color.FromArgb(175, 73, 73);
            btnGuardarPr.FlatAppearance.BorderSize = 0;
            btnGuardarPr.FlatStyle = FlatStyle.Flat;
            btnGuardarPr.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarPr.ForeColor = SystemColors.ControlLightLight;
            btnGuardarPr.Image = (Image)resources.GetObject("btnGuardarPr.Image");
            btnGuardarPr.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarPr.Location = new Point(379, 267);
            btnGuardarPr.Name = "btnGuardarPr";
            btnGuardarPr.Size = new Size(115, 31);
            btnGuardarPr.TabIndex = 183;
            btnGuardarPr.Text = "Guardar";
            btnGuardarPr.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarPr.UseVisualStyleBackColor = false;
            btnGuardarPr.Click += btnGuardarPr_Click;
            // 
            // FormProducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(535, 310);
            Controls.Add(btnGuardarPr);
            Controls.Add(panel1);
            Controls.Add(groupBox2);
            Controls.Add(label6);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormProducto";
            Text = "ApiBee - Registrar producto";
            FormClosing += FormProducto_FormClosing;
            Load += FormProducto_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecioPr).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidadPr).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtNombrePr;
        private Label labelPreciounitario;
        private Label label6;
        private Label labelNombreP;
        private Label labelFechaCL;
        private Label labelRegistrarP;
        private Label labelFormatoP;
        private Label labelUnidadP;
        private ComboBox cbxFormatoPr;
        private DateTimePicker dateTimePickerAgregarP;
        private GroupBox groupBox2;
        private ComboBox cbxUnidadPr;
        private Label label1;
        private Panel panel1;
        private NumericUpDown nudPrecioPr;
        private NumericUpDown nudCantidadPr;
        private Button btnGuardarPr;
    }
}