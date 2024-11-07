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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormApiarioFecha));
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            dgvFechasAp = new DataGridView();
            label1 = new Label();
            dtpBuscarFecha = new DateTimePicker();
            label3 = new Label();
            cbcOrdenFechas = new ComboBox();
            btnActualizarAlimentacion = new Button();
            dtpFechaAlimentacion = new DateTimePicker();
            label4 = new Label();
            dtpFechaRevision = new DateTimePicker();
            label5 = new Label();
            btnActualizarRevision = new Button();
            dataGridView1 = new DataGridView();
            ColumnRevision = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dateTimePicker1 = new DateTimePicker();
            label2 = new Label();
            panelTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFechasAp).BeginInit();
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
            // dgvFechasAp
            // 
            dgvFechasAp.AllowUserToAddRows = false;
            dgvFechasAp.AllowUserToDeleteRows = false;
            dgvFechasAp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            dgvFechasAp.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvFechasAp.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle3.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = SystemColors.Window;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvFechasAp.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvFechasAp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFechasAp.Columns.AddRange(new DataGridViewColumn[] { ColumnRevision });
            dgvFechasAp.EnableHeadersVisualStyles = false;
            dgvFechasAp.Location = new Point(75, 307);
            dgvFechasAp.Name = "dgvFechasAp";
            dgvFechasAp.ReadOnly = true;
            dgvFechasAp.RowHeadersVisible = false;
            dgvFechasAp.RowHeadersWidth = 51;
            dgvFechasAp.RowTemplate.Height = 29;
            dgvFechasAp.Size = new Size(475, 415);
            dgvFechasAp.TabIndex = 179;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(51, 231);
            label1.Name = "label1";
            label1.Size = new Size(127, 22);
            label1.TabIndex = 180;
            label1.Text = "Buscar desde: ";
            // 
            // dtpBuscarFecha
            // 
            dtpBuscarFecha.Location = new Point(173, 228);
            dtpBuscarFecha.Margin = new Padding(3, 4, 3, 4);
            dtpBuscarFecha.Name = "dtpBuscarFecha";
            dtpBuscarFecha.Size = new Size(297, 27);
            dtpBuscarFecha.TabIndex = 181;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(882, 231);
            label3.Name = "label3";
            label3.Size = new Size(62, 22);
            label3.TabIndex = 183;
            label3.Text = "Orden:";
            // 
            // cbcOrdenFechas
            // 
            cbcOrdenFechas.DropDownStyle = ComboBoxStyle.DropDownList;
            cbcOrdenFechas.FormattingEnabled = true;
            cbcOrdenFechas.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbcOrdenFechas.Location = new Point(944, 228);
            cbcOrdenFechas.Margin = new Padding(3, 4, 3, 4);
            cbcOrdenFechas.Name = "cbcOrdenFechas";
            cbcOrdenFechas.Size = new Size(166, 28);
            cbcOrdenFechas.TabIndex = 185;
            // 
            // btnActualizarAlimentacion
            // 
            btnActualizarAlimentacion.BackColor = Color.FromArgb(175, 73, 73);
            btnActualizarAlimentacion.FlatAppearance.BorderSize = 0;
            btnActualizarAlimentacion.FlatStyle = FlatStyle.Flat;
            btnActualizarAlimentacion.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnActualizarAlimentacion.ForeColor = SystemColors.ControlLightLight;
            btnActualizarAlimentacion.Image = (Image)resources.GetObject("btnActualizarAlimentacion.Image");
            btnActualizarAlimentacion.ImageAlign = ContentAlignment.MiddleLeft;
            btnActualizarAlimentacion.Location = new Point(945, 151);
            btnActualizarAlimentacion.Margin = new Padding(3, 4, 3, 4);
            btnActualizarAlimentacion.Name = "btnActualizarAlimentacion";
            btnActualizarAlimentacion.Size = new Size(166, 45);
            btnActualizarAlimentacion.TabIndex = 186;
            btnActualizarAlimentacion.Text = "Actualizar";
            btnActualizarAlimentacion.TextAlign = ContentAlignment.MiddleRight;
            btnActualizarAlimentacion.UseVisualStyleBackColor = false;
            btnActualizarAlimentacion.Click += buttonEditarApiario_Click;
            // 
            // dtpFechaAlimentacion
            // 
            dtpFechaAlimentacion.Location = new Point(814, 105);
            dtpFechaAlimentacion.Margin = new Padding(3, 4, 3, 4);
            dtpFechaAlimentacion.Name = "dtpFechaAlimentacion";
            dtpFechaAlimentacion.Size = new Size(297, 27);
            dtpFechaAlimentacion.TabIndex = 190;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(581, 109);
            label4.Name = "label4";
            label4.Size = new Size(242, 22);
            label4.TabIndex = 189;
            label4.Text = "Última fecha de alimentación:";
            // 
            // dtpFechaRevision
            // 
            dtpFechaRevision.Location = new Point(254, 107);
            dtpFechaRevision.Margin = new Padding(3, 4, 3, 4);
            dtpFechaRevision.Name = "dtpFechaRevision";
            dtpFechaRevision.Size = new Size(297, 27);
            dtpFechaRevision.TabIndex = 188;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(56, 109);
            label5.Name = "label5";
            label5.Size = new Size(203, 22);
            label5.TabIndex = 187;
            label5.Text = "Última fecha de revisión:";
            // 
            // btnActualizarRevision
            // 
            btnActualizarRevision.BackColor = Color.FromArgb(175, 73, 73);
            btnActualizarRevision.FlatAppearance.BorderSize = 0;
            btnActualizarRevision.FlatStyle = FlatStyle.Flat;
            btnActualizarRevision.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnActualizarRevision.ForeColor = SystemColors.ControlLightLight;
            btnActualizarRevision.Image = (Image)resources.GetObject("btnActualizarRevision.Image");
            btnActualizarRevision.ImageAlign = ContentAlignment.MiddleLeft;
            btnActualizarRevision.Location = new Point(384, 151);
            btnActualizarRevision.Margin = new Padding(3, 4, 3, 4);
            btnActualizarRevision.Name = "btnActualizarRevision";
            btnActualizarRevision.Size = new Size(166, 45);
            btnActualizarRevision.TabIndex = 191;
            btnActualizarRevision.Text = "Actualizar";
            btnActualizarRevision.TextAlign = ContentAlignment.MiddleRight;
            btnActualizarRevision.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            dataGridView1.BackgroundColor = Color.FromArgb(247, 225, 202);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle4.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle4.ForeColor = SystemColors.Window;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1 });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(581, 307);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.Size = new Size(475, 415);
            dataGridView1.TabIndex = 192;
            // 
            // ColumnRevision
            // 
            ColumnRevision.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRevision.HeaderText = "Fecha de revisión";
            ColumnRevision.MinimumWidth = 6;
            ColumnRevision.Name = "ColumnRevision";
            ColumnRevision.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn1.HeaderText = "Fecha de revisión";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(543, 227);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(297, 27);
            dateTimePicker1.TabIndex = 194;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(476, 230);
            label2.Name = "label2";
            label2.Size = new Size(61, 22);
            label2.TabIndex = 193;
            label2.Text = "Hasta:";
            // 
            // FormApiarioFecha
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1135, 749);
            Controls.Add(dateTimePicker1);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(btnActualizarRevision);
            Controls.Add(dtpFechaAlimentacion);
            Controls.Add(label4);
            Controls.Add(dtpFechaRevision);
            Controls.Add(label5);
            Controls.Add(btnActualizarAlimentacion);
            Controls.Add(cbcOrdenFechas);
            Controls.Add(label3);
            Controls.Add(dtpBuscarFecha);
            Controls.Add(label1);
            Controls.Add(dgvFechasAp);
            Controls.Add(panelTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormApiarioFecha";
            Text = "ApiBee - Historial de fechas";
            panelTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFechasAp).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTitulo;
        private Label labelRegistrarP;
        private DataGridView dgvFechasAp;
        private Label label1;
        private DateTimePicker dtpBuscarFecha;
        private Label label3;
        private ComboBox cbcOrdenFechas;
        private Button btnActualizarAlimentacion;
        private DateTimePicker dtpFechaAlimentacion;
        private Label label4;
        private DateTimePicker dtpFechaRevision;
        private Label label5;
        private Button btnActualizarRevision;
        private DataGridViewTextBoxColumn ColumnRevision;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DateTimePicker dateTimePicker1;
        private Label label2;
    }
}