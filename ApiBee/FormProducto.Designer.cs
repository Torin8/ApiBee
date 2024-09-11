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
            textBoxNombreP = new TextBox();
            labelPreciounitario = new Label();
            label6 = new Label();
            labelNombreP = new Label();
            labelRegistrarP = new Label();
            labelFormatoP = new Label();
            labelUnidadP = new Label();
            comboBoxUnidadP = new ComboBox();
            groupBox2 = new GroupBox();
            numericUpDownPrecio = new NumericUpDown();
            numericUpDownCantidadProducto = new NumericUpDown();
            label1 = new Label();
            comboBox1 = new ComboBox();
            panel1 = new Panel();
            buttonGuardarProducto = new Button();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCantidadProducto).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxNombreP
            // 
            textBoxNombreP.Location = new Point(139, 25);
            textBoxNombreP.Name = "textBoxNombreP";
            textBoxNombreP.Size = new Size(272, 27);
            textBoxNombreP.TabIndex = 152;
            // 
            // labelPreciounitario
            // 
            labelPreciounitario.AutoSize = true;
            labelPreciounitario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelPreciounitario.Location = new Point(16, 136);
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
            labelNombreP.Location = new Point(58, 26);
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
            labelRegistrarP.Click += labelRegistrarP_Click;
            // 
            // labelFormatoP
            // 
            labelFormatoP.AutoSize = true;
            labelFormatoP.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelFormatoP.Location = new Point(57, 54);
            labelFormatoP.Name = "labelFormatoP";
            labelFormatoP.Size = new Size(66, 18);
            labelFormatoP.TabIndex = 162;
            labelFormatoP.Text = "Formato:";
            // 
            // labelUnidadP
            // 
            labelUnidadP.AutoSize = true;
            labelUnidadP.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelUnidadP.Location = new Point(65, 79);
            labelUnidadP.Name = "labelUnidadP";
            labelUnidadP.Size = new Size(58, 18);
            labelUnidadP.TabIndex = 164;
            labelUnidadP.Text = "Unidad:";
            // 
            // comboBoxUnidadP
            // 
            comboBoxUnidadP.FormattingEnabled = true;
            comboBoxUnidadP.Location = new Point(139, 52);
            comboBoxUnidadP.Margin = new Padding(3, 2, 3, 2);
            comboBoxUnidadP.Name = "comboBoxUnidadP";
            comboBoxUnidadP.Size = new Size(272, 24);
            comboBoxUnidadP.TabIndex = 166;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(numericUpDownPrecio);
            groupBox2.Controls.Add(numericUpDownCantidadProducto);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(comboBoxUnidadP);
            groupBox2.Controls.Add(labelPreciounitario);
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Controls.Add(labelFormatoP);
            groupBox2.Controls.Add(textBoxNombreP);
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
            // numericUpDownPrecio
            // 
            numericUpDownPrecio.Location = new Point(139, 133);
            numericUpDownPrecio.Margin = new Padding(3, 2, 3, 2);
            numericUpDownPrecio.Name = "numericUpDownPrecio";
            numericUpDownPrecio.Size = new Size(271, 27);
            numericUpDownPrecio.TabIndex = 176;
            // 
            // numericUpDownCantidadProducto
            // 
            numericUpDownCantidadProducto.Location = new Point(139, 104);
            numericUpDownCantidadProducto.Margin = new Padding(3, 2, 3, 2);
            numericUpDownCantidadProducto.Name = "numericUpDownCantidadProducto";
            numericUpDownCantidadProducto.Size = new Size(271, 27);
            numericUpDownCantidadProducto.TabIndex = 175;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(52, 106);
            label1.Name = "label1";
            label1.Size = new Size(71, 18);
            label1.TabIndex = 175;
            label1.Text = "Cantidad:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(139, 77);
            comboBox1.Margin = new Padding(3, 2, 3, 2);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(272, 24);
            comboBox1.TabIndex = 174;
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
            // buttonGuardarProducto
            // 
            buttonGuardarProducto.BackColor = Color.FromArgb(175, 73, 73);
            buttonGuardarProducto.FlatAppearance.BorderSize = 0;
            buttonGuardarProducto.FlatStyle = FlatStyle.Flat;
            buttonGuardarProducto.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonGuardarProducto.ForeColor = SystemColors.ControlLightLight;
            buttonGuardarProducto.Image = (Image)resources.GetObject("buttonGuardarProducto.Image");
            buttonGuardarProducto.ImageAlign = ContentAlignment.MiddleLeft;
            buttonGuardarProducto.Location = new Point(379, 267);
            buttonGuardarProducto.Name = "buttonGuardarProducto";
            buttonGuardarProducto.Size = new Size(115, 31);
            buttonGuardarProducto.TabIndex = 183;
            buttonGuardarProducto.Text = "Guardar";
            buttonGuardarProducto.TextAlign = ContentAlignment.MiddleRight;
            buttonGuardarProducto.UseVisualStyleBackColor = false;
            // 
            // FormProducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(535, 310);
            Controls.Add(buttonGuardarProducto);
            Controls.Add(panel1);
            Controls.Add(groupBox2);
            Controls.Add(label6);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormProducto";
            Text = "ApiBee - Registrar producto";
            Load += FormProducto_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCantidadProducto).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBoxNombreP;
        private Label labelPreciounitario;
        private Label label6;
        private Label labelNombreP;
        private Label labelFechaCL;
        private Label labelRegistrarP;
        private Label labelFormatoP;
        private Label labelUnidadP;
        private ComboBox comboBoxUnidadP;
        private DateTimePicker dateTimePickerAgregarP;
        private GroupBox groupBox2;
        private ComboBox comboBox1;
        private Label label1;
        private Panel panel1;
        private NumericUpDown numericUpDownPrecio;
        private NumericUpDown numericUpDownCantidadProducto;
        private Button buttonGuardarProducto;
    }
}