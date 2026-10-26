namespace ApiBee
{
    partial class FormVerColmenas
    {
        // Required designer variable.
        private System.ComponentModel.IContainer components = null;
        // Clean up any resources being used.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        // Required method for Designer support - do not modify
        // the contents of this method with the code editor.
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerColmenas));
            dgvCo = new DataGridView();
            ColumnIdColmena = new DataGridViewTextBoxColumn();
            ColumnIdApiario = new DataGridViewTextBoxColumn();
            ColumnLugarApiario = new DataGridViewTextBoxColumn();
            ColumnFechaAgregado = new DataGridViewTextBoxColumn();
            ColumnOrigen = new DataGridViewTextBoxColumn();
            ColumnBastidores = new DataGridViewTextBoxColumn();
            ColumnEstado = new DataGridViewTextBoxColumn();
            ColumnReina = new DataGridViewCheckBoxColumn();
            ColumnAlza = new DataGridViewCheckBoxColumn();
            cbxVerCo = new ComboBox();
            label3 = new Label();
            cbxOrdenarCo = new ComboBox();
            label2 = new Label();
            cbxOrdenCo = new ComboBox();
            label4 = new Label();
            buttonEditarColmena = new Button();
            buttonInhabilitarColmena = new Button();
            label1 = new Label();
            txtBuscarCo = new TextBox();
            cbxBuscarPorCo = new ComboBox();
            label5 = new Label();
            buttonDivision = new Button();
            lbColmenasDe = new Label();
            btnReporte = new Button();
            btnHabilitar = new Button();
            buttonAgregarColmena = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCo).BeginInit();
            SuspendLayout();
            // 
            // dgvCo
            // 
            dgvCo.AllowUserToAddRows = false;
            dgvCo.AllowUserToDeleteRows = false;
            dgvCo.AllowUserToResizeRows = false;
            dgvCo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCo.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvCo.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvCo.BorderStyle = BorderStyle.None;
            dgvCo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCo.Columns.AddRange(new DataGridViewColumn[] { ColumnIdColmena, ColumnIdApiario, ColumnLugarApiario, ColumnFechaAgregado, ColumnOrigen, ColumnBastidores, ColumnEstado, ColumnReina, ColumnAlza });
            dgvCo.EnableHeadersVisualStyles = false;
            dgvCo.GridColor = Color.FromArgb(217, 160, 139);
            dgvCo.Location = new Point(24, 156);
            dgvCo.Margin = new Padding(3, 4, 3, 4);
            dgvCo.MultiSelect = false;
            dgvCo.Name = "dgvCo";
            dgvCo.ReadOnly = true;
            dgvCo.RowHeadersVisible = false;
            dgvCo.RowHeadersWidth = 51;
            dgvCo.RowTemplate.Height = 28;
            dgvCo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCo.Size = new Size(1192, 476);
            dgvCo.TabIndex = 4;
            dgvCo.CellClick += dgvCo_CellClick;
            dgvCo.CellDoubleClick += dgvCo_CellDoubleClick;
            // 
            // ColumnIdColmena
            // 
            ColumnIdColmena.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnIdColmena.FillWeight = 75F;
            ColumnIdColmena.HeaderText = "Identificador";
            ColumnIdColmena.MinimumWidth = 65;
            ColumnIdColmena.Name = "ColumnIdColmena";
            ColumnIdColmena.ReadOnly = true;
            ColumnIdColmena.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnIdApiario
            // 
            ColumnIdApiario.HeaderText = "IDApiario";
            ColumnIdApiario.MinimumWidth = 6;
            ColumnIdApiario.Name = "ColumnIdApiario";
            ColumnIdApiario.ReadOnly = true;
            ColumnIdApiario.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnIdApiario.Visible = false;
            // 
            // ColumnLugarApiario
            // 
            ColumnLugarApiario.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnLugarApiario.HeaderText = "Apiario perteneciente";
            ColumnLugarApiario.MinimumWidth = 6;
            ColumnLugarApiario.Name = "ColumnLugarApiario";
            ColumnLugarApiario.ReadOnly = true;
            ColumnLugarApiario.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnLugarApiario.Visible = false;
            // 
            // ColumnFechaAgregado
            // 
            ColumnFechaAgregado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFechaAgregado.FillWeight = 105F;
            ColumnFechaAgregado.HeaderText = "Fecha de agregado";
            ColumnFechaAgregado.MinimumWidth = 80;
            ColumnFechaAgregado.Name = "ColumnFechaAgregado";
            ColumnFechaAgregado.ReadOnly = true;
            ColumnFechaAgregado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnOrigen
            // 
            ColumnOrigen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnOrigen.FillWeight = 115F;
            ColumnOrigen.HeaderText = "Origen";
            ColumnOrigen.MinimumWidth = 75;
            ColumnOrigen.Name = "ColumnOrigen";
            ColumnOrigen.ReadOnly = true;
            ColumnOrigen.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnBastidores
            // 
            ColumnBastidores.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnBastidores.FillWeight = 85F;
            ColumnBastidores.HeaderText = "Bastidores";
            ColumnBastidores.MinimumWidth = 65;
            ColumnBastidores.Name = "ColumnBastidores";
            ColumnBastidores.ReadOnly = true;
            ColumnBastidores.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnEstado
            // 
            ColumnEstado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEstado.FillWeight = 95F;
            ColumnEstado.HeaderText = "Estado";
            ColumnEstado.MinimumWidth = 65;
            ColumnEstado.Name = "ColumnEstado";
            ColumnEstado.ReadOnly = true;
            ColumnEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnReina
            // 
            ColumnReina.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnReina.FillWeight = 62F;
            ColumnReina.HeaderText = "Reina";
            ColumnReina.MinimumWidth = 52;
            ColumnReina.Name = "ColumnReina";
            ColumnReina.ReadOnly = true;
            ColumnReina.Resizable = DataGridViewTriState.True;
            // 
            // ColumnAlza
            // 
            ColumnAlza.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnAlza.FillWeight = 62F;
            ColumnAlza.HeaderText = "Alza";
            ColumnAlza.MinimumWidth = 52;
            ColumnAlza.Name = "ColumnAlza";
            ColumnAlza.ReadOnly = true;
            ColumnAlza.Resizable = DataGridViewTriState.True;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(24, 90);
            label1.Name = "label1";
            label1.Size = new Size(70, 22);
            label1.TabIndex = 32;
            label1.Text = "Buscar:";
            // 
            // txtBuscarCo
            // 
            txtBuscarCo.Location = new Point(24, 114);
            txtBuscarCo.Name = "txtBuscarCo";
            txtBuscarCo.Size = new Size(190, 27);
            txtBuscarCo.TabIndex = 33;
            txtBuscarCo.KeyPress += txtBuscarCo_KeyPress;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(230, 90);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 34;
            label5.Text = "Buscar por:";
            // 
            // cbxBuscarPorCo
            // 
            cbxBuscarPorCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorCo.FormattingEnabled = true;
            cbxBuscarPorCo.Items.AddRange(new object[] { "Bastidores", "Estado", "ID", "Origen", "Reina" });
            cbxBuscarPorCo.Location = new Point(230, 114);
            cbxBuscarPorCo.Name = "cbxBuscarPorCo";
            cbxBuscarPorCo.Size = new Size(190, 28);
            cbxBuscarPorCo.Sorted = true;
            cbxBuscarPorCo.TabIndex = 35;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(436, 90);
            label3.Name = "label3";
            label3.Size = new Size(120, 22);
            label3.TabIndex = 24;
            label3.Text = "Ver colmenas:";
            // 
            // cbxVerCo
            // 
            cbxVerCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerCo.FormattingEnabled = true;
            cbxVerCo.Items.AddRange(new object[] { "Con Alza", "Con Reina", "Habilitadas", "Inhabilitadas", "Sin Alza", "Sin Reina" });
            cbxVerCo.Location = new Point(436, 114);
            cbxVerCo.Name = "cbxVerCo";
            cbxVerCo.Size = new Size(190, 28);
            cbxVerCo.Sorted = true;
            cbxVerCo.TabIndex = 25;
            cbxVerCo.SelectedIndexChanged += cbxVerCo_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(642, 90);
            label2.Name = "label2";
            label2.Size = new Size(108, 22);
            label2.TabIndex = 26;
            label2.Text = "Ordenar por:";
            // 
            // cbxOrdenarCo
            // 
            cbxOrdenarCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarCo.FormattingEnabled = true;
            cbxOrdenarCo.Items.AddRange(new object[] { "Alza", "Bastidores", "Estado", "Fecha de Creación", "ID", "Origen", "Reina" });
            cbxOrdenarCo.Location = new Point(642, 114);
            cbxOrdenarCo.Name = "cbxOrdenarCo";
            cbxOrdenarCo.Size = new Size(190, 28);
            cbxOrdenarCo.Sorted = true;
            cbxOrdenarCo.TabIndex = 27;
            cbxOrdenarCo.SelectedIndexChanged += cbxOrdenarCo_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(848, 90);
            label4.Name = "label4";
            label4.Size = new Size(62, 22);
            label4.TabIndex = 28;
            label4.Text = "Orden:";
            // 
            // cbxOrdenCo
            // 
            cbxOrdenCo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenCo.FormattingEnabled = true;
            cbxOrdenCo.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenCo.Location = new Point(848, 114);
            cbxOrdenCo.Name = "cbxOrdenCo";
            cbxOrdenCo.Size = new Size(190, 28);
            cbxOrdenCo.Sorted = true;
            cbxOrdenCo.TabIndex = 29;
            cbxOrdenCo.SelectedIndexChanged += cbxOrdenCo_SelectedIndexChanged;
            // 
            // buttonEditarColmena
            // 
            buttonEditarColmena.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonEditarColmena.BackColor = Color.FromArgb(166, 81, 73);
            buttonEditarColmena.FlatAppearance.BorderSize = 0;
            buttonEditarColmena.FlatStyle = FlatStyle.Flat;
            buttonEditarColmena.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarColmena.ForeColor = SystemColors.ControlLightLight;
            buttonEditarColmena.Image = (Image)resources.GetObject("buttonEditarColmena.Image");
            buttonEditarColmena.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarColmena.Location = new Point(24, 643);
            buttonEditarColmena.Name = "buttonEditarColmena";
            buttonEditarColmena.Size = new Size(118, 45);
            buttonEditarColmena.TabIndex = 30;
            buttonEditarColmena.Text = "Editar";
            buttonEditarColmena.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarColmena.UseVisualStyleBackColor = false;
            buttonEditarColmena.Click += buttonEditarColmena_Click;
            // 
            // buttonInhabilitarColmena
            // 
            buttonInhabilitarColmena.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonInhabilitarColmena.BackColor = Color.FromArgb(166, 81, 73);
            buttonInhabilitarColmena.FlatAppearance.BorderSize = 0;
            buttonInhabilitarColmena.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarColmena.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarColmena.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarColmena.Image = (Image)resources.GetObject("buttonInhabilitarColmena.Image");
            buttonInhabilitarColmena.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarColmena.Location = new Point(152, 643);
            buttonInhabilitarColmena.Name = "buttonInhabilitarColmena";
            buttonInhabilitarColmena.Size = new Size(154, 45);
            buttonInhabilitarColmena.TabIndex = 31;
            buttonInhabilitarColmena.Text = "Inhabilitar";
            buttonInhabilitarColmena.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarColmena.UseVisualStyleBackColor = false;
            buttonInhabilitarColmena.Click += buttonInhabilitarColmena_Click;
            // 
            // buttonDivision
            // 
            buttonDivision.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonDivision.BackColor = Color.FromArgb(166, 81, 73);
            buttonDivision.FlatAppearance.BorderSize = 0;
            buttonDivision.FlatStyle = FlatStyle.Flat;
            buttonDivision.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonDivision.ForeColor = SystemColors.ControlLightLight;
            buttonDivision.Image = (Image)resources.GetObject("buttonDivision.Image");
            buttonDivision.ImageAlign = ContentAlignment.MiddleLeft;
            buttonDivision.Location = new Point(316, 643);
            buttonDivision.Margin = new Padding(3, 4, 3, 4);
            buttonDivision.Name = "buttonDivision";
            buttonDivision.Size = new Size(131, 45);
            buttonDivision.TabIndex = 188;
            buttonDivision.Text = "División";
            buttonDivision.TextAlign = ContentAlignment.MiddleRight;
            buttonDivision.UseVisualStyleBackColor = false;
            buttonDivision.Click += buttonDivision_Click;
            // 
            // btnReporte
            // 
            btnReporte.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnReporte.BackColor = Color.FromArgb(166, 81, 73);
            btnReporte.FlatAppearance.BorderSize = 0;
            btnReporte.FlatStyle = FlatStyle.Flat;
            btnReporte.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnReporte.ForeColor = SystemColors.ControlLightLight;
            btnReporte.Image = (Image)resources.GetObject("btnReporte.Image");
            btnReporte.ImageAlign = ContentAlignment.MiddleLeft;
            btnReporte.Location = new Point(457, 643);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(134, 45);
            btnReporte.TabIndex = 191;
            btnReporte.Text = "Reporte";
            btnReporte.TextAlign = ContentAlignment.MiddleRight;
            btnReporte.UseVisualStyleBackColor = false;
            btnReporte.Click += btnReporte_Click;
            // 
            // btnHabilitar
            // 
            btnHabilitar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnHabilitar.BackColor = Color.FromArgb(166, 81, 73);
            btnHabilitar.FlatAppearance.BorderSize = 0;
            btnHabilitar.FlatStyle = FlatStyle.Flat;
            btnHabilitar.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnHabilitar.ForeColor = SystemColors.ControlLightLight;
            btnHabilitar.Image = Properties.Resources.agregarLogo;
            btnHabilitar.ImageAlign = ContentAlignment.MiddleLeft;
            btnHabilitar.Location = new Point(601, 643);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(139, 45);
            btnHabilitar.TabIndex = 192;
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.TextAlign = ContentAlignment.MiddleRight;
            btnHabilitar.UseVisualStyleBackColor = false;
            btnHabilitar.Click += btnHabilitar_Click;
            // 
            // buttonAgregarColmena
            // 
            buttonAgregarColmena.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAgregarColmena.BackColor = Color.FromArgb(166, 81, 73);
            buttonAgregarColmena.FlatAppearance.BorderSize = 0;
            buttonAgregarColmena.FlatStyle = FlatStyle.Flat;
            buttonAgregarColmena.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonAgregarColmena.ForeColor = SystemColors.ControlLightLight;
            buttonAgregarColmena.Image = Properties.Resources.agregarLogo;
            buttonAgregarColmena.ImageAlign = ContentAlignment.MiddleLeft;
            buttonAgregarColmena.Location = new Point(601, 643);
            buttonAgregarColmena.Name = "buttonAgregarColmena";
            buttonAgregarColmena.Size = new Size(195, 45);
            buttonAgregarColmena.TabIndex = 193;
            buttonAgregarColmena.Text = "Agregar colmena";
            buttonAgregarColmena.TextAlign = ContentAlignment.MiddleRight;
            buttonAgregarColmena.UseVisualStyleBackColor = false;
            buttonAgregarColmena.Click += buttonAgregarColmena_Click;
            // 
            // lbColmenasDe
            // 
            lbColmenasDe.BackColor = Color.FromArgb(166, 81, 73);
            lbColmenasDe.Dock = DockStyle.Top;
            lbColmenasDe.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lbColmenasDe.ForeColor = Color.FromArgb(248, 241, 241);
            lbColmenasDe.Location = new Point(0, 0);
            lbColmenasDe.Name = "lbColmenasDe";
            lbColmenasDe.Size = new Size(1240, 76);
            lbColmenasDe.TabIndex = 190;
            lbColmenasDe.Text = "COLMENAS DE ";
            lbColmenasDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormVerColmenas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1240, 700);
            Controls.Add(buttonAgregarColmena);
            Controls.Add(btnHabilitar);
            Controls.Add(btnReporte);
            Controls.Add(buttonEditarColmena);
            Controls.Add(lbColmenasDe);
            Controls.Add(buttonInhabilitarColmena);
            Controls.Add(buttonDivision);
            Controls.Add(cbxBuscarPorCo);
            Controls.Add(label5);
            Controls.Add(txtBuscarCo);
            Controls.Add(label1);
            Controls.Add(cbxOrdenCo);
            Controls.Add(label4);
            Controls.Add(cbxOrdenarCo);
            Controls.Add(label2);
            Controls.Add(cbxVerCo);
            Controls.Add(label3);
            Controls.Add(dgvCo);
            FormBorderStyle = FormBorderStyle.Sizable;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1060, 600);
            Name = "FormVerColmenas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApiBee - Colmenas";
            Load += FormVerColmenas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCo;
        private ComboBox cbxVerCo;
        private Label label3;
        private ComboBox cbxOrdenarCo;
        private Label label2;
        private ComboBox cbxOrdenCo;
        private Label label4;
        private Button buttonEditarColmena;
        private Button buttonInhabilitarColmena;
        private Label label1;
        private TextBox txtBuscarCo;
        private ComboBox cbxBuscarPorCo;
        private Label label5;
        private Button buttonDivision;
        private Label lbColmenasDe;
        private Button btnReporte;
        private DataGridViewTextBoxColumn ColumnIdColmena;
        private DataGridViewTextBoxColumn ColumnIdApiario;
        private DataGridViewTextBoxColumn ColumnLugarApiario;
        private DataGridViewTextBoxColumn ColumnFechaAgregado;
        private DataGridViewTextBoxColumn ColumnOrigen;
        private DataGridViewTextBoxColumn ColumnBastidores;
        private DataGridViewTextBoxColumn ColumnEstado;
        private DataGridViewCheckBoxColumn ColumnReina;
        private DataGridViewCheckBoxColumn ColumnAlza;
        private Button btnHabilitar;
        private Button buttonAgregarColmena;
    }
}
