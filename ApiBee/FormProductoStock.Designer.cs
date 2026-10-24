namespace ApiBee
{
    partial class FormProductoStock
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormProductoStock));
            panel1 = new Panel();
            labelRegistrarP = new Label();
            label1 = new Label();
            nudStock = new NumericUpDown();
            dgvStock = new DataGridView();
            ColumnID = new DataGridViewTextBoxColumn();
            ColumnMovimiento = new DataGridViewTextBoxColumn();
            ColumnStock = new DataGridViewTextBoxColumn();
            ColumnFecha = new DataGridViewTextBoxColumn();
            label2 = new Label();
            cbxOrdenStock = new ComboBox();
            label3 = new Label();
            dtpBuscarDeStock = new DateTimePicker();
            label4 = new Label();
            textBoxStockTotal = new TextBox();
            btnAgregarStock = new Button();
            btnInhabilitarStock = new Button();
            dtpFechaStock = new DateTimePicker();
            label5 = new Label();
            dtpBuscarHastaStock = new DateTimePicker();
            label6 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(166, 81, 73);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1122, 76);
            panel1.TabIndex = 175;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(1122, 76);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "STOCK (Producto)";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(24, 107);
            label1.Name = "label1";
            label1.Size = new Size(122, 22);
            label1.TabIndex = 176;
            label1.Text = "Agregar stock:";
            // 
            // nudStock
            // 
            nudStock.Font = new Font("Yu Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point);
            nudStock.Location = new Point(145, 103);
            nudStock.Margin = new Padding(2, 3, 2, 3);
            nudStock.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(299, 29);
            nudStock.TabIndex = 177;
            // 
            // dgvStock
            // 
            dgvStock.AllowUserToAddRows = false;
            dgvStock.AllowUserToDeleteRows = false;
            dgvStock.AllowUserToResizeRows = false;
            dgvStock.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStock.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvStock.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvStock.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStock.Columns.AddRange(new DataGridViewColumn[] { ColumnID, ColumnMovimiento, ColumnStock, ColumnFecha });
            dgvStock.EnableHeadersVisualStyles = false;
            dgvStock.GridColor = Color.FromArgb(217, 160, 139);
            dgvStock.Location = new Point(24, 200);
            dgvStock.MultiSelect = false;
            dgvStock.Name = "dgvStock";
            dgvStock.ReadOnly = true;
            dgvStock.RowHeadersVisible = false;
            dgvStock.RowHeadersWidth = 51;
            dgvStock.RowTemplate.Height = 29;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStock.Size = new Size(1074, 375);
            dgvStock.TabIndex = 178;
            // 
            // ColumnID
            // 
            ColumnID.HeaderText = "ID";
            ColumnID.MinimumWidth = 6;
            ColumnID.Name = "ColumnID";
            ColumnID.ReadOnly = true;
            ColumnID.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnID.Visible = false;
            // 
            // ColumnMovimiento
            // 
            ColumnMovimiento.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnMovimiento.FillWeight = 45F;
            ColumnMovimiento.HeaderText = "Movimiento";
            ColumnMovimiento.MinimumWidth = 120;
            ColumnMovimiento.Name = "ColumnMovimiento";
            ColumnMovimiento.ReadOnly = true;
            ColumnMovimiento.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnStock
            // 
            ColumnStock.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnStock.FillWeight = 25F;
            ColumnStock.HeaderText = "Stock";
            ColumnStock.MinimumWidth = 60;
            ColumnStock.Name = "ColumnStock";
            ColumnStock.ReadOnly = true;
            ColumnStock.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnFecha
            // 
            ColumnFecha.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFecha.FillWeight = 30F;
            ColumnFecha.HeaderText = "Fecha del movimiento";
            ColumnFecha.MinimumWidth = 80;
            ColumnFecha.Name = "ColumnFecha";
            ColumnFecha.ReadOnly = true;
            ColumnFecha.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(845, 163);
            label2.Name = "label2";
            label2.Size = new Size(62, 22);
            label2.TabIndex = 179;
            label2.Text = "Orden:";
            // 
            // cbxOrdenStock
            // 
            cbxOrdenStock.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenStock.FormattingEnabled = true;
            cbxOrdenStock.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenStock.Location = new Point(906, 157);
            cbxOrdenStock.Name = "cbxOrdenStock";
            cbxOrdenStock.Size = new Size(192, 28);
            cbxOrdenStock.TabIndex = 180;
            cbxOrdenStock.SelectedIndexChanged += cbxOrdenStock_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(24, 163);
            label3.Name = "label3";
            label3.Size = new Size(122, 22);
            label3.TabIndex = 184;
            label3.Text = "Buscar desde:";
            // 
            // dtpBuscarDeStock
            // 
            dtpBuscarDeStock.Location = new Point(145, 159);
            dtpBuscarDeStock.Margin = new Padding(3, 4, 3, 4);
            dtpBuscarDeStock.MaxDate = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            dtpBuscarDeStock.Name = "dtpBuscarDeStock";
            dtpBuscarDeStock.Size = new Size(300, 27);
            dtpBuscarDeStock.TabIndex = 185;
            dtpBuscarDeStock.Value = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            dtpBuscarDeStock.ValueChanged += dtpBuscarDeStock_ValueChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(24, 597);
            label4.Name = "label4";
            label4.Size = new Size(125, 22);
            label4.TabIndex = 186;
            label4.Text = "Total de stock:";
            // 
            // textBoxStockTotal
            // 
            textBoxStockTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxStockTotal.Enabled = false;
            textBoxStockTotal.Location = new Point(152, 595);
            textBoxStockTotal.Margin = new Padding(3, 4, 3, 4);
            textBoxStockTotal.Name = "textBoxStockTotal";
            textBoxStockTotal.Size = new Size(179, 27);
            textBoxStockTotal.TabIndex = 187;
            // 
            // btnAgregarStock
            // 
            btnAgregarStock.BackColor = Color.FromArgb(166, 81, 73);
            btnAgregarStock.FlatAppearance.BorderSize = 0;
            btnAgregarStock.FlatStyle = FlatStyle.Flat;
            btnAgregarStock.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnAgregarStock.ForeColor = SystemColors.ControlLightLight;
            btnAgregarStock.Image = (Image)resources.GetObject("btnAgregarStock.Image");
            btnAgregarStock.ImageAlign = ContentAlignment.MiddleLeft;
            btnAgregarStock.Location = new Point(981, 99);
            btnAgregarStock.Margin = new Padding(3, 4, 3, 4);
            btnAgregarStock.Name = "btnAgregarStock";
            btnAgregarStock.Size = new Size(117, 48);
            btnAgregarStock.TabIndex = 188;
            btnAgregarStock.Text = "Agregar";
            btnAgregarStock.TextAlign = ContentAlignment.MiddleRight;
            btnAgregarStock.UseVisualStyleBackColor = false;
            btnAgregarStock.Click += btnAgregarStock_Click;
            // 
            // btnInhabilitarStock
            // 
            btnInhabilitarStock.BackColor = Color.FromArgb(166, 81, 73);
            btnInhabilitarStock.FlatAppearance.BorderSize = 0;
            btnInhabilitarStock.FlatStyle = FlatStyle.Flat;
            btnInhabilitarStock.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            btnInhabilitarStock.ForeColor = SystemColors.ControlLightLight;
            btnInhabilitarStock.Image = (Image)resources.GetObject("btnInhabilitarStock.Image");
            btnInhabilitarStock.ImageAlign = ContentAlignment.MiddleLeft;
            btnInhabilitarStock.Location = new Point(859, 99);
            btnInhabilitarStock.Margin = new Padding(3, 4, 3, 4);
            btnInhabilitarStock.Name = "btnInhabilitarStock";
            btnInhabilitarStock.Size = new Size(101, 48);
            btnInhabilitarStock.TabIndex = 189;
            btnInhabilitarStock.Text = "Quitar";
            btnInhabilitarStock.TextAlign = ContentAlignment.MiddleRight;
            btnInhabilitarStock.UseVisualStyleBackColor = false;
            btnInhabilitarStock.Click += btnInhabilitarStock_Click;
            // 
            // dtpFechaStock
            // 
            dtpFechaStock.Location = new Point(518, 105);
            dtpFechaStock.Margin = new Padding(3, 4, 3, 4);
            dtpFechaStock.MaxDate = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            dtpFechaStock.Name = "dtpFechaStock";
            dtpFechaStock.Size = new Size(300, 27);
            dtpFechaStock.TabIndex = 191;
            dtpFechaStock.Value = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(456, 109);
            label5.Name = "label5";
            label5.Size = new Size(61, 22);
            label5.TabIndex = 190;
            label5.Text = "Fecha:";
            // 
            // dtpBuscarHastaStock
            // 
            dtpBuscarHastaStock.Location = new Point(518, 157);
            dtpBuscarHastaStock.Margin = new Padding(3, 4, 3, 4);
            dtpBuscarHastaStock.MaxDate = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            dtpBuscarHastaStock.Name = "dtpBuscarHastaStock";
            dtpBuscarHastaStock.Size = new Size(300, 27);
            dtpBuscarHastaStock.TabIndex = 193;
            dtpBuscarHastaStock.Value = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            dtpBuscarHastaStock.ValueChanged += dtpBuscarHastaStock_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(451, 161);
            label6.Name = "label6";
            label6.Size = new Size(66, 22);
            label6.TabIndex = 192;
            label6.Text = "Hasta: ";
            // 
            // FormProductoStock
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1122, 657);
            Controls.Add(dtpBuscarHastaStock);
            Controls.Add(label6);
            Controls.Add(dtpFechaStock);
            Controls.Add(label5);
            Controls.Add(btnInhabilitarStock);
            Controls.Add(btnAgregarStock);
            Controls.Add(textBoxStockTotal);
            Controls.Add(label4);
            Controls.Add(dtpBuscarDeStock);
            Controls.Add(label3);
            Controls.Add(cbxOrdenStock);
            Controls.Add(label2);
            Controls.Add(dgvStock);
            Controls.Add(nudStock);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.Sizable;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1000, 600);
            Name = "FormProductoStock";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApiBee - Stock";
            FormClosing += FormProductoStock_FormClosing;
            Load += FormProductoStock_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label labelRegistrarP;
        private Label label1;
        private NumericUpDown nudStock;
        private DataGridView dgvStock;
        private Label label2;
        private ComboBox cbxOrdenStock;
        private Label label3;
        private DateTimePicker dtpBuscarDeStock;
        private Label label4;
        private TextBox textBoxStockTotal;
        private Button btnAgregarStock;
        private Button btnInhabilitarStock;
        private DateTimePicker dtpFechaStock;
        private Label label5;
        private DateTimePicker dtpBuscarHastaStock;
        private Label label6;
        private DataGridViewTextBoxColumn ColumnID;
        private DataGridViewTextBoxColumn ColumnMovimiento;
        private DataGridViewTextBoxColumn ColumnStock;
        private DataGridViewTextBoxColumn ColumnFecha;
    }
}
