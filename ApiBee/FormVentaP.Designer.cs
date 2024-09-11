namespace ApiBee
{
    partial class FormVentaP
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVentaP));
            label1 = new Label();
            dataGridView1 = new DataGridView();
            ColumnIdVentaDetalle = new DataGridViewTextBoxColumn();
            ColumnUnidad = new DataGridViewTextBoxColumn();
            ColumnProductoVenta = new DataGridViewTextBoxColumn();
            ColumnCantidadVenta = new DataGridViewTextBoxColumn();
            ColumnUnitarioVenta = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            textBox1 = new TextBox();
            textBoxTotalVenta = new TextBox();
            label3 = new Label();
            comboBox2 = new ComboBox();
            numericUpDownCantidadProducto = new NumericUpDown();
            label2 = new Label();
            comboBoxUnidadP = new ComboBox();
            labelclientev = new Label();
            textBoxNombreP = new TextBox();
            labelPreciounitario = new Label();
            labelNombreP = new Label();
            panel1 = new Panel();
            labelRegistrarVenta = new Label();
            buttonBorrarVenta = new Button();
            buttonEditarApiario = new Button();
            buttonGuardarVenta = new Button();
            buttonAgregarVenta = new Button();
            label5 = new Label();
            textBox2 = new TextBox();
            checkBoxFactura = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCantidadProducto).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(322, 49);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 107;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = Color.FromArgb(243, 226, 203);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle3.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = SystemColors.Window;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnIdVentaDetalle, ColumnUnidad, ColumnProductoVenta, ColumnCantidadVenta, ColumnUnitarioVenta });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(243, 226, 203);
            dataGridView1.Location = new Point(597, 99);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.Size = new Size(600, 345);
            dataGridView1.TabIndex = 139;
            // 
            // ColumnIdVentaDetalle
            // 
            ColumnIdVentaDetalle.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnIdVentaDetalle.HeaderText = "ID";
            ColumnIdVentaDetalle.MinimumWidth = 6;
            ColumnIdVentaDetalle.Name = "ColumnIdVentaDetalle";
            ColumnIdVentaDetalle.ReadOnly = true;
            ColumnIdVentaDetalle.Width = 55;
            // 
            // ColumnUnidad
            // 
            ColumnUnidad.HeaderText = "Unidad";
            ColumnUnidad.MinimumWidth = 6;
            ColumnUnidad.Name = "ColumnUnidad";
            ColumnUnidad.ReadOnly = true;
            ColumnUnidad.Width = 125;
            // 
            // ColumnProductoVenta
            // 
            ColumnProductoVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnProductoVenta.HeaderText = "Producto";
            ColumnProductoVenta.MinimumWidth = 6;
            ColumnProductoVenta.Name = "ColumnProductoVenta";
            ColumnProductoVenta.ReadOnly = true;
            // 
            // ColumnCantidadVenta
            // 
            ColumnCantidadVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCantidadVenta.HeaderText = "Cantidad";
            ColumnCantidadVenta.MinimumWidth = 6;
            ColumnCantidadVenta.Name = "ColumnCantidadVenta";
            ColumnCantidadVenta.ReadOnly = true;
            // 
            // ColumnUnitarioVenta
            // 
            ColumnUnitarioVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnUnitarioVenta.HeaderText = "Precio unitario";
            ColumnUnitarioVenta.MinimumWidth = 6;
            ColumnUnitarioVenta.Name = "ColumnUnitarioVenta";
            ColumnUnitarioVenta.ReadOnly = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(textBoxTotalVenta);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(comboBox2);
            groupBox2.Controls.Add(numericUpDownCantidadProducto);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(comboBoxUnidadP);
            groupBox2.Controls.Add(labelclientev);
            groupBox2.Controls.Add(textBoxNombreP);
            groupBox2.Controls.Add(labelPreciounitario);
            groupBox2.Controls.Add(labelNombreP);
            groupBox2.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox2.Location = new Point(61, 99);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(506, 391);
            groupBox2.TabIndex = 173;
            groupBox2.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Location = new Point(160, 180);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(311, 32);
            textBox1.TabIndex = 184;
            // 
            // textBoxTotalVenta
            // 
            textBoxTotalVenta.Enabled = false;
            textBoxTotalVenta.Location = new Point(159, 332);
            textBoxTotalVenta.Name = "textBoxTotalVenta";
            textBoxTotalVenta.Size = new Size(311, 32);
            textBoxTotalVenta.TabIndex = 183;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(91, 339);
            label3.Name = "label3";
            label3.Size = new Size(53, 22);
            label3.TabIndex = 178;
            label3.Text = "Total:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(159, 111);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(311, 28);
            comboBox2.TabIndex = 177;
            // 
            // numericUpDownCantidadProducto
            // 
            numericUpDownCantidadProducto.Location = new Point(159, 255);
            numericUpDownCantidadProducto.Name = "numericUpDownCantidadProducto";
            numericUpDownCantidadProducto.Size = new Size(312, 32);
            numericUpDownCantidadProducto.TabIndex = 175;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(59, 261);
            label2.Name = "label2";
            label2.Size = new Size(85, 22);
            label2.TabIndex = 175;
            label2.Text = "Cantidad:";
            // 
            // comboBoxUnidadP
            // 
            comboBoxUnidadP.FormattingEnabled = true;
            comboBoxUnidadP.Location = new Point(160, 51);
            comboBoxUnidadP.Name = "comboBoxUnidadP";
            comboBoxUnidadP.Size = new Size(310, 28);
            comboBoxUnidadP.TabIndex = 166;
            // 
            // labelclientev
            // 
            labelclientev.AutoSize = true;
            labelclientev.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelclientev.Location = new Point(75, 56);
            labelclientev.Name = "labelclientev";
            labelclientev.Size = new Size(69, 22);
            labelclientev.TabIndex = 162;
            labelclientev.Text = "Cliente:";
            // 
            // textBoxNombreP
            // 
            textBoxNombreP.Location = new Point(159, 51);
            textBoxNombreP.Margin = new Padding(3, 4, 3, 4);
            textBoxNombreP.Name = "textBoxNombreP";
            textBoxNombreP.Size = new Size(0, 32);
            textBoxNombreP.TabIndex = 152;
            // 
            // labelPreciounitario
            // 
            labelPreciounitario.AutoSize = true;
            labelPreciounitario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelPreciounitario.Location = new Point(16, 183);
            labelPreciounitario.Name = "labelPreciounitario";
            labelPreciounitario.Size = new Size(128, 22);
            labelPreciounitario.TabIndex = 145;
            labelPreciounitario.Text = "Precio unitario:";
            // 
            // labelNombreP
            // 
            labelNombreP.AutoSize = true;
            labelNombreP.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombreP.Location = new Point(57, 113);
            labelNombreP.Name = "labelNombreP";
            labelNombreP.Size = new Size(87, 22);
            labelNombreP.TabIndex = 139;
            labelNombreP.Text = "Producto:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarVenta);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1294, 83);
            panel1.TabIndex = 177;
            // 
            // labelRegistrarVenta
            // 
            labelRegistrarVenta.Dock = DockStyle.Fill;
            labelRegistrarVenta.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarVenta.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarVenta.Location = new Point(0, 0);
            labelRegistrarVenta.Name = "labelRegistrarVenta";
            labelRegistrarVenta.Size = new Size(1294, 83);
            labelRegistrarVenta.TabIndex = 137;
            labelRegistrarVenta.Text = "AGREGAR VENTA";
            labelRegistrarVenta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonBorrarVenta
            // 
            buttonBorrarVenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonBorrarVenta.FlatAppearance.BorderSize = 0;
            buttonBorrarVenta.FlatStyle = FlatStyle.Flat;
            buttonBorrarVenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonBorrarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonBorrarVenta.Image = (Image)resources.GetObject("buttonBorrarVenta.Image");
            buttonBorrarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonBorrarVenta.Location = new Point(800, 519);
            buttonBorrarVenta.Margin = new Padding(3, 4, 3, 4);
            buttonBorrarVenta.Name = "buttonBorrarVenta";
            buttonBorrarVenta.Size = new Size(119, 45);
            buttonBorrarVenta.TabIndex = 179;
            buttonBorrarVenta.Text = "Borrar";
            buttonBorrarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonBorrarVenta.UseVisualStyleBackColor = false;
            // 
            // buttonEditarApiario
            // 
            buttonEditarApiario.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarApiario.FlatAppearance.BorderSize = 0;
            buttonEditarApiario.FlatStyle = FlatStyle.Flat;
            buttonEditarApiario.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarApiario.ForeColor = SystemColors.ControlLightLight;
            buttonEditarApiario.Image = (Image)resources.GetObject("buttonEditarApiario.Image");
            buttonEditarApiario.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarApiario.Location = new Point(938, 519);
            buttonEditarApiario.Margin = new Padding(3, 4, 3, 4);
            buttonEditarApiario.Name = "buttonEditarApiario";
            buttonEditarApiario.Size = new Size(111, 45);
            buttonEditarApiario.TabIndex = 178;
            buttonEditarApiario.Text = "Editar";
            buttonEditarApiario.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarApiario.UseVisualStyleBackColor = false;
            // 
            // buttonGuardarVenta
            // 
            buttonGuardarVenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonGuardarVenta.FlatAppearance.BorderSize = 0;
            buttonGuardarVenta.FlatStyle = FlatStyle.Flat;
            buttonGuardarVenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonGuardarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonGuardarVenta.Image = (Image)resources.GetObject("buttonGuardarVenta.Image");
            buttonGuardarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonGuardarVenta.Location = new Point(1065, 519);
            buttonGuardarVenta.Margin = new Padding(3, 4, 3, 4);
            buttonGuardarVenta.Name = "buttonGuardarVenta";
            buttonGuardarVenta.Size = new Size(131, 45);
            buttonGuardarVenta.TabIndex = 180;
            buttonGuardarVenta.Text = "Guardar";
            buttonGuardarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonGuardarVenta.UseVisualStyleBackColor = false;
            // 
            // buttonAgregarVenta
            // 
            buttonAgregarVenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonAgregarVenta.FlatAppearance.BorderSize = 0;
            buttonAgregarVenta.FlatStyle = FlatStyle.Flat;
            buttonAgregarVenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonAgregarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonAgregarVenta.Image = (Image)resources.GetObject("buttonAgregarVenta.Image");
            buttonAgregarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonAgregarVenta.Location = new Point(435, 519);
            buttonAgregarVenta.Margin = new Padding(3, 4, 3, 4);
            buttonAgregarVenta.Name = "buttonAgregarVenta";
            buttonAgregarVenta.Size = new Size(131, 45);
            buttonAgregarVenta.TabIndex = 181;
            buttonAgregarVenta.Text = "Agregar";
            buttonAgregarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonAgregarVenta.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(912, 467);
            label5.Name = "label5";
            label5.Size = new Size(142, 22);
            label5.TabIndex = 185;
            label5.Text = "Total de la venta:";
            // 
            // textBox2
            // 
            textBox2.Enabled = false;
            textBox2.Location = new Point(1055, 465);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(142, 27);
            textBox2.TabIndex = 186;
            // 
            // checkBoxFactura
            // 
            checkBoxFactura.AutoSize = true;
            checkBoxFactura.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxFactura.Location = new Point(607, 465);
            checkBoxFactura.Margin = new Padding(3, 4, 3, 4);
            checkBoxFactura.Name = "checkBoxFactura";
            checkBoxFactura.Size = new Size(90, 26);
            checkBoxFactura.TabIndex = 187;
            checkBoxFactura.Text = "Factura";
            checkBoxFactura.UseVisualStyleBackColor = true;
            // 
            // FormVentaP
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 226, 203);
            ClientSize = new Size(1294, 589);
            Controls.Add(checkBoxFactura);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(buttonAgregarVenta);
            Controls.Add(buttonGuardarVenta);
            Controls.Add(buttonBorrarVenta);
            Controls.Add(buttonEditarApiario);
            Controls.Add(panel1);
            Controls.Add(groupBox2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormVentaP";
            Text = "ApiBee - Agregar venta";
            Load += FormVentaP_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCantidadProducto).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label labelRegistrarP;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn idproducto;
        private DataGridViewTextBoxColumn prodcutoventa;
        private DataGridViewTextBoxColumn cantidadventa;
        private DataGridViewTextBoxColumn montoventa;
        private GroupBox groupBox2;
        private ComboBox comboBox2;
        private NumericUpDown numericUpDownCantidadProducto;
        private Label label2;
        private ComboBox comboBoxUnidadP;
        private Label labelPreciounitario;
        private Label labelclientev;
        private TextBox textBoxNombreP;
        private Label labelNombreP;
        private TextBox textBox1;
        private Label label3;
        private NumericUpDown numericUpDownTotalVenta;
        private Panel panel1;
        private Label labelRegistrarVenta;
        private TextBox textBoxTotalVenta;
        private Button buttonBorrarVenta;
        private Button buttonEditarApiario;
        private Button buttonGuardarVenta;
        private Button buttonAgregarVenta;
        private DataGridViewTextBoxColumn ColumnIdVentaDetalle;
        private DataGridViewTextBoxColumn ColumnUnidad;
        private DataGridViewTextBoxColumn ColumnProductoVenta;
        private DataGridViewTextBoxColumn ColumnCantidadVenta;
        private DataGridViewTextBoxColumn ColumnUnitarioVenta;
        private Label label5;
        private TextBox textBox2;
        private CheckBox checkBoxFactura;
    }
}