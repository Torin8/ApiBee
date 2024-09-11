namespace ApiBee
{
    partial class FormApiarioFecha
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormApiarioFecha));
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            dataGridView1 = new DataGridView();
            ColumnRevision = new DataGridViewTextBoxColumn();
            ColumnAlimentacion = new DataGridViewTextBoxColumn();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            buttonEditarApiario = new Button();
            dateTimePicker2 = new DateTimePicker();
            label4 = new Label();
            dateTimePicker3 = new DateTimePicker();
            label5 = new Label();
            button1 = new Button();
            panelTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(135, 66, 58);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(1135, 83);
            panelTitulo.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(1135, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "HISTORIAL DE FECHAS";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColumnRevision, ColumnAlimentacion });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(48, 306);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.Size = new Size(1062, 415);
            dataGridView1.TabIndex = 179;
            // 
            // ColumnRevision
            // 
            ColumnRevision.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRevision.HeaderText = "Fecha de revisión";
            ColumnRevision.MinimumWidth = 6;
            ColumnRevision.Name = "ColumnRevision";
            ColumnRevision.ReadOnly = true;
            // 
            // ColumnAlimentacion
            // 
            ColumnAlimentacion.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnAlimentacion.HeaderText = "Fecha de alimentación";
            ColumnAlimentacion.MinimumWidth = 6;
            ColumnAlimentacion.Name = "ColumnAlimentacion";
            ColumnAlimentacion.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(48, 231);
            label1.Name = "label1";
            label1.Size = new Size(75, 22);
            label1.TabIndex = 180;
            label1.Text = "Buscar: ";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(125, 228);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(296, 27);
            dateTimePicker1.TabIndex = 181;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(494, 228);
            label2.Name = "label2";
            label2.Size = new Size(101, 22);
            label2.TabIndex = 182;
            label2.Text = "Buscar por:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(878, 231);
            label3.Name = "label3";
            label3.Size = new Size(62, 22);
            label3.TabIndex = 183;
            label3.Text = "Orden:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(591, 225);
            comboBox1.Margin = new Padding(3, 4, 3, 4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(166, 28);
            comboBox1.TabIndex = 184;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(944, 228);
            comboBox2.Margin = new Padding(3, 4, 3, 4);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(166, 28);
            comboBox2.TabIndex = 185;
            // 
            // buttonEditarApiario
            // 
            buttonEditarApiario.BackColor = Color.FromArgb(175, 73, 73);
            buttonEditarApiario.FlatAppearance.BorderSize = 0;
            buttonEditarApiario.FlatStyle = FlatStyle.Flat;
            buttonEditarApiario.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonEditarApiario.ForeColor = SystemColors.ControlLightLight;
            buttonEditarApiario.Image = (Image)resources.GetObject("buttonEditarApiario.Image");
            buttonEditarApiario.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEditarApiario.Location = new Point(956, 151);
            buttonEditarApiario.Margin = new Padding(3, 4, 3, 4);
            buttonEditarApiario.Name = "buttonEditarApiario";
            buttonEditarApiario.Size = new Size(166, 45);
            buttonEditarApiario.TabIndex = 186;
            buttonEditarApiario.Text = "Actualizar";
            buttonEditarApiario.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarApiario.UseVisualStyleBackColor = false;
            buttonEditarApiario.Click += buttonEditarApiario_Click;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(826, 105);
            dateTimePicker2.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(296, 27);
            dateTimePicker2.TabIndex = 190;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(582, 110);
            label4.Name = "label4";
            label4.Size = new Size(242, 22);
            label4.TabIndex = 189;
            label4.Text = "Última fecha de alimentación:";
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.Location = new Point(254, 107);
            dateTimePicker3.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(296, 27);
            dateTimePicker3.TabIndex = 188;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(49, 110);
            label5.Name = "label5";
            label5.Size = new Size(203, 22);
            label5.TabIndex = 187;
            label5.Text = "Última fecha de revisión:";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(175, 73, 73);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(384, 151);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(166, 45);
            button1.TabIndex = 191;
            button1.Text = "Actualizar";
            button1.TextAlign = ContentAlignment.MiddleRight;
            button1.UseVisualStyleBackColor = false;
            // 
            // FormApiarioFecha
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1135, 769);
            Controls.Add(button1);
            Controls.Add(dateTimePicker2);
            Controls.Add(label4);
            Controls.Add(dateTimePicker3);
            Controls.Add(label5);
            Controls.Add(buttonEditarApiario);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dateTimePicker1);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(panelTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormApiarioFecha";
            Text = "ApiBee - Historial de fechas";
            panelTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTitulo;
        private Label labelRegistrarP;
        private DataGridView dataGridView1;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private DataGridViewTextBoxColumn ColumnRevision;
        private DataGridViewTextBoxColumn ColumnAlimentacion;
        private Button buttonEditarApiario;
        private DateTimePicker dateTimePicker2;
        private Label label4;
        private DateTimePicker dateTimePicker3;
        private Label label5;
        private Button button1;
    }
}