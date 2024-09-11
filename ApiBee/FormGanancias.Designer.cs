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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGanancias));
            dataGridView1 = new DataGridView();
            textBoxBuscarCliente = new TextBox();
            label4 = new Label();
            comboBoxBuscarPorCliente = new ComboBox();
            label5 = new Label();
            comboBox1 = new ComboBox();
            label2 = new Label();
            comboBox2 = new ComboBox();
            label3 = new Label();
            ColumnAnio = new DataGridViewTextBoxColumn();
            ColumnMes = new DataGridViewTextBoxColumn();
            ColumnDia = new DataGridViewTextBoxColumn();
            ColumnCliente = new DataGridViewTextBoxColumn();
            ColumnOperación = new DataGridViewTextBoxColumn();
            ColumnFactura = new DataGridViewTextBoxColumn();
            ColumnNumFactura = new DataGridViewTextBoxColumn();
            ColumnMonto = new DataGridViewTextBoxColumn();
            buttonEditarRenta = new Button();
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnAnio, ColumnMes, ColumnDia, ColumnCliente, ColumnOperación, ColumnFactura, ColumnNumFactura, ColumnMonto });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(247, 225, 202);
            dataGridView1.Location = new Point(29, 207);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(1528, 709);
            dataGridView1.TabIndex = 4;
            // 
            // textBoxBuscarCliente
            // 
            textBoxBuscarCliente.Location = new Point(110, 141);
            textBoxBuscarCliente.Name = "textBoxBuscarCliente";
            textBoxBuscarCliente.Size = new Size(181, 27);
            textBoxBuscarCliente.TabIndex = 102;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(33, 144);
            label4.Name = "label4";
            label4.Size = new Size(70, 22);
            label4.TabIndex = 101;
            label4.Text = "Buscar:";
            // 
            // comboBoxBuscarPorCliente
            // 
            comboBoxBuscarPorCliente.FormattingEnabled = true;
            comboBoxBuscarPorCliente.Location = new Point(544, 142);
            comboBoxBuscarPorCliente.Name = "comboBoxBuscarPorCliente";
            comboBoxBuscarPorCliente.Size = new Size(177, 28);
            comboBoxBuscarPorCliente.Sorted = true;
            comboBoxBuscarPorCliente.TabIndex = 104;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(442, 145);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 103;
            label5.Text = "Buscar por:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(1003, 145);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(177, 28);
            comboBox1.Sorted = true;
            comboBox1.TabIndex = 106;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(874, 148);
            label2.Name = "label2";
            label2.Size = new Size(123, 22);
            label2.TabIndex = 105;
            label2.Text = "Ver ganancias:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(1380, 147);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(177, 28);
            comboBox2.Sorted = true;
            comboBox2.TabIndex = 108;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(1284, 151);
            label3.Name = "label3";
            label3.Size = new Size(94, 22);
            label3.TabIndex = 107;
            label3.Text = "Operación:";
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
            // buttonEditarRenta
            // 
            buttonEditarRenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarRenta.FlatAppearance.BorderSize = 0;
            buttonEditarRenta.FlatStyle = FlatStyle.Flat;
            buttonEditarRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarRenta.ForeColor = SystemColors.ControlLightLight;
            buttonEditarRenta.Image = (Image)resources.GetObject("buttonEditarRenta.Image");
            buttonEditarRenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarRenta.Location = new Point(1393, 937);
            buttonEditarRenta.Margin = new Padding(3, 4, 3, 4);
            buttonEditarRenta.Name = "buttonEditarRenta";
            buttonEditarRenta.Size = new Size(164, 45);
            buttonEditarRenta.TabIndex = 178;
            buttonEditarRenta.Text = "Ver gráfica";
            buttonEditarRenta.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarRenta.UseVisualStyleBackColor = false;
            // 
            // FormGanancias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1607, 1033);
            Controls.Add(buttonEditarRenta);
            Controls.Add(comboBox2);
            Controls.Add(label3);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(comboBoxBuscarPorCliente);
            Controls.Add(label5);
            Controls.Add(textBoxBuscarCliente);
            Controls.Add(label4);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormGanancias";
            Text = "FormGanancias";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dataGridView1;
        private TextBox textBoxBuscarCliente;
        private Label label4;
        private ComboBox comboBoxBuscarPorCliente;
        private Label label5;
        private ComboBox comboBox1;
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