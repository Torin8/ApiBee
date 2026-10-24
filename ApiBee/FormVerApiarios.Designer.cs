namespace ApiBee
{
    partial class FormVerApiarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerApiarios));
            dgvAp = new DataGridView();
            idapiario = new DataGridViewTextBoxColumn();
            nombreapi = new DataGridViewTextBoxColumn();
            fechadecreacionap = new DataGridViewTextBoxColumn();
            ubicacionap = new DataGridViewTextBoxColumn();
            capacidadcolmenasap = new DataGridViewTextBoxColumn();
            ColumnNumeroColmena = new DataGridViewTextBoxColumn();
            ColumnColmenasVivas = new DataGridViewTextBoxColumn();
            ColumnColmenasMuertas = new DataGridViewTextBoxColumn();
            ColumnEspacioColmena = new DataGridViewTextBoxColumn();
            ColumnFechaAlimentación = new DataGridViewTextBoxColumn();
            ColumnFechaRevision = new DataGridViewTextBoxColumn();
            ColumnRentado = new DataGridViewCheckBoxColumn();
            label2 = new Label();
            cbxVerAp = new ComboBox();
            label3 = new Label();
            cbxOrdenarAp = new ComboBox();
            cbxOrdenAp = new ComboBox();
            label1 = new Label();
            buttonEditarApiario = new Button();
            buttonInhabilitarApiario = new Button();
            buttonHistorialFechas = new Button();
            label4 = new Label();
            txtBuscarAp = new TextBox();
            cbxBuscarPorAp = new ComboBox();
            label5 = new Label();
            buttonVerRenta = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnReporte = new Button();
            btnHabilitar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAp).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvAp
            // 
            dgvAp.AllowUserToAddRows = false;
            dgvAp.AllowUserToDeleteRows = false;
            dgvAp.AllowUserToResizeColumns = false;
            dgvAp.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvAp.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle2.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAp.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAp.Columns.AddRange(new DataGridViewColumn[] { idapiario, nombreapi, fechadecreacionap, ubicacionap, capacidadcolmenasap, ColumnNumeroColmena, ColumnColmenasVivas, ColumnColmenasMuertas, ColumnEspacioColmena, ColumnFechaAlimentación, ColumnFechaRevision, ColumnRentado });
            dgvAp.EnableHeadersVisualStyles = false;
            dgvAp.GridColor = Color.FromArgb(217, 160, 139);
            dgvAp.Location = new Point(19, 179);
            dgvAp.Margin = new Padding(3, 4, 3, 4);
            dgvAp.MultiSelect = false;
            dgvAp.Name = "dgvAp";
            dgvAp.ReadOnly = true;
            dgvAp.RowHeadersVisible = false;
            dgvAp.RowHeadersWidth = 51;
            dgvAp.RowTemplate.Height = 25;
            dgvAp.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAp.Size = new Size(1320, 555);
            dgvAp.TabIndex = 14;
            dgvAp.CellClick += dgvAp_CellClick;
            dgvAp.CellDoubleClick += dataGridViewApiario_CellDoubleClick;
            // 
            // idapiario
            // 
            idapiario.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            idapiario.HeaderText = "ID";
            idapiario.MinimumWidth = 6;
            idapiario.Name = "idapiario";
            idapiario.ReadOnly = true;
            idapiario.SortMode = DataGridViewColumnSortMode.NotSortable;
            idapiario.Width = 32;
            // 
            // nombreapi
            // 
            nombreapi.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            nombreapi.HeaderText = "Nombre";
            nombreapi.MinimumWidth = 6;
            nombreapi.Name = "nombreapi";
            nombreapi.ReadOnly = true;
            nombreapi.SortMode = DataGridViewColumnSortMode.NotSortable;
            nombreapi.Width = 74;
            // 
            // fechadecreacionap
            // 
            fechadecreacionap.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            fechadecreacionap.HeaderText = "Fecha de creación";
            fechadecreacionap.MinimumWidth = 6;
            fechadecreacionap.Name = "fechadecreacionap";
            fechadecreacionap.ReadOnly = true;
            fechadecreacionap.SortMode = DataGridViewColumnSortMode.NotSortable;
            fechadecreacionap.Width = 132;
            // 
            // ubicacionap
            // 
            ubicacionap.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ubicacionap.HeaderText = "Ubicación";
            ubicacionap.MinimumWidth = 6;
            ubicacionap.Name = "ubicacionap";
            ubicacionap.ReadOnly = true;
            ubicacionap.SortMode = DataGridViewColumnSortMode.NotSortable;
            ubicacionap.Width = 87;
            // 
            // capacidadcolmenasap
            // 
            capacidadcolmenasap.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            capacidadcolmenasap.HeaderText = "Capacidad de colmenas";
            capacidadcolmenasap.MinimumWidth = 6;
            capacidadcolmenasap.Name = "capacidadcolmenasap";
            capacidadcolmenasap.ReadOnly = true;
            capacidadcolmenasap.SortMode = DataGridViewColumnSortMode.NotSortable;
            capacidadcolmenasap.Width = 169;
            // 
            // ColumnNumeroColmena
            // 
            ColumnNumeroColmena.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnNumeroColmena.HeaderText = "Número de colmenas";
            ColumnNumeroColmena.MinimumWidth = 6;
            ColumnNumeroColmena.Name = "ColumnNumeroColmena";
            ColumnNumeroColmena.ReadOnly = true;
            ColumnNumeroColmena.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnNumeroColmena.Width = 153;
            // 
            // ColumnColmenasVivas
            // 
            ColumnColmenasVivas.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnColmenasVivas.HeaderText = "Colmenas vivas";
            ColumnColmenasVivas.MinimumWidth = 6;
            ColumnColmenasVivas.Name = "ColumnColmenasVivas";
            ColumnColmenasVivas.ReadOnly = true;
            ColumnColmenasVivas.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnColmenasVivas.Width = 116;
            // 
            // ColumnColmenasMuertas
            // 
            ColumnColmenasMuertas.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnColmenasMuertas.HeaderText = "Colmenas muertas";
            ColumnColmenasMuertas.MinimumWidth = 6;
            ColumnColmenasMuertas.Name = "ColumnColmenasMuertas";
            ColumnColmenasMuertas.ReadOnly = true;
            ColumnColmenasMuertas.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnColmenasMuertas.Width = 138;
            // 
            // ColumnEspacioColmena
            // 
            ColumnEspacioColmena.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnEspacioColmena.HeaderText = "Espacios libres";
            ColumnEspacioColmena.MinimumWidth = 6;
            ColumnEspacioColmena.Name = "ColumnEspacioColmena";
            ColumnEspacioColmena.ReadOnly = true;
            ColumnEspacioColmena.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnEspacioColmena.Width = 112;
            // 
            // ColumnFechaAlimentación
            // 
            ColumnFechaAlimentación.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnFechaAlimentación.HeaderText = "Última fecha de alimentación";
            ColumnFechaAlimentación.MinimumWidth = 6;
            ColumnFechaAlimentación.Name = "ColumnFechaAlimentación";
            ColumnFechaAlimentación.ReadOnly = true;
            ColumnFechaAlimentación.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnFechaAlimentación.Width = 206;
            // 
            // ColumnFechaRevision
            // 
            ColumnFechaRevision.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnFechaRevision.HeaderText = "Última fecha de revisión";
            ColumnFechaRevision.MinimumWidth = 6;
            ColumnFechaRevision.Name = "ColumnFechaRevision";
            ColumnFechaRevision.ReadOnly = true;
            ColumnFechaRevision.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnFechaRevision.Width = 122;
            // 
            // ColumnRentado
            // 
            ColumnRentado.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnRentado.HeaderText = "Rentado";
            ColumnRentado.MinimumWidth = 6;
            ColumnRentado.Name = "ColumnRentado";
            ColumnRentado.ReadOnly = true;
            ColumnRentado.Resizable = DataGridViewTriState.True;
            ColumnRentado.Width = 76;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(404, 97);
            label2.Name = "label2";
            label2.Size = new Size(106, 22);
            label2.TabIndex = 16;
            label2.Text = "Ver apiarios:";
            // 
            // cbxVerAp
            // 
            cbxVerAp.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerAp.FormattingEnabled = true;
            cbxVerAp.Items.AddRange(new object[] { "Habilitados", "Inhabilitados", "No rentados", "Rentados" });
            cbxVerAp.Location = new Point(404, 117);
            cbxVerAp.Name = "cbxVerAp";
            cbxVerAp.Size = new Size(177, 28);
            cbxVerAp.Sorted = true;
            cbxVerAp.TabIndex = 17;
            cbxVerAp.SelectedIndexChanged += cbxVerAp_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(608, 97);
            label3.Name = "label3";
            label3.Size = new Size(108, 22);
            label3.TabIndex = 18;
            label3.Text = "Ordenar por:";
            // 
            // cbxOrdenarAp
            // 
            cbxOrdenarAp.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarAp.FormattingEnabled = true;
            cbxOrdenarAp.Items.AddRange(new object[] { "Capacidad de colmenas", "Fecha de creación", "ID", "Nombre", "Número de colmenas", "Rentado", "Ubicación" });
            cbxOrdenarAp.Location = new Point(608, 117);
            cbxOrdenarAp.Name = "cbxOrdenarAp";
            cbxOrdenarAp.Size = new Size(189, 28);
            cbxOrdenarAp.Sorted = true;
            cbxOrdenarAp.TabIndex = 19;
            cbxOrdenarAp.SelectedIndexChanged += cbxOrdenarAp_SelectedIndexChanged;
            // 
            // cbxOrdenAp
            // 
            cbxOrdenAp.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenAp.FormattingEnabled = true;
            cbxOrdenAp.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenAp.Location = new Point(820, 117);
            cbxOrdenAp.Name = "cbxOrdenAp";
            cbxOrdenAp.Size = new Size(189, 28);
            cbxOrdenAp.Sorted = true;
            cbxOrdenAp.TabIndex = 21;
            cbxOrdenAp.SelectedIndexChanged += cbxOrdenAp_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(820, 97);
            label1.Name = "label1";
            label1.Size = new Size(62, 22);
            label1.TabIndex = 20;
            label1.Text = "Orden:";
            // 
            // buttonEditarApiario
            // 
            buttonEditarApiario.BackColor = Color.FromArgb(166, 81, 73);
            buttonEditarApiario.FlatAppearance.BorderSize = 0;
            buttonEditarApiario.FlatStyle = FlatStyle.Flat;
            buttonEditarApiario.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarApiario.ForeColor = SystemColors.ControlLightLight;
            buttonEditarApiario.Image = (Image)resources.GetObject("buttonEditarApiario.Image");
            buttonEditarApiario.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarApiario.Location = new Point(3, 3);
            buttonEditarApiario.Name = "buttonEditarApiario";
            buttonEditarApiario.Size = new Size(118, 45);
            buttonEditarApiario.TabIndex = 86;
            buttonEditarApiario.Text = "Editar";
            buttonEditarApiario.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarApiario.UseVisualStyleBackColor = false;
            buttonEditarApiario.Click += buttonEditarApiario_Click;
            // 
            // buttonInhabilitarApiario
            // 
            buttonInhabilitarApiario.BackColor = Color.FromArgb(166, 81, 73);
            buttonInhabilitarApiario.FlatAppearance.BorderSize = 0;
            buttonInhabilitarApiario.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarApiario.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarApiario.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarApiario.Image = (Image)resources.GetObject("buttonInhabilitarApiario.Image");
            buttonInhabilitarApiario.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarApiario.Location = new Point(127, 3);
            buttonInhabilitarApiario.Name = "buttonInhabilitarApiario";
            buttonInhabilitarApiario.Size = new Size(150, 45);
            buttonInhabilitarApiario.TabIndex = 87;
            buttonInhabilitarApiario.Text = "Inhabilitar";
            buttonInhabilitarApiario.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarApiario.UseVisualStyleBackColor = false;
            buttonInhabilitarApiario.Click += buttonInhabilitarApiario_Click;
            // 
            // buttonHistorialFechas
            // 
            buttonHistorialFechas.BackColor = Color.FromArgb(166, 81, 73);
            buttonHistorialFechas.FlatAppearance.BorderSize = 0;
            buttonHistorialFechas.FlatStyle = FlatStyle.Flat;
            buttonHistorialFechas.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonHistorialFechas.ForeColor = SystemColors.ControlLightLight;
            buttonHistorialFechas.Image = (Image)resources.GetObject("buttonHistorialFechas.Image");
            buttonHistorialFechas.ImageAlign = ContentAlignment.MiddleLeft;
            buttonHistorialFechas.Location = new Point(283, 3);
            buttonHistorialFechas.Name = "buttonHistorialFechas";
            buttonHistorialFechas.Size = new Size(154, 45);
            buttonHistorialFechas.TabIndex = 88;
            buttonHistorialFechas.Text = "Ver fechas";
            buttonHistorialFechas.TextAlign = ContentAlignment.MiddleRight;
            buttonHistorialFechas.UseVisualStyleBackColor = false;
            buttonHistorialFechas.Click += buttonHistorialFechas_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(16, 97);
            label4.Name = "label4";
            label4.Size = new Size(70, 22);
            label4.TabIndex = 89;
            label4.Text = "Buscar:";
            // 
            // txtBuscarAp
            // 
            txtBuscarAp.Location = new Point(16, 117);
            txtBuscarAp.Name = "txtBuscarAp";
            txtBuscarAp.Size = new Size(181, 27);
            txtBuscarAp.TabIndex = 90;
            txtBuscarAp.KeyPress += txtBuscarAp_KeyPress;
            // 
            // cbxBuscarPorAp
            // 
            cbxBuscarPorAp.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorAp.FormattingEnabled = true;
            cbxBuscarPorAp.Items.AddRange(new object[] { "Capacidad de colmenas", "ID", "Nombre", "Número de colmenas", "Ubicación" });
            cbxBuscarPorAp.Location = new Point(214, 117);
            cbxBuscarPorAp.Name = "cbxBuscarPorAp";
            cbxBuscarPorAp.Size = new Size(177, 28);
            cbxBuscarPorAp.Sorted = true;
            cbxBuscarPorAp.TabIndex = 92;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(214, 97);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 91;
            label5.Text = "Buscar por:";
            // 
            // buttonVerRenta
            // 
            buttonVerRenta.BackColor = Color.FromArgb(166, 81, 73);
            buttonVerRenta.FlatAppearance.BorderSize = 0;
            buttonVerRenta.FlatStyle = FlatStyle.Flat;
            buttonVerRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonVerRenta.ForeColor = SystemColors.ControlLightLight;
            buttonVerRenta.Image = (Image)resources.GetObject("buttonVerRenta.Image");
            buttonVerRenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonVerRenta.Location = new Point(443, 3);
            buttonVerRenta.Name = "buttonVerRenta";
            buttonVerRenta.Size = new Size(159, 45);
            buttonVerRenta.TabIndex = 93;
            buttonVerRenta.Text = "Ver rentas";
            buttonVerRenta.TextAlign = ContentAlignment.MiddleRight;
            buttonVerRenta.UseVisualStyleBackColor = false;
            buttonVerRenta.Click += buttonVerRenta_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(buttonEditarApiario);
            flowLayoutPanel1.Controls.Add(buttonInhabilitarApiario);
            flowLayoutPanel1.Controls.Add(buttonHistorialFechas);
            flowLayoutPanel1.Controls.Add(buttonVerRenta);
            flowLayoutPanel1.Controls.Add(btnReporte);
            flowLayoutPanel1.Controls.Add(btnHabilitar);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 692);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1386, 55);
            flowLayoutPanel1.TabIndex = 95;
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
            btnReporte.Location = new Point(608, 3);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(134, 45);
            btnReporte.TabIndex = 192;
            btnReporte.Text = "Reporte";
            btnReporte.TextAlign = ContentAlignment.MiddleRight;
            btnReporte.UseVisualStyleBackColor = false;
            btnReporte.Click += btnReporte_Click;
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
            btnHabilitar.Location = new Point(748, 3);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(139, 45);
            btnHabilitar.TabIndex = 193;
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.TextAlign = ContentAlignment.MiddleRight;
            btnHabilitar.UseVisualStyleBackColor = false;
            btnHabilitar.Click += btnHabilitar_Click;
            // 
            // FormVerApiarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1386, 747);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(cbxBuscarPorAp);
            Controls.Add(label5);
            Controls.Add(txtBuscarAp);
            Controls.Add(label4);
            Controls.Add(cbxOrdenAp);
            Controls.Add(label1);
            Controls.Add(cbxOrdenarAp);
            Controls.Add(label3);
            Controls.Add(cbxVerAp);
            Controls.Add(label2);
            Controls.Add(dgvAp);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormVerApiarios";
            Text = "FormVerApiarios";
            Load += FormVerApiarios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAp).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAp;
        private Label label2;
        private ComboBox cbxVerAp;
        private Label label3;
        private ComboBox cbxOrdenarAp;
        private ComboBox cbxOrdenAp;
        private Label label1;
        private Button buttonEditarApiario;
        private Button buttonInhabilitarApiario;
        private Button buttonHistorialFechas;
        private Label label4;
        private TextBox txtBuscarAp;
        private ComboBox cbxBuscarPorAp;
        private Label label5;
        private Button buttonVerRenta;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnReporte;
        private DataGridViewTextBoxColumn idapiario;
        private DataGridViewTextBoxColumn nombreapi;
        private DataGridViewTextBoxColumn fechadecreacionap;
        private DataGridViewTextBoxColumn ubicacionap;
        private DataGridViewTextBoxColumn capacidadcolmenasap;
        private DataGridViewTextBoxColumn ColumnNumeroColmena;
        private DataGridViewTextBoxColumn ColumnColmenasVivas;
        private DataGridViewTextBoxColumn ColumnColmenasMuertas;
        private DataGridViewTextBoxColumn ColumnEspacioColmena;
        private DataGridViewTextBoxColumn ColumnFechaAlimentación;
        private DataGridViewTextBoxColumn ColumnFechaRevision;
        private DataGridViewCheckBoxColumn ColumnRentado;
        private Button btnHabilitar;
    }

    /*private DataGridView dgvAp;
    
    private ComboBox cbxVerAp;
    private ComboBox cbxOrdenarAp;
    private ComboBox cbxOrdenAp;
    private Button buttonEditarApiario;
    private Button buttonInhabilitarApiario;
    private Button buttonHistorialFechas;
    private TextBox txtBuscarAp;
    private ComboBox cbxBuscarPorAp;
    private Button buttonVerRenta;

    private DataGridViewTextBoxColumn idapiario;
    private DataGridViewTextBoxColumn nombreapi;
    private DataGridViewTextBoxColumn fechadecreacionap;
    private DataGridViewTextBoxColumn ubicacionap;
    private DataGridViewTextBoxColumn capacidadcolmenasap;
    private DataGridViewTextBoxColumn ColumnNumeroColmena;
    private DataGridViewTextBoxColumn ColumnColmenasVivas;
    private DataGridViewTextBoxColumn ColumnColmenasMuertas;
    private DataGridViewTextBoxColumn ColumnEspacioColmena;
    private DataGridViewTextBoxColumn ColumnFechaAlimentación;
    private DataGridViewTextBoxColumn ColumnFechaRevision;
    private DataGridViewTextBoxColumn ColumnRentado;
    private Button button1;
    */
}