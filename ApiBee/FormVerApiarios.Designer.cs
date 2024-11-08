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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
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
            ColumnRentado = new DataGridViewTextBoxColumn();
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
            button1 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dgvAp).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvAp
            // 
            dgvAp.AllowUserToAddRows = false;
            dgvAp.AllowUserToDeleteRows = false;
            dgvAp.AllowUserToResizeColumns = false;
            dgvAp.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvAp.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvAp.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAp.Columns.AddRange(new DataGridViewColumn[] { idapiario, nombreapi, fechadecreacionap, ubicacionap, capacidadcolmenasap, ColumnNumeroColmena, ColumnColmenasVivas, ColumnColmenasMuertas, ColumnEspacioColmena, ColumnFechaAlimentación, ColumnFechaRevision, ColumnRentado });
            dgvAp.EnableHeadersVisualStyles = false;
            dgvAp.GridColor = Color.FromArgb(220, 173, 141);
            dgvAp.Location = new Point(19, 124);
            dgvAp.Name = "dgvAp";
            dgvAp.ReadOnly = true;
            dgvAp.RowHeadersVisible = false;
            dgvAp.RowHeadersWidth = 51;
            dgvAp.RowTemplate.Height = 25;
            dgvAp.Size = new Size(898, 416);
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
            idapiario.Width = 45;
            // 
            // nombreapi
            // 
            nombreapi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            nombreapi.HeaderText = "Nombre";
            nombreapi.MinimumWidth = 6;
            nombreapi.Name = "nombreapi";
            nombreapi.ReadOnly = true;
            // 
            // fechadecreacionap
            // 
            fechadecreacionap.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            fechadecreacionap.HeaderText = "Fecha de creación";
            fechadecreacionap.MinimumWidth = 6;
            fechadecreacionap.Name = "fechadecreacionap";
            fechadecreacionap.ReadOnly = true;
            // 
            // ubicacionap
            // 
            ubicacionap.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ubicacionap.HeaderText = "Ubicación";
            ubicacionap.MinimumWidth = 6;
            ubicacionap.Name = "ubicacionap";
            ubicacionap.ReadOnly = true;
            // 
            // capacidadcolmenasap
            // 
            capacidadcolmenasap.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            capacidadcolmenasap.HeaderText = "Capacidad de colmenas";
            capacidadcolmenasap.MinimumWidth = 6;
            capacidadcolmenasap.Name = "capacidadcolmenasap";
            capacidadcolmenasap.ReadOnly = true;
            // 
            // ColumnNumeroColmena
            // 
            ColumnNumeroColmena.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnNumeroColmena.HeaderText = "Número de colmenas";
            ColumnNumeroColmena.MinimumWidth = 6;
            ColumnNumeroColmena.Name = "ColumnNumeroColmena";
            ColumnNumeroColmena.ReadOnly = true;
            // 
            // ColumnColmenasVivas
            // 
            ColumnColmenasVivas.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnColmenasVivas.HeaderText = "Colmenas vivas";
            ColumnColmenasVivas.MinimumWidth = 6;
            ColumnColmenasVivas.Name = "ColumnColmenasVivas";
            ColumnColmenasVivas.ReadOnly = true;
            // 
            // ColumnColmenasMuertas
            // 
            ColumnColmenasMuertas.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnColmenasMuertas.HeaderText = "Colmenas muertas";
            ColumnColmenasMuertas.MinimumWidth = 6;
            ColumnColmenasMuertas.Name = "ColumnColmenasMuertas";
            ColumnColmenasMuertas.ReadOnly = true;
            // 
            // ColumnEspacioColmena
            // 
            ColumnEspacioColmena.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEspacioColmena.HeaderText = "Espacios libres";
            ColumnEspacioColmena.MinimumWidth = 6;
            ColumnEspacioColmena.Name = "ColumnEspacioColmena";
            ColumnEspacioColmena.ReadOnly = true;
            // 
            // ColumnFechaAlimentación
            // 
            ColumnFechaAlimentación.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFechaAlimentación.HeaderText = "Última fecha de alimentación";
            ColumnFechaAlimentación.MinimumWidth = 6;
            ColumnFechaAlimentación.Name = "ColumnFechaAlimentación";
            ColumnFechaAlimentación.ReadOnly = true;
            // 
            // ColumnFechaRevision
            // 
            ColumnFechaRevision.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFechaRevision.HeaderText = "Última fecha de revisión";
            ColumnFechaRevision.MinimumWidth = 6;
            ColumnFechaRevision.Name = "ColumnFechaRevision";
            ColumnFechaRevision.ReadOnly = true;
            // 
            // ColumnRentado
            // 
            ColumnRentado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRentado.HeaderText = "Rentado";
            ColumnRentado.MinimumWidth = 6;
            ColumnRentado.Name = "ColumnRentado";
            ColumnRentado.ReadOnly = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(356, 48);
            label2.Name = "label2";
            label2.Size = new Size(89, 18);
            label2.TabIndex = 16;
            label2.Text = "Ver apiarios:";
            // 
            // cbxVerAp
            // 
            cbxVerAp.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerAp.FormattingEnabled = true;
            cbxVerAp.Items.AddRange(new object[] { "Inhabilitados", "Rentados", "Todos" });
            cbxVerAp.Location = new Point(356, 63);
            cbxVerAp.Margin = new Padding(3, 2, 3, 2);
            cbxVerAp.Name = "cbxVerAp";
            cbxVerAp.Size = new Size(155, 23);
            cbxVerAp.Sorted = true;
            cbxVerAp.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(535, 48);
            label3.Name = "label3";
            label3.Size = new Size(89, 18);
            label3.TabIndex = 18;
            label3.Text = "Ordenar por:";
            // 
            // cbxOrdenarAp
            // 
            cbxOrdenarAp.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarAp.FormattingEnabled = true;
            cbxOrdenarAp.Location = new Point(535, 63);
            cbxOrdenarAp.Margin = new Padding(3, 2, 3, 2);
            cbxOrdenarAp.Name = "cbxOrdenarAp";
            cbxOrdenarAp.Size = new Size(166, 23);
            cbxOrdenarAp.Sorted = true;
            cbxOrdenarAp.TabIndex = 19;
            // 
            // cbxOrdenAp
            // 
            cbxOrdenAp.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenAp.FormattingEnabled = true;
            cbxOrdenAp.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenAp.Location = new Point(720, 63);
            cbxOrdenAp.Margin = new Padding(3, 2, 3, 2);
            cbxOrdenAp.Name = "cbxOrdenAp";
            cbxOrdenAp.Size = new Size(166, 23);
            cbxOrdenAp.Sorted = true;
            cbxOrdenAp.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(720, 48);
            label1.Name = "label1";
            label1.Size = new Size(51, 18);
            label1.TabIndex = 20;
            label1.Text = "Orden:";
            // 
            // buttonEditarApiario
            // 
            buttonEditarApiario.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarApiario.FlatAppearance.BorderSize = 0;
            buttonEditarApiario.FlatStyle = FlatStyle.Flat;
            buttonEditarApiario.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarApiario.ForeColor = SystemColors.ControlLightLight;
            buttonEditarApiario.Image = (Image)resources.GetObject("buttonEditarApiario.Image");
            buttonEditarApiario.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarApiario.Location = new Point(3, 2);
            buttonEditarApiario.Margin = new Padding(3, 2, 3, 2);
            buttonEditarApiario.Name = "buttonEditarApiario";
            buttonEditarApiario.Size = new Size(103, 34);
            buttonEditarApiario.TabIndex = 86;
            buttonEditarApiario.Text = "Editar";
            buttonEditarApiario.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarApiario.UseVisualStyleBackColor = false;
            buttonEditarApiario.Click += buttonEditarApiario_Click;
            // 
            // buttonInhabilitarApiario
            // 
            buttonInhabilitarApiario.BackColor = Color.FromArgb(175, 73, 73);
            buttonInhabilitarApiario.FlatAppearance.BorderSize = 0;
            buttonInhabilitarApiario.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarApiario.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarApiario.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarApiario.Image = (Image)resources.GetObject("buttonInhabilitarApiario.Image");
            buttonInhabilitarApiario.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarApiario.Location = new Point(112, 2);
            buttonInhabilitarApiario.Margin = new Padding(3, 2, 3, 2);
            buttonInhabilitarApiario.Name = "buttonInhabilitarApiario";
            buttonInhabilitarApiario.Size = new Size(131, 34);
            buttonInhabilitarApiario.TabIndex = 87;
            buttonInhabilitarApiario.Text = "Inhabilitar";
            buttonInhabilitarApiario.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarApiario.UseVisualStyleBackColor = false;
            // 
            // buttonHistorialFechas
            // 
            buttonHistorialFechas.BackColor = Color.FromArgb(175, 73, 73);
            buttonHistorialFechas.FlatAppearance.BorderSize = 0;
            buttonHistorialFechas.FlatStyle = FlatStyle.Flat;
            buttonHistorialFechas.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonHistorialFechas.ForeColor = SystemColors.ControlLightLight;
            buttonHistorialFechas.Image = (Image)resources.GetObject("buttonHistorialFechas.Image");
            buttonHistorialFechas.ImageAlign = ContentAlignment.MiddleLeft;
            buttonHistorialFechas.Location = new Point(249, 2);
            buttonHistorialFechas.Margin = new Padding(3, 2, 3, 2);
            buttonHistorialFechas.Name = "buttonHistorialFechas";
            buttonHistorialFechas.Size = new Size(135, 34);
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
            label4.Location = new Point(17, 48);
            label4.Name = "label4";
            label4.Size = new Size(57, 18);
            label4.TabIndex = 89;
            label4.Text = "Buscar:";
            // 
            // txtBuscarAp
            // 
            txtBuscarAp.Location = new Point(17, 63);
            txtBuscarAp.Margin = new Padding(3, 2, 3, 2);
            txtBuscarAp.Name = "txtBuscarAp";
            txtBuscarAp.Size = new Size(159, 23);
            txtBuscarAp.TabIndex = 90;
            // 
            // cbxBuscarPorAp
            // 
            cbxBuscarPorAp.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorAp.FormattingEnabled = true;
            cbxBuscarPorAp.Items.AddRange(new object[] { "Capacidad de colmenas", "Fecha de alimentación", "Fecha de creación", "Fecha de revisión", "ID", "Nombre", "Número de colmenas", "Ubicación" });
            cbxBuscarPorAp.Location = new Point(190, 63);
            cbxBuscarPorAp.Margin = new Padding(3, 2, 3, 2);
            cbxBuscarPorAp.Name = "cbxBuscarPorAp";
            cbxBuscarPorAp.Size = new Size(155, 23);
            cbxBuscarPorAp.Sorted = true;
            cbxBuscarPorAp.TabIndex = 92;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(190, 48);
            label5.Name = "label5";
            label5.Size = new Size(82, 18);
            label5.TabIndex = 91;
            label5.Text = "Buscar por:";
            // 
            // buttonVerRenta
            // 
            buttonVerRenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonVerRenta.FlatAppearance.BorderSize = 0;
            buttonVerRenta.FlatStyle = FlatStyle.Flat;
            buttonVerRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonVerRenta.ForeColor = SystemColors.ControlLightLight;
            buttonVerRenta.Image = (Image)resources.GetObject("buttonVerRenta.Image");
            buttonVerRenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonVerRenta.Location = new Point(390, 2);
            buttonVerRenta.Margin = new Padding(3, 2, 3, 2);
            buttonVerRenta.Name = "buttonVerRenta";
            buttonVerRenta.Size = new Size(139, 34);
            buttonVerRenta.TabIndex = 93;
            buttonVerRenta.Text = "Ver rentas";
            buttonVerRenta.TextAlign = ContentAlignment.MiddleRight;
            buttonVerRenta.UseVisualStyleBackColor = false;
            buttonVerRenta.Click += buttonVerRenta_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(175, 73, 73);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(535, 2);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(108, 34);
            button1.TabIndex = 94;
            button1.Text = "Rentar";
            button1.TextAlign = ContentAlignment.MiddleRight;
            button1.UseVisualStyleBackColor = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(buttonEditarApiario);
            flowLayoutPanel1.Controls.Add(buttonInhabilitarApiario);
            flowLayoutPanel1.Controls.Add(buttonHistorialFechas);
            flowLayoutPanel1.Controls.Add(buttonVerRenta);
            flowLayoutPanel1.Controls.Add(button1);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 529);
            flowLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1213, 31);
            flowLayoutPanel1.TabIndex = 95;
            // 
            // FormVerApiarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1213, 560);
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
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormVerApiarios";
            Text = "FormVerApiarios";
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
        private FlowLayoutPanel flowLayoutPanel1;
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