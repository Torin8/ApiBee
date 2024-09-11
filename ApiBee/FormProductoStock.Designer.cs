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
            numericUpDownStock = new NumericUpDown();
            dataGridView1 = new DataGridView();
            ColumnStock = new DataGridViewTextBoxColumn();
            ColumnFecha = new DataGridViewTextBoxColumn();
            label2 = new Label();
            comboBoxOrdenStock = new ComboBox();
            label3 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label4 = new Label();
            textBoxStockTotal = new TextBox();
            buttonAgregarVenta = new Button();
            buttonInhabilitarCliente = new Button();
            dateTimePicker2 = new DateTimePicker();
            label5 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1013, 83);
            panel1.TabIndex = 175;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(1013, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "STOCK (Producto)";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(25, 107);
            label1.Name = "label1";
            label1.Size = new Size(122, 22);
            label1.TabIndex = 176;
            label1.Text = "Agregar stock:";
            // 
            // numericUpDownStock
            // 
            numericUpDownStock.Font = new Font("Yu Gothic", 8F, FontStyle.Regular, GraphicsUnit.Point);
            numericUpDownStock.Location = new Point(152, 103);
            numericUpDownStock.Margin = new Padding(2, 3, 2, 3);
            numericUpDownStock.Name = "numericUpDownStock";
            numericUpDownStock.Size = new Size(163, 29);
            numericUpDownStock.TabIndex = 177;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            dataGridView1.BackgroundColor = Color.FromArgb(247, 225, 202);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnStock, ColumnFecha });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(25, 202);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.Size = new Size(929, 354);
            dataGridView1.TabIndex = 178;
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
            label2.Location = new Point(687, 161);
            label2.Name = "label2";
            label2.Size = new Size(62, 22);
            label2.TabIndex = 179;
            label2.Text = "Orden:";
            // 
            // comboBoxOrdenStock
            // 
            comboBoxOrdenStock.FormattingEnabled = true;
            comboBoxOrdenStock.Location = new Point(763, 157);
            comboBoxOrdenStock.Name = "comboBoxOrdenStock";
            comboBoxOrdenStock.Size = new Size(191, 28);
            comboBoxOrdenStock.TabIndex = 180;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(32, 163);
            label3.Name = "label3";
            label3.Size = new Size(70, 22);
            label3.TabIndex = 184;
            label3.Text = "Buscar:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(104, 159);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(261, 27);
            dateTimePicker1.TabIndex = 185;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(30, 593);
            label4.Name = "label4";
            label4.Size = new Size(125, 22);
            label4.TabIndex = 186;
            label4.Text = "Total de stock:";
            // 
            // textBoxStockTotal
            // 
            textBoxStockTotal.Enabled = false;
            textBoxStockTotal.Location = new Point(152, 591);
            textBoxStockTotal.Margin = new Padding(3, 4, 3, 4);
            textBoxStockTotal.Name = "textBoxStockTotal";
            textBoxStockTotal.Size = new Size(179, 27);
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
            buttonAgregarVenta.Location = new Point(837, 99);
            buttonAgregarVenta.Margin = new Padding(3, 4, 3, 4);
            buttonAgregarVenta.Name = "buttonAgregarVenta";
            buttonAgregarVenta.Size = new Size(117, 36);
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
            buttonInhabilitarCliente.Location = new Point(714, 99);
            buttonInhabilitarCliente.Margin = new Padding(3, 4, 3, 4);
            buttonInhabilitarCliente.Name = "buttonInhabilitarCliente";
            buttonInhabilitarCliente.Size = new Size(101, 36);
            buttonInhabilitarCliente.TabIndex = 189;
            buttonInhabilitarCliente.Text = "Quitar";
            buttonInhabilitarCliente.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarCliente.UseVisualStyleBackColor = false;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(405, 103);
            dateTimePicker2.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(291, 27);
            dateTimePicker2.TabIndex = 191;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(333, 106);
            label5.Name = "label5";
            label5.Size = new Size(61, 22);
            label5.TabIndex = 190;
            label5.Text = "Fecha:";
            // 
            // FormProductoStock
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1013, 657);
            Controls.Add(dateTimePicker2);
            Controls.Add(label5);
            Controls.Add(buttonInhabilitarCliente);
            Controls.Add(buttonAgregarVenta);
            Controls.Add(textBoxStockTotal);
            Controls.Add(label4);
            Controls.Add(dateTimePicker1);
            Controls.Add(label3);
            Controls.Add(comboBoxOrdenStock);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(numericUpDownStock);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormProductoStock";
            Text = "ApiBee - Stock";
            Load += FormProductoStock_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDownStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label labelRegistrarP;
        private Label label1;
        private NumericUpDown numericUpDownStock;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ColumnStock;
        private DataGridViewTextBoxColumn ColumnFecha;
        private Label label2;
        private ComboBox comboBoxOrdenStock;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private Label label4;
        private TextBox textBoxStockTotal;
        private Button buttonAgregarVenta;
        private Button buttonInhabilitarCliente;
        private DateTimePicker dateTimePicker2;
        private Label label5;
    }
}