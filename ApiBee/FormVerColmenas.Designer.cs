namespace ApiBee
{
    partial class FormVerColmenas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerColmenas));
            dataGridViewColmenas = new DataGridView();
            ColumnIdColmena = new DataGridViewTextBoxColumn();
            ColumnFechaAgregado = new DataGridViewTextBoxColumn();
            ColumnLugarApiario = new DataGridViewTextBoxColumn();
            ColumnOrigen = new DataGridViewTextBoxColumn();
            ColumnBastidores = new DataGridViewTextBoxColumn();
            ColumnReina = new DataGridViewTextBoxColumn();
            ColumnAlza = new DataGridViewTextBoxColumn();
            ColumnEstado = new DataGridViewTextBoxColumn();
            comboBoxVerColmenas = new ComboBox();
            label3 = new Label();
            comboBoxOrdenarColmena = new ComboBox();
            label2 = new Label();
            comboBoxOrdenColmena = new ComboBox();
            label4 = new Label();
            buttonEditarColmena = new Button();
            buttonInhabilitarColmena = new Button();
            label1 = new Label();
            textBoxBuscar = new TextBox();
            comboBoxBuscarPor = new ComboBox();
            label5 = new Label();
            buttonDivision = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewColmenas).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewColmenas
            // 
            dataGridViewColmenas.AllowUserToDeleteRows = false;
            dataGridViewColmenas.BackgroundColor = Color.FromArgb(247, 225, 202);
            dataGridViewColmenas.BorderStyle = BorderStyle.None;
            dataGridViewColmenas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewColmenas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewColmenas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewColmenas.Columns.AddRange(new DataGridViewColumn[] { ColumnIdColmena, ColumnFechaAgregado, ColumnLugarApiario, ColumnOrigen, ColumnBastidores, ColumnReina, ColumnAlza, ColumnEstado });
            dataGridViewColmenas.EnableHeadersVisualStyles = false;
            dataGridViewColmenas.GridColor = Color.FromArgb(220, 173, 141);
            dataGridViewColmenas.Location = new Point(26, 134);
            dataGridViewColmenas.Name = "dataGridViewColmenas";
            dataGridViewColmenas.ReadOnly = true;
            dataGridViewColmenas.RowHeadersVisible = false;
            dataGridViewColmenas.RowHeadersWidth = 51;
            dataGridViewColmenas.RowTemplate.Height = 25;
            dataGridViewColmenas.Size = new Size(1321, 527);
            dataGridViewColmenas.TabIndex = 4;
            dataGridViewColmenas.CellContentClick += dataGridViewColmenas_CellContentClick;
            // 
            // ColumnIdColmena
            // 
            ColumnIdColmena.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnIdColmena.HeaderText = "ID";
            ColumnIdColmena.MinimumWidth = 6;
            ColumnIdColmena.Name = "ColumnIdColmena";
            ColumnIdColmena.ReadOnly = true;
            ColumnIdColmena.Width = 44;
            // 
            // ColumnFechaAgregado
            // 
            ColumnFechaAgregado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFechaAgregado.HeaderText = "Fecha de agregado";
            ColumnFechaAgregado.MinimumWidth = 6;
            ColumnFechaAgregado.Name = "ColumnFechaAgregado";
            ColumnFechaAgregado.ReadOnly = true;
            // 
            // ColumnLugarApiario
            // 
            ColumnLugarApiario.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnLugarApiario.HeaderText = "Apiario";
            ColumnLugarApiario.MinimumWidth = 6;
            ColumnLugarApiario.Name = "ColumnLugarApiario";
            ColumnLugarApiario.ReadOnly = true;
            // 
            // ColumnOrigen
            // 
            ColumnOrigen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnOrigen.HeaderText = "Origen";
            ColumnOrigen.MinimumWidth = 6;
            ColumnOrigen.Name = "ColumnOrigen";
            ColumnOrigen.ReadOnly = true;
            // 
            // ColumnBastidores
            // 
            ColumnBastidores.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnBastidores.HeaderText = "Bastidores";
            ColumnBastidores.MinimumWidth = 6;
            ColumnBastidores.Name = "ColumnBastidores";
            ColumnBastidores.ReadOnly = true;
            // 
            // ColumnReina
            // 
            ColumnReina.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnReina.HeaderText = "Reina";
            ColumnReina.MinimumWidth = 6;
            ColumnReina.Name = "ColumnReina";
            ColumnReina.ReadOnly = true;
            // 
            // ColumnAlza
            // 
            ColumnAlza.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnAlza.HeaderText = "Alza";
            ColumnAlza.MinimumWidth = 6;
            ColumnAlza.Name = "ColumnAlza";
            ColumnAlza.ReadOnly = true;
            // 
            // ColumnEstado
            // 
            ColumnEstado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEstado.HeaderText = "Estado";
            ColumnEstado.MinimumWidth = 6;
            ColumnEstado.Name = "ColumnEstado";
            ColumnEstado.ReadOnly = true;
            // 
            // comboBoxVerColmenas
            // 
            comboBoxVerColmenas.FormattingEnabled = true;
            comboBoxVerColmenas.Location = new Point(645, 88);
            comboBoxVerColmenas.Margin = new Padding(3, 2, 3, 2);
            comboBoxVerColmenas.Name = "comboBoxVerColmenas";
            comboBoxVerColmenas.Size = new Size(166, 23);
            comboBoxVerColmenas.Sorted = true;
            comboBoxVerColmenas.TabIndex = 25;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(538, 91);
            label3.Name = "label3";
            label3.Size = new Size(99, 18);
            label3.TabIndex = 24;
            label3.Text = "Ver colmenas:";
            // 
            // comboBoxOrdenarColmena
            // 
            comboBoxOrdenarColmena.FormattingEnabled = true;
            comboBoxOrdenarColmena.Location = new Point(923, 89);
            comboBoxOrdenarColmena.Margin = new Padding(3, 2, 3, 2);
            comboBoxOrdenarColmena.Name = "comboBoxOrdenarColmena";
            comboBoxOrdenarColmena.Size = new Size(166, 23);
            comboBoxOrdenarColmena.Sorted = true;
            comboBoxOrdenarColmena.TabIndex = 27;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(827, 92);
            label2.Name = "label2";
            label2.Size = new Size(89, 18);
            label2.TabIndex = 26;
            label2.Text = "Ordenar por:";
            // 
            // comboBoxOrdenColmena
            // 
            comboBoxOrdenColmena.FormattingEnabled = true;
            comboBoxOrdenColmena.Location = new Point(1182, 89);
            comboBoxOrdenColmena.Margin = new Padding(3, 2, 3, 2);
            comboBoxOrdenColmena.Name = "comboBoxOrdenColmena";
            comboBoxOrdenColmena.Size = new Size(166, 23);
            comboBoxOrdenColmena.Sorted = true;
            comboBoxOrdenColmena.TabIndex = 29;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(1125, 92);
            label4.Name = "label4";
            label4.Size = new Size(51, 18);
            label4.TabIndex = 28;
            label4.Text = "Orden:";
            // 
            // buttonEditarColmena
            // 
            buttonEditarColmena.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarColmena.FlatAppearance.BorderSize = 0;
            buttonEditarColmena.FlatStyle = FlatStyle.Flat;
            buttonEditarColmena.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarColmena.ForeColor = SystemColors.ControlLightLight;
            buttonEditarColmena.Image = (Image)resources.GetObject("buttonEditarColmena.Image");
            buttonEditarColmena.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarColmena.Location = new Point(1249, 694);
            buttonEditarColmena.Margin = new Padding(3, 2, 3, 2);
            buttonEditarColmena.Name = "buttonEditarColmena";
            buttonEditarColmena.Size = new Size(99, 34);
            buttonEditarColmena.TabIndex = 30;
            buttonEditarColmena.Text = "Editar";
            buttonEditarColmena.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarColmena.UseVisualStyleBackColor = false;
            buttonEditarColmena.Click += buttonEditarColmena_Click;
            // 
            // buttonInhabilitarColmena
            // 
            buttonInhabilitarColmena.BackColor = Color.FromArgb(175, 73, 73);
            buttonInhabilitarColmena.FlatAppearance.BorderSize = 0;
            buttonInhabilitarColmena.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarColmena.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarColmena.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarColmena.Image = (Image)resources.GetObject("buttonInhabilitarColmena.Image");
            buttonInhabilitarColmena.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarColmena.Location = new Point(1097, 694);
            buttonInhabilitarColmena.Margin = new Padding(3, 2, 3, 2);
            buttonInhabilitarColmena.Name = "buttonInhabilitarColmena";
            buttonInhabilitarColmena.Size = new Size(135, 34);
            buttonInhabilitarColmena.TabIndex = 31;
            buttonInhabilitarColmena.Text = "Inhabilitar";
            buttonInhabilitarColmena.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarColmena.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(26, 89);
            label1.Name = "label1";
            label1.Size = new Size(57, 18);
            label1.TabIndex = 32;
            label1.Text = "Buscar:";
            // 
            // textBoxBuscar
            // 
            textBoxBuscar.Location = new Point(93, 88);
            textBoxBuscar.Margin = new Padding(3, 2, 3, 2);
            textBoxBuscar.Name = "textBoxBuscar";
            textBoxBuscar.Size = new Size(153, 23);
            textBoxBuscar.TabIndex = 33;
            // 
            // comboBoxBuscarPor
            // 
            comboBoxBuscarPor.FormattingEnabled = true;
            comboBoxBuscarPor.Location = new Point(361, 88);
            comboBoxBuscarPor.Margin = new Padding(3, 2, 3, 2);
            comboBoxBuscarPor.Name = "comboBoxBuscarPor";
            comboBoxBuscarPor.Size = new Size(166, 23);
            comboBoxBuscarPor.Sorted = true;
            comboBoxBuscarPor.TabIndex = 35;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(268, 90);
            label5.Name = "label5";
            label5.Size = new Size(82, 18);
            label5.TabIndex = 34;
            label5.Text = "Buscar por:";
            // 
            // buttonDivision
            // 
            buttonDivision.BackColor = Color.FromArgb(175, 73, 73);
            buttonDivision.FlatAppearance.BorderSize = 0;
            buttonDivision.FlatStyle = FlatStyle.Flat;
            buttonDivision.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonDivision.ForeColor = SystemColors.ControlLightLight;
            buttonDivision.Image = (Image)resources.GetObject("buttonDivision.Image");
            buttonDivision.ImageAlign = ContentAlignment.MiddleLeft;
            buttonDivision.Location = new Point(965, 694);
            buttonDivision.Name = "buttonDivision";
            buttonDivision.Size = new Size(115, 34);
            buttonDivision.TabIndex = 188;
            buttonDivision.Text = "División";
            buttonDivision.TextAlign = ContentAlignment.MiddleRight;
            buttonDivision.UseVisualStyleBackColor = false;
            // 
            // FormVerColmenas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1406, 775);
            Controls.Add(buttonDivision);
            Controls.Add(comboBoxBuscarPor);
            Controls.Add(label5);
            Controls.Add(textBoxBuscar);
            Controls.Add(label1);
            Controls.Add(buttonInhabilitarColmena);
            Controls.Add(buttonEditarColmena);
            Controls.Add(comboBoxOrdenColmena);
            Controls.Add(label4);
            Controls.Add(comboBoxOrdenarColmena);
            Controls.Add(label2);
            Controls.Add(comboBoxVerColmenas);
            Controls.Add(label3);
            Controls.Add(dataGridViewColmenas);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormVerColmenas";
            Text = "FormVerColmenas";
            ((System.ComponentModel.ISupportInitialize)dataGridViewColmenas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewColmenas;
        private ComboBox comboBoxVerColmenas;
        private Label label3;
        private ComboBox comboBoxOrdenarColmena;
        private Label label2;
        private ComboBox comboBoxOrdenColmena;
        private Label label4;
        private Button buttonEditarColmena;
        private Button buttonInhabilitarColmena;
        private DataGridViewTextBoxColumn ColumnIdColmena;
        private DataGridViewTextBoxColumn ColumnFechaAgregado;
        private DataGridViewTextBoxColumn ColumnLugarApiario;
        private DataGridViewTextBoxColumn ColumnOrigen;
        private DataGridViewTextBoxColumn ColumnBastidores;
        private DataGridViewTextBoxColumn ColumnReina;
        private DataGridViewTextBoxColumn ColumnAlza;
        private DataGridViewTextBoxColumn ColumnEstado;
        private Label label1;
        private TextBox textBoxBuscar;
        private ComboBox comboBoxBuscarPor;
        private Label label5;
        private Button buttonDivision;
    }
}