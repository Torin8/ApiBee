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
            ColumnUnidad = new DataGridViewTextBoxColumn();
            ColumnProductoVenta = new DataGridViewTextBoxColumn();
            ColumnCantidadVenta = new DataGridViewTextBoxColumn();
            ColumnUnitarioVenta = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            labelRegistrarVenta = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVe).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvDetalleVe
            // 
            dgvDetalleVe.AllowUserToAddRows = false;
            dgvDetalleVe.AllowUserToDeleteRows = false;
            dgvDetalleVe.BackgroundColor = Color.FromArgb(243, 226, 203);
            dgvDetalleVe.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDetalleVe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDetalleVe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleVe.Columns.AddRange(new DataGridViewColumn[] { ColumnIdVentaDetalle, ColumnUnidad, ColumnProductoVenta, ColumnCantidadVenta, ColumnUnitarioVenta });
            dgvDetalleVe.EnableHeadersVisualStyles = false;
            dgvDetalleVe.GridColor = Color.FromArgb(243, 226, 203);
            dgvDetalleVe.Location = new Point(45, 86);
            dgvDetalleVe.Margin = new Padding(3, 2, 3, 2);
            dgvDetalleVe.Name = "dgvDetalleVe";
            dgvDetalleVe.ReadOnly = true;
            dgvDetalleVe.RowHeadersVisible = false;
            dgvDetalleVe.RowHeadersWidth = 51;
            dgvDetalleVe.RowTemplate.Height = 29;
            dgvDetalleVe.Size = new Size(889, 319);
            dgvDetalleVe.TabIndex = 140;
            // 
            // ColumnIdVentaDetalle
            // 
            ColumnIdVentaDetalle.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnIdVentaDetalle.HeaderText = "ID";
            ColumnIdVentaDetalle.MinimumWidth = 6;
            ColumnIdVentaDetalle.Name = "ColumnIdVentaDetalle";
            ColumnIdVentaDetalle.ReadOnly = true;
            ColumnIdVentaDetalle.Width = 45;
            // 
            // ColumnUnidad
            // 
            ColumnUnidad.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnUnidad.HeaderText = "Unidad";
            ColumnUnidad.Name = "ColumnUnidad";
            ColumnUnidad.ReadOnly = true;
            // 
            // ColumnProductoVenta
            // 
            ColumnProductoVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnProductoVenta.HeaderText = "Producto";
            ColumnProductoVenta.MinimumWidth = 6;
            ColumnProductoVenta.Name = "ColumnProductoVenta";
            ColumnProductoVenta.ReadOnly = true;
            // 
            // ColumnCantidadVenta
            // 
            ColumnCantidadVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCantidadVenta.HeaderText = "Cantidad";
            ColumnCantidadVenta.MinimumWidth = 6;
            ColumnCantidadVenta.Name = "ColumnCantidadVenta";
            ColumnCantidadVenta.ReadOnly = true;
            // 
            // ColumnUnitarioVenta
            // 
            ColumnUnitarioVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnUnitarioVenta.HeaderText = "Precio unitario";
            ColumnUnitarioVenta.MinimumWidth = 6;
            ColumnUnitarioVenta.Name = "ColumnUnitarioVenta";
            ColumnUnitarioVenta.ReadOnly = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarVenta);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(981, 62);
            panel1.TabIndex = 178;
            // 
            // labelRegistrarVenta
            // 
            labelRegistrarVenta.Dock = DockStyle.Fill;
            labelRegistrarVenta.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarVenta.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarVenta.Location = new Point(0, 0);
            labelRegistrarVenta.Name = "labelRegistrarVenta";
            labelRegistrarVenta.Size = new Size(981, 62);
            labelRegistrarVenta.TabIndex = 137;
            labelRegistrarVenta.Text = "DETALLE DE VENTA";
            labelRegistrarVenta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormVentaDetalle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 226, 203);
            ClientSize = new Size(981, 442);
            Controls.Add(panel1);
            Controls.Add(dgvDetalleVe);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormVentaDetalle";
            Text = "ApiBee - Detalle de venta";
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVe).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDetalleVe;
        private Panel panel1;
        private Label labelRegistrarVenta;
        private DataGridViewTextBoxColumn ColumnIdVentaDetalle;
        private DataGridViewTextBoxColumn ColumnUnidad;
        private DataGridViewTextBoxColumn ColumnProductoVenta;
        private DataGridViewTextBoxColumn ColumnCantidadVenta;
        private DataGridViewTextBoxColumn ColumnUnitarioVenta;
    }
}