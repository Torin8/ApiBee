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
            dataGridViewRetiro = new DataGridView();
            ColumnIdRetiro = new DataGridViewTextBoxColumn();
            ColumnCliente = new DataGridViewTextBoxColumn();
            ColumnFecha = new DataGridViewTextBoxColumn();
            ColumnEnjambresRetirados = new DataGridViewTextBoxColumn();
            ColumnEstructura = new DataGridViewTextBoxColumn();
            ColumnGradoAvance = new DataGridViewTextBoxColumn();
            ColumnEstatus = new DataGridViewTextBoxColumn();
            ColumnCobrado = new DataGridViewTextBoxColumn();
            ColumnFactura = new DataGridViewTextBoxColumn();
            ColumnMontoAdquirido = new DataGridViewTextBoxColumn();
            ColumnMontoExtra = new DataGridViewTextBoxColumn();
            buttonInhabilitarRetiro = new Button();
            buttonEditarRetiro = new Button();
            comboBoxOrdenRetiro = new ComboBox();
            label4 = new Label();
            comboBoxOrdenarRetiro = new ComboBox();
            label2 = new Label();
            comboBoxVerRetiro = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            textBox1 = new TextBox();
            label5 = new Label();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRetiro).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewRetiro
            // 
            dataGridViewRetiro.AllowUserToDeleteRows = false;
            dataGridViewRetiro.BackgroundColor = Color.FromArgb(247, 225, 202);
            dataGridViewRetiro.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.InactiveBorder;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ActiveBorder;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewRetiro.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewRetiro.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRetiro.Columns.AddRange(new DataGridViewColumn[] { ColumnIdRetiro, ColumnCliente, ColumnFecha, ColumnEnjambresRetirados, ColumnEstructura, ColumnGradoAvance, ColumnEstatus, ColumnCobrado, ColumnFactura, ColumnMontoAdquirido, ColumnMontoExtra });
            dataGridViewRetiro.EnableHeadersVisualStyles = false;
            dataGridViewRetiro.GridColor = Color.FromArgb(220, 173, 141);
            dataGridViewRetiro.Location = new Point(14, 148);
            dataGridViewRetiro.Name = "dataGridViewRetiro";
            dataGridViewRetiro.ReadOnly = true;
            dataGridViewRetiro.RowHeadersVisible = false;
            dataGridViewRetiro.RowHeadersWidth = 51;
            dataGridViewRetiro.RowTemplate.Height = 25;
            dataGridViewRetiro.Size = new Size(1349, 501);
            dataGridViewRetiro.TabIndex = 3;
            // 
            // ColumnIdRetiro
            // 
            ColumnIdRetiro.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnIdRetiro.HeaderText = "ID";
            ColumnIdRetiro.MinimumWidth = 6;
            ColumnIdRetiro.Name = "ColumnIdRetiro";
            ColumnIdRetiro.ReadOnly = true;
            ColumnIdRetiro.Width = 45;
            // 
            // ColumnCliente
            // 
            ColumnCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCliente.HeaderText = "Cliente";
            ColumnCliente.MinimumWidth = 6;
            ColumnCliente.Name = "ColumnCliente";
            ColumnCliente.ReadOnly = true;
            // 
            // ColumnFecha
            // 
            ColumnFecha.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFecha.HeaderText = "Fecha";
            ColumnFecha.MinimumWidth = 6;
            ColumnFecha.Name = "ColumnFecha";
            ColumnFecha.ReadOnly = true;
            // 
            // ColumnEnjambresRetirados
            // 
            ColumnEnjambresRetirados.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEnjambresRetirados.HeaderText = "No. Enjambres retirados";
            ColumnEnjambresRetirados.MinimumWidth = 6;
            ColumnEnjambresRetirados.Name = "ColumnEnjambresRetirados";
            ColumnEnjambresRetirados.ReadOnly = true;
            // 
            // ColumnEstructura
            // 
            ColumnEstructura.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEstructura.HeaderText = "Estructura";
            ColumnEstructura.MinimumWidth = 6;
            ColumnEstructura.Name = "ColumnEstructura";
            ColumnEstructura.ReadOnly = true;
            // 
            // ColumnGradoAvance
            // 
            ColumnGradoAvance.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnGradoAvance.HeaderText = "Grado de avance";
            ColumnGradoAvance.MinimumWidth = 6;
            ColumnGradoAvance.Name = "ColumnGradoAvance";
            ColumnGradoAvance.ReadOnly = true;
            // 
            // ColumnEstatus
            // 
            ColumnEstatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEstatus.HeaderText = "Estatus";
            ColumnEstatus.MinimumWidth = 6;
            ColumnEstatus.Name = "ColumnEstatus";
            ColumnEstatus.ReadOnly = true;
            // 
            // ColumnCobrado
            // 
            ColumnCobrado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCobrado.HeaderText = "Cobrado";
            ColumnCobrado.MinimumWidth = 6;
            ColumnCobrado.Name = "ColumnCobrado";
            ColumnCobrado.ReadOnly = true;
            // 
            // ColumnFactura
            // 
            ColumnFactura.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFactura.HeaderText = "Factura";
            ColumnFactura.MinimumWidth = 6;
            ColumnFactura.Name = "ColumnFactura";
            ColumnFactura.ReadOnly = true;
            // 
            // ColumnMontoAdquirido
            // 
            ColumnMontoAdquirido.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnMontoAdquirido.HeaderText = "Monto adquirido";
            ColumnMontoAdquirido.MinimumWidth = 6;
            ColumnMontoAdquirido.Name = "ColumnMontoAdquirido";
            ColumnMontoAdquirido.ReadOnly = true;
            // 
            // ColumnMontoExtra
            // 
            ColumnMontoExtra.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnMontoExtra.HeaderText = "Monto extra ";
            ColumnMontoExtra.MinimumWidth = 6;
            ColumnMontoExtra.Name = "ColumnMontoExtra";
            ColumnMontoExtra.ReadOnly = true;
            // 
            // buttonInhabilitarRetiro
            // 
            buttonInhabilitarRetiro.BackColor = Color.FromArgb(175, 73, 73);
            buttonInhabilitarRetiro.FlatAppearance.BorderSize = 0;
            buttonInhabilitarRetiro.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarRetiro.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarRetiro.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarRetiro.Image = (Image)resources.GetObject("buttonInhabilitarRetiro.Image");
            buttonInhabilitarRetiro.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarRetiro.Location = new Point(1113, 674);
            buttonInhabilitarRetiro.Margin = new Padding(3, 2, 3, 2);
            buttonInhabilitarRetiro.Name = "buttonInhabilitarRetiro";
            buttonInhabilitarRetiro.Size = new Size(135, 34);
            buttonInhabilitarRetiro.TabIndex = 33;
            buttonInhabilitarRetiro.Text = "Inhabilitar";
            buttonInhabilitarRetiro.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarRetiro.UseVisualStyleBackColor = false;
            // 
            // buttonEditarRetiro
            // 
            buttonEditarRetiro.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarRetiro.FlatAppearance.BorderSize = 0;
            buttonEditarRetiro.FlatStyle = FlatStyle.Flat;
            buttonEditarRetiro.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarRetiro.ForeColor = SystemColors.ControlLightLight;
            buttonEditarRetiro.Image = (Image)resources.GetObject("buttonEditarRetiro.Image");
            buttonEditarRetiro.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarRetiro.Location = new Point(1264, 674);
            buttonEditarRetiro.Margin = new Padding(3, 2, 3, 2);
            buttonEditarRetiro.Name = "buttonEditarRetiro";
            buttonEditarRetiro.Size = new Size(99, 34);
            buttonEditarRetiro.TabIndex = 32;
            buttonEditarRetiro.Text = "Editar";
            buttonEditarRetiro.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarRetiro.UseVisualStyleBackColor = false;
            buttonEditarRetiro.Click += buttonEditarRetiro_Click;
            // 
            // comboBoxOrdenRetiro
            // 
            comboBoxOrdenRetiro.FormattingEnabled = true;
            comboBoxOrdenRetiro.Location = new Point(1199, 94);
            comboBoxOrdenRetiro.Margin = new Padding(3, 2, 3, 2);
            comboBoxOrdenRetiro.Name = "comboBoxOrdenRetiro";
            comboBoxOrdenRetiro.Size = new Size(166, 23);
            comboBoxOrdenRetiro.Sorted = true;
            comboBoxOrdenRetiro.TabIndex = 39;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(1142, 96);
            label4.Name = "label4";
            label4.Size = new Size(51, 18);
            label4.TabIndex = 38;
            label4.Text = "Orden:";
            // 
            // comboBoxOrdenarRetiro
            // 
            comboBoxOrdenarRetiro.FormattingEnabled = true;
            comboBoxOrdenarRetiro.Location = new Point(940, 94);
            comboBoxOrdenarRetiro.Margin = new Padding(3, 2, 3, 2);
            comboBoxOrdenarRetiro.Name = "comboBoxOrdenarRetiro";
            comboBoxOrdenarRetiro.Size = new Size(166, 23);
            comboBoxOrdenarRetiro.Sorted = true;
            comboBoxOrdenarRetiro.TabIndex = 37;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(844, 96);
            label2.Name = "label2";
            label2.Size = new Size(89, 18);
            label2.TabIndex = 36;
            label2.Text = "Ordenar por:";
            // 
            // comboBoxVerRetiro
            // 
            comboBoxVerRetiro.FormattingEnabled = true;
            comboBoxVerRetiro.Location = new Point(662, 93);
            comboBoxVerRetiro.Margin = new Padding(3, 2, 3, 2);
            comboBoxVerRetiro.Name = "comboBoxVerRetiro";
            comboBoxVerRetiro.Size = new Size(166, 23);
            comboBoxVerRetiro.Sorted = true;
            comboBoxVerRetiro.TabIndex = 35;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(564, 95);
            label3.Name = "label3";
            label3.Size = new Size(79, 18);
            label3.TabIndex = 34;
            label3.Text = "Ver retiros:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(31, 94);
            label1.Name = "label1";
            label1.Size = new Size(57, 18);
            label1.TabIndex = 40;
            label1.Text = "Buscar:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(97, 92);
            textBox1.Margin = new Padding(3, 2, 3, 2);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(182, 23);
            textBox1.TabIndex = 41;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(292, 95);
            label5.Name = "label5";
            label5.Size = new Size(82, 18);
            label5.TabIndex = 42;
            label5.Text = "Buscar por:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(382, 93);
            comboBox1.Margin = new Padding(3, 2, 3, 2);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(166, 23);
            comboBox1.Sorted = true;
            comboBox1.TabIndex = 43;
            // 
            // FormVerRetiro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1390, 740);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(comboBoxOrdenRetiro);
            Controls.Add(label4);
            Controls.Add(comboBoxOrdenarRetiro);
            Controls.Add(label2);
            Controls.Add(comboBoxVerRetiro);
            Controls.Add(label3);
            Controls.Add(buttonInhabilitarRetiro);
            Controls.Add(buttonEditarRetiro);
            Controls.Add(dataGridViewRetiro);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormVerRetiro";
            Text = "FormVerRetiro";
            Load += FormVerRetiro_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRetiro).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewRetiro;
        private Button buttonInhabilitarRetiro;
        private Button buttonEditarRetiro;
        private ComboBox comboBoxOrdenRetiro;
        private Label label4;
        private ComboBox comboBoxOrdenarRetiro;
        private Label label2;
        private ComboBox comboBoxVerRetiro;
        private Label label3;
        private Label label1;
        private TextBox textBox1;
        private Label label5;
        private ComboBox comboBox1;
        private DataGridViewTextBoxColumn ColumnIdRetiro;
        private DataGridViewTextBoxColumn ColumnCliente;
        private DataGridViewTextBoxColumn ColumnFecha;
        private DataGridViewTextBoxColumn ColumnEnjambresRetirados;
        private DataGridViewTextBoxColumn ColumnEstructura;
        private DataGridViewTextBoxColumn ColumnGradoAvance;
        private DataGridViewTextBoxColumn ColumnEstatus;
        private DataGridViewTextBoxColumn ColumnCobrado;
        private DataGridViewTextBoxColumn ColumnFactura;
        private DataGridViewTextBoxColumn ColumnMontoAdquirido;
        private DataGridViewTextBoxColumn ColumnMontoExtra;
    }
}