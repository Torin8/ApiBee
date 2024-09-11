namespace ApiBee
{
    partial class FormVerVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerVentas));
            dataGridView1 = new DataGridView();
            comboBoxBuscarPorVenta = new ComboBox();
            label5 = new Label();
            textBoxBuscarVenta = new TextBox();
            label4 = new Label();
            comboBoxOrdenVenta = new ComboBox();
            label2 = new Label();
            comboBoxOrdenarVenta = new ComboBox();
            label3 = new Label();
            comboBoxVerVenta = new ComboBox();
            label6 = new Label();
            buttonInhabilitarVenta = new Button();
            buttonEditarVenta = new Button();
            ColumnId = new DataGridViewTextBoxColumn();
            ColumnFechaVenta = new DataGridViewTextBoxColumn();
            ColumnClienteVenta = new DataGridViewTextBoxColumn();
            ColumnSubtotalVenta = new DataGridViewTextBoxColumn();
            ColumnFacturaVenta = new DataGridViewTextBoxColumn();
            ColumnTotalVenta = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = Color.FromArgb(247, 225, 202);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnId, ColumnFechaVenta, ColumnClienteVenta, ColumnSubtotalVenta, ColumnFacturaVenta, ColumnTotalVenta });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(220, 173, 141);
            dataGridView1.Location = new Point(16, 213);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(1528, 691);
            dataGridView1.TabIndex = 4;
            // 
            // comboBoxBuscarPorVenta
            // 
            comboBoxBuscarPorVenta.FormattingEnabled = true;
            comboBoxBuscarPorVenta.Location = new Point(416, 132);
            comboBoxBuscarPorVenta.Name = "comboBoxBuscarPorVenta";
            comboBoxBuscarPorVenta.Size = new Size(177, 28);
            comboBoxBuscarPorVenta.Sorted = true;
            comboBoxBuscarPorVenta.TabIndex = 102;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(305, 135);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 101;
            label5.Text = "Buscar por:";
            // 
            // textBoxBuscarVenta
            // 
            textBoxBuscarVenta.Location = new Point(95, 132);
            textBoxBuscarVenta.Name = "textBoxBuscarVenta";
            textBoxBuscarVenta.Size = new Size(181, 27);
            textBoxBuscarVenta.TabIndex = 100;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(18, 135);
            label4.Name = "label4";
            label4.Size = new Size(70, 22);
            label4.TabIndex = 99;
            label4.Text = "Buscar:";
            // 
            // comboBoxOrdenVenta
            // 
            comboBoxOrdenVenta.FormattingEnabled = true;
            comboBoxOrdenVenta.Location = new Point(1354, 135);
            comboBoxOrdenVenta.Name = "comboBoxOrdenVenta";
            comboBoxOrdenVenta.Size = new Size(189, 28);
            comboBoxOrdenVenta.Sorted = true;
            comboBoxOrdenVenta.TabIndex = 98;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(1280, 137);
            label2.Name = "label2";
            label2.Size = new Size(62, 22);
            label2.TabIndex = 97;
            label2.Text = "Orden:";
            // 
            // comboBoxOrdenarVenta
            // 
            comboBoxOrdenarVenta.FormattingEnabled = true;
            comboBoxOrdenarVenta.Location = new Point(1048, 133);
            comboBoxOrdenarVenta.Name = "comboBoxOrdenarVenta";
            comboBoxOrdenarVenta.Size = new Size(189, 28);
            comboBoxOrdenarVenta.Sorted = true;
            comboBoxOrdenarVenta.TabIndex = 96;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(938, 136);
            label3.Name = "label3";
            label3.Size = new Size(108, 22);
            label3.TabIndex = 95;
            label3.Text = "Ordenar por:";
            // 
            // comboBoxVerVenta
            // 
            comboBoxVerVenta.FormattingEnabled = true;
            comboBoxVerVenta.Location = new Point(735, 132);
            comboBoxVerVenta.Name = "comboBoxVerVenta";
            comboBoxVerVenta.Size = new Size(177, 28);
            comboBoxVerVenta.Sorted = true;
            comboBoxVerVenta.TabIndex = 94;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(624, 136);
            label6.Name = "label6";
            label6.Size = new Size(96, 22);
            label6.TabIndex = 93;
            label6.Text = "Ver ventas:";
            // 
            // buttonInhabilitarVenta
            // 
            buttonInhabilitarVenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonInhabilitarVenta.FlatAppearance.BorderSize = 0;
            buttonInhabilitarVenta.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarVenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarVenta.Image = (Image)resources.GetObject("buttonInhabilitarVenta.Image");
            buttonInhabilitarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarVenta.Location = new Point(1218, 949);
            buttonInhabilitarVenta.Margin = new Padding(3, 4, 3, 4);
            buttonInhabilitarVenta.Name = "buttonInhabilitarVenta";
            buttonInhabilitarVenta.Size = new Size(154, 45);
            buttonInhabilitarVenta.TabIndex = 104;
            buttonInhabilitarVenta.Text = "Inhabilitar";
            buttonInhabilitarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarVenta.UseVisualStyleBackColor = false;
            // 
            // buttonEditarVenta
            // 
            buttonEditarVenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarVenta.FlatAppearance.BorderSize = 0;
            buttonEditarVenta.FlatStyle = FlatStyle.Flat;
            buttonEditarVenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarVenta.ForeColor = SystemColors.ControlLightLight;
            buttonEditarVenta.Image = (Image)resources.GetObject("buttonEditarVenta.Image");
            buttonEditarVenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarVenta.Location = new Point(1379, 949);
            buttonEditarVenta.Margin = new Padding(3, 4, 3, 4);
            buttonEditarVenta.Name = "buttonEditarVenta";
            buttonEditarVenta.RightToLeft = RightToLeft.No;
            buttonEditarVenta.Size = new Size(165, 45);
            buttonEditarVenta.TabIndex = 103;
            buttonEditarVenta.Text = "Ver detalles";
            buttonEditarVenta.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarVenta.UseVisualStyleBackColor = false;
            buttonEditarVenta.Click += buttonEditarVenta_Click;
            // 
            // ColumnId
            // 
            ColumnId.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnId.HeaderText = "ID";
            ColumnId.MinimumWidth = 6;
            ColumnId.Name = "ColumnId";
            ColumnId.ReadOnly = true;
            ColumnId.Resizable = DataGridViewTriState.False;
            ColumnId.Width = 55;
            // 
            // ColumnFechaVenta
            // 
            ColumnFechaVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFechaVenta.HeaderText = "Fecha";
            ColumnFechaVenta.MinimumWidth = 6;
            ColumnFechaVenta.Name = "ColumnFechaVenta";
            ColumnFechaVenta.ReadOnly = true;
            ColumnFechaVenta.Resizable = DataGridViewTriState.False;
            // 
            // ColumnClienteVenta
            // 
            ColumnClienteVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnClienteVenta.HeaderText = "Cliente";
            ColumnClienteVenta.MinimumWidth = 6;
            ColumnClienteVenta.Name = "ColumnClienteVenta";
            ColumnClienteVenta.ReadOnly = true;
            ColumnClienteVenta.Resizable = DataGridViewTriState.False;
            // 
            // ColumnSubtotalVenta
            // 
            ColumnSubtotalVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnSubtotalVenta.HeaderText = "Subtotal";
            ColumnSubtotalVenta.MinimumWidth = 6;
            ColumnSubtotalVenta.Name = "ColumnSubtotalVenta";
            ColumnSubtotalVenta.ReadOnly = true;
            ColumnSubtotalVenta.Resizable = DataGridViewTriState.False;
            // 
            // ColumnFacturaVenta
            // 
            ColumnFacturaVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFacturaVenta.HeaderText = "Factura";
            ColumnFacturaVenta.MinimumWidth = 6;
            ColumnFacturaVenta.Name = "ColumnFacturaVenta";
            ColumnFacturaVenta.ReadOnly = true;
            ColumnFacturaVenta.Resizable = DataGridViewTriState.False;
            // 
            // ColumnTotalVenta
            // 
            ColumnTotalVenta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTotalVenta.HeaderText = "Total";
            ColumnTotalVenta.MinimumWidth = 6;
            ColumnTotalVenta.Name = "ColumnTotalVenta";
            ColumnTotalVenta.ReadOnly = true;
            ColumnTotalVenta.Resizable = DataGridViewTriState.False;
            // 
            // FormVerVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1607, 1033);
            Controls.Add(buttonInhabilitarVenta);
            Controls.Add(buttonEditarVenta);
            Controls.Add(comboBoxBuscarPorVenta);
            Controls.Add(label5);
            Controls.Add(textBoxBuscarVenta);
            Controls.Add(label4);
            Controls.Add(comboBoxOrdenVenta);
            Controls.Add(label2);
            Controls.Add(comboBoxOrdenarVenta);
            Controls.Add(label3);
            Controls.Add(comboBoxVerVenta);
            Controls.Add(label6);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormVerVentas";
            Text = "FormVerVentas";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dataGridView1;
        private ComboBox comboBoxBuscarPorVenta;
        private Label label5;
        private TextBox textBoxBuscarVenta;
        private Label label4;
        private ComboBox comboBoxOrdenVenta;
        private Label label2;
        private ComboBox comboBoxOrdenarVenta;
        private Label label3;
        private ComboBox comboBoxVerVenta;
        private Label label6;
        private Button buttonInhabilitarVenta;
        private Button buttonEditarVenta;
        private DataGridViewTextBoxColumn ColumnId;
        private DataGridViewTextBoxColumn ColumnFechaVenta;
        private DataGridViewTextBoxColumn ColumnClienteVenta;
        private DataGridViewTextBoxColumn ColumnSubtotalVenta;
        private DataGridViewTextBoxColumn ColumnFacturaVenta;
        private DataGridViewTextBoxColumn ColumnTotalVenta;
    }
}