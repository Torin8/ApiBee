namespace ApiBee
{
    partial class FormVerRetiro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerRetiro));
            dgvRt = new DataGridView();
            ColumnIdRetiro = new DataGridViewTextBoxColumn();
            ColumnCliente = new DataGridViewTextBoxColumn();
            ColumnFecha = new DataGridViewTextBoxColumn();
            ColumnEnjambresRetirados = new DataGridViewTextBoxColumn();
            ColumnUbicacion = new DataGridViewTextBoxColumn();
            ColumnEstructura = new DataGridViewTextBoxColumn();
            ColumnGradoAvance = new DataGridViewTextBoxColumn();
            ColumnEstatus = new DataGridViewTextBoxColumn();
            ColumnCobrado = new DataGridViewCheckBoxColumn();
            ColumnFactura = new DataGridViewTextBoxColumn();
            ColumnMontoAdquirido = new DataGridViewTextBoxColumn();
            ColumnMontoExtra = new DataGridViewTextBoxColumn();
            ColumnSubtotal = new DataGridViewTextBoxColumn();
            ColumnTotal = new DataGridViewTextBoxColumn();
            buttonInhabilitarRetiro = new Button();
            buttonEditarRetiro = new Button();
            cbxOrdenRt = new ComboBox();
            label4 = new Label();
            cbxOrdenarRt = new ComboBox();
            label2 = new Label();
            cbxVerRt = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            txtBuscarRt = new TextBox();
            label5 = new Label();
            cbxBuscarPorRt = new ComboBox();
            btnReporte = new Button();
            btnFacturaRetiro = new Button();
            btnHabilitar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRt).BeginInit();
            SuspendLayout();
            // 
            // dgvRt
            // 
            dgvRt.AllowUserToAddRows = false;
            dgvRt.AllowUserToDeleteRows = false;
            dgvRt.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvRt.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.InactiveBorder;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRt.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRt.Columns.AddRange(new DataGridViewColumn[] { ColumnIdRetiro, ColumnCliente, ColumnFecha, ColumnEnjambresRetirados, ColumnUbicacion, ColumnEstructura, ColumnGradoAvance, ColumnEstatus, ColumnCobrado, ColumnFactura, ColumnMontoAdquirido, ColumnMontoExtra, ColumnSubtotal, ColumnTotal });
            dgvRt.EnableHeadersVisualStyles = false;
            dgvRt.GridColor = Color.FromArgb(217, 160, 139);
            dgvRt.Location = new Point(16, 197);
            dgvRt.Margin = new Padding(3, 4, 3, 4);
            dgvRt.MultiSelect = false;
            dgvRt.Name = "dgvRt";
            dgvRt.ReadOnly = true;
            dgvRt.RowHeadersVisible = false;
            dgvRt.RowHeadersWidth = 51;
            dgvRt.RowTemplate.Height = 25;
            dgvRt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRt.Size = new Size(1542, 668);
            dgvRt.TabIndex = 3;
            dgvRt.CellClick += dgvRt_CellClick;
            // 
            // ColumnIdRetiro
            // 
            ColumnIdRetiro.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnIdRetiro.HeaderText = "ID";
            ColumnIdRetiro.MinimumWidth = 6;
            ColumnIdRetiro.Name = "ColumnIdRetiro";
            ColumnIdRetiro.ReadOnly = true;
            ColumnIdRetiro.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnIdRetiro.Width = 32;
            // 
            // ColumnCliente
            // 
            ColumnCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnCliente.HeaderText = "Cliente";
            ColumnCliente.MinimumWidth = 6;
            ColumnCliente.Name = "ColumnCliente";
            ColumnCliente.ReadOnly = true;
            ColumnCliente.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnCliente.Width = 67;
            // 
            // ColumnFecha
            // 
            ColumnFecha.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnFecha.HeaderText = "Fecha";
            ColumnFecha.MinimumWidth = 6;
            ColumnFecha.Name = "ColumnFecha";
            ColumnFecha.ReadOnly = true;
            ColumnFecha.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnFecha.Width = 59;
            // 
            // ColumnEnjambresRetirados
            // 
            ColumnEnjambresRetirados.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnEnjambresRetirados.HeaderText = "No. Enjambres retirados";
            ColumnEnjambresRetirados.MinimumWidth = 6;
            ColumnEnjambresRetirados.Name = "ColumnEnjambresRetirados";
            ColumnEnjambresRetirados.ReadOnly = true;
            ColumnEnjambresRetirados.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnEnjambresRetirados.Width = 174;
            // 
            // ColumnUbicacion
            // 
            ColumnUbicacion.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnUbicacion.HeaderText = "Ubicación";
            ColumnUbicacion.MinimumWidth = 6;
            ColumnUbicacion.Name = "ColumnUbicacion";
            ColumnUbicacion.ReadOnly = true;
            ColumnUbicacion.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnUbicacion.Width = 87;
            // 
            // ColumnEstructura
            // 
            ColumnEstructura.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnEstructura.HeaderText = "Estructura";
            ColumnEstructura.MinimumWidth = 6;
            ColumnEstructura.Name = "ColumnEstructura";
            ColumnEstructura.ReadOnly = true;
            ColumnEstructura.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnEstructura.Width = 92;
            // 
            // ColumnGradoAvance
            // 
            ColumnGradoAvance.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnGradoAvance.HeaderText = "Grado de avance";
            ColumnGradoAvance.MinimumWidth = 6;
            ColumnGradoAvance.Name = "ColumnGradoAvance";
            ColumnGradoAvance.ReadOnly = true;
            ColumnGradoAvance.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnGradoAvance.Width = 123;
            // 
            // ColumnEstatus
            // 
            ColumnEstatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnEstatus.HeaderText = "Estatus";
            ColumnEstatus.MinimumWidth = 6;
            ColumnEstatus.Name = "ColumnEstatus";
            ColumnEstatus.ReadOnly = true;
            ColumnEstatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnEstatus.Width = 71;
            // 
            // ColumnCobrado
            // 
            ColumnCobrado.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnCobrado.HeaderText = "Cobrado";
            ColumnCobrado.MinimumWidth = 6;
            ColumnCobrado.Name = "ColumnCobrado";
            ColumnCobrado.ReadOnly = true;
            ColumnCobrado.Resizable = DataGridViewTriState.True;
            ColumnCobrado.Width = 77;
            // 
            // ColumnFactura
            // 
            ColumnFactura.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnFactura.HeaderText = "Factura";
            ColumnFactura.MinimumWidth = 6;
            ColumnFactura.Name = "ColumnFactura";
            ColumnFactura.ReadOnly = true;
            ColumnFactura.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnFactura.Width = 71;
            // 
            // ColumnMontoAdquirido
            // 
            ColumnMontoAdquirido.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnMontoAdquirido.HeaderText = "Monto adquirido";
            ColumnMontoAdquirido.MinimumWidth = 6;
            ColumnMontoAdquirido.Name = "ColumnMontoAdquirido";
            ColumnMontoAdquirido.ReadOnly = true;
            ColumnMontoAdquirido.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnMontoAdquirido.Width = 121;
            // 
            // ColumnMontoExtra
            // 
            ColumnMontoExtra.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnMontoExtra.HeaderText = "Monto extra ";
            ColumnMontoExtra.MinimumWidth = 6;
            ColumnMontoExtra.Name = "ColumnMontoExtra";
            ColumnMontoExtra.ReadOnly = true;
            ColumnMontoExtra.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnMontoExtra.Width = 97;
            // 
            // ColumnSubtotal
            // 
            ColumnSubtotal.HeaderText = "Subtotal";
            ColumnSubtotal.MinimumWidth = 6;
            ColumnSubtotal.Name = "ColumnSubtotal";
            ColumnSubtotal.ReadOnly = true;
            ColumnSubtotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnSubtotal.Width = 125;
            // 
            // ColumnTotal
            // 
            ColumnTotal.HeaderText = "Total";
            ColumnTotal.MinimumWidth = 6;
            ColumnTotal.Name = "ColumnTotal";
            ColumnTotal.ReadOnly = true;
            ColumnTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnTotal.Width = 125;
            // 
            // buttonInhabilitarRetiro
            // 
            buttonInhabilitarRetiro.BackColor = Color.FromArgb(166, 81, 73);
            buttonInhabilitarRetiro.FlatAppearance.BorderSize = 0;
            buttonInhabilitarRetiro.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarRetiro.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarRetiro.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarRetiro.Image = (Image)resources.GetObject("buttonInhabilitarRetiro.Image");
            buttonInhabilitarRetiro.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarRetiro.Location = new Point(1285, 899);
            buttonInhabilitarRetiro.Name = "buttonInhabilitarRetiro";
            buttonInhabilitarRetiro.Size = new Size(154, 45);
            buttonInhabilitarRetiro.TabIndex = 33;
            buttonInhabilitarRetiro.Text = "Inhabilitar";
            buttonInhabilitarRetiro.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarRetiro.UseVisualStyleBackColor = false;
            buttonInhabilitarRetiro.Click += buttonInhabilitarRetiro_Click;
            // 
            // buttonEditarRetiro
            // 
            buttonEditarRetiro.BackColor = Color.FromArgb(166, 81, 73);
            buttonEditarRetiro.FlatAppearance.BorderSize = 0;
            buttonEditarRetiro.FlatStyle = FlatStyle.Flat;
            buttonEditarRetiro.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarRetiro.ForeColor = SystemColors.ControlLightLight;
            buttonEditarRetiro.Image = (Image)resources.GetObject("buttonEditarRetiro.Image");
            buttonEditarRetiro.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarRetiro.Location = new Point(1445, 899);
            buttonEditarRetiro.Name = "buttonEditarRetiro";
            buttonEditarRetiro.Size = new Size(113, 45);
            buttonEditarRetiro.TabIndex = 32;
            buttonEditarRetiro.Text = "Editar";
            buttonEditarRetiro.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarRetiro.UseVisualStyleBackColor = false;
            buttonEditarRetiro.Click += buttonEditarRetiro_Click;
            // 
            // cbxOrdenRt
            // 
            cbxOrdenRt.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenRt.FormattingEnabled = true;
            cbxOrdenRt.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenRt.Location = new Point(1370, 125);
            cbxOrdenRt.Name = "cbxOrdenRt";
            cbxOrdenRt.Size = new Size(189, 28);
            cbxOrdenRt.Sorted = true;
            cbxOrdenRt.TabIndex = 39;
            cbxOrdenRt.SelectedIndexChanged += cbxOrdenRt_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(1305, 128);
            label4.Name = "label4";
            label4.Size = new Size(62, 22);
            label4.TabIndex = 38;
            label4.Text = "Orden:";
            // 
            // cbxOrdenarRt
            // 
            cbxOrdenarRt.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarRt.FormattingEnabled = true;
            cbxOrdenarRt.Items.AddRange(new object[] { "Cliente", "Estatus", "Estructura", "Grado de avance", "ID", "Monto adquirido", "Número de enjambres retirados", "Ubicación" });
            cbxOrdenarRt.Location = new Point(1074, 125);
            cbxOrdenarRt.Name = "cbxOrdenarRt";
            cbxOrdenarRt.Size = new Size(189, 28);
            cbxOrdenarRt.Sorted = true;
            cbxOrdenarRt.TabIndex = 37;
            cbxOrdenarRt.SelectedIndexChanged += cbxOrdenarRt_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(965, 128);
            label2.Name = "label2";
            label2.Size = new Size(108, 22);
            label2.TabIndex = 36;
            label2.Text = "Ordenar por:";
            // 
            // cbxVerRt
            // 
            cbxVerRt.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerRt.FormattingEnabled = true;
            cbxVerRt.Items.AddRange(new object[] { "Cobrados", "Con factura", "Inhabilitados", "No cobrados", "Sin factura", "Todos" });
            cbxVerRt.Location = new Point(757, 124);
            cbxVerRt.Name = "cbxVerRt";
            cbxVerRt.Size = new Size(189, 28);
            cbxVerRt.Sorted = true;
            cbxVerRt.TabIndex = 35;
            cbxVerRt.SelectedIndexChanged += cbxVerRt_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(663, 127);
            label3.Name = "label3";
            label3.Size = new Size(95, 22);
            label3.TabIndex = 34;
            label3.Text = "Ver retiros:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(35, 125);
            label1.Name = "label1";
            label1.Size = new Size(70, 22);
            label1.TabIndex = 40;
            label1.Text = "Buscar:";
            // 
            // txtBuscarRt
            // 
            txtBuscarRt.Location = new Point(111, 123);
            txtBuscarRt.Name = "txtBuscarRt";
            txtBuscarRt.Size = new Size(207, 27);
            txtBuscarRt.TabIndex = 41;
            txtBuscarRt.KeyPress += txtBuscarRt_KeyPress;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(334, 127);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 42;
            label5.Text = "Buscar por:";
            // 
            // cbxBuscarPorRt
            // 
            cbxBuscarPorRt.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorRt.FormattingEnabled = true;
            cbxBuscarPorRt.Items.AddRange(new object[] { "Cliente", "Estatus", "Estructura", "Grado de avance", "ID", "Monto adquirido", "Número de enjambres retirados", "Ubicación" });
            cbxBuscarPorRt.Location = new Point(437, 124);
            cbxBuscarPorRt.Name = "cbxBuscarPorRt";
            cbxBuscarPorRt.Size = new Size(189, 28);
            cbxBuscarPorRt.Sorted = true;
            cbxBuscarPorRt.TabIndex = 43;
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
            btnReporte.Location = new Point(1145, 899);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(134, 45);
            btnReporte.TabIndex = 44;
            btnReporte.Text = "Reporte";
            btnReporte.TextAlign = ContentAlignment.MiddleRight;
            btnReporte.UseVisualStyleBackColor = false;
            btnReporte.Click += btnReporte_Click;
            // 
            // btnFacturaRetiro
            // 
            btnFacturaRetiro.BackColor = Color.FromArgb(166, 81, 73);
            btnFacturaRetiro.FlatAppearance.BorderSize = 0;
            btnFacturaRetiro.FlatStyle = FlatStyle.Flat;
            btnFacturaRetiro.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnFacturaRetiro.ForeColor = SystemColors.ControlLightLight;
            btnFacturaRetiro.Image = (Image)resources.GetObject("btnFacturaRetiro.Image");
            btnFacturaRetiro.ImageAlign = ContentAlignment.MiddleLeft;
            btnFacturaRetiro.Location = new Point(1005, 899);
            btnFacturaRetiro.Name = "btnFacturaRetiro";
            btnFacturaRetiro.Size = new Size(134, 45);
            btnFacturaRetiro.TabIndex = 46;
            btnFacturaRetiro.Text = "Factura";
            btnFacturaRetiro.TextAlign = ContentAlignment.MiddleRight;
            btnFacturaRetiro.UseVisualStyleBackColor = false;
            btnFacturaRetiro.Click += btnFacturaRetiro_Click;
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
            btnHabilitar.Location = new Point(861, 899);
            btnHabilitar.Name = "btnHabilitar";
            btnHabilitar.Size = new Size(138, 45);
            btnHabilitar.TabIndex = 47;
            btnHabilitar.Text = "Habilitar";
            btnHabilitar.TextAlign = ContentAlignment.MiddleRight;
            btnHabilitar.UseVisualStyleBackColor = false;
            btnHabilitar.Click += btnHabilitar_Click;
            // 
            // FormVerRetiro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1584, 987);
            Controls.Add(btnHabilitar);
            Controls.Add(btnFacturaRetiro);
            Controls.Add(btnReporte);
            Controls.Add(cbxBuscarPorRt);
            Controls.Add(label5);
            Controls.Add(txtBuscarRt);
            Controls.Add(label1);
            Controls.Add(cbxOrdenRt);
            Controls.Add(label4);
            Controls.Add(cbxOrdenarRt);
            Controls.Add(label2);
            Controls.Add(cbxVerRt);
            Controls.Add(label3);
            Controls.Add(buttonInhabilitarRetiro);
            Controls.Add(buttonEditarRetiro);
            Controls.Add(dgvRt);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormVerRetiro";
            Text = "FormVerRetiro";
            Load += FormVerRetiro_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRt).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvRt;
        private Button buttonInhabilitarRetiro;
        private Button buttonEditarRetiro;
        private ComboBox cbxOrdenRt;
        private Label label4;
        private ComboBox cbxOrdenarRt;
        private Label label2;
        private ComboBox cbxVerRt;
        private Label label3;
        private Label label1;
        private TextBox txtBuscarRt;
        private Label label5;
        private ComboBox cbxBuscarPorRt;
        private Button btnReporte;
        private Button btnFacturaRetiro;
        private DataGridViewTextBoxColumn ColumnIdRetiro;
        private DataGridViewTextBoxColumn ColumnCliente;
        private DataGridViewTextBoxColumn ColumnFecha;
        private DataGridViewTextBoxColumn ColumnEnjambresRetirados;
        private DataGridViewTextBoxColumn ColumnUbicacion;
        private DataGridViewTextBoxColumn ColumnEstructura;
        private DataGridViewTextBoxColumn ColumnGradoAvance;
        private DataGridViewTextBoxColumn ColumnEstatus;
        private DataGridViewCheckBoxColumn ColumnCobrado;
        private DataGridViewTextBoxColumn ColumnFactura;
        private DataGridViewTextBoxColumn ColumnMontoAdquirido;
        private DataGridViewTextBoxColumn ColumnMontoExtra;
        private DataGridViewTextBoxColumn ColumnSubtotal;
        private DataGridViewTextBoxColumn ColumnTotal;
        private Button btnHabilitar;
    }
}