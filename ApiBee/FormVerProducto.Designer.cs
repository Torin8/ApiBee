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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerProducto));
            dataGridView1 = new DataGridView();
            idpr = new DataGridViewTextBoxColumn();
            nombrep = new DataGridViewTextBoxColumn();
            preciounitariop = new DataGridViewTextBoxColumn();
            ColumnFormato = new DataGridViewTextBoxColumn();
            ColumnUnidad = new DataGridViewTextBoxColumn();
            cantidadstockp = new DataGridViewTextBoxColumn();
            buttonInhabilitarProducto = new Button();
            buttonStockProducto = new Button();
            comboBoxOrdenColmena = new ComboBox();
            label4 = new Label();
            comboBoxOrdenarColmena = new ComboBox();
            label2 = new Label();
            comboBoxVerColmenas = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToDeleteRows = false;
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { idpr, nombrep, preciounitariop, ColumnFormato, ColumnUnidad, cantidadstockp });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(220, 173, 141);
            dataGridView1.Location = new Point(27, 181);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(1484, 690);
            dataGridView1.TabIndex = 11;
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
            // comboBoxOrdenColmena
            // 
            comboBoxOrdenColmena.FormattingEnabled = true;
            comboBoxOrdenColmena.Location = new Point(1322, 122);
            comboBoxOrdenColmena.Name = "comboBoxOrdenColmena";
            comboBoxOrdenColmena.Size = new Size(189, 24);
            comboBoxOrdenColmena.Sorted = true;
            comboBoxOrdenColmena.TabIndex = 39;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(1257, 125);
            label4.Name = "label4";
            label4.Size = new Size(51, 18);
            label4.TabIndex = 38;
            label4.Text = "Orden:";
            // 
            // comboBoxOrdenarColmena
            // 
            comboBoxOrdenarColmena.FormattingEnabled = true;
            comboBoxOrdenarColmena.Location = new Point(1037, 122);
            comboBoxOrdenarColmena.Name = "comboBoxOrdenarColmena";
            comboBoxOrdenarColmena.Size = new Size(189, 24);
            comboBoxOrdenarColmena.Sorted = true;
            comboBoxOrdenarColmena.TabIndex = 37;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(927, 125);
            label2.Name = "label2";
            label2.Size = new Size(89, 18);
            label2.TabIndex = 36;
            label2.Text = "Ordenar por:";
            // 
            // comboBoxVerColmenas
            // 
            comboBoxVerColmenas.FormattingEnabled = true;
            comboBoxVerColmenas.Location = new Point(716, 122);
            comboBoxVerColmenas.Name = "comboBoxVerColmenas";
            comboBoxVerColmenas.Size = new Size(189, 24);
            comboBoxVerColmenas.Sorted = true;
            comboBoxVerColmenas.TabIndex = 35;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(583, 125);
            label3.Name = "label3";
            label3.Size = new Size(101, 18);
            label3.TabIndex = 34;
            label3.Text = "Ver productos:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(27, 121);
            label1.Name = "label1";
            label1.Size = new Size(57, 18);
            label1.TabIndex = 40;
            label1.Text = "Buscar:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(103, 116);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(166, 27);
            textBox1.TabIndex = 41;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(381, 119);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(189, 24);
            comboBox1.Sorted = true;
            comboBox1.TabIndex = 43;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(275, 122);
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
            ClientSize = new Size(1589, 986);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(comboBoxOrdenColmena);
            Controls.Add(label4);
            Controls.Add(comboBoxOrdenarColmena);
            Controls.Add(label2);
            Controls.Add(comboBoxVerColmenas);
            Controls.Add(label3);
            Controls.Add(buttonInhabilitarProducto);
            Controls.Add(buttonStockProducto);
            Controls.Add(dataGridView1);
            Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormVerProducto";
            Text = "FormVerProducto";
            Load += FormVerProducto_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn idpr;
        private DataGridViewTextBoxColumn nombrep;
        private DataGridViewTextBoxColumn preciounitariop;
        private DataGridViewTextBoxColumn ColumnFormato;
        private DataGridViewTextBoxColumn ColumnUnidad;
        private DataGridViewTextBoxColumn cantidadstockp;
        private Button buttonInhabilitarProducto;
        private Button buttonStockProducto;
        private ComboBox comboBoxOrdenColmena;
        private Label label4;
        private ComboBox comboBoxOrdenarColmena;
        private Label label2;
        private ComboBox comboBoxVerColmenas;
        private Label label3;
        private Label label1;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private Label label5;
    }
}