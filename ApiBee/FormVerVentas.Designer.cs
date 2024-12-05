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
            ((System.ComponentModel.ISupportInitialize)dgvVe).BeginInit();
            SuspendLayout();
            // 
            // dgvVe
            // 
            dgvVe.AllowUserToAddRows = false;
            dgvVe.AllowUserToDeleteRows = false;
            dgvVe.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvVe.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvVe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvVe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVe.Columns.AddRange(new DataGridViewColumn[] { ColumnId, ColumnFechaVenta, ColumnClienteVenta, ColumnSubtotalVenta, ColumnFacturaVenta, ColumnTotalVenta });
            dgvVe.EnableHeadersVisualStyles = false;
            dgvVe.GridColor = Color.FromArgb(220, 173, 141);
            dgvVe.Location = new Point(22, 141);
            dgvVe.Name = "dgvVe";
            dgvVe.ReadOnly = true;
            dgvVe.RowHeadersVisible = false;
            dgvVe.RowHeadersWidth = 51;
            dgvVe.RowTemplate.Height = 25;
            dgvVe.Size = new Size(1008, 324);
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
            ColumnId.Width = 45;
            // 
            // ColumnFechaVenta
            // 
            ColumnFechaVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFechaVenta.HeaderText = "Fecha";
            ColumnFechaVenta.MinimumWidth = 6;
            ColumnFechaVenta.Name = "ColumnFechaVenta";
            ColumnFechaVenta.ReadOnly = true;
            ColumnFechaVenta.Resizable = DataGridViewTriState.False;
            // 
            // ColumnClienteVenta
            // 
            ColumnClienteVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnClienteVenta.HeaderText = "Cliente";
            ColumnClienteVenta.MinimumWidth = 6;
            ColumnClienteVenta.Name = "ColumnClienteVenta";
            ColumnClienteVenta.ReadOnly = true;
            ColumnClienteVenta.Resizable = DataGridViewTriState.False;
            // 
            // ColumnSubtotalVenta
            // 
            ColumnSubtotalVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnSubtotalVenta.HeaderText = "Subtotal";
            ColumnSubtotalVenta.MinimumWidth = 6;
            ColumnSubtotalVenta.Name = "ColumnSubtotalVenta";
            ColumnSubtotalVenta.ReadOnly = true;
            ColumnSubtotalVenta.Resizable = DataGridViewTriState.False;
            // 
            // ColumnFacturaVenta
            // 
            ColumnFacturaVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFacturaVenta.HeaderText = "Factura";
            ColumnFacturaVenta.MinimumWidth = 6;
            ColumnFacturaVenta.Name = "ColumnFacturaVenta";
            ColumnFacturaVenta.ReadOnly = true;
            ColumnFacturaVenta.Resizable = DataGridViewTriState.False;
            // 
            // ColumnTotalVenta
            // 
            ColumnTotalVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTotalVenta.HeaderText = "Total";
            ColumnTotalVenta.MinimumWidth = 6;
            ColumnTotalVenta.Name = "ColumnTotalVenta";
            ColumnTotalVenta.ReadOnly = true;
            ColumnTotalVenta.Resizable = DataGridViewTriState.False;
            // 
            // cbxBuscarPorVe
            // 
            cbxBuscarPorVe.FormattingEnabled = true;
            cbxBuscarPorVe.Items.AddRange(new object[] { "CLIENTE", "FACTURA", "FECHA", "ID", "TOTAL" });
            cbxBuscarPorVe.Location = new Point(226, 97);
            cbxBuscarPorVe.Margin = new Padding(3, 2, 3, 2);
            cbxBuscarPorVe.Name = "cbxBuscarPorVe";
            cbxBuscarPorVe.Size = new Size(155, 23);
            cbxBuscarPorVe.Sorted = true;
            cbxBuscarPorVe.TabIndex = 102;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(226, 77);
            label5.Name = "label5";
            label5.Size = new Size(82, 18);
            label5.TabIndex = 101;
            label5.Text = "Buscar por:";
            // 
            // txtBuscarVe
            // 
            txtBuscarVe.Location = new Point(39, 97);
            txtBuscarVe.Margin = new Padding(3, 2, 3, 2);
            txtBuscarVe.Name = "txtBuscarVe";
            txtBuscarVe.Size = new Size(159, 23);
            txtBuscarVe.TabIndex = 100;
            txtBuscarVe.KeyPress += txtBuscarVe_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(39, 77);
            label4.Name = "label4";
            label4.Size = new Size(57, 18);
            label4.TabIndex = 99;
            label4.Text = "Buscar:";
            // 
            // cbxOrdenVe
            // 
            cbxOrdenVe.FormattingEnabled = true;
            cbxOrdenVe.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenVe.Location = new Point(782, 97);
            cbxOrdenVe.Margin = new Padding(3, 2, 3, 2);
            cbxOrdenVe.Name = "cbxOrdenVe";
            cbxOrdenVe.Size = new Size(166, 23);
            cbxOrdenVe.Sorted = true;
            cbxOrdenVe.TabIndex = 98;
            cbxOrdenVe.SelectedIndexChanged += cbxOrdenVe_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(782, 77);
            label2.Name = "label2";
            label2.Size = new Size(51, 18);
            label2.TabIndex = 97;
            label2.Text = "Orden:";
            // 
            // cbxOrdenarVe
            // 
            cbxOrdenarVe.FormattingEnabled = true;
            cbxOrdenarVe.Items.AddRange(new object[] { "CLIENTE", "FACTURA", "FECHA", "ID", "TOTAL" });
            cbxOrdenarVe.Location = new Point(588, 97);
            cbxOrdenarVe.Margin = new Padding(3, 2, 3, 2);
            cbxOrdenarVe.Name = "cbxOrdenarVe";
            cbxOrdenarVe.Size = new Size(166, 23);
            cbxOrdenarVe.Sorted = true;
            cbxOrdenarVe.TabIndex = 96;
            cbxOrdenarVe.SelectedIndexChanged += cbxOrdenarVe_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(588, 77);
            label3.Name = "label3";
            label3.Size = new Size(89, 18);
            label3.TabIndex = 95;
            label3.Text = "Ordenar por:";
            // 
            // cbxVerVe
            // 
            cbxVerVe.FormattingEnabled = true;
            cbxVerVe.Items.AddRange(new object[] { "Con Factura", "Habilitadas", "Inhabilitadas", "Sin Factura" });
            cbxVerVe.Location = new Point(405, 97);
            cbxVerVe.Margin = new Padding(3, 2, 3, 2);
            cbxVerVe.Name = "cbxVerVe";
            cbxVerVe.Size = new Size(155, 23);
            cbxVerVe.Sorted = true;
            cbxVerVe.TabIndex = 94;
            cbxVerVe.SelectedIndexChanged += cbxVerVe_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(405, 77);
            label6.Name = "label6";
            label6.Size = new Size(80, 18);
            label6.TabIndex = 93;
            label6.Text = "Ver ventas:";
            // 
            // buttonInhabilitarVenta
            // 
            buttonInhabilitarVenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonInhabilitarVenta.FlatAppearance.BorderSize = 0;
            buttonInhabilitarVenta.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarVenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarVenta.Image = (Image)resources.GetObject("buttonInhabilitarVenta.Image");
            buttonInhabilitarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarVenta.Location = new Point(745, 491);
            buttonInhabilitarVenta.Name = "buttonInhabilitarVenta";
            buttonInhabilitarVenta.Size = new Size(135, 34);
            buttonInhabilitarVenta.TabIndex = 104;
            buttonInhabilitarVenta.Text = "Inhabilitar";
            buttonInhabilitarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarVenta.UseVisualStyleBackColor = false;
            buttonInhabilitarVenta.Click += buttonInhabilitarVenta_Click;
            // 
            // buttonEditarVenta
            // 
            buttonEditarVenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarVenta.FlatAppearance.BorderSize = 0;
            buttonEditarVenta.FlatStyle = FlatStyle.Flat;
            buttonEditarVenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonEditarVenta.Image = (Image)resources.GetObject("buttonEditarVenta.Image");
            buttonEditarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarVenta.Location = new Point(886, 491);
            buttonEditarVenta.Name = "buttonEditarVenta";
            buttonEditarVenta.RightToLeft = RightToLeft.No;
            buttonEditarVenta.Size = new Size(144, 34);
            buttonEditarVenta.TabIndex = 103;
            buttonEditarVenta.Text = "Ver detalles";
            buttonEditarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarVenta.UseVisualStyleBackColor = false;
            buttonEditarVenta.Click += buttonEditarVenta_Click;
            // 
            // FormVerVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1386, 548);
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
            Name = "FormVerVentas";
            Text = "FormVerVentas";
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
        private DataGridViewTextBoxColumn ColumnId;
        private DataGridViewTextBoxColumn ColumnFechaVenta;
        private DataGridViewTextBoxColumn ColumnClienteVenta;
        private DataGridViewTextBoxColumn ColumnSubtotalVenta;
        private DataGridViewTextBoxColumn ColumnFacturaVenta;
        private DataGridViewTextBoxColumn ColumnTotalVenta;
    }
}