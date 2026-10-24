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
            ColumnIdVentaDetalle = new DataGridViewTextBoxColumn();
            ColumnProductoVenta = new DataGridViewTextBoxColumn();
            ColumnIdP = new DataGridViewTextBoxColumn();
            ColumnUnitarioVenta = new DataGridViewTextBoxColumn();
            ColumnCantidadVenta = new DataGridViewTextBoxColumn();
            ColumnImporte = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            btnAgregarCliente = new Button();
            btnBuscarCliente = new Button();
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
            txtSubtotalVe = new TextBox();
            label6 = new Label();
            txtIvaVe = new TextBox();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVenta).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidadProductoVe).BeginInit();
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
            // dgvVenta
            // 
            dgvVenta.AllowUserToAddRows = false;
            dgvVenta.AllowUserToDeleteRows = false;
            dgvVenta.AllowUserToResizeRows = false;
            dgvVenta.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVenta.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvVenta.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvVenta.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvVenta.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVenta.Columns.AddRange(new DataGridViewColumn[] { ColumnIdVentaDetalle, ColumnProductoVenta, ColumnIdP, ColumnUnitarioVenta, ColumnCantidadVenta, ColumnImporte });
            dgvVenta.EnableHeadersVisualStyles = false;
            dgvVenta.GridColor = Color.FromArgb(217, 160, 139);
            dgvVenta.Location = new Point(597, 99);
            dgvVenta.MultiSelect = false;
            dgvVenta.Name = "dgvVenta";
            dgvVenta.ReadOnly = true;
            dgvVenta.RowHeadersVisible = false;
            dgvVenta.RowHeadersWidth = 51;
            dgvVenta.RowTemplate.Height = 29;
            dgvVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVenta.Size = new Size(673, 350);
            dgvVenta.TabIndex = 139;
            // 
            // ColumnIdVentaDetalle
            // 
            ColumnIdVentaDetalle.HeaderText = "ID";
            ColumnIdVentaDetalle.MinimumWidth = 6;
            ColumnIdVentaDetalle.Name = "ColumnIdVentaDetalle";
            ColumnIdVentaDetalle.ReadOnly = true;
            ColumnIdVentaDetalle.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnIdVentaDetalle.Visible = false;
            // 
            // ColumnProductoVenta
            // 
            ColumnProductoVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnProductoVenta.FillWeight = 135F;
            ColumnProductoVenta.HeaderText = "Producto";
            ColumnProductoVenta.MinimumWidth = 80;
            ColumnProductoVenta.Name = "ColumnProductoVenta";
            ColumnProductoVenta.ReadOnly = true;
            ColumnProductoVenta.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnIdP
            // 
            ColumnIdP.HeaderText = "Id P";
            ColumnIdP.MinimumWidth = 6;
            ColumnIdP.Name = "ColumnIdP";
            ColumnIdP.ReadOnly = true;
            ColumnIdP.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnIdP.Visible = false;
            // 
            // ColumnUnitarioVenta
            // 
            ColumnUnitarioVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnUnitarioVenta.FillWeight = 90F;
            ColumnUnitarioVenta.HeaderText = "Precio unitario";
            ColumnUnitarioVenta.MinimumWidth = 70;
            ColumnUnitarioVenta.Name = "ColumnUnitarioVenta";
            ColumnUnitarioVenta.ReadOnly = true;
            ColumnUnitarioVenta.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnCantidadVenta
            // 
            ColumnCantidadVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCantidadVenta.FillWeight = 80F;
            ColumnCantidadVenta.HeaderText = "Cantidad";
            ColumnCantidadVenta.MinimumWidth = 65;
            ColumnCantidadVenta.Name = "ColumnCantidadVenta";
            ColumnCantidadVenta.ReadOnly = true;
            ColumnCantidadVenta.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnImporte
            // 
            ColumnImporte.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnImporte.FillWeight = 90F;
            ColumnImporte.HeaderText = "Importe";
            ColumnImporte.MinimumWidth = 70;
            ColumnImporte.Name = "ColumnImporte";
            ColumnImporte.ReadOnly = true;
            ColumnImporte.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnAgregarCliente);
            groupBox2.Controls.Add(btnBuscarCliente);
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
            groupBox2.Location = new Point(24, 99);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(555, 497);
            groupBox2.TabIndex = 173;
            groupBox2.TabStop = false;
            // 
            // btnAgregarCliente
            // 
            btnAgregarCliente.BackColor = Color.FromArgb(166, 81, 73);
            btnAgregarCliente.FlatAppearance.BorderSize = 0;
            btnAgregarCliente.FlatStyle = FlatStyle.Flat;
            btnAgregarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnAgregarCliente.ForeColor = SystemColors.ControlLightLight;
            btnAgregarCliente.Image = Properties.Resources.agregarLogo;
            btnAgregarCliente.Location = new Point(512, 140);
            btnAgregarCliente.Margin = new Padding(3, 5, 3, 5);
            btnAgregarCliente.Name = "btnAgregarCliente";
            btnAgregarCliente.Size = new Size(33, 32);
            btnAgregarCliente.TabIndex = 190;
            btnAgregarCliente.UseVisualStyleBackColor = false;
            btnAgregarCliente.Click += btnAgregarCliente_Click;
            // 
            // btnBuscarCliente
            // 
            btnBuscarCliente.BackColor = Color.FromArgb(166, 81, 73);
            btnBuscarCliente.FlatAppearance.BorderSize = 0;
            btnBuscarCliente.FlatStyle = FlatStyle.Flat;
            btnBuscarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnBuscarCliente.ForeColor = SystemColors.ControlLightLight;
            btnBuscarCliente.Image = Properties.Resources.buscarIco;
            btnBuscarCliente.Location = new Point(473, 140);
            btnBuscarCliente.Margin = new Padding(3, 5, 3, 5);
            btnBuscarCliente.Name = "btnBuscarCliente";
            btnBuscarCliente.Size = new Size(33, 32);
            btnBuscarCliente.TabIndex = 188;
            btnBuscarCliente.UseVisualStyleBackColor = false;
            btnBuscarCliente.Click += btnBuscarCliente_Click;
            // 
            // txtStock
            // 
            txtStock.Enabled = false;
            txtStock.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtStock.Location = new Point(401, 204);
            txtStock.Margin = new Padding(3, 5, 3, 5);
            txtStock.MaxLength = 50;
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(74, 32);
            txtStock.TabIndex = 189;
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Enabled = false;
            txtNombreCliente.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtNombreCliente.Location = new Point(234, 140);
            txtNombreCliente.Margin = new Padding(3, 5, 3, 5);
            txtNombreCliente.MaxLength = 50;
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(233, 32);
            txtNombreCliente.TabIndex = 188;
            // 
            // txtIdCliente
            // 
            txtIdCliente.Enabled = false;
            txtIdCliente.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtIdCliente.Location = new Point(162, 140);
            txtIdCliente.Margin = new Padding(3, 5, 3, 5);
            txtIdCliente.MaxLength = 50;
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.Size = new Size(65, 32);
            txtIdCliente.TabIndex = 187;
            // 
            // dtpFechaV
            // 
            dtpFechaV.Location = new Point(162, 78);
            dtpFechaV.MaxDate = new DateTime(2024, 10, 23, 9, 0, 12, 0);
            dtpFechaV.Name = "dtpFechaV";
            dtpFechaV.Size = new Size(313, 32);
            dtpFechaV.TabIndex = 186;
            dtpFechaV.Value = new DateTime(2024, 10, 23, 0, 0, 0, 0);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(95, 85);
            label4.Name = "label4";
            label4.Size = new Size(61, 22);
            label4.TabIndex = 185;
            label4.Text = "Fecha:";
            // 
            // txtPrecioProductoVe
            // 
            txtPrecioProductoVe.Enabled = false;
            txtPrecioProductoVe.Location = new Point(162, 269);
            txtPrecioProductoVe.Margin = new Padding(3, 4, 3, 4);
            txtPrecioProductoVe.MaxLength = 999;
            txtPrecioProductoVe.Name = "txtPrecioProductoVe";
            txtPrecioProductoVe.Size = new Size(311, 32);
            txtPrecioProductoVe.TabIndex = 184;
            // 
            // txtTotalProductoVe
            // 
            txtTotalProductoVe.Enabled = false;
            txtTotalProductoVe.Location = new Point(162, 409);
            txtTotalProductoVe.MaxLength = 999;
            txtTotalProductoVe.Name = "txtTotalProductoVe";
            txtTotalProductoVe.Size = new Size(311, 32);
            txtTotalProductoVe.TabIndex = 183;
            txtTotalProductoVe.Text = "0.00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(107, 417);
            label3.Name = "label3";
            label3.Size = new Size(53, 22);
            label3.TabIndex = 178;
            label3.Text = "Total:";
            // 
            // cbxProductoVe
            // 
            cbxProductoVe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxProductoVe.FormattingEnabled = true;
            cbxProductoVe.Items.AddRange(new object[] { "relleno" });
            cbxProductoVe.Location = new Point(162, 204);
            cbxProductoVe.Name = "cbxProductoVe";
            cbxProductoVe.Size = new Size(231, 28);
            cbxProductoVe.TabIndex = 177;
            cbxProductoVe.SelectedIndexChanged += cbxProductoVe_SelectedIndexChanged;
            cbxProductoVe.SelectionChangeCommitted += cbxProductoVe_SelectionChangeCommitted;
            // 
            // nudCantidadProductoVe
            // 
            nudCantidadProductoVe.Location = new Point(162, 344);
            nudCantidadProductoVe.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudCantidadProductoVe.Name = "nudCantidadProductoVe";
            nudCantidadProductoVe.Size = new Size(312, 32);
            nudCantidadProductoVe.TabIndex = 175;
            nudCantidadProductoVe.ValueChanged += nudCantidadProductoVe_ValueChanged;
            nudCantidadProductoVe.KeyPress += nudCantidadProductoVe_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(77, 352);
            label2.Name = "label2";
            label2.Size = new Size(85, 22);
            label2.TabIndex = 175;
            label2.Text = "Cantidad:";
            // 
            // labelclientev
            // 
            labelclientev.AutoSize = true;
            labelclientev.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelclientev.Location = new Point(91, 146);
            labelclientev.Name = "labelclientev";
            labelclientev.Size = new Size(69, 22);
            labelclientev.TabIndex = 162;
            labelclientev.Text = "Cliente:";
            // 
            // textBoxNombreP
            // 
            textBoxNombreP.Location = new Point(161, 140);
            textBoxNombreP.Margin = new Padding(3, 4, 3, 4);
            textBoxNombreP.Name = "textBoxNombreP";
            textBoxNombreP.Size = new Size(0, 32);
            textBoxNombreP.TabIndex = 152;
            // 
            // labelPreciounitario
            // 
            labelPreciounitario.AutoSize = true;
            labelPreciounitario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelPreciounitario.Location = new Point(36, 276);
            labelPreciounitario.Name = "labelPreciounitario";
            labelPreciounitario.Size = new Size(128, 22);
            labelPreciounitario.TabIndex = 145;
            labelPreciounitario.Text = "Precio unitario:";
            // 
            // labelNombreP
            // 
            labelNombreP.AutoSize = true;
            labelNombreP.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombreP.Location = new Point(79, 208);
            labelNombreP.Name = "labelNombreP";
            labelNombreP.Size = new Size(87, 22);
            labelNombreP.TabIndex = 139;
            labelNombreP.Text = "Producto:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(166, 81, 73);
            panel1.Controls.Add(labelRegistrarVenta);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1294, 76);
            panel1.TabIndex = 177;
            // 
            // labelRegistrarVenta
            // 
            labelRegistrarVenta.Dock = DockStyle.Fill;
            labelRegistrarVenta.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarVenta.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarVenta.Location = new Point(0, 0);
            labelRegistrarVenta.Name = "labelRegistrarVenta";
            labelRegistrarVenta.Size = new Size(1294, 76);
            labelRegistrarVenta.TabIndex = 137;
            labelRegistrarVenta.Text = "AGREGAR VENTA";
            labelRegistrarVenta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBorrarVe
            // 
            btnBorrarVe.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBorrarVe.BackColor = Color.FromArgb(166, 81, 73);
            btnBorrarVe.FlatAppearance.BorderSize = 0;
            btnBorrarVe.FlatStyle = FlatStyle.Flat;
            btnBorrarVe.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnBorrarVe.ForeColor = SystemColors.ControlLightLight;
            btnBorrarVe.Image = (Image)resources.GetObject("btnBorrarVe.Image");
            btnBorrarVe.ImageAlign = ContentAlignment.MiddleLeft;
            btnBorrarVe.Location = new Point(713, 603);
            btnBorrarVe.Margin = new Padding(3, 4, 3, 4);
            btnBorrarVe.Name = "btnBorrarVe";
            btnBorrarVe.Size = new Size(119, 45);
            btnBorrarVe.TabIndex = 179;
            btnBorrarVe.Text = "Borrar";
            btnBorrarVe.TextAlign = ContentAlignment.MiddleRight;
            btnBorrarVe.UseVisualStyleBackColor = false;
            btnBorrarVe.Click += btnBorrarVe_Click;
            // 
            // btnGuardarVe
            // 
            btnGuardarVe.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGuardarVe.BackColor = Color.FromArgb(166, 81, 73);
            btnGuardarVe.FlatAppearance.BorderSize = 0;
            btnGuardarVe.FlatStyle = FlatStyle.Flat;
            btnGuardarVe.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarVe.ForeColor = SystemColors.ControlLightLight;
            btnGuardarVe.Image = (Image)resources.GetObject("btnGuardarVe.Image");
            btnGuardarVe.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarVe.Location = new Point(1139, 603);
            btnGuardarVe.Margin = new Padding(3, 4, 3, 4);
            btnGuardarVe.Name = "btnGuardarVe";
            btnGuardarVe.Size = new Size(131, 45);
            btnGuardarVe.TabIndex = 180;
            btnGuardarVe.Text = "Guardar";
            btnGuardarVe.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarVe.UseVisualStyleBackColor = false;
            btnGuardarVe.Click += btnGuardarVe_Click;
            // 
            // btnAgregarVe
            // 
            btnAgregarVe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarVe.BackColor = Color.FromArgb(166, 81, 73);
            btnAgregarVe.FlatAppearance.BorderSize = 0;
            btnAgregarVe.FlatStyle = FlatStyle.Flat;
            btnAgregarVe.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnAgregarVe.ForeColor = SystemColors.ControlLightLight;
            btnAgregarVe.Image = (Image)resources.GetObject("btnAgregarVe.Image");
            btnAgregarVe.ImageAlign = ContentAlignment.MiddleLeft;
            btnAgregarVe.Location = new Point(448, 603);
            btnAgregarVe.Margin = new Padding(3, 4, 3, 4);
            btnAgregarVe.Name = "btnAgregarVe";
            btnAgregarVe.Size = new Size(131, 45);
            btnAgregarVe.TabIndex = 181;
            btnAgregarVe.Text = "Agregar";
            btnAgregarVe.TextAlign = ContentAlignment.MiddleRight;
            btnAgregarVe.UseVisualStyleBackColor = false;
            btnAgregarVe.Click += btnAgregarVe_Click;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(963, 546);
            label5.Name = "label5";
            label5.Size = new Size(162, 22);
            label5.TabIndex = 185;
            label5.Text = "Total de la venta:  $";
            // 
            // txtTotalVe
            // 
            txtTotalVe.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtTotalVe.Enabled = false;
            txtTotalVe.Location = new Point(1128, 544);
            txtTotalVe.Margin = new Padding(3, 4, 3, 4);
            txtTotalVe.Name = "txtTotalVe";
            txtTotalVe.Size = new Size(142, 27);
            txtTotalVe.TabIndex = 186;
            // 
            // chkFacturaVe
            // 
            chkFacturaVe.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkFacturaVe.AutoSize = true;
            chkFacturaVe.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            chkFacturaVe.Location = new Point(597, 504);
            chkFacturaVe.Margin = new Padding(3, 4, 3, 4);
            chkFacturaVe.Name = "chkFacturaVe";
            chkFacturaVe.Size = new Size(90, 26);
            chkFacturaVe.TabIndex = 187;
            chkFacturaVe.Text = "Factura";
            chkFacturaVe.UseVisualStyleBackColor = true;
            chkFacturaVe.CheckedChanged += chkFacturaVe_CheckedChanged;
            // 
            // txtSubtotalVe
            // 
            txtSubtotalVe.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtSubtotalVe.Enabled = false;
            txtSubtotalVe.Location = new Point(1128, 467);
            txtSubtotalVe.Margin = new Padding(3, 4, 3, 4);
            txtSubtotalVe.Name = "txtSubtotalVe";
            txtSubtotalVe.Size = new Size(142, 27);
            txtSubtotalVe.TabIndex = 189;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(935, 469);
            label6.Name = "label6";
            label6.Size = new Size(190, 22);
            label6.TabIndex = 188;
            label6.Text = "Subtotal de la venta:  $";
            // 
            // txtIvaVe
            // 
            txtIvaVe.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtIvaVe.Enabled = false;
            txtIvaVe.Location = new Point(1128, 506);
            txtIvaVe.Margin = new Padding(3, 4, 3, 4);
            txtIvaVe.Name = "txtIvaVe";
            txtIvaVe.Size = new Size(142, 27);
            txtIvaVe.TabIndex = 191;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(1032, 508);
            label7.Name = "label7";
            label7.Size = new Size(93, 22);
            label7.TabIndex = 190;
            label7.Text = "IVA 16%  $";
            // 
            // FormVentaP
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1294, 681);
            Controls.Add(txtIvaVe);
            Controls.Add(label7);
            Controls.Add(txtSubtotalVe);
            Controls.Add(label6);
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
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormVentaP";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApiBee - Agregar venta";
            FormClosing += FormVentaP_FormClosing;
            Load += FormVentaP_Load;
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
        private Button btnAgregarCliente;
        private TextBox txtSubtotalVe;
        private Label label6;
        private TextBox txtIvaVe;
        private Label label7;
    }
}
