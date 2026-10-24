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
            dgvRe.AllowUserToResizeColumns = false;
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
            dgvRe.Location = new Point(32, 183);
            dgvRe.Margin = new Padding(3, 4, 3, 4);
            dgvRe.MultiSelect = false;
            dgvRe.Name = "dgvRe";
            dgvRe.ReadOnly = true;
            dgvRe.RowHeadersVisible = false;
            dgvRe.RowHeadersWidth = 51;
            dgvRe.RowTemplate.Height = 25;
            dgvRe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRe.Size = new Size(1527, 550);
            dgvRe.TabIndex = 15;
            dgvRe.CellClick += dgvRe_CellClick;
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
            // ColumnClienteA
            // 
            ColumnClienteA.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnClienteA.HeaderText = "Cliente";
            ColumnClienteA.MinimumWidth = 6;
            ColumnClienteA.Name = "ColumnClienteA";
            ColumnClienteA.ReadOnly = true;
            ColumnClienteA.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnCultivo
            // 
            ColumnCultivo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCultivo.HeaderText = "Cultivo";
            ColumnCultivo.MinimumWidth = 6;
            ColumnCultivo.Name = "ColumnCultivo";
            ColumnCultivo.ReadOnly = true;
            ColumnCultivo.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // ColumnMonto
            // 
            ColumnMonto.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnMonto.HeaderText = "Monto adquirido";
            ColumnMonto.MinimumWidth = 6;
            ColumnMonto.Name = "ColumnMonto";
            ColumnMonto.ReadOnly = true;
            ColumnMonto.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnTotal
            // 
            ColumnTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTotal.HeaderText = "Total";
            ColumnTotal.MinimumWidth = 6;
            ColumnTotal.Name = "ColumnTotal";
            ColumnTotal.ReadOnly = true;
            ColumnTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnEntrada
            // 
            ColumnEntrada.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEntrada.HeaderText = "Fecha de entrada";
            ColumnEntrada.MinimumWidth = 6;
            ColumnEntrada.Name = "ColumnEntrada";
            ColumnEntrada.ReadOnly = true;
            ColumnEntrada.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColumnSalida
            // 
            ColumnSalida.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnSalida.HeaderText = "Fecha de salida";
            ColumnSalida.MinimumWidth = 6;
            ColumnSalida.Name = "ColumnSalida";
            ColumnSalida.ReadOnly = true;
            ColumnSalida.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // cbxBuscarPorRe
            // 
            cbxBuscarPorRe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarPorRe.FormattingEnabled = true;
            cbxBuscarPorRe.Items.AddRange(new object[] { "Cliente", "Cultivo", "Factura", "ID", "Monto adquirido" });
            cbxBuscarPorRe.Location = new Point(431, 112);
            cbxBuscarPorRe.Name = "cbxBuscarPorRe";
            cbxBuscarPorRe.Size = new Size(177, 28);
            cbxBuscarPorRe.Sorted = true;
            cbxBuscarPorRe.TabIndex = 189;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(334, 115);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 188;
            label5.Text = "Buscar por:";
            // 
            // txtBuscarRe
            // 
            txtBuscarRe.Location = new Point(110, 112);
            txtBuscarRe.Name = "txtBuscarRe";
            txtBuscarRe.Size = new Size(181, 27);
            txtBuscarRe.TabIndex = 187;
            txtBuscarRe.KeyPress += txtBuscarRe_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(41, 115);
            label4.Name = "label4";
            label4.Size = new Size(70, 22);
            label4.TabIndex = 186;
            label4.Text = "Buscar:";
            // 
            // cbxOrdenRe
            // 
            cbxOrdenRe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenRe.FormattingEnabled = true;
            cbxOrdenRe.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbxOrdenRe.Location = new Point(1370, 113);
            cbxOrdenRe.Name = "cbxOrdenRe";
            cbxOrdenRe.Size = new Size(189, 28);
            cbxOrdenRe.Sorted = true;
            cbxOrdenRe.TabIndex = 185;
            cbxOrdenRe.SelectedIndexChanged += cbxOrdenRe_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(1309, 116);
            label2.Name = "label2";
            label2.Size = new Size(62, 22);
            label2.TabIndex = 184;
            label2.Text = "Orden:";
            // 
            // cbxOrdenarPorRe
            // 
            cbxOrdenarPorRe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxOrdenarPorRe.FormattingEnabled = true;
            cbxOrdenarPorRe.Items.AddRange(new object[] { "Cliente", "Cobrado", "Fecha de entrada", "Fecha de salida", "ID" });
            cbxOrdenarPorRe.Location = new Point(1063, 113);
            cbxOrdenarPorRe.Name = "cbxOrdenarPorRe";
            cbxOrdenarPorRe.Size = new Size(189, 28);
            cbxOrdenarPorRe.Sorted = true;
            cbxOrdenarPorRe.TabIndex = 183;
            cbxOrdenarPorRe.SelectedIndexChanged += cbxOrdenarPorRe_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(957, 116);
            label3.Name = "label3";
            label3.Size = new Size(108, 22);
            label3.TabIndex = 182;
            label3.Text = "Ordenar por:";
            // 
            // cbxVerRe
            // 
            cbxVerRe.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxVerRe.FormattingEnabled = true;
            cbxVerRe.Items.AddRange(new object[] { "Cobrados", "Habilitadas", "Inhabilitadas", "No cobrados" });
            cbxVerRe.Location = new Point(750, 112);
            cbxVerRe.Name = "cbxVerRe";
            cbxVerRe.Size = new Size(177, 28);
            cbxVerRe.Sorted = true;
            cbxVerRe.TabIndex = 181;
            cbxVerRe.SelectedIndexChanged += cbxVerRe_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(656, 115);
            label6.Name = "label6";
            label6.Size = new Size(94, 22);
            label6.TabIndex = 180;
            label6.Text = "Ver rentas:";
            // 
            // lbColmenasDe
            // 
            lbColmenasDe.BackColor = Color.FromArgb(166, 81, 73);
            lbColmenasDe.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lbColmenasDe.ForeColor = Color.FromArgb(248, 241, 241);
            lbColmenasDe.Location = new Point(0, -1);
            lbColmenasDe.Name = "lbColmenasDe";
            lbColmenasDe.Size = new Size(1572, 84);
            lbColmenasDe.TabIndex = 191;
            lbColmenasDe.Text = "RENTAS";
            lbColmenasDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(166, 81, 73);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1571, 83);
            panel1.TabIndex = 192;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(1571, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "RENTAS";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnReporteRenta
            // 
            btnReporteRenta.BackColor = Color.FromArgb(166, 81, 73);
            btnReporteRenta.FlatAppearance.BorderSize = 0;
            btnReporteRenta.FlatStyle = FlatStyle.Flat;
            btnReporteRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnReporteRenta.ForeColor = SystemColors.ControlLightLight;
            btnReporteRenta.Image = (Image)resources.GetObject("btnReporteRenta.Image");
            btnReporteRenta.ImageAlign = ContentAlignment.MiddleLeft;
            btnReporteRenta.Location = new Point(1425, 770);
            btnReporteRenta.Name = "btnReporteRenta";
            btnReporteRenta.Size = new Size(134, 45);
            btnReporteRenta.TabIndex = 194;
            btnReporteRenta.Text = "Reporte";
            btnReporteRenta.TextAlign = ContentAlignment.MiddleRight;
            btnReporteRenta.UseVisualStyleBackColor = false;
            btnReporteRenta.Click += btnReporteRenta_Click;
            // 
            // btnFacturaRenta
            // 
            btnFacturaRenta.BackColor = Color.FromArgb(166, 81, 73);
            btnFacturaRenta.FlatAppearance.BorderSize = 0;
            btnFacturaRenta.FlatStyle = FlatStyle.Flat;
            btnFacturaRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnFacturaRenta.ForeColor = SystemColors.ControlLightLight;
            btnFacturaRenta.Image = (Image)resources.GetObject("btnFacturaRenta.Image");
            btnFacturaRenta.ImageAlign = ContentAlignment.MiddleLeft;
            btnFacturaRenta.Location = new Point(1285, 770);
            btnFacturaRenta.Name = "btnFacturaRenta";
            btnFacturaRenta.Size = new Size(134, 45);
            btnFacturaRenta.TabIndex = 195;
            btnFacturaRenta.Text = "Factura";
            btnFacturaRenta.TextAlign = ContentAlignment.MiddleRight;
            btnFacturaRenta.UseVisualStyleBackColor = false;
            btnFacturaRenta.Click += btnFacturaRenta_Click;
            // 
            // FormVerRenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1571, 850);
            Controls.Add(btnFacturaRenta);
            Controls.Add(btnReporteRenta);
            Controls.Add(panel1);
            Controls.Add(lbColmenasDe);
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
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormVerRenta";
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