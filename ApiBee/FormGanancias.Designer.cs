namespace ApiBee
{
    partial class FormGanancias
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGanancias));
            dgvGanancias = new DataGridView();
            ColumnAnio = new DataGridViewTextBoxColumn();
            ColumnMes = new DataGridViewTextBoxColumn();
            ColumnDia = new DataGridViewTextBoxColumn();
            ColumnCliente = new DataGridViewTextBoxColumn();
            ColumnOperación = new DataGridViewTextBoxColumn();
            ColumnFactura = new DataGridViewTextBoxColumn();
            ColumnNumFactura = new DataGridViewTextBoxColumn();
            ColumnMonto = new DataGridViewTextBoxColumn();
            txtBuscarCL = new TextBox();
            label4 = new Label();
            cbxBuscarPor = new ComboBox();
            label5 = new Label();
            cbxVerGanancias = new ComboBox();
            label2 = new Label();
            comboBox2 = new ComboBox();
            label3 = new Label();
            buttonEditarRenta = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGanancias).BeginInit();
            SuspendLayout();
            // 
            // dgvGanancias
            // 
            dgvGanancias.AllowUserToDeleteRows = false;
            dgvGanancias.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvGanancias.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle2.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = SystemColors.Window;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvGanancias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvGanancias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGanancias.Columns.AddRange(new DataGridViewColumn[] { ColumnAnio, ColumnMes, ColumnDia, ColumnCliente, ColumnOperación, ColumnFactura, ColumnNumFactura, ColumnMonto });
            dgvGanancias.EnableHeadersVisualStyles = false;
            dgvGanancias.GridColor = Color.FromArgb(247, 225, 202);
            dgvGanancias.Location = new Point(25, 155);
            dgvGanancias.Name = "dgvGanancias";
            dgvGanancias.ReadOnly = true;
            dgvGanancias.RowHeadersVisible = false;
            dgvGanancias.RowHeadersWidth = 51;
            dgvGanancias.RowTemplate.Height = 25;
            dgvGanancias.Size = new Size(1337, 532);
            dgvGanancias.TabIndex = 4;
            // 
            // ColumnAnio
            // 
            ColumnAnio.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnAnio.HeaderText = "Año";
            ColumnAnio.MinimumWidth = 6;
            ColumnAnio.Name = "ColumnAnio";
            ColumnAnio.ReadOnly = true;
            // 
            // ColumnMes
            // 
            ColumnMes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnMes.HeaderText = "Mes";
            ColumnMes.MinimumWidth = 6;
            ColumnMes.Name = "ColumnMes";
            ColumnMes.ReadOnly = true;
            // 
            // ColumnDia
            // 
            ColumnDia.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnDia.HeaderText = "Día";
            ColumnDia.MinimumWidth = 6;
            ColumnDia.Name = "ColumnDia";
            ColumnDia.ReadOnly = true;
            // 
            // ColumnCliente
            // 
            ColumnCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCliente.HeaderText = "Cliente";
            ColumnCliente.MinimumWidth = 6;
            ColumnCliente.Name = "ColumnCliente";
            ColumnCliente.ReadOnly = true;
            // 
            // ColumnOperación
            // 
            ColumnOperación.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnOperación.HeaderText = "Operación";
            ColumnOperación.MinimumWidth = 6;
            ColumnOperación.Name = "ColumnOperación";
            ColumnOperación.ReadOnly = true;
            // 
            // ColumnFactura
            // 
            ColumnFactura.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFactura.HeaderText = "Factura";
            ColumnFactura.MinimumWidth = 6;
            ColumnFactura.Name = "ColumnFactura";
            ColumnFactura.ReadOnly = true;
            // 
            // ColumnNumFactura
            // 
            ColumnNumFactura.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnNumFactura.HeaderText = "No. Factura";
            ColumnNumFactura.MinimumWidth = 6;
            ColumnNumFactura.Name = "ColumnNumFactura";
            ColumnNumFactura.ReadOnly = true;
            // 
            // ColumnMonto
            // 
            ColumnMonto.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnMonto.HeaderText = "Monto";
            ColumnMonto.MinimumWidth = 6;
            ColumnMonto.Name = "ColumnMonto";
            ColumnMonto.ReadOnly = true;
            // 
            // txtBuscarCL
            // 
            txtBuscarCL.Location = new Point(96, 106);
            txtBuscarCL.Margin = new Padding(3, 2, 3, 2);
            txtBuscarCL.Name = "txtBuscarCL";
            txtBuscarCL.Size = new Size(159, 23);
            txtBuscarCL.TabIndex = 102;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(29, 108);
            label4.Name = "label4";
            label4.Size = new Size(57, 18);
            label4.TabIndex = 101;
            label4.Text = "Buscar:";
            // 
            // cbxBuscarPor
            // 
            cbxBuscarPor.FormattingEnabled = true;
            cbxBuscarPor.Location = new Point(476, 106);
            cbxBuscarPor.Margin = new Padding(3, 2, 3, 2);
            cbxBuscarPor.Name = "cbxBuscarPor";
            cbxBuscarPor.Size = new Size(155, 23);
            cbxBuscarPor.Sorted = true;
            cbxBuscarPor.TabIndex = 104;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(387, 109);
            label5.Name = "label5";
            label5.Size = new Size(82, 18);
            label5.TabIndex = 103;
            label5.Text = "Buscar por:";
            // 
            // cbxVerGanancias
            // 
            cbxVerGanancias.FormattingEnabled = true;
            cbxVerGanancias.Location = new Point(878, 109);
            cbxVerGanancias.Margin = new Padding(3, 2, 3, 2);
            cbxVerGanancias.Name = "cbxVerGanancias";
            cbxVerGanancias.Size = new Size(155, 23);
            cbxVerGanancias.Sorted = true;
            cbxVerGanancias.TabIndex = 106;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(765, 111);
            label2.Name = "label2";
            label2.Size = new Size(103, 18);
            label2.TabIndex = 105;
            label2.Text = "Ver ganancias:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(1208, 110);
            comboBox2.Margin = new Padding(3, 2, 3, 2);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(155, 23);
            comboBox2.Sorted = true;
            comboBox2.TabIndex = 108;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(1124, 113);
            label3.Name = "label3";
            label3.Size = new Size(78, 18);
            label3.TabIndex = 107;
            label3.Text = "Operación:";
            // 
            // buttonEditarRenta
            // 
            buttonEditarRenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarRenta.FlatAppearance.BorderSize = 0;
            buttonEditarRenta.FlatStyle = FlatStyle.Flat;
            buttonEditarRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarRenta.ForeColor = SystemColors.ControlLightLight;
            buttonEditarRenta.Image = (Image)resources.GetObject("buttonEditarRenta.Image");
            buttonEditarRenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarRenta.Location = new Point(1219, 703);
            buttonEditarRenta.Name = "buttonEditarRenta";
            buttonEditarRenta.Size = new Size(144, 34);
            buttonEditarRenta.TabIndex = 178;
            buttonEditarRenta.Text = "Ver gráfica";
            buttonEditarRenta.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarRenta.UseVisualStyleBackColor = false;
            // 
            // FormGanancias
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1213, 591);
            Controls.Add(buttonEditarRenta);
            Controls.Add(comboBox2);
            Controls.Add(label3);
            Controls.Add(cbxVerGanancias);
            Controls.Add(label2);
            Controls.Add(cbxBuscarPor);
            Controls.Add(label5);
            Controls.Add(txtBuscarCL);
            Controls.Add(label4);
            Controls.Add(dgvGanancias);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormGanancias";
            Text = "FormGanancias";
            ((System.ComponentModel.ISupportInitialize)dgvGanancias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvGanancias;
        private TextBox txtBuscarCL;
        private Label label4;
        private ComboBox cbxBuscarPor;
        private Label label5;
        private ComboBox cbxVerGanancias;
        private Label label2;
        private ComboBox comboBox2;
        private Label label3;
        private DataGridViewTextBoxColumn ColumnAnio;
        private DataGridViewTextBoxColumn ColumnMes;
        private DataGridViewTextBoxColumn ColumnDia;
        private DataGridViewTextBoxColumn ColumnCliente;
        private DataGridViewTextBoxColumn ColumnOperación;
        private DataGridViewTextBoxColumn ColumnFactura;
        private DataGridViewTextBoxColumn ColumnNumFactura;
        private DataGridViewTextBoxColumn ColumnMonto;
        private Button buttonEditarRenta;
    }
}