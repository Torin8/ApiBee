namespace ApiBee
{
    partial class FormVentaDetalle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVentaDetalle));
            dgvDetalleVe = new DataGridView();
            ColumnIdVentaDetalle = new DataGridViewTextBoxColumn();
            ColumnProductoVenta = new DataGridViewTextBoxColumn();
            ColumnUnitarioVenta = new DataGridViewTextBoxColumn();
            ColumnCantidadVenta = new DataGridViewTextBoxColumn();
            ColumnImporte = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            labelRegistrarVenta = new Label();
            txtTotalVe = new TextBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVe).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvDetalleVe
            // 
            dgvDetalleVe.AllowUserToAddRows = false;
            dgvDetalleVe.AllowUserToDeleteRows = false;
            dgvDetalleVe.AllowUserToResizeRows = false;
            dgvDetalleVe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDetalleVe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleVe.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvDetalleVe.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvDetalleVe.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDetalleVe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDetalleVe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleVe.Columns.AddRange(new DataGridViewColumn[] { ColumnIdVentaDetalle, ColumnProductoVenta, ColumnUnitarioVenta, ColumnCantidadVenta, ColumnImporte });
            dgvDetalleVe.EnableHeadersVisualStyles = false;
            dgvDetalleVe.GridColor = Color.FromArgb(217, 160, 139);
            dgvDetalleVe.Location = new Point(24, 92);
            dgvDetalleVe.Margin = new Padding(3, 2, 3, 2);
            dgvDetalleVe.MultiSelect = false;
            dgvDetalleVe.Name = "dgvDetalleVe";
            dgvDetalleVe.ReadOnly = true;
            dgvDetalleVe.RowHeadersVisible = false;
            dgvDetalleVe.RowHeadersWidth = 51;
            dgvDetalleVe.RowTemplate.Height = 29;
            dgvDetalleVe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleVe.Size = new Size(933, 290);
            dgvDetalleVe.TabIndex = 140;
            // 
            // ColumnIdVentaDetalle
            // 
            ColumnIdVentaDetalle.HeaderText = "ID";
            ColumnIdVentaDetalle.MinimumWidth = 6;
            ColumnIdVentaDetalle.Name = "ColumnIdVentaDetalle";
            ColumnIdVentaDetalle.ReadOnly = true;
            ColumnIdVentaDetalle.Visible = false;
            // 
            // ColumnProductoVenta
            // 
            ColumnProductoVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnProductoVenta.FillWeight = 135F;
            ColumnProductoVenta.HeaderText = "Producto";
            ColumnProductoVenta.MinimumWidth = 80;
            ColumnProductoVenta.Name = "ColumnProductoVenta";
            ColumnProductoVenta.ReadOnly = true;
            // 
            // ColumnUnitarioVenta
            // 
            ColumnUnitarioVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnUnitarioVenta.FillWeight = 90F;
            ColumnUnitarioVenta.HeaderText = "Precio unitario";
            ColumnUnitarioVenta.MinimumWidth = 70;
            ColumnUnitarioVenta.Name = "ColumnUnitarioVenta";
            ColumnUnitarioVenta.ReadOnly = true;
            // 
            // ColumnCantidadVenta
            // 
            ColumnCantidadVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCantidadVenta.FillWeight = 80F;
            ColumnCantidadVenta.HeaderText = "Cantidad";
            ColumnCantidadVenta.MinimumWidth = 65;
            ColumnCantidadVenta.Name = "ColumnCantidadVenta";
            ColumnCantidadVenta.ReadOnly = true;
            // 
            // ColumnImporte
            // 
            ColumnImporte.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnImporte.FillWeight = 90F;
            ColumnImporte.HeaderText = "Importe";
            ColumnImporte.MinimumWidth = 70;
            ColumnImporte.Name = "ColumnImporte";
            ColumnImporte.ReadOnly = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(166, 81, 73);
            panel1.Controls.Add(labelRegistrarVenta);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(981, 76);
            panel1.TabIndex = 178;
            // 
            // labelRegistrarVenta
            // 
            labelRegistrarVenta.Dock = DockStyle.Fill;
            labelRegistrarVenta.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarVenta.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarVenta.Location = new Point(0, 0);
            labelRegistrarVenta.Name = "labelRegistrarVenta";
            labelRegistrarVenta.Size = new Size(981, 76);
            labelRegistrarVenta.TabIndex = 137;
            labelRegistrarVenta.Text = "DETALLE DE VENTA";
            labelRegistrarVenta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTotalVe
            // 
            txtTotalVe.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtTotalVe.Enabled = false;
            txtTotalVe.Location = new Point(822, 396);
            txtTotalVe.Name = "txtTotalVe";
            txtTotalVe.Size = new Size(135, 23);
            txtTotalVe.TabIndex = 188;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(692, 397);
            label5.Name = "label5";
            label5.Size = new Size(121, 18);
            label5.TabIndex = 187;
            label5.Text = "Total de la venta:";
            // 
            // FormVentaDetalle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(981, 442);
            Controls.Add(txtTotalVe);
            Controls.Add(label5);
            Controls.Add(panel1);
            Controls.Add(dgvDetalleVe);
            FormBorderStyle = FormBorderStyle.Sizable;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(760, 420);
            Name = "FormVentaDetalle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApiBee - Detalle de venta";
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVe).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDetalleVe;
        private Panel panel1;
        private Label labelRegistrarVenta;
        private DataGridViewTextBoxColumn ColumnIdVentaDetalle;
        private DataGridViewTextBoxColumn ColumnProductoVenta;
        private DataGridViewTextBoxColumn ColumnUnitarioVenta;
        private DataGridViewTextBoxColumn ColumnCantidadVenta;
        private DataGridViewTextBoxColumn ColumnImporte;
        private TextBox txtTotalVe;
        private Label label5;
    }
}
