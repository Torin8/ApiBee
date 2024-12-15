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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVentaP));
            label1 = new Label();
            dgvVenta = new DataGridView();
            groupBox2 = new GroupBox();
            txtStock = new TextBox();
            txtNombreCliente = new TextBox();
            txtIdCliente = new TextBox();
            dtpFechaV = new DateTimePicker();
            label4 = new Label();
            txtPrecioProductoVe = new TextBox();
            txtTotalProductoVe = new TextBox();
            label3 = new Label();
            cbxProductoVe = new ComboBox();
            nudCantidadProductoVe = new NumericUpDown();
            label2 = new Label();
            labelclientev = new Label();
            textBoxNombreP = new TextBox();
            labelPreciounitario = new Label();
            labelNombreP = new Label();
            panel1 = new Panel();
            labelRegistrarVenta = new Label();
            btnBorrarVe = new Button();
            btnGuardarVe = new Button();
            btnAgregarVe = new Button();
            label5 = new Label();
            txtTotalVe = new TextBox();
            chkFacturaVe = new CheckBox();
            btnBuscarCliente = new Button();
            ColumnIdVentaDetalle = new DataGridViewTextBoxColumn();
            ColumnProductoVenta = new DataGridViewTextBoxColumn();
            ColumnIdP = new DataGridViewTextBoxColumn();
            ColumnUnitarioVenta = new DataGridViewTextBoxColumn();
            ColumnCantidadVenta = new DataGridViewTextBoxColumn();
            ColumnImporte = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvVenta).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidadProductoVe).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(282, 37);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 107;
            // 
            // dgvVenta
            // 
            dgvVenta.AllowUserToAddRows = false;
            dgvVenta.AllowUserToDeleteRows = false;
            dgvVenta.BackgroundColor = Color.FromArgb(243, 226, 203);
            dgvVenta.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvVenta.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVenta.Columns.AddRange(new DataGridViewColumn[] { ColumnIdVentaDetalle, ColumnProductoVenta, ColumnIdP, ColumnUnitarioVenta, ColumnCantidadVenta, ColumnImporte });
            dgvVenta.EnableHeadersVisualStyles = false;
            dgvVenta.GridColor = Color.FromArgb(243, 226, 203);
            dgvVenta.Location = new Point(522, 74);
            dgvVenta.Margin = new Padding(3, 2, 3, 2);
            dgvVenta.Name = "dgvVenta";
            dgvVenta.ReadOnly = true;
            dgvVenta.RowHeadersVisible = false;
            dgvVenta.RowHeadersWidth = 51;
            dgvVenta.RowTemplate.Height = 29;
            dgvVenta.Size = new Size(525, 259);
            dgvVenta.TabIndex = 139;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtStock);
            groupBox2.Controls.Add(txtNombreCliente);
            groupBox2.Controls.Add(txtIdCliente);
            groupBox2.Controls.Add(dtpFechaV);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtPrecioProductoVe);
            groupBox2.Controls.Add(txtTotalProductoVe);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(cbxProductoVe);
            groupBox2.Controls.Add(nudCantidadProductoVe);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(labelclientev);
            groupBox2.Controls.Add(textBoxNombreP);
            groupBox2.Controls.Add(labelPreciounitario);
            groupBox2.Controls.Add(labelNombreP);
            groupBox2.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox2.Location = new Point(53, 74);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(443, 332);
            groupBox2.TabIndex = 173;
            groupBox2.TabStop = false;
            // 
            // txtStock
            // 
            txtStock.Enabled = false;
            txtStock.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtStock.Location = new Point(349, 122);
            txtStock.Margin = new Padding(3, 4, 3, 4);
            txtStock.MaxLength = 50;
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(65, 27);
            txtStock.TabIndex = 189;
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Enabled = false;
            txtNombreCliente.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtNombreCliente.Location = new Point(206, 74);
            txtNombreCliente.Margin = new Padding(3, 4, 3, 4);
            txtNombreCliente.MaxLength = 50;
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(207, 27);
            txtNombreCliente.TabIndex = 188;
            // 
            // txtIdCliente
            // 
            txtIdCliente.Enabled = false;
            txtIdCliente.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtIdCliente.Location = new Point(143, 74);
            txtIdCliente.Margin = new Padding(3, 4, 3, 4);
            txtIdCliente.MaxLength = 50;
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.Size = new Size(57, 27);
            txtIdCliente.TabIndex = 187;
            // 
            // dtpFechaV
            // 
            dtpFechaV.Location = new Point(140, 28);
            dtpFechaV.Margin = new Padding(3, 2, 3, 2);
            dtpFechaV.MaxDate = new DateTime(2024, 10, 23, 9, 0, 12, 0);
            dtpFechaV.Name = "dtpFechaV";
            dtpFechaV.Size = new Size(274, 27);
            dtpFechaV.TabIndex = 186;
            dtpFechaV.Value = new DateTime(2024, 10, 23, 0, 0, 0, 0);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(81, 33);
            label4.Name = "label4";
            label4.Size = new Size(51, 18);
            label4.TabIndex = 185;
            label4.Text = "Fecha:";
            // 
            // txtPrecioProductoVe
            // 
            txtPrecioProductoVe.Enabled = false;
            txtPrecioProductoVe.Location = new Point(140, 171);
            txtPrecioProductoVe.MaxLength = 999;
            txtPrecioProductoVe.Name = "txtPrecioProductoVe";
            txtPrecioProductoVe.Size = new Size(273, 27);
            txtPrecioProductoVe.TabIndex = 184;
            // 
            // txtTotalProductoVe
            // 
            txtTotalProductoVe.Enabled = false;
            txtTotalProductoVe.Location = new Point(140, 276);
            txtTotalProductoVe.Margin = new Padding(3, 2, 3, 2);
            txtTotalProductoVe.MaxLength = 999;
            txtTotalProductoVe.Name = "txtTotalProductoVe";
            txtTotalProductoVe.Size = new Size(273, 27);
            txtTotalProductoVe.TabIndex = 183;
            txtTotalProductoVe.Text = "0.00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(92, 282);
            label3.Name = "label3";
            label3.Size = new Size(45, 18);
            label3.TabIndex = 178;
            label3.Text = "Total:";
            // 
            // cbxProductoVe
            // 
            cbxProductoVe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxProductoVe.FormattingEnabled = true;
            cbxProductoVe.Items.AddRange(new object[] { "relleno" });
            cbxProductoVe.Location = new Point(140, 122);
            cbxProductoVe.Margin = new Padding(3, 2, 3, 2);
            cbxProductoVe.Name = "cbxProductoVe";
            cbxProductoVe.Size = new Size(203, 24);
            cbxProductoVe.TabIndex = 177;
            cbxProductoVe.SelectedIndexChanged += cbxProductoVe_SelectedIndexChanged;
            cbxProductoVe.SelectionChangeCommitted += cbxProductoVe_SelectionChangeCommitted;
            // 
            // nudCantidadProductoVe
            // 
            nudCantidadProductoVe.Location = new Point(140, 227);
            nudCantidadProductoVe.Margin = new Padding(3, 2, 3, 2);
            nudCantidadProductoVe.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudCantidadProductoVe.Name = "nudCantidadProductoVe";
            nudCantidadProductoVe.Size = new Size(273, 27);
            nudCantidadProductoVe.TabIndex = 175;
            nudCantidadProductoVe.ValueChanged += nudCantidadProductoVe_ValueChanged;
            nudCantidadProductoVe.KeyPress += nudCantidadProductoVe_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(66, 233);
            label2.Name = "label2";
            label2.Size = new Size(71, 18);
            label2.TabIndex = 175;
            label2.Text = "Cantidad:";
            // 
            // labelclientev
            // 
            labelclientev.AutoSize = true;
            labelclientev.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelclientev.Location = new Point(78, 79);
            labelclientev.Name = "labelclientev";
            labelclientev.Size = new Size(59, 18);
            labelclientev.TabIndex = 162;
            labelclientev.Text = "Cliente:";
            // 
            // textBoxNombreP
            // 
            textBoxNombreP.Location = new Point(139, 74);
            textBoxNombreP.Name = "textBoxNombreP";
            textBoxNombreP.Size = new Size(0, 27);
            textBoxNombreP.TabIndex = 152;
            // 
            // labelPreciounitario
            // 
            labelPreciounitario.AutoSize = true;
            labelPreciounitario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelPreciounitario.Location = new Point(30, 176);
            labelPreciounitario.Name = "labelPreciounitario";
            labelPreciounitario.Size = new Size(107, 18);
            labelPreciounitario.TabIndex = 145;
            labelPreciounitario.Text = "Precio unitario:";
            // 
            // labelNombreP
            // 
            labelNombreP.AutoSize = true;
            labelNombreP.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombreP.Location = new Point(67, 125);
            labelNombreP.Name = "labelNombreP";
            labelNombreP.Size = new Size(70, 18);
            labelNombreP.TabIndex = 139;
            labelNombreP.Text = "Producto:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarVenta);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1132, 62);
            panel1.TabIndex = 177;
            // 
            // labelRegistrarVenta
            // 
            labelRegistrarVenta.Dock = DockStyle.Fill;
            labelRegistrarVenta.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarVenta.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarVenta.Location = new Point(0, 0);
            labelRegistrarVenta.Name = "labelRegistrarVenta";
            labelRegistrarVenta.Size = new Size(1132, 62);
            labelRegistrarVenta.TabIndex = 137;
            labelRegistrarVenta.Text = "AGREGAR VENTA";
            labelRegistrarVenta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBorrarVe
            // 
            btnBorrarVe.BackColor = Color.FromArgb(175, 73, 73);
            btnBorrarVe.FlatAppearance.BorderSize = 0;
            btnBorrarVe.FlatStyle = FlatStyle.Flat;
            btnBorrarVe.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnBorrarVe.ForeColor = SystemColors.ControlLightLight;
            btnBorrarVe.Image = (Image)resources.GetObject("btnBorrarVe.Image");
            btnBorrarVe.ImageAlign = ContentAlignment.MiddleLeft;
            btnBorrarVe.Location = new Point(622, 422);
            btnBorrarVe.Name = "btnBorrarVe";
            btnBorrarVe.Size = new Size(104, 34);
            btnBorrarVe.TabIndex = 179;
            btnBorrarVe.Text = "Borrar";
            btnBorrarVe.TextAlign = ContentAlignment.MiddleRight;
            btnBorrarVe.UseVisualStyleBackColor = false;
            btnBorrarVe.Click += btnBorrarVe_Click;
            // 
            // btnGuardarVe
            // 
            btnGuardarVe.BackColor = Color.FromArgb(175, 73, 73);
            btnGuardarVe.FlatAppearance.BorderSize = 0;
            btnGuardarVe.FlatStyle = FlatStyle.Flat;
            btnGuardarVe.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarVe.ForeColor = SystemColors.ControlLightLight;
            btnGuardarVe.Image = (Image)resources.GetObject("btnGuardarVe.Image");
            btnGuardarVe.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarVe.Location = new Point(936, 422);
            btnGuardarVe.Name = "btnGuardarVe";
            btnGuardarVe.Size = new Size(115, 34);
            btnGuardarVe.TabIndex = 180;
            btnGuardarVe.Text = "Guardar";
            btnGuardarVe.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarVe.UseVisualStyleBackColor = false;
            btnGuardarVe.Click += btnGuardarVe_Click;
            // 
            // btnAgregarVe
            // 
            btnAgregarVe.BackColor = Color.FromArgb(175, 73, 73);
            btnAgregarVe.FlatAppearance.BorderSize = 0;
            btnAgregarVe.FlatStyle = FlatStyle.Flat;
            btnAgregarVe.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnAgregarVe.ForeColor = SystemColors.ControlLightLight;
            btnAgregarVe.Image = (Image)resources.GetObject("btnAgregarVe.Image");
            btnAgregarVe.ImageAlign = ContentAlignment.MiddleLeft;
            btnAgregarVe.Location = new Point(385, 422);
            btnAgregarVe.Name = "btnAgregarVe";
            btnAgregarVe.Size = new Size(115, 34);
            btnAgregarVe.TabIndex = 181;
            btnAgregarVe.Text = "Agregar";
            btnAgregarVe.TextAlign = ContentAlignment.MiddleRight;
            btnAgregarVe.UseVisualStyleBackColor = false;
            btnAgregarVe.Click += btnAgregarVe_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(798, 350);
            label5.Name = "label5";
            label5.Size = new Size(121, 18);
            label5.TabIndex = 185;
            label5.Text = "Total de la venta:";
            // 
            // txtTotalVe
            // 
            txtTotalVe.Enabled = false;
            txtTotalVe.Location = new Point(923, 349);
            txtTotalVe.Name = "txtTotalVe";
            txtTotalVe.Size = new Size(125, 23);
            txtTotalVe.TabIndex = 186;
            // 
            // chkFacturaVe
            // 
            chkFacturaVe.AutoSize = true;
            chkFacturaVe.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            chkFacturaVe.Location = new Point(531, 349);
            chkFacturaVe.Name = "chkFacturaVe";
            chkFacturaVe.Size = new Size(76, 22);
            chkFacturaVe.TabIndex = 187;
            chkFacturaVe.Text = "Factura";
            chkFacturaVe.UseVisualStyleBackColor = true;
            chkFacturaVe.CheckedChanged += chkFacturaVe_CheckedChanged;
            // 
            // btnBuscarCliente
            // 
            btnBuscarCliente.BackColor = Color.FromArgb(175, 73, 73);
            btnBuscarCliente.FlatAppearance.BorderSize = 0;
            btnBuscarCliente.FlatStyle = FlatStyle.Flat;
            btnBuscarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnBuscarCliente.ForeColor = SystemColors.ControlLightLight;
            btnBuscarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscarCliente.Location = new Point(209, 422);
            btnBuscarCliente.Margin = new Padding(3, 4, 3, 4);
            btnBuscarCliente.Name = "btnBuscarCliente";
            btnBuscarCliente.Size = new Size(170, 34);
            btnBuscarCliente.TabIndex = 188;
            btnBuscarCliente.Text = "Buscar cliente";
            btnBuscarCliente.UseVisualStyleBackColor = false;
            btnBuscarCliente.Click += btnBuscarCliente_Click;
            // 
            // ColumnIdVentaDetalle
            // 
            ColumnIdVentaDetalle.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnIdVentaDetalle.HeaderText = "ID";
            ColumnIdVentaDetalle.MinimumWidth = 6;
            ColumnIdVentaDetalle.Name = "ColumnIdVentaDetalle";
            ColumnIdVentaDetalle.ReadOnly = true;
            ColumnIdVentaDetalle.Visible = false;
            ColumnIdVentaDetalle.Width = 26;
            // 
            // ColumnProductoVenta
            // 
            ColumnProductoVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnProductoVenta.HeaderText = "Producto";
            ColumnProductoVenta.MinimumWidth = 6;
            ColumnProductoVenta.Name = "ColumnProductoVenta";
            ColumnProductoVenta.ReadOnly = true;
            // 
            // ColumnIdP
            // 
            ColumnIdP.HeaderText = "Id P";
            ColumnIdP.Name = "ColumnIdP";
            ColumnIdP.ReadOnly = true;
            ColumnIdP.Visible = false;
            // 
            // ColumnUnitarioVenta
            // 
            ColumnUnitarioVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnUnitarioVenta.HeaderText = "Precio unitario";
            ColumnUnitarioVenta.MinimumWidth = 6;
            ColumnUnitarioVenta.Name = "ColumnUnitarioVenta";
            ColumnUnitarioVenta.ReadOnly = true;
            // 
            // ColumnCantidadVenta
            // 
            ColumnCantidadVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCantidadVenta.HeaderText = "Cantidad";
            ColumnCantidadVenta.MinimumWidth = 6;
            ColumnCantidadVenta.Name = "ColumnCantidadVenta";
            ColumnCantidadVenta.ReadOnly = true;
            // 
            // ColumnImporte
            // 
            ColumnImporte.HeaderText = "Importe";
            ColumnImporte.MinimumWidth = 6;
            ColumnImporte.Name = "ColumnImporte";
            ColumnImporte.ReadOnly = true;
            ColumnImporte.Width = 125;
            // 
            // FormVentaP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 226, 203);
            ClientSize = new Size(1132, 474);
            Controls.Add(btnBuscarCliente);
            Controls.Add(chkFacturaVe);
            Controls.Add(txtTotalVe);
            Controls.Add(label5);
            Controls.Add(btnAgregarVe);
            Controls.Add(btnGuardarVe);
            Controls.Add(btnBorrarVe);
            Controls.Add(panel1);
            Controls.Add(groupBox2);
            Controls.Add(dgvVenta);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormVentaP";
            Text = "ApiBee - Agregar venta";
            FormClosing += FormVentaP_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dgvVenta).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidadProductoVe).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label labelRegistrarP;
        private DataGridView dgvVenta;
        private DataGridViewTextBoxColumn idproducto;
        private DataGridViewTextBoxColumn prodcutoventa;
        private DataGridViewTextBoxColumn cantidadventa;
        private DataGridViewTextBoxColumn montoventa;
        private GroupBox groupBox2;
        private ComboBox cbxProductoVe;
        private NumericUpDown nudCantidadProductoVe;
        private Label label2;
        private Label labelPreciounitario;
        private Label labelclientev;
        private TextBox textBoxNombreP;
        private Label labelNombreP;
        private TextBox txtPrecioProductoVe;
        private Label label3;
        private NumericUpDown numericUpDownTotalVenta;
        private Panel panel1;
        private Label labelRegistrarVenta;
        private TextBox txtTotalProductoVe;
        private Button btnBorrarVe;
        private Button btnGuardarVe;
        private Button btnAgregarVe;
        private Label label5;
        private TextBox txtTotalVe;
        private CheckBox chkFacturaVe;
        private DateTimePicker dtpFechaV;
        private Label label4;
        private TextBox txtNombreCliente;
        private TextBox txtIdCliente;
        private Button btnBuscarCliente;
        private TextBox txtStock;
        private DataGridViewTextBoxColumn ColumnIdVentaDetalle;
        private DataGridViewTextBoxColumn ColumnProductoVenta;
        private DataGridViewTextBoxColumn ColumnIdP;
        private DataGridViewTextBoxColumn ColumnUnitarioVenta;
        private DataGridViewTextBoxColumn ColumnCantidadVenta;
        private DataGridViewTextBoxColumn ColumnImporte;
    }
}