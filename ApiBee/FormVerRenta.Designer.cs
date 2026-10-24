namespace ApiBee
{
    partial class FormVerRenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerRenta));
            dgvRe = new DataGridView();
            idapiario = new DataGridViewTextBoxColumn();
            ColumnClienteA = new DataGridViewTextBoxColumn();
            ColumnCultivo = new DataGridViewTextBoxColumn();
            ColumnCobrado = new DataGridViewCheckBoxColumn();
            ColumnFactura = new DataGridViewTextBoxColumn();
            ColumnMonto = new DataGridViewTextBoxColumn();
            ColumnTotal = new DataGridViewTextBoxColumn();
            ColumnEntrada = new DataGridViewTextBoxColumn();
            ColumnSalida = new DataGridViewTextBoxColumn();
            cbxBuscarPorRe = new ComboBox();
            label5 = new Label();
            txtBuscarRe = new TextBox();
            label4 = new Label();
            cbxOrdenRe = new ComboBox();
            label2 = new Label();
            cbxOrdenarPorRe = new ComboBox();
            label3 = new Label();
            cbxVerRe = new ComboBox();
            label6 = new Label();
            lbColmenasDe = new Label();
            panel1 = new Panel();
            labelRegistrarP = new Label();
            btnReporteRenta = new Button();
            btnFacturaRenta = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRe).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRe
            // 
            dgvRe.AllowUserToAddRows = false;
            dgvRe.AllowUserToDeleteRows = false;
            dgvRe.AllowUserToResizeRows = false;
            dgvRe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRe.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvRe.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvRe.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRe.Columns.AddRange(new DataGridViewColumn[] { idapiario, ColumnClienteA, ColumnCultivo, ColumnCobrado, ColumnFactura, ColumnMonto, ColumnTotal, ColumnEntrada, ColumnSalida });
            dgvRe.EnableHeadersVisualStyles = false;
            dgvRe.GridColor = Color.FromArgb(217, 160, 139);
            dgvRe.Location = new Point(24, 156);
            dgvRe.Margin = new Padding(3, 4, 3, 4);
            dgvRe.MultiSelect = false;
            dgvRe.Name = "dgvRe";
            dgvRe.ReadOnly = true;
            dgvRe.RowHeadersVisible = false;
            dgvRe.RowHeadersWidth = 51;
            dgvRe.RowTemplate.Height = 28;
            dgvRe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRe.Size = new Size(1192, 476);
            dgvRe.TabIndex = 15;
            dgvRe.CellClick += dgvRe_CellClick;
            // 
            // idapiario
            // 
            idapiario.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            idapiario.FillWeight = 45F;
            idapiario.HeaderText = "ID";
            idapiario.MinimumWidth = 38;
            idapiario.Name = "idapiario";
            idapiario.ReadOnly = true;
            idapiario.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnClienteA
            // 
            ColumnClienteA.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnClienteA.FillWeight = 130F;
            ColumnClienteA.HeaderText = "Cliente";
            ColumnClienteA.MinimumWidth = 80;
            ColumnClienteA.Name = "ColumnClienteA";
            ColumnClienteA.ReadOnly = true;
            ColumnClienteA.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnCultivo
            // 
            ColumnCultivo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCultivo.FillWeight = 110F;
            ColumnCultivo.HeaderText = "Cultivo";
            ColumnCultivo.MinimumWidth = 75;
            ColumnCultivo.Name = "ColumnCultivo";
            ColumnCultivo.ReadOnly = true;
            ColumnCultivo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnCobrado
            // 
            ColumnCobrado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCobrado.FillWeight = 62F;
            ColumnCobrado.HeaderText = "Cobrado";
            ColumnCobrado.MinimumWidth = 52;
            ColumnCobrado.Name = "ColumnCobrado";
            ColumnCobrado.ReadOnly = true;
            ColumnCobrado.Resizable = DataGridViewTriState.True;
            // 
            // ColumnFactura
            // 
            ColumnFactura.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFactura.FillWeight = 70F;
            ColumnFactura.HeaderText = "Factura";
            ColumnFactura.MinimumWidth = 55;
            ColumnFactura.Name = "ColumnFactura";
            ColumnFactura.ReadOnly = true;
            ColumnFactura.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnMonto
            // 
            ColumnMonto.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnMonto.FillWeight = 95F;
            ColumnMonto.HeaderText = "Monto adquirido";
            ColumnMonto.MinimumWidth = 70;
            ColumnMonto.Name = "ColumnMonto";
            ColumnMonto.ReadOnly = true;
            ColumnMonto.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnTotal
            // 
            ColumnTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTotal.FillWeight = 90F;
            ColumnTotal.HeaderText = "Total";
            ColumnTotal.MinimumWidth = 65;
            ColumnTotal.Name = "ColumnTotal";
            ColumnTotal.ReadOnly = true;
            ColumnTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnEntrada
            // 
            ColumnEntrada.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEntrada.FillWeight = 95F;
            ColumnEntrada.HeaderText = "Fecha de entrada";
            ColumnEntrada.MinimumWidth = 75;
            ColumnEntrada.Name = "ColumnEntrada";
            ColumnEntrada.ReadOnly = true;
            ColumnEntrada.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnSalida
            // 
            ColumnSalida.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnSalida.FillWeight = 95F;
            ColumnSalida.HeaderText = "Fecha de salida";
            ColumnSalida.MinimumWidth = 75;
            ColumnSalida.Name = "ColumnSalida";
            ColumnSalida.ReadOnly = true;
            ColumnSalida.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(24, 90);
            label4.Name = "label4";
            label4.Size = new Size(70, 22);
            label4.TabIndex = 186;
            label4.Text = "Buscar:";
            // 
            // txtBuscarRe
            // 
            txtBuscarRe.Location = new Point(24, 114);
            txtBuscarRe.Name = "txtBuscarRe";
            txtBuscarRe.Size = new Size(190, 27);
            txtBuscarRe.TabIndex = 187;
            txtBuscarRe.KeyPress += txtBuscarRe_KeyPress;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(230, 90);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 188;
            label5.Text = "Buscar por:";
            // 
            // cbxBuscarPorRe
            // 
            cbxBuscarPorRe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorRe.FormattingEnabled = true;
            cbxBuscarPorRe.Items.AddRange(new object[] { "Cliente", "Cultivo", "Factura", "ID", "Monto adquirido" });
            cbxBuscarPorRe.Location = new Point(230, 114);
            cbxBuscarPorRe.Name = "cbxBuscarPorRe";
            cbxBuscarPorRe.Size = new Size(190, 28);
            cbxBuscarPorRe.Sorted = true;
            cbxBuscarPorRe.TabIndex = 189;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(436, 90);
            label6.Name = "label6";
            label6.Size = new Size(94, 22);
            label6.TabIndex = 180;
            label6.Text = "Ver rentas:";
            // 
            // cbxVerRe
            // 
            cbxVerRe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerRe.FormattingEnabled = true;
            cbxVerRe.Items.AddRange(new object[] { "Cobrados", "Habilitadas", "Inhabilitadas", "No cobrados" });
            cbxVerRe.Location = new Point(436, 114);
            cbxVerRe.Name = "cbxVerRe";
            cbxVerRe.Size = new Size(190, 28);
            cbxVerRe.Sorted = true;
            cbxVerRe.TabIndex = 181;
            cbxVerRe.SelectedIndexChanged += cbxVerRe_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(642, 90);
            label3.Name = "label3";
            label3.Size = new Size(108, 22);
            label3.TabIndex = 182;
            label3.Text = "Ordenar por:";
            // 
            // cbxOrdenarPorRe
            // 
            cbxOrdenarPorRe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarPorRe.FormattingEnabled = true;
            cbxOrdenarPorRe.Items.AddRange(new object[] { "Cliente", "Cobrado", "Fecha de entrada", "Fecha de salida", "ID" });
            cbxOrdenarPorRe.Location = new Point(642, 114);
            cbxOrdenarPorRe.Name = "cbxOrdenarPorRe";
            cbxOrdenarPorRe.Size = new Size(190, 28);
            cbxOrdenarPorRe.Sorted = true;
            cbxOrdenarPorRe.TabIndex = 183;
            cbxOrdenarPorRe.SelectedIndexChanged += cbxOrdenarPorRe_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(848, 90);
            label2.Name = "label2";
            label2.Size = new Size(62, 22);
            label2.TabIndex = 184;
            label2.Text = "Orden:";
            // 
            // cbxOrdenRe
            // 
            cbxOrdenRe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenRe.FormattingEnabled = true;
            cbxOrdenRe.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenRe.Location = new Point(848, 114);
            cbxOrdenRe.Name = "cbxOrdenRe";
            cbxOrdenRe.Size = new Size(190, 28);
            cbxOrdenRe.Sorted = true;
            cbxOrdenRe.TabIndex = 185;
            cbxOrdenRe.SelectedIndexChanged += cbxOrdenRe_SelectedIndexChanged;
            // 
            // lbColmenasDe
            // 
            lbColmenasDe.Visible = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(166, 81, 73);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1240, 76);
            panel1.TabIndex = 192;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(1240, 76);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "RENTAS";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnFacturaRenta
            // 
            btnFacturaRenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnFacturaRenta.BackColor = Color.FromArgb(166, 81, 73);
            btnFacturaRenta.FlatAppearance.BorderSize = 0;
            btnFacturaRenta.FlatStyle = FlatStyle.Flat;
            btnFacturaRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnFacturaRenta.ForeColor = SystemColors.ControlLightLight;
            btnFacturaRenta.Image = (Image)resources.GetObject("btnFacturaRenta.Image");
            btnFacturaRenta.ImageAlign = ContentAlignment.MiddleLeft;
            btnFacturaRenta.Location = new Point(24, 643);
            btnFacturaRenta.Name = "btnFacturaRenta";
            btnFacturaRenta.Size = new Size(134, 45);
            btnFacturaRenta.TabIndex = 195;
            btnFacturaRenta.Text = "Factura";
            btnFacturaRenta.TextAlign = ContentAlignment.MiddleRight;
            btnFacturaRenta.UseVisualStyleBackColor = false;
            btnFacturaRenta.Click += btnFacturaRenta_Click;
            // 
            // btnReporteRenta
            // 
            btnReporteRenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnReporteRenta.BackColor = Color.FromArgb(166, 81, 73);
            btnReporteRenta.FlatAppearance.BorderSize = 0;
            btnReporteRenta.FlatStyle = FlatStyle.Flat;
            btnReporteRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnReporteRenta.ForeColor = SystemColors.ControlLightLight;
            btnReporteRenta.Image = (Image)resources.GetObject("btnReporteRenta.Image");
            btnReporteRenta.ImageAlign = ContentAlignment.MiddleLeft;
            btnReporteRenta.Location = new Point(168, 643);
            btnReporteRenta.Name = "btnReporteRenta";
            btnReporteRenta.Size = new Size(134, 45);
            btnReporteRenta.TabIndex = 194;
            btnReporteRenta.Text = "Reporte";
            btnReporteRenta.TextAlign = ContentAlignment.MiddleRight;
            btnReporteRenta.UseVisualStyleBackColor = false;
            btnReporteRenta.Click += btnReporteRenta_Click;
            // 
            // FormVerRenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1240, 700);
            Controls.Add(btnFacturaRenta);
            Controls.Add(btnReporteRenta);
            Controls.Add(panel1);
            Controls.Add(cbxBuscarPorRe);
            Controls.Add(label5);
            Controls.Add(txtBuscarRe);
            Controls.Add(label4);
            Controls.Add(cbxOrdenRe);
            Controls.Add(label2);
            Controls.Add(cbxOrdenarPorRe);
            Controls.Add(label3);
            Controls.Add(cbxVerRe);
            Controls.Add(label6);
            Controls.Add(dgvRe);
            FormBorderStyle = FormBorderStyle.Sizable;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1060, 600);
            Name = "FormVerRenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApiBee - Ver renta";
            Load += FormVerRenta_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRe).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvRe;
        private ComboBox cbxBuscarPorRe;
        private Label label5;
        private TextBox txtBuscarRe;
        private Label label4;
        private ComboBox cbxOrdenRe;
        private Label label2;
        private ComboBox cbxOrdenarPorRe;
        private Label label3;
        private ComboBox cbxVerRe;
        private Label label6;
        private Label lbColmenasDe;
        private Panel panel1;
        private Label labelRegistrarP;
        private Button btnReporteRenta;
        private Button btnFacturaRenta;
        private DataGridViewTextBoxColumn idapiario;
        private DataGridViewTextBoxColumn ColumnClienteA;
        private DataGridViewTextBoxColumn ColumnCultivo;
        private DataGridViewCheckBoxColumn ColumnCobrado;
        private DataGridViewTextBoxColumn ColumnFactura;
        private DataGridViewTextBoxColumn ColumnMonto;
        private DataGridViewTextBoxColumn ColumnTotal;
        private DataGridViewTextBoxColumn ColumnEntrada;
        private DataGridViewTextBoxColumn ColumnSalida;
    }
}
