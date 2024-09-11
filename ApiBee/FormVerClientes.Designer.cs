namespace ApiBee
{
    partial class FormVerClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerClientes));
            dataGridView1 = new DataGridView();
            ColumnIdCliente = new DataGridViewTextBoxColumn();
            ColumnNombreCliente = new DataGridViewTextBoxColumn();
            ColumnEmpresa = new DataGridViewTextBoxColumn();
            ColumnPuestoCliente = new DataGridViewTextBoxColumn();
            ColumnRazonSocial = new DataGridViewTextBoxColumn();
            ColumnRFC = new DataGridViewTextBoxColumn();
            ColumnTelCliente = new DataGridViewTextBoxColumn();
            ColumnCorreoCliente = new DataGridViewTextBoxColumn();
            comboBoxBuscarPorCliente = new ComboBox();
            label5 = new Label();
            textBoxBuscarCliente = new TextBox();
            label4 = new Label();
            comboBoxOrdenCliente = new ComboBox();
            label2 = new Label();
            comboBoxOrdenarCliente = new ComboBox();
            label3 = new Label();
            comboBoxVerCliente = new ComboBox();
            label6 = new Label();
            buttonInhabilitarCliente = new Button();
            buttonEditarCliente = new Button();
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnIdCliente, ColumnNombreCliente, ColumnEmpresa, ColumnPuestoCliente, ColumnRazonSocial, ColumnRFC, ColumnTelCliente, ColumnCorreoCliente });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(247, 225, 202);
            dataGridView1.Location = new Point(19, 135);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(1337, 535);
            dataGridView1.TabIndex = 3;
            // 
            // ColumnIdCliente
            // 
            ColumnIdCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnIdCliente.HeaderText = "ID ";
            ColumnIdCliente.MinimumWidth = 6;
            ColumnIdCliente.Name = "ColumnIdCliente";
            ColumnIdCliente.ReadOnly = true;
            ColumnIdCliente.Width = 45;
            // 
            // ColumnNombreCliente
            // 
            ColumnNombreCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnNombreCliente.HeaderText = "Nombre";
            ColumnNombreCliente.MinimumWidth = 6;
            ColumnNombreCliente.Name = "ColumnNombreCliente";
            ColumnNombreCliente.ReadOnly = true;
            // 
            // ColumnEmpresa
            // 
            ColumnEmpresa.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEmpresa.HeaderText = "Empresa";
            ColumnEmpresa.MinimumWidth = 6;
            ColumnEmpresa.Name = "ColumnEmpresa";
            ColumnEmpresa.ReadOnly = true;
            // 
            // ColumnPuestoCliente
            // 
            ColumnPuestoCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnPuestoCliente.HeaderText = "Puesto";
            ColumnPuestoCliente.MinimumWidth = 6;
            ColumnPuestoCliente.Name = "ColumnPuestoCliente";
            ColumnPuestoCliente.ReadOnly = true;
            // 
            // ColumnRazonSocial
            // 
            ColumnRazonSocial.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRazonSocial.HeaderText = "Razón social";
            ColumnRazonSocial.MinimumWidth = 6;
            ColumnRazonSocial.Name = "ColumnRazonSocial";
            ColumnRazonSocial.ReadOnly = true;
            // 
            // ColumnRFC
            // 
            ColumnRFC.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRFC.HeaderText = "RFC";
            ColumnRFC.MinimumWidth = 6;
            ColumnRFC.Name = "ColumnRFC";
            ColumnRFC.ReadOnly = true;
            // 
            // ColumnTelCliente
            // 
            ColumnTelCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTelCliente.HeaderText = "Teléfono";
            ColumnTelCliente.MinimumWidth = 6;
            ColumnTelCliente.Name = "ColumnTelCliente";
            ColumnTelCliente.ReadOnly = true;
            // 
            // ColumnCorreoCliente
            // 
            ColumnCorreoCliente.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCorreoCliente.HeaderText = "Correo electrónico";
            ColumnCorreoCliente.MinimumWidth = 6;
            ColumnCorreoCliente.Name = "ColumnCorreoCliente";
            ColumnCorreoCliente.ReadOnly = true;
            // 
            // comboBoxBuscarPorCliente
            // 
            comboBoxBuscarPorCliente.FormattingEnabled = true;
            comboBoxBuscarPorCliente.Location = new Point(369, 88);
            comboBoxBuscarPorCliente.Margin = new Padding(3, 2, 3, 2);
            comboBoxBuscarPorCliente.Name = "comboBoxBuscarPorCliente";
            comboBoxBuscarPorCliente.Size = new Size(155, 23);
            comboBoxBuscarPorCliente.Sorted = true;
            comboBoxBuscarPorCliente.TabIndex = 102;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(272, 90);
            label5.Name = "label5";
            label5.Size = new Size(82, 18);
            label5.TabIndex = 101;
            label5.Text = "Buscar por:";
            // 
            // textBoxBuscarCliente
            // 
            textBoxBuscarCliente.Location = new Point(88, 88);
            textBoxBuscarCliente.Margin = new Padding(3, 2, 3, 2);
            textBoxBuscarCliente.Name = "textBoxBuscarCliente";
            textBoxBuscarCliente.Size = new Size(159, 23);
            textBoxBuscarCliente.TabIndex = 100;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(21, 90);
            label4.Name = "label4";
            label4.Size = new Size(57, 18);
            label4.TabIndex = 99;
            label4.Text = "Buscar:";
            // 
            // comboBoxOrdenCliente
            // 
            comboBoxOrdenCliente.FormattingEnabled = true;
            comboBoxOrdenCliente.Location = new Point(1190, 90);
            comboBoxOrdenCliente.Margin = new Padding(3, 2, 3, 2);
            comboBoxOrdenCliente.Name = "comboBoxOrdenCliente";
            comboBoxOrdenCliente.Size = new Size(166, 23);
            comboBoxOrdenCliente.Sorted = true;
            comboBoxOrdenCliente.TabIndex = 98;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(1125, 92);
            label2.Name = "label2";
            label2.Size = new Size(51, 18);
            label2.TabIndex = 97;
            label2.Text = "Orden:";
            // 
            // comboBoxOrdenarCliente
            // 
            comboBoxOrdenarCliente.FormattingEnabled = true;
            comboBoxOrdenarCliente.Location = new Point(922, 89);
            comboBoxOrdenarCliente.Margin = new Padding(3, 2, 3, 2);
            comboBoxOrdenarCliente.Name = "comboBoxOrdenarCliente";
            comboBoxOrdenarCliente.Size = new Size(166, 23);
            comboBoxOrdenarCliente.Sorted = true;
            comboBoxOrdenarCliente.TabIndex = 96;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(826, 91);
            label3.Name = "label3";
            label3.Size = new Size(89, 18);
            label3.TabIndex = 95;
            label3.Text = "Ordenar por:";
            // 
            // comboBoxVerCliente
            // 
            comboBoxVerCliente.FormattingEnabled = true;
            comboBoxVerCliente.Location = new Point(648, 88);
            comboBoxVerCliente.Margin = new Padding(3, 2, 3, 2);
            comboBoxVerCliente.Name = "comboBoxVerCliente";
            comboBoxVerCliente.Size = new Size(155, 23);
            comboBoxVerCliente.Sorted = true;
            comboBoxVerCliente.TabIndex = 94;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(551, 91);
            label6.Name = "label6";
            label6.Size = new Size(88, 18);
            label6.TabIndex = 93;
            label6.Text = "Ver clientes:";
            // 
            // buttonInhabilitarCliente
            // 
            buttonInhabilitarCliente.BackColor = Color.FromArgb(175, 73, 73);
            buttonInhabilitarCliente.FlatAppearance.BorderSize = 0;
            buttonInhabilitarCliente.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarCliente.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarCliente.Image = (Image)resources.GetObject("buttonInhabilitarCliente.Image");
            buttonInhabilitarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarCliente.Location = new Point(1099, 707);
            buttonInhabilitarCliente.Name = "buttonInhabilitarCliente";
            buttonInhabilitarCliente.Size = new Size(135, 34);
            buttonInhabilitarCliente.TabIndex = 104;
            buttonInhabilitarCliente.Text = "Inhabilitar";
            buttonInhabilitarCliente.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarCliente.UseVisualStyleBackColor = false;
            // 
            // buttonEditarCliente
            // 
            buttonEditarCliente.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarCliente.FlatAppearance.BorderSize = 0;
            buttonEditarCliente.FlatStyle = FlatStyle.Flat;
            buttonEditarCliente.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarCliente.ForeColor = SystemColors.ControlLightLight;
            buttonEditarCliente.Image = (Image)resources.GetObject("buttonEditarCliente.Image");
            buttonEditarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarCliente.Location = new Point(1253, 707);
            buttonEditarCliente.Name = "buttonEditarCliente";
            buttonEditarCliente.Size = new Size(103, 34);
            buttonEditarCliente.TabIndex = 103;
            buttonEditarCliente.Text = "Editar";
            buttonEditarCliente.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarCliente.UseVisualStyleBackColor = false;
            buttonEditarCliente.Click += buttonEditarCliente_Click;
            // 
            // FormVerClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1406, 775);
            Controls.Add(buttonInhabilitarCliente);
            Controls.Add(buttonEditarCliente);
            Controls.Add(comboBoxBuscarPorCliente);
            Controls.Add(label5);
            Controls.Add(textBoxBuscarCliente);
            Controls.Add(label4);
            Controls.Add(comboBoxOrdenCliente);
            Controls.Add(label2);
            Controls.Add(comboBoxOrdenarCliente);
            Controls.Add(label3);
            Controls.Add(comboBoxVerCliente);
            Controls.Add(label6);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormVerClientes";
            Text = "FormVerClientes";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ColumnIdCliente;
        private DataGridViewTextBoxColumn ColumnNombreCliente;
        private DataGridViewTextBoxColumn ColumnEmpresa;
        private DataGridViewTextBoxColumn ColumnPuestoCliente;
        private DataGridViewTextBoxColumn ColumnRazonSocial;
        private DataGridViewTextBoxColumn ColumnRFC;
        private DataGridViewTextBoxColumn ColumnTelCliente;
        private DataGridViewTextBoxColumn ColumnCorreoCliente;
        private ComboBox comboBoxBuscarPorCliente;
        private Label label5;
        private TextBox textBoxBuscarCliente;
        private Label label4;
        private ComboBox comboBoxOrdenCliente;
        private Label label2;
        private ComboBox comboBoxOrdenarCliente;
        private Label label3;
        private ComboBox comboBoxVerCliente;
        private Label label6;
        private Button buttonInhabilitarCliente;
        private Button buttonEditarCliente;
    }
}