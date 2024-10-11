namespace ApiBee
{
    partial class FormVerProducto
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerProducto));
            dgvPr = new DataGridView();
            idpr = new DataGridViewTextBoxColumn();
            nombrep = new DataGridViewTextBoxColumn();
            preciounitariop = new DataGridViewTextBoxColumn();
            ColumnFormato = new DataGridViewTextBoxColumn();
            ColumnUnidad = new DataGridViewTextBoxColumn();
            cantidadstockp = new DataGridViewTextBoxColumn();
            buttonInhabilitarProducto = new Button();
            buttonStockProducto = new Button();
            cbxOrdenPr = new ComboBox();
            label4 = new Label();
            cbxOrdenarPorPr = new ComboBox();
            label2 = new Label();
            cbxVerPr = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            txtBuscarPr = new TextBox();
            cbxBuscarPorPr = new ComboBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPr).BeginInit();
            SuspendLayout();
            // 
            // dgvPr
            // 
            dgvPr.AllowUserToDeleteRows = false;
            dgvPr.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvPr.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle2.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPr.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPr.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPr.Columns.AddRange(new DataGridViewColumn[] { idpr, nombrep, preciounitariop, ColumnFormato, ColumnUnidad, cantidadstockp });
            dgvPr.EnableHeadersVisualStyles = false;
            dgvPr.GridColor = Color.FromArgb(220, 173, 141);
            dgvPr.Location = new Point(27, 181);
            dgvPr.Margin = new Padding(3, 4, 3, 4);
            dgvPr.Name = "dgvPr";
            dgvPr.ReadOnly = true;
            dgvPr.RowHeadersVisible = false;
            dgvPr.RowHeadersWidth = 51;
            dgvPr.RowTemplate.Height = 25;
            dgvPr.Size = new Size(1484, 690);
            dgvPr.TabIndex = 11;
            // 
            // idpr
            // 
            idpr.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            idpr.HeaderText = "ID";
            idpr.MinimumWidth = 6;
            idpr.Name = "idpr";
            idpr.ReadOnly = true;
            idpr.Width = 45;
            // 
            // nombrep
            // 
            nombrep.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            nombrep.HeaderText = "Nombre";
            nombrep.MinimumWidth = 6;
            nombrep.Name = "nombrep";
            nombrep.ReadOnly = true;
            // 
            // preciounitariop
            // 
            preciounitariop.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            preciounitariop.HeaderText = "Precio unitario";
            preciounitariop.MinimumWidth = 6;
            preciounitariop.Name = "preciounitariop";
            preciounitariop.ReadOnly = true;
            // 
            // ColumnFormato
            // 
            ColumnFormato.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFormato.HeaderText = "Formato";
            ColumnFormato.MinimumWidth = 6;
            ColumnFormato.Name = "ColumnFormato";
            ColumnFormato.ReadOnly = true;
            // 
            // ColumnUnidad
            // 
            ColumnUnidad.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnUnidad.HeaderText = "Unidad";
            ColumnUnidad.MinimumWidth = 6;
            ColumnUnidad.Name = "ColumnUnidad";
            ColumnUnidad.ReadOnly = true;
            // 
            // cantidadstockp
            // 
            cantidadstockp.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            cantidadstockp.HeaderText = "Cantidad en Stock";
            cantidadstockp.MinimumWidth = 6;
            cantidadstockp.Name = "cantidadstockp";
            cantidadstockp.ReadOnly = true;
            // 
            // buttonInhabilitarProducto
            // 
            buttonInhabilitarProducto.BackColor = Color.FromArgb(175, 73, 73);
            buttonInhabilitarProducto.FlatAppearance.BorderSize = 0;
            buttonInhabilitarProducto.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarProducto.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarProducto.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarProducto.Image = (Image)resources.GetObject("buttonInhabilitarProducto.Image");
            buttonInhabilitarProducto.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarProducto.Location = new Point(1257, 899);
            buttonInhabilitarProducto.Name = "buttonInhabilitarProducto";
            buttonInhabilitarProducto.Size = new Size(134, 45);
            buttonInhabilitarProducto.TabIndex = 33;
            buttonInhabilitarProducto.Text = "Inhabilitar";
            buttonInhabilitarProducto.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarProducto.UseVisualStyleBackColor = false;
            // 
            // buttonStockProducto
            // 
            buttonStockProducto.BackColor = Color.FromArgb(175, 73, 73);
            buttonStockProducto.FlatAppearance.BorderSize = 0;
            buttonStockProducto.FlatStyle = FlatStyle.Flat;
            buttonStockProducto.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonStockProducto.ForeColor = SystemColors.ControlLightLight;
            buttonStockProducto.Image = (Image)resources.GetObject("buttonStockProducto.Image");
            buttonStockProducto.ImageAlign = ContentAlignment.MiddleLeft;
            buttonStockProducto.Location = new Point(1408, 899);
            buttonStockProducto.Name = "buttonStockProducto";
            buttonStockProducto.Size = new Size(103, 45);
            buttonStockProducto.TabIndex = 32;
            buttonStockProducto.Text = "Stock";
            buttonStockProducto.TextAlign = ContentAlignment.MiddleRight;
            buttonStockProducto.UseVisualStyleBackColor = false;
            buttonStockProducto.Click += buttonStockProducto_Click;
            // 
            // cbxOrdenPr
            // 
            cbxOrdenPr.FormattingEnabled = true;
            cbxOrdenPr.Location = new Point(1322, 119);
            cbxOrdenPr.Name = "cbxOrdenPr";
            cbxOrdenPr.Size = new Size(189, 24);
            cbxOrdenPr.Sorted = true;
            cbxOrdenPr.TabIndex = 39;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(1268, 122);
            label4.Name = "label4";
            label4.Size = new Size(51, 18);
            label4.TabIndex = 38;
            label4.Text = "Orden:";
            // 
            // cbxOrdenarPorPr
            // 
            cbxOrdenarPorPr.FormattingEnabled = true;
            cbxOrdenarPorPr.Location = new Point(1037, 119);
            cbxOrdenarPorPr.Name = "cbxOrdenarPorPr";
            cbxOrdenarPorPr.Size = new Size(189, 24);
            cbxOrdenarPorPr.Sorted = true;
            cbxOrdenarPorPr.TabIndex = 37;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(945, 125);
            label2.Name = "label2";
            label2.Size = new Size(89, 18);
            label2.TabIndex = 36;
            label2.Text = "Ordenar por:";
            // 
            // cbxVerPr
            // 
            cbxVerPr.FormattingEnabled = true;
            cbxVerPr.Location = new Point(716, 119);
            cbxVerPr.Name = "cbxVerPr";
            cbxVerPr.Size = new Size(189, 24);
            cbxVerPr.Sorted = true;
            cbxVerPr.TabIndex = 35;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(612, 125);
            label3.Name = "label3";
            label3.Size = new Size(101, 18);
            label3.TabIndex = 34;
            label3.Text = "Ver productos:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(43, 122);
            label1.Name = "label1";
            label1.Size = new Size(57, 18);
            label1.TabIndex = 40;
            label1.Text = "Buscar:";
            // 
            // txtBuscarPr
            // 
            txtBuscarPr.Location = new Point(103, 116);
            txtBuscarPr.Name = "txtBuscarPr";
            txtBuscarPr.Size = new Size(166, 27);
            txtBuscarPr.TabIndex = 41;
            // 
            // cbxBuscarPorPr
            // 
            cbxBuscarPorPr.FormattingEnabled = true;
            cbxBuscarPorPr.Location = new Point(381, 119);
            cbxBuscarPorPr.Name = "cbxBuscarPorPr";
            cbxBuscarPorPr.Size = new Size(189, 24);
            cbxBuscarPorPr.Sorted = true;
            cbxBuscarPorPr.TabIndex = 43;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(296, 125);
            label5.Name = "label5";
            label5.Size = new Size(82, 18);
            label5.TabIndex = 42;
            label5.Text = "Buscar por:";
            // 
            // FormVerProducto
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1370, 749);
            Controls.Add(cbxBuscarPorPr);
            Controls.Add(label5);
            Controls.Add(txtBuscarPr);
            Controls.Add(label1);
            Controls.Add(cbxOrdenPr);
            Controls.Add(label4);
            Controls.Add(cbxOrdenarPorPr);
            Controls.Add(label2);
            Controls.Add(cbxVerPr);
            Controls.Add(label3);
            Controls.Add(buttonInhabilitarProducto);
            Controls.Add(buttonStockProducto);
            Controls.Add(dgvPr);
            Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormVerProducto";
            Text = "FormVerProducto";
            Load += FormVerProducto_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPr).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPr;
        private DataGridViewTextBoxColumn idpr;
        private DataGridViewTextBoxColumn nombrep;
        private DataGridViewTextBoxColumn preciounitariop;
        private DataGridViewTextBoxColumn ColumnFormato;
        private DataGridViewTextBoxColumn ColumnUnidad;
        private DataGridViewTextBoxColumn cantidadstockp;
        private Button buttonInhabilitarProducto;
        private Button buttonStockProducto;
        private ComboBox cbxOrdenPr;
        private Label label4;
        private ComboBox cbxOrdenarPorPr;
        private Label label2;
        private ComboBox cbxVerPr;
        private Label label3;
        private Label label1;
        private TextBox txtBuscarPr;
        private ComboBox cbxBuscarPorPr;
        private Label label5;
    }
}