namespace ApiBee
{
    partial class FormVerClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerClientes));
            dgvCL = new DataGridView();
            ColumnIdCliente = new DataGridViewTextBoxColumn();
            ColumnNombreCliente = new DataGridViewTextBoxColumn();
            ColumnApellido = new DataGridViewTextBoxColumn();
            ColumnFechaIngreso = new DataGridViewTextBoxColumn();
            ColumnEmpresa = new DataGridViewTextBoxColumn();
            ColumnPuestoCliente = new DataGridViewTextBoxColumn();
            ColumnRazonSocial = new DataGridViewTextBoxColumn();
            ColumnRFC = new DataGridViewTextBoxColumn();
            ColumnTelCliente = new DataGridViewTextBoxColumn();
            ColumnCorreoCliente = new DataGridViewTextBoxColumn();
            cbxBuscarPorCL = new ComboBox();
            label5 = new Label();
            txtBuscarCL = new TextBox();
            label4 = new Label();
            cbxOrdenarCL = new ComboBox();
            label3 = new Label();
            cbxVerCL = new ComboBox();
            label6 = new Label();
            buttonInhabilitarCliente = new Button();
            buttonEditarCliente = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnHabilitar = new Button();
            cbxOrdenPr = new ComboBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCL).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCL
            // 
            dgvCL.AllowUserToAddRows = false;
            dgvCL.AllowUserToDeleteRows = false;
            dgvCL.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCL.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvCL.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCL.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCL.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCL.Columns.AddRange(new DataGridViewColumn[] { ColumnIdCliente, ColumnNombreCliente, ColumnApellido, ColumnFechaIngreso, ColumnEmpresa, ColumnPuestoCliente, ColumnRazonSocial, ColumnRFC, ColumnTelCliente, ColumnCorreoCliente });
            dgvCL.EnableHeadersVisualStyles = false;
            dgvCL.GridColor = Color.FromArgb(217, 160, 139);
            dgvCL.Location = new Point(22, 180);
            dgvCL.Margin = new Padding(3, 4, 3, 4);
            dgvCL.MultiSelect = false;
            dgvCL.Name = "dgvCL";
            dgvCL.ReadOnly = true;
            dgvCL.RowHeadersVisible = false;
            dgvCL.RowHeadersWidth = 51;
            dgvCL.RowTemplate.Height = 25;
            dgvCL.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCL.Size = new Size(1158, 451);
            dgvCL.TabIndex = 3;
            dgvCL.CellClick += dgvCL_CellClick;
            dgvCL.CellContentClick += dgvCL_CellContentClick;
            dgvCL.CellDoubleClick += dgvCL_CellDoubleClick;
            // 
            // ColumnIdCliente
            // 
            ColumnIdCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnIdCliente.HeaderText = "ID ";
            ColumnIdCliente.MinimumWidth = 6;
            ColumnIdCliente.Name = "ColumnIdCliente";
            ColumnIdCliente.ReadOnly = true;
            ColumnIdCliente.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnIdCliente.Visible = false;
            ColumnIdCliente.Width = 125;
            // 
            // ColumnNombreCliente
            // 
            ColumnNombreCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnNombreCliente.HeaderText = "Nombre";
            ColumnNombreCliente.MinimumWidth = 6;
            ColumnNombreCliente.Name = "ColumnNombreCliente";
            ColumnNombreCliente.ReadOnly = true;
            ColumnNombreCliente.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnApellido
            // 
            ColumnApellido.HeaderText = "Apellido";
            ColumnApellido.MinimumWidth = 6;
            ColumnApellido.Name = "ColumnApellido";
            ColumnApellido.ReadOnly = true;
            ColumnApellido.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnApellido.Width = 125;
            // 
            // ColumnFechaIngreso
            // 
            ColumnFechaIngreso.HeaderText = "Fecha de Ingreso";
            ColumnFechaIngreso.MinimumWidth = 6;
            ColumnFechaIngreso.Name = "ColumnFechaIngreso";
            ColumnFechaIngreso.ReadOnly = true;
            ColumnFechaIngreso.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnFechaIngreso.Width = 125;
            // 
            // ColumnEmpresa
            // 
            ColumnEmpresa.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEmpresa.HeaderText = "Empresa";
            ColumnEmpresa.MinimumWidth = 6;
            ColumnEmpresa.Name = "ColumnEmpresa";
            ColumnEmpresa.ReadOnly = true;
            ColumnEmpresa.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnPuestoCliente
            // 
            ColumnPuestoCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnPuestoCliente.HeaderText = "Puesto";
            ColumnPuestoCliente.MinimumWidth = 6;
            ColumnPuestoCliente.Name = "ColumnPuestoCliente";
            ColumnPuestoCliente.ReadOnly = true;
            ColumnPuestoCliente.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnRazonSocial
            // 
            ColumnRazonSocial.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRazonSocial.HeaderText = "Razón social";
            ColumnRazonSocial.MinimumWidth = 6;
            ColumnRazonSocial.Name = "ColumnRazonSocial";
            ColumnRazonSocial.ReadOnly = true;
            ColumnRazonSocial.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnRFC
            // 
            ColumnRFC.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRFC.HeaderText = "RFC";
            ColumnRFC.MinimumWidth = 6;
            ColumnRFC.Name = "ColumnRFC";
            ColumnRFC.ReadOnly = true;
            ColumnRFC.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnTelCliente
            // 
            ColumnTelCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTelCliente.HeaderText = "Teléfono";
            ColumnTelCliente.MinimumWidth = 6;
            ColumnTelCliente.Name = "ColumnTelCliente";
            ColumnTelCliente.ReadOnly = true;
            ColumnTelCliente.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnCorreoCliente
            // 
            ColumnCorreoCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCorreoCliente.HeaderText = "Correo electrónico";
            ColumnCorreoCliente.MinimumWidth = 6;
            ColumnCorreoCliente.Name = "ColumnCorreoCliente";
            ColumnCorreoCliente.ReadOnly = true;
            ColumnCorreoCliente.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // cbxBuscarPorCL
            // 
            cbxBuscarPorCL.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorCL.FormattingEnabled = true;
            cbxBuscarPorCL.Items.AddRange(new object[] { "Apellido", "Correo Electrónico", "Empresa", "Fecha de Ingreso", "Nombre", "Puesto", "Razón Social", "RFC", "Teléfono" });
            cbxBuscarPorCL.Location = new Point(230, 143);
            cbxBuscarPorCL.Name = "cbxBuscarPorCL";
            cbxBuscarPorCL.Size = new Size(177, 28);
            cbxBuscarPorCL.Sorted = true;
            cbxBuscarPorCL.TabIndex = 102;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(230, 116);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 101;
            label5.Text = "Buscar por:";
            // 
            // txtBuscarCL
            // 
            txtBuscarCL.Location = new Point(23, 143);
            txtBuscarCL.Name = "txtBuscarCL";
            txtBuscarCL.Size = new Size(181, 27);
            txtBuscarCL.TabIndex = 100;
            txtBuscarCL.KeyPress += txtBuscarCL_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(23, 116);
            label4.Name = "label4";
            label4.Size = new Size(70, 22);
            label4.TabIndex = 99;
            label4.Text = "Buscar:";
            // 
            // cbxOrdenarCL
            // 
            cbxOrdenarCL.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarCL.FormattingEnabled = true;
            cbxOrdenarCL.Items.AddRange(new object[] { "Apellido", "Correo Electrónico", "Empresa", "Fecha de Ingreso", "Nombre", "Puesto", "Razón Social", "RFC", "Teléfono" });
            cbxOrdenarCL.Location = new Point(618, 143);
            cbxOrdenarCL.Name = "cbxOrdenarCL";
            cbxOrdenarCL.Size = new Size(189, 28);
            cbxOrdenarCL.Sorted = true;
            cbxOrdenarCL.TabIndex = 96;
            cbxOrdenarCL.SelectedIndexChanged += cbxOrdenarCL_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(618, 116);
            label3.Name = "label3";
            label3.Size = new Size(108, 22);
            label3.TabIndex = 95;
            label3.Text = "Ordenar por:";
            // 
            // cbxVerCL
            // 
            cbxVerCL.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerCL.FormattingEnabled = true;
            cbxVerCL.Items.AddRange(new object[] { "Con empresa", "Habilitados", "Inhabilitados", "Sin empresa" });
            cbxVerCL.Location = new Point(422, 143);
            cbxVerCL.Name = "cbxVerCL";
            cbxVerCL.Size = new Size(177, 28);
            cbxVerCL.Sorted = true;
            cbxVerCL.TabIndex = 94;
            cbxVerCL.SelectedIndexChanged += cbxVerCL_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(422, 116);
            label6.Name = "label6";
            label6.Size = new Size(105, 22);
            label6.TabIndex = 93;
            label6.Text = "Ver clientes:";
            // 
            // buttonInhabilitarCliente
            // 
            buttonInhabilitarCliente.BackColor = Color.FromArgb(166, 81, 73);
            buttonInhabilitarCliente.FlatAppearance.BorderSize = 0;
            buttonInhabilitarCliente.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarCliente.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarCliente.Image = (Image)resources.GetObject("buttonInhabilitarCliente.Image");
            buttonInhabilitarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarCliente.Location = new Point(127, 4);
            buttonInhabilitarCliente.Margin = new Padding(3, 4, 3, 4);
            buttonInhabilitarCliente.Name = "buttonInhabilitarCliente";
            buttonInhabilitarCliente.Size = new Size(154, 45);
            buttonInhabilitarCliente.TabIndex = 104;
            buttonInhabilitarCliente.Text = "Inhabilitar";
            buttonInhabilitarCliente.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarCliente.UseVisualStyleBackColor = false;
            buttonInhabilitarCliente.Click += buttonInhabilitarCliente_Click;
            // 
            // buttonEditarCliente
            // 
            buttonEditarCliente.BackColor = Color.FromArgb(166, 81, 73);
            buttonEditarCliente.FlatAppearance.BorderSize = 0;
            buttonEditarCliente.FlatStyle = FlatStyle.Flat;
            buttonEditarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarCliente.ForeColor = SystemColors.ControlLightLight;
            buttonEditarCliente.Image = (Image)resources.GetObject("buttonEditarCliente.Image");
            buttonEditarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarCliente.Location = new Point(3, 4);
            buttonEditarCliente.Margin = new Padding(3, 4, 3, 4);
            buttonEditarCliente.Name = "buttonEditarCliente";
            buttonEditarCliente.Size = new Size(118, 45);
            buttonEditarCliente.TabIndex = 103;
            buttonEditarCliente.Text = "Editar";
            buttonEditarCliente.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarCliente.UseVisualStyleBackColor = false;
            buttonEditarCliente.Click += buttonEditarCliente_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(buttonEditarCliente);
            flowLayoutPanel1.Controls.Add(buttonInhabilitarCliente);
            flowLayoutPanel1.Controls.Add(btnHabilitar);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 979);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1215, 72);
            flowLayoutPanel1.TabIndex = 105;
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
            btnHabilitar.Location = new Point(287, 4);
            btnHabilitar.Margin = new Padding(3, 4, 3, 4);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(137, 45);
            btnHabilitar.TabIndex = 105;
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.TextAlign = ContentAlignment.MiddleRight;
            btnHabilitar.UseVisualStyleBackColor = false;
            btnHabilitar.Click += btnHabilitar_Click;
            // 
            // cbxOrdenPr
            // 
            cbxOrdenPr.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenPr.FormattingEnabled = true;
            cbxOrdenPr.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenPr.Location = new Point(825, 144);
            cbxOrdenPr.Margin = new Padding(3, 4, 3, 4);
            cbxOrdenPr.Name = "cbxOrdenPr";
            cbxOrdenPr.Size = new Size(215, 28);
            cbxOrdenPr.Sorted = true;
            cbxOrdenPr.TabIndex = 107;
            cbxOrdenPr.SelectedIndexChanged += cbxOrdenPr_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(825, 116);
            label1.Name = "label1";
            label1.Size = new Size(62, 22);
            label1.TabIndex = 106;
            label1.Text = "Orden:";
            // 
            // FormVerClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1215, 1051);
            Controls.Add(cbxOrdenPr);
            Controls.Add(label1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(cbxBuscarPorCL);
            Controls.Add(label5);
            Controls.Add(txtBuscarCL);
            Controls.Add(label4);
            Controls.Add(cbxOrdenarCL);
            Controls.Add(label3);
            Controls.Add(cbxVerCL);
            Controls.Add(label6);
            Controls.Add(dgvCL);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormVerClientes";
            Text = "FormVerClientes";
            Load += FormVerClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCL).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCL;
        private ComboBox cbxBuscarPorCL;
        private Label label5;
        private TextBox txtBuscarCL;
        private Label label4;
        private ComboBox cbxOrdenarCL;
        private Label label3;
        private ComboBox cbxVerCL;
        private Label label6;
        private Button buttonInhabilitarCliente;
        private Button buttonEditarCliente;
        private FlowLayoutPanel flowLayoutPanel1;
        private ComboBox cbxOrdenPr;
        private Label label1;
        private DataGridViewTextBoxColumn ColumnIdCliente;
        private DataGridViewTextBoxColumn ColumnNombreCliente;
        private DataGridViewTextBoxColumn ColumnApellido;
        private DataGridViewTextBoxColumn ColumnFechaIngreso;
        private DataGridViewTextBoxColumn ColumnEmpresa;
        private DataGridViewTextBoxColumn ColumnPuestoCliente;
        private DataGridViewTextBoxColumn ColumnRazonSocial;
        private DataGridViewTextBoxColumn ColumnRFC;
        private DataGridViewTextBoxColumn ColumnTelCliente;
        private DataGridViewTextBoxColumn ColumnCorreoCliente;
        private Button btnHabilitar;
    }
}