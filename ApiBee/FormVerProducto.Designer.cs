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
            dgvPr.AllowUserToResizeRows = false;
            dgvPr.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPr.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPr.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvPr.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvPr.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle2.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPr.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPr.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPr.Columns.AddRange(new DataGridViewColumn[] { idpr, nombrep, ColumnFormato, ColumnUnidad, ColumnCa, preciounitariop, cantidadstockp, ColumnAct });
            dgvPr.EnableHeadersVisualStyles = false;
            dgvPr.GridColor = Color.FromArgb(217, 160, 139);
            dgvPr.Location = new Point(24, 156);
            dgvPr.Margin = new Padding(3, 4, 3, 4);
            dgvPr.MultiSelect = false;
            dgvPr.Name = "dgvPr";
            dgvPr.ReadOnly = true;
            dgvPr.RowHeadersVisible = false;
            dgvPr.RowHeadersWidth = 51;
            dgvPr.RowTemplate.Height = 28;
            dgvPr.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPr.Size = new Size(1052, 476);
            dgvPr.TabIndex = 11;
            dgvPr.CellClick += dgvPr_CellClick;
            dgvPr.CellDoubleClick += dgvPr_CellDoubleClick;
            // 
            // idpr
            // 
            idpr.HeaderText = "ID";
            idpr.MinimumWidth = 6;
            idpr.Name = "idpr";
            idpr.ReadOnly = true;
            idpr.SortMode = DataGridViewColumnSortMode.NotSortable;
            idpr.Visible = false;
            // 
            // nombrep
            // 
            nombrep.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            nombrep.FillWeight = 130F;
            nombrep.HeaderText = "Nombre";
            nombrep.MinimumWidth = 80;
            nombrep.Name = "nombrep";
            nombrep.ReadOnly = true;
            nombrep.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnFormato
            // 
            ColumnFormato.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFormato.FillWeight = 100F;
            ColumnFormato.HeaderText = "Formato";
            ColumnFormato.MinimumWidth = 70;
            ColumnFormato.Name = "ColumnFormato";
            ColumnFormato.ReadOnly = true;
            ColumnFormato.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnUnidad
            // 
            ColumnUnidad.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnUnidad.FillWeight = 90F;
            ColumnUnidad.HeaderText = "Contenido";
            ColumnUnidad.MinimumWidth = 65;
            ColumnUnidad.Name = "ColumnUnidad";
            ColumnUnidad.ReadOnly = true;
            ColumnUnidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnCa
            // 
            ColumnCa.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCa.FillWeight = 85F;
            ColumnCa.HeaderText = "Unidades";
            ColumnCa.MinimumWidth = 65;
            ColumnCa.Name = "ColumnCa";
            ColumnCa.ReadOnly = true;
            ColumnCa.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // preciounitariop
            // 
            preciounitariop.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            preciounitariop.FillWeight = 95F;
            preciounitariop.HeaderText = "Precio unitario";
            preciounitariop.MinimumWidth = 75;
            preciounitariop.Name = "preciounitariop";
            preciounitariop.ReadOnly = true;
            preciounitariop.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // cantidadstockp
            // 
            cantidadstockp.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            cantidadstockp.FillWeight = 85F;
            cantidadstockp.HeaderText = "Stock";
            cantidadstockp.MinimumWidth = 65;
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
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(24, 90);
            label1.Name = "label1";
            label1.Size = new Size(70, 22);
            label1.TabIndex = 40;
            label1.Text = "Buscar:";
            // 
            // txtBuscarPr
            // 
            txtBuscarPr.Location = new Point(24, 114);
            txtBuscarPr.Name = "txtBuscarPr";
            txtBuscarPr.Size = new Size(190, 27);
            txtBuscarPr.TabIndex = 41;
            txtBuscarPr.KeyPress += txtBuscarPr_KeyPress;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(230, 90);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 42;
            label5.Text = "Buscar por:";
            // 
            // cbxBuscarPorPr
            // 
            cbxBuscarPorPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorPr.FormattingEnabled = true;
            cbxBuscarPorPr.Items.AddRange(new object[] { "Contenido", "Formato", "Nombre", "Precio Unitario", "Unidad" });
            cbxBuscarPorPr.Location = new Point(230, 114);
            cbxBuscarPorPr.Name = "cbxBuscarPorPr";
            cbxBuscarPorPr.Size = new Size(190, 28);
            cbxBuscarPorPr.Sorted = true;
            cbxBuscarPorPr.TabIndex = 43;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(436, 90);
            label3.Name = "label3";
            label3.Size = new Size(125, 22);
            label3.TabIndex = 34;
            label3.Text = "Ver productos:";
            // 
            // cbxVerPr
            // 
            cbxVerPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerPr.FormattingEnabled = true;
            cbxVerPr.Items.AddRange(new object[] { "Habilitados", "Inhabilitados" });
            cbxVerPr.Location = new Point(436, 114);
            cbxVerPr.Name = "cbxVerPr";
            cbxVerPr.Size = new Size(190, 28);
            cbxVerPr.Sorted = true;
            cbxVerPr.TabIndex = 35;
            cbxVerPr.SelectedIndexChanged += cbxVerPr_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(642, 90);
            label2.Name = "label2";
            label2.Size = new Size(108, 22);
            label2.TabIndex = 36;
            label2.Text = "Ordenar por:";
            // 
            // cbxOrdenarPorPr
            // 
            cbxOrdenarPorPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarPorPr.FormattingEnabled = true;
            cbxOrdenarPorPr.Items.AddRange(new object[] { "Contenido", "Formato", "ID", "Nombre", "Precio Unitario", "Stock", "Unidad" });
            cbxOrdenarPorPr.Location = new Point(642, 114);
            cbxOrdenarPorPr.Name = "cbxOrdenarPorPr";
            cbxOrdenarPorPr.Size = new Size(190, 28);
            cbxOrdenarPorPr.Sorted = true;
            cbxOrdenarPorPr.TabIndex = 37;
            cbxOrdenarPorPr.SelectedIndexChanged += cbxOrdenarPorPr_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(848, 90);
            label4.Name = "label4";
            label4.Size = new Size(62, 22);
            label4.TabIndex = 38;
            label4.Text = "Orden:";
            // 
            // cbxOrdenPr
            // 
            cbxOrdenPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenPr.FormattingEnabled = true;
            cbxOrdenPr.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenPr.Location = new Point(848, 114);
            cbxOrdenPr.Name = "cbxOrdenPr";
            cbxOrdenPr.Size = new Size(190, 28);
            cbxOrdenPr.Sorted = true;
            cbxOrdenPr.TabIndex = 39;
            cbxOrdenPr.SelectedIndexChanged += cbxOrdenPr_SelectedIndexChanged;
            // 
            // buttonStockProducto
            // 
            buttonStockProducto.BackColor = Color.FromArgb(166, 81, 73);
            buttonStockProducto.FlatAppearance.BorderSize = 0;
            buttonStockProducto.FlatStyle = FlatStyle.Flat;
            buttonStockProducto.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonStockProducto.ForeColor = SystemColors.ControlLightLight;
            buttonStockProducto.Image = (Image)resources.GetObject("buttonStockProducto.Image");
            buttonStockProducto.ImageAlign = ContentAlignment.MiddleLeft;
            buttonStockProducto.Location = new Point(24, 9);
            buttonStockProducto.Margin = new Padding(3, 3, 7, 3);
            buttonStockProducto.Name = "buttonStockProducto";
            buttonStockProducto.Size = new Size(110, 45);
            buttonStockProducto.TabIndex = 32;
            buttonStockProducto.Text = "Stock";
            buttonStockProducto.TextAlign = ContentAlignment.MiddleRight;
            buttonStockProducto.UseVisualStyleBackColor = false;
            buttonStockProducto.Click += buttonStockProducto_Click;
            // 
            // buttonInhabilitarProducto
            // 
            buttonInhabilitarProducto.BackColor = Color.FromArgb(166, 81, 73);
            buttonInhabilitarProducto.FlatAppearance.BorderSize = 0;
            buttonInhabilitarProducto.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarProducto.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarProducto.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarProducto.Image = (Image)resources.GetObject("buttonInhabilitarProducto.Image");
            buttonInhabilitarProducto.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarProducto.Location = new Point(144, 9);
            buttonInhabilitarProducto.Margin = new Padding(3, 3, 7, 3);
            buttonInhabilitarProducto.Name = "buttonInhabilitarProducto";
            buttonInhabilitarProducto.Size = new Size(150, 45);
            buttonInhabilitarProducto.TabIndex = 33;
            buttonInhabilitarProducto.Text = "Inhabilitar";
            buttonInhabilitarProducto.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarProducto.UseVisualStyleBackColor = false;
            buttonInhabilitarProducto.Click += buttonInhabilitarProducto_Click;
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
            btnHabilitar.Location = new Point(304, 9);
            btnHabilitar.Margin = new Padding(3, 3, 7, 3);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(138, 45);
            btnHabilitar.TabIndex = 34;
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.TextAlign = ContentAlignment.MiddleRight;
            btnHabilitar.UseVisualStyleBackColor = false;
            btnHabilitar.Click += btnHabilitar_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(buttonStockProducto);
            flowLayoutPanel1.Controls.Add(buttonInhabilitarProducto);
            flowLayoutPanel1.Controls.Add(btnHabilitar);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 640);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(21, 6, 21, 6);
            flowLayoutPanel1.Size = new Size(1100, 60);
            flowLayoutPanel1.TabIndex = 44;
            // 
            // FormVerProducto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1100, 700);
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
