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
            ColumnFormato = new DataGridViewTextBoxColumn();
            ColumnUnidad = new DataGridViewTextBoxColumn();
            ColumnCa = new DataGridViewTextBoxColumn();
            preciounitariop = new DataGridViewTextBoxColumn();
            cantidadstockp = new DataGridViewTextBoxColumn();
            ColumnAct = new DataGridViewCheckBoxColumn();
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnHabilitar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPr).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvPr
            // 
            dgvPr.AllowUserToAddRows = false;
            dgvPr.AllowUserToDeleteRows = false;
            dgvPr.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvPr.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle2.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPr.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPr.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPr.Columns.AddRange(new DataGridViewColumn[] { idpr, nombrep, ColumnFormato, ColumnUnidad, ColumnCa, preciounitariop, cantidadstockp, ColumnAct });
            dgvPr.EnableHeadersVisualStyles = false;
            dgvPr.GridColor = Color.FromArgb(220, 173, 141);
            dgvPr.Location = new Point(27, 175);
            dgvPr.Margin = new Padding(3, 4, 3, 4);
            dgvPr.MultiSelect = false;
            dgvPr.Name = "dgvPr";
            dgvPr.ReadOnly = true;
            dgvPr.RowHeadersVisible = false;
            dgvPr.RowHeadersWidth = 51;
            dgvPr.RowTemplate.Height = 25;
            dgvPr.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPr.Size = new Size(1075, 523);
            dgvPr.TabIndex = 11;
            dgvPr.CellClick += dgvPr_CellClick;
            dgvPr.CellDoubleClick += dgvPr_CellDoubleClick;
            // 
            // idpr
            // 
            idpr.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            idpr.HeaderText = "ID";
            idpr.MinimumWidth = 6;
            idpr.Name = "idpr";
            idpr.ReadOnly = true;
            idpr.SortMode = DataGridViewColumnSortMode.NotSortable;
            idpr.Visible = false;
            idpr.Width = 125;
            // 
            // nombrep
            // 
            nombrep.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            nombrep.HeaderText = "Nombre";
            nombrep.MinimumWidth = 6;
            nombrep.Name = "nombrep";
            nombrep.ReadOnly = true;
            nombrep.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnFormato
            // 
            ColumnFormato.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFormato.HeaderText = "Formato";
            ColumnFormato.MinimumWidth = 6;
            ColumnFormato.Name = "ColumnFormato";
            ColumnFormato.ReadOnly = true;
            ColumnFormato.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnUnidad
            // 
            ColumnUnidad.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnUnidad.HeaderText = "Contenido";
            ColumnUnidad.MinimumWidth = 6;
            ColumnUnidad.Name = "ColumnUnidad";
            ColumnUnidad.ReadOnly = true;
            ColumnUnidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnCa
            // 
            ColumnCa.HeaderText = "Unidades";
            ColumnCa.MinimumWidth = 6;
            ColumnCa.Name = "ColumnCa";
            ColumnCa.ReadOnly = true;
            ColumnCa.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnCa.Width = 125;
            // 
            // preciounitariop
            // 
            preciounitariop.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            preciounitariop.HeaderText = "Precio unitario";
            preciounitariop.MinimumWidth = 6;
            preciounitariop.Name = "preciounitariop";
            preciounitariop.ReadOnly = true;
            preciounitariop.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // cantidadstockp
            // 
            cantidadstockp.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            cantidadstockp.HeaderText = "Stock";
            cantidadstockp.MinimumWidth = 6;
            cantidadstockp.Name = "cantidadstockp";
            cantidadstockp.ReadOnly = true;
            cantidadstockp.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnAct
            // 
            ColumnAct.HeaderText = "Habilitado";
            ColumnAct.MinimumWidth = 6;
            ColumnAct.Name = "ColumnAct";
            ColumnAct.ReadOnly = true;
            ColumnAct.Resizable = DataGridViewTriState.True;
            ColumnAct.Visible = false;
            ColumnAct.Width = 125;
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
            buttonInhabilitarProducto.Location = new Point(112, 3);
            buttonInhabilitarProducto.Name = "buttonInhabilitarProducto";
            buttonInhabilitarProducto.Size = new Size(147, 45);
            buttonInhabilitarProducto.TabIndex = 33;
            buttonInhabilitarProducto.Text = "Inhabilitar";
            buttonInhabilitarProducto.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarProducto.UseVisualStyleBackColor = false;
            buttonInhabilitarProducto.Click += buttonInhabilitarProducto_Click;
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
            buttonStockProducto.Location = new Point(3, 3);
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
            cbxOrdenPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenPr.FormattingEnabled = true;
            cbxOrdenPr.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenPr.Location = new Point(784, 134);
            cbxOrdenPr.Name = "cbxOrdenPr";
            cbxOrdenPr.Size = new Size(189, 28);
            cbxOrdenPr.Sorted = true;
            cbxOrdenPr.TabIndex = 39;
            cbxOrdenPr.SelectedIndexChanged += cbxOrdenPr_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(784, 110);
            label4.Name = "label4";
            label4.Size = new Size(62, 22);
            label4.TabIndex = 38;
            label4.Text = "Orden:";
            // 
            // cbxOrdenarPorPr
            // 
            cbxOrdenarPorPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarPorPr.FormattingEnabled = true;
            cbxOrdenarPorPr.Items.AddRange(new object[] { "Contenido", "Formato", "ID", "Nombre", "Precio Unitario", "Stock", "Unidad" });
            cbxOrdenarPorPr.Location = new Point(589, 134);
            cbxOrdenarPorPr.Name = "cbxOrdenarPorPr";
            cbxOrdenarPorPr.Size = new Size(189, 28);
            cbxOrdenarPorPr.Sorted = true;
            cbxOrdenarPorPr.TabIndex = 37;
            cbxOrdenarPorPr.SelectedIndexChanged += cbxOrdenarPorPr_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(589, 110);
            label2.Name = "label2";
            label2.Size = new Size(108, 22);
            label2.TabIndex = 36;
            label2.Text = "Ordenar por:";
            // 
            // cbxVerPr
            // 
            cbxVerPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerPr.FormattingEnabled = true;
            cbxVerPr.Items.AddRange(new object[] { "Habilitados", "Inhabilitados" });
            cbxVerPr.Location = new Point(394, 134);
            cbxVerPr.Name = "cbxVerPr";
            cbxVerPr.Size = new Size(189, 28);
            cbxVerPr.Sorted = true;
            cbxVerPr.TabIndex = 35;
            cbxVerPr.SelectedIndexChanged += cbxVerPr_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(394, 110);
            label3.Name = "label3";
            label3.Size = new Size(125, 22);
            label3.TabIndex = 34;
            label3.Text = "Ver productos:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(27, 110);
            label1.Name = "label1";
            label1.Size = new Size(70, 22);
            label1.TabIndex = 40;
            label1.Text = "Buscar:";
            // 
            // txtBuscarPr
            // 
            txtBuscarPr.Location = new Point(27, 131);
            txtBuscarPr.Name = "txtBuscarPr";
            txtBuscarPr.Size = new Size(166, 32);
            txtBuscarPr.TabIndex = 41;
            txtBuscarPr.KeyPress += txtBuscarPr_KeyPress;
            // 
            // cbxBuscarPorPr
            // 
            cbxBuscarPorPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorPr.FormattingEnabled = true;
            cbxBuscarPorPr.Items.AddRange(new object[] { "Contenido", "Formato", "Nombre", "Precio Unitario", "Unidad" });
            cbxBuscarPorPr.Location = new Point(199, 134);
            cbxBuscarPorPr.Name = "cbxBuscarPorPr";
            cbxBuscarPorPr.Size = new Size(189, 28);
            cbxBuscarPorPr.Sorted = true;
            cbxBuscarPorPr.TabIndex = 43;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(199, 110);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 42;
            label5.Text = "Buscar por:";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(buttonStockProducto);
            flowLayoutPanel1.Controls.Add(buttonInhabilitarProducto);
            flowLayoutPanel1.Controls.Add(btnHabilitar);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 696);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1370, 53);
            flowLayoutPanel1.TabIndex = 44;
            // 
            // btnHabilitar
            // 
            btnHabilitar.BackColor = Color.FromArgb(175, 73, 73);
            btnHabilitar.FlatAppearance.BorderSize = 0;
            btnHabilitar.FlatStyle = FlatStyle.Flat;
            btnHabilitar.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnHabilitar.ForeColor = SystemColors.ControlLightLight;
            btnHabilitar.Image = Properties.Resources.agregarLogo;
            btnHabilitar.ImageAlign = ContentAlignment.MiddleLeft;
            btnHabilitar.Location = new Point(265, 3);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(138, 45);
            btnHabilitar.TabIndex = 34;
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.TextAlign = ContentAlignment.MiddleRight;
            btnHabilitar.UseVisualStyleBackColor = false;
            btnHabilitar.Click += btnHabilitar_Click;
            // 
            // FormVerProducto
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1370, 749);
            Controls.Add(flowLayoutPanel1);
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
            Controls.Add(dgvPr);
            Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormVerProducto";
            Text = "FormVerProducto";
            Load += FormVerProducto_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPr).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPr;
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
        private FlowLayoutPanel flowLayoutPanel1;
        private DataGridViewTextBoxColumn idpr;
        private DataGridViewTextBoxColumn nombrep;
        private DataGridViewTextBoxColumn ColumnFormato;
        private DataGridViewTextBoxColumn ColumnUnidad;
        private DataGridViewTextBoxColumn ColumnCa;
        private DataGridViewTextBoxColumn preciounitariop;
        private DataGridViewTextBoxColumn cantidadstockp;
        private DataGridViewCheckBoxColumn ColumnAct;
        private Button btnHabilitar;
    }
}