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
            ColumnStock = new DataGridViewTextBoxColumn();
            ColumnFecha = new DataGridViewTextBoxColumn();
            label2 = new Label();
            cbxOrdenStock = new ComboBox();
            label3 = new Label();
            dtpBuscarStock = new DateTimePicker();
            label4 = new Label();
            textBoxStockTotal = new TextBox();
            buttonAgregarVenta = new Button();
            buttonInhabilitarCliente = new Button();
            dtpFechaStock = new DateTimePicker();
            label5 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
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
            panel1.Size = new Size(886, 62);
            panel1.TabIndex = 175;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(886, 62);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "STOCK (Producto)";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(22, 80);
            label1.Name = "label1";
            label1.Size = new Size(101, 18);
            label1.TabIndex = 176;
            label1.Text = "Agregar stock:";
            // 
            // nudStock
            // 
            nudStock.Font = new Font("Yu Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point);
            nudStock.Location = new Point(127, 77);
            nudStock.Margin = new Padding(2, 2, 2, 2);
            nudStock.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(143, 25);
            nudStock.TabIndex = 177;
            // 
            // dgvStock
            // 
            dgvStock.AllowUserToDeleteRows = false;
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            dgvStock.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvStock.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStock.Columns.AddRange(new DataGridViewColumn[] { ColumnStock, ColumnFecha });
            dgvStock.EnableHeadersVisualStyles = false;
            dgvStock.Location = new Point(22, 152);
            dgvStock.Margin = new Padding(3, 2, 3, 2);
            dgvStock.Name = "dgvStock";
            dgvStock.ReadOnly = true;
            dgvStock.RowHeadersVisible = false;
            dgvStock.RowHeadersWidth = 51;
            dgvStock.RowTemplate.Height = 29;
            dgvStock.Size = new Size(813, 266);
            dgvStock.TabIndex = 178;
            // 
            // ColumnStock
            // 
            ColumnStock.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnStock.HeaderText = "Stock";
            ColumnStock.MinimumWidth = 6;
            ColumnStock.Name = "ColumnStock";
            ColumnStock.ReadOnly = true;
            // 
            // ColumnFecha
            // 
            ColumnFecha.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFecha.HeaderText = "Fecha del movimiento";
            ColumnFecha.MinimumWidth = 6;
            ColumnFecha.Name = "ColumnFecha";
            ColumnFecha.ReadOnly = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(614, 121);
            label2.Name = "label2";
            label2.Size = new Size(51, 18);
            label2.TabIndex = 179;
            label2.Text = "Orden:";
            // 
            // cbxOrdenStock
            // 
            cbxOrdenStock.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenStock.FormattingEnabled = true;
            cbxOrdenStock.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenStock.Location = new Point(668, 118);
            cbxOrdenStock.Margin = new Padding(3, 2, 3, 2);
            cbxOrdenStock.Name = "cbxOrdenStock";
            cbxOrdenStock.Size = new Size(168, 23);
            cbxOrdenStock.TabIndex = 180;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(22, 122);
            label3.Name = "label3";
            label3.Size = new Size(57, 18);
            label3.TabIndex = 184;
            label3.Text = "Buscar:";
            // 
            // dtpBuscarStock
            // 
            dtpBuscarStock.Location = new Point(91, 119);
            dtpBuscarStock.MaxDate = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            dtpBuscarStock.Name = "dtpBuscarStock";
            dtpBuscarStock.Size = new Size(229, 23);
            dtpBuscarStock.TabIndex = 185;
            dtpBuscarStock.Value = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(26, 445);
            label4.Name = "label4";
            label4.Size = new Size(103, 18);
            label4.TabIndex = 186;
            label4.Text = "Total de stock:";
            // 
            // textBoxStockTotal
            // 
            textBoxStockTotal.Enabled = false;
            textBoxStockTotal.Location = new Point(133, 443);
            textBoxStockTotal.Name = "textBoxStockTotal";
            textBoxStockTotal.Size = new Size(157, 23);
            textBoxStockTotal.TabIndex = 187;
            // 
            // buttonAgregarVenta
            // 
            buttonAgregarVenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonAgregarVenta.FlatAppearance.BorderSize = 0;
            buttonAgregarVenta.FlatStyle = FlatStyle.Flat;
            buttonAgregarVenta.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            buttonAgregarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonAgregarVenta.Image = (Image)resources.GetObject("buttonAgregarVenta.Image");
            buttonAgregarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonAgregarVenta.Location = new Point(732, 74);
            buttonAgregarVenta.Name = "buttonAgregarVenta";
            buttonAgregarVenta.Size = new Size(102, 39);
            buttonAgregarVenta.TabIndex = 188;
            buttonAgregarVenta.Text = "Agregar";
            buttonAgregarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonAgregarVenta.UseVisualStyleBackColor = false;
            // 
            // buttonInhabilitarCliente
            // 
            buttonInhabilitarCliente.BackColor = Color.FromArgb(175, 73, 73);
            buttonInhabilitarCliente.FlatAppearance.BorderSize = 0;
            buttonInhabilitarCliente.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarCliente.Font = new Font("Yu Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarCliente.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarCliente.Image = (Image)resources.GetObject("buttonInhabilitarCliente.Image");
            buttonInhabilitarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarCliente.Location = new Point(627, 74);
            buttonInhabilitarCliente.Name = "buttonInhabilitarCliente";
            buttonInhabilitarCliente.Size = new Size(88, 39);
            buttonInhabilitarCliente.TabIndex = 189;
            buttonInhabilitarCliente.Text = "Quitar";
            buttonInhabilitarCliente.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarCliente.UseVisualStyleBackColor = false;
            // 
            // dtpFechaStock
            // 
            dtpFechaStock.Location = new Point(354, 77);
            dtpFechaStock.MaxDate = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            dtpFechaStock.Name = "dtpFechaStock";
            dtpFechaStock.Size = new Size(255, 23);
            dtpFechaStock.TabIndex = 191;
            dtpFechaStock.Value = new DateTime(2024, 10, 17, 0, 0, 0, 0);
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(300, 80);
            label5.Name = "label5";
            label5.Size = new Size(51, 18);
            label5.TabIndex = 190;
            label5.Text = "Fecha:";
            // 
            // FormProductoStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(886, 493);
            Controls.Add(dtpFechaStock);
            Controls.Add(label5);
            Controls.Add(buttonInhabilitarCliente);
            Controls.Add(buttonAgregarVenta);
            Controls.Add(textBoxStockTotal);
            Controls.Add(label4);
            Controls.Add(dtpBuscarStock);
            Controls.Add(label3);
            Controls.Add(cbxOrdenStock);
            Controls.Add(label2);
            Controls.Add(dgvStock);
            Controls.Add(nudStock);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FormProductoStock";
            Text = "ApiBee - Stock";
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
        private DataGridViewTextBoxColumn ColumnStock;
        private DataGridViewTextBoxColumn ColumnFecha;
        private Label label2;
        private ComboBox cbxOrdenStock;
        private Label label3;
        private DateTimePicker dtpBuscarStock;
        private Label label4;
        private TextBox textBoxStockTotal;
        private Button buttonAgregarVenta;
        private Button buttonInhabilitarCliente;
        private DateTimePicker dtpFechaStock;
        private Label label5;
    }
}