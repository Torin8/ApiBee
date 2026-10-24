namespace ApiBee
{
    partial class FormVerVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerVentas));
            dgvVe = new DataGridView();
            ColumnId = new DataGridViewTextBoxColumn();
            ColumnFechaVenta = new DataGridViewTextBoxColumn();
            ColumnClienteVenta = new DataGridViewTextBoxColumn();
            ColumnSubtotalVenta = new DataGridViewTextBoxColumn();
            ColumnFacturaVenta = new DataGridViewTextBoxColumn();
            ColumnTotalVenta = new DataGridViewTextBoxColumn();
            cbxBuscarPorVe = new ComboBox();
            label5 = new Label();
            txtBuscarVe = new TextBox();
            label4 = new Label();
            cbxOrdenVe = new ComboBox();
            label2 = new Label();
            cbxOrdenarVe = new ComboBox();
            label3 = new Label();
            cbxVerVe = new ComboBox();
            label6 = new Label();
            buttonInhabilitarVenta = new Button();
            buttonEditarVenta = new Button();
            btnReporte = new Button();
            btnFactura = new Button();
            btnHabilitar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvVe).BeginInit();
            SuspendLayout();
            // 
            // dgvVe
            // 
            dgvVe.AllowUserToAddRows = false;
            dgvVe.AllowUserToDeleteRows = false;
            dgvVe.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvVe.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvVe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvVe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVe.Columns.AddRange(new DataGridViewColumn[] { ColumnId, ColumnFechaVenta, ColumnClienteVenta, ColumnSubtotalVenta, ColumnFacturaVenta, ColumnTotalVenta });
            dgvVe.EnableHeadersVisualStyles = false;
            dgvVe.GridColor = Color.FromArgb(217, 160, 139);
            dgvVe.Location = new Point(25, 188);
            dgvVe.Margin = new Padding(3, 4, 3, 4);
            dgvVe.MultiSelect = false;
            dgvVe.Name = "dgvVe";
            dgvVe.ReadOnly = true;
            dgvVe.RowHeadersVisible = false;
            dgvVe.RowHeadersWidth = 51;
            dgvVe.RowTemplate.Height = 25;
            dgvVe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVe.Size = new Size(1152, 432);
            dgvVe.TabIndex = 4;
            dgvVe.CellClick += dgvVe_CellClick;
            dgvVe.CellDoubleClick += dgvVe_CellDoubleClick;
            // 
            // ColumnId
            // 
            ColumnId.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnId.HeaderText = "ID";
            ColumnId.MinimumWidth = 6;
            ColumnId.Name = "ColumnId";
            ColumnId.ReadOnly = true;
            ColumnId.Resizable = DataGridViewTriState.False;
            ColumnId.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnId.Width = 32;
            // 
            // ColumnFechaVenta
            // 
            ColumnFechaVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFechaVenta.HeaderText = "Fecha";
            ColumnFechaVenta.MinimumWidth = 6;
            ColumnFechaVenta.Name = "ColumnFechaVenta";
            ColumnFechaVenta.ReadOnly = true;
            ColumnFechaVenta.Resizable = DataGridViewTriState.False;
            ColumnFechaVenta.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnClienteVenta
            // 
            ColumnClienteVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnClienteVenta.HeaderText = "Cliente";
            ColumnClienteVenta.MinimumWidth = 6;
            ColumnClienteVenta.Name = "ColumnClienteVenta";
            ColumnClienteVenta.ReadOnly = true;
            ColumnClienteVenta.Resizable = DataGridViewTriState.False;
            ColumnClienteVenta.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnSubtotalVenta
            // 
            ColumnSubtotalVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnSubtotalVenta.HeaderText = "Subtotal";
            ColumnSubtotalVenta.MinimumWidth = 6;
            ColumnSubtotalVenta.Name = "ColumnSubtotalVenta";
            ColumnSubtotalVenta.ReadOnly = true;
            ColumnSubtotalVenta.Resizable = DataGridViewTriState.False;
            ColumnSubtotalVenta.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnFacturaVenta
            // 
            ColumnFacturaVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFacturaVenta.HeaderText = "Factura";
            ColumnFacturaVenta.MinimumWidth = 6;
            ColumnFacturaVenta.Name = "ColumnFacturaVenta";
            ColumnFacturaVenta.ReadOnly = true;
            ColumnFacturaVenta.Resizable = DataGridViewTriState.False;
            ColumnFacturaVenta.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnTotalVenta
            // 
            ColumnTotalVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTotalVenta.HeaderText = "Total";
            ColumnTotalVenta.MinimumWidth = 6;
            ColumnTotalVenta.Name = "ColumnTotalVenta";
            ColumnTotalVenta.ReadOnly = true;
            ColumnTotalVenta.Resizable = DataGridViewTriState.False;
            ColumnTotalVenta.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // cbxBuscarPorVe
            // 
            cbxBuscarPorVe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorVe.FormattingEnabled = true;
            cbxBuscarPorVe.Items.AddRange(new object[] { "CLIENTE", "FACTURA", "FECHA", "ID", "TOTAL" });
            cbxBuscarPorVe.Location = new Point(258, 129);
            cbxBuscarPorVe.Name = "cbxBuscarPorVe";
            cbxBuscarPorVe.Size = new Size(177, 28);
            cbxBuscarPorVe.Sorted = true;
            cbxBuscarPorVe.TabIndex = 102;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(258, 103);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 101;
            label5.Text = "Buscar por:";
            // 
            // txtBuscarVe
            // 
            txtBuscarVe.Location = new Point(45, 129);
            txtBuscarVe.Name = "txtBuscarVe";
            txtBuscarVe.Size = new Size(181, 27);
            txtBuscarVe.TabIndex = 100;
            txtBuscarVe.KeyPress += txtBuscarVe_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(45, 103);
            label4.Name = "label4";
            label4.Size = new Size(70, 22);
            label4.TabIndex = 99;
            label4.Text = "Buscar:";
            // 
            // cbxOrdenVe
            // 
            cbxOrdenVe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenVe.FormattingEnabled = true;
            cbxOrdenVe.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenVe.Location = new Point(894, 129);
            cbxOrdenVe.Name = "cbxOrdenVe";
            cbxOrdenVe.Size = new Size(189, 28);
            cbxOrdenVe.Sorted = true;
            cbxOrdenVe.TabIndex = 98;
            cbxOrdenVe.SelectedIndexChanged += cbxOrdenVe_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(894, 103);
            label2.Name = "label2";
            label2.Size = new Size(62, 22);
            label2.TabIndex = 97;
            label2.Text = "Orden:";
            // 
            // cbxOrdenarVe
            // 
            cbxOrdenarVe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarVe.FormattingEnabled = true;
            cbxOrdenarVe.Items.AddRange(new object[] { "CLIENTE", "FACTURA", "FECHA", "ID", "TOTAL" });
            cbxOrdenarVe.Location = new Point(672, 129);
            cbxOrdenarVe.Name = "cbxOrdenarVe";
            cbxOrdenarVe.Size = new Size(189, 28);
            cbxOrdenarVe.Sorted = true;
            cbxOrdenarVe.TabIndex = 96;
            cbxOrdenarVe.SelectedIndexChanged += cbxOrdenarVe_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(672, 103);
            label3.Name = "label3";
            label3.Size = new Size(108, 22);
            label3.TabIndex = 95;
            label3.Text = "Ordenar por:";
            // 
            // cbxVerVe
            // 
            cbxVerVe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerVe.FormattingEnabled = true;
            cbxVerVe.Items.AddRange(new object[] { "Con Factura", "Habilitadas", "Inhabilitadas", "Sin Factura" });
            cbxVerVe.Location = new Point(463, 129);
            cbxVerVe.Name = "cbxVerVe";
            cbxVerVe.Size = new Size(177, 28);
            cbxVerVe.Sorted = true;
            cbxVerVe.TabIndex = 94;
            cbxVerVe.SelectedIndexChanged += cbxVerVe_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(463, 103);
            label6.Name = "label6";
            label6.Size = new Size(96, 22);
            label6.TabIndex = 93;
            label6.Text = "Ver ventas:";
            // 
            // buttonInhabilitarVenta
            // 
            buttonInhabilitarVenta.BackColor = Color.FromArgb(166, 81, 73);
            buttonInhabilitarVenta.FlatAppearance.BorderSize = 0;
            buttonInhabilitarVenta.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarVenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarVenta.Image = (Image)resources.GetObject("buttonInhabilitarVenta.Image");
            buttonInhabilitarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarVenta.Location = new Point(851, 655);
            buttonInhabilitarVenta.Margin = new Padding(3, 4, 3, 4);
            buttonInhabilitarVenta.Name = "buttonInhabilitarVenta";
            buttonInhabilitarVenta.Size = new Size(154, 45);
            buttonInhabilitarVenta.TabIndex = 104;
            buttonInhabilitarVenta.Text = "Inhabilitar";
            buttonInhabilitarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarVenta.UseVisualStyleBackColor = false;
            buttonInhabilitarVenta.Click += buttonInhabilitarVenta_Click;
            // 
            // buttonEditarVenta
            // 
            buttonEditarVenta.BackColor = Color.FromArgb(166, 81, 73);
            buttonEditarVenta.FlatAppearance.BorderSize = 0;
            buttonEditarVenta.FlatStyle = FlatStyle.Flat;
            buttonEditarVenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonEditarVenta.Image = (Image)resources.GetObject("buttonEditarVenta.Image");
            buttonEditarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarVenta.Location = new Point(1013, 655);
            buttonEditarVenta.Margin = new Padding(3, 4, 3, 4);
            buttonEditarVenta.Name = "buttonEditarVenta";
            buttonEditarVenta.RightToLeft = RightToLeft.No;
            buttonEditarVenta.Size = new Size(165, 45);
            buttonEditarVenta.TabIndex = 103;
            buttonEditarVenta.Text = "Ver detalles";
            buttonEditarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarVenta.UseVisualStyleBackColor = false;
            buttonEditarVenta.Click += buttonEditarVenta_Click;
            // 
            // btnReporte
            // 
            btnReporte.BackColor = Color.FromArgb(166, 81, 73);
            btnReporte.FlatAppearance.BorderSize = 0;
            btnReporte.FlatStyle = FlatStyle.Flat;
            btnReporte.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnReporte.ForeColor = SystemColors.ControlLightLight;
            btnReporte.Image = (Image)resources.GetObject("btnReporte.Image");
            btnReporte.ImageAlign = ContentAlignment.MiddleLeft;
            btnReporte.Location = new Point(711, 655);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(134, 45);
            btnReporte.TabIndex = 193;
            btnReporte.Text = "Reporte";
            btnReporte.TextAlign = ContentAlignment.MiddleRight;
            btnReporte.UseVisualStyleBackColor = false;
            btnReporte.Click += btnReporte_Click;
            // 
            // btnFactura
            // 
            btnFactura.BackColor = Color.FromArgb(166, 81, 73);
            btnFactura.FlatAppearance.BorderSize = 0;
            btnFactura.FlatStyle = FlatStyle.Flat;
            btnFactura.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnFactura.ForeColor = SystemColors.ControlLightLight;
            btnFactura.Image = (Image)resources.GetObject("btnFactura.Image");
            btnFactura.ImageAlign = ContentAlignment.MiddleLeft;
            btnFactura.Location = new Point(571, 655);
            btnFactura.Name = "btnFactura";
            btnFactura.Size = new Size(134, 45);
            btnFactura.TabIndex = 194;
            btnFactura.Text = "Factura";
            btnFactura.TextAlign = ContentAlignment.MiddleRight;
            btnFactura.UseVisualStyleBackColor = false;
            btnFactura.Click += btnFactura_Click;
            // 
            // btnHabilitar
            // 
            btnHabilitar.BackColor = Color.FromArgb(166, 81, 73);
            btnHabilitar.FlatAppearance.BorderSize = 0;
            btnHabilitar.FlatStyle = FlatStyle.Flat;
            btnHabilitar.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnHabilitar.ForeColor = SystemColors.ControlLightLight;
            btnHabilitar.Image = Properties.Resources.agregarLogo;
            btnHabilitar.ImageAlign = ContentAlignment.MiddleLeft;
            btnHabilitar.Location = new Point(427, 655);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(138, 45);
            btnHabilitar.TabIndex = 195;
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.TextAlign = ContentAlignment.MiddleRight;
            btnHabilitar.UseVisualStyleBackColor = false;
            btnHabilitar.Click += btnHabilitar_Click;
            // 
            // FormVerVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1584, 731);
            Controls.Add(btnHabilitar);
            Controls.Add(btnFactura);
            Controls.Add(btnReporte);
            Controls.Add(buttonInhabilitarVenta);
            Controls.Add(buttonEditarVenta);
            Controls.Add(cbxBuscarPorVe);
            Controls.Add(label5);
            Controls.Add(txtBuscarVe);
            Controls.Add(label4);
            Controls.Add(cbxOrdenVe);
            Controls.Add(label2);
            Controls.Add(cbxOrdenarVe);
            Controls.Add(label3);
            Controls.Add(cbxVerVe);
            Controls.Add(label6);
            Controls.Add(dgvVe);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormVerVentas";
            Text = "FormVerVentas";
            Load += FormVerVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvVe;
        private ComboBox cbxBuscarPorVe;
        private Label label5;
        private TextBox txtBuscarVe;
        private Label label4;
        private ComboBox cbxOrdenVe;
        private Label label2;
        private ComboBox cbxOrdenarVe;
        private Label label3;
        private ComboBox cbxVerVe;
        private Label label6;
        private Button buttonInhabilitarVenta;
        private Button buttonEditarVenta;
        private Button btnReporte;
        private Button btnFactura;
        private DataGridViewTextBoxColumn ColumnId;
        private DataGridViewTextBoxColumn ColumnFechaVenta;
        private DataGridViewTextBoxColumn ColumnClienteVenta;
        private DataGridViewTextBoxColumn ColumnSubtotalVenta;
        private DataGridViewTextBoxColumn ColumnFacturaVenta;
        private DataGridViewTextBoxColumn ColumnTotalVenta;
        private Button btnHabilitar;
    }
}