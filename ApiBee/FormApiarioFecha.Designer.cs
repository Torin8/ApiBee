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
            dgvFechasAp = new DataGridView();
            ColumnRevision = new DataGridViewTextBoxColumn();
            ColumnAlimentacion = new DataGridViewTextBoxColumn();
            label1 = new Label();
            dtpBuscarFecha = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            cbxBuscarPor = new ComboBox();
            cbcOrdenFechas = new ComboBox();
            btnActualizarAlimentacion = new Button();
            dtpFechaAlimentacion = new DateTimePicker();
            label4 = new Label();
            dtpFechaRevision = new DateTimePicker();
            label5 = new Label();
            btnActualizarRevision = new Button();
            panelTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFechasAp).BeginInit();
            SuspendLayout();
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(135, 66, 58);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Margin = new Padding(3, 2, 3, 2);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(993, 62);
            panelTitulo.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(993, 62);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "HISTORIAL DE FECHAS";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvFechasAp
            // 
            dgvFechasAp.AllowUserToDeleteRows = false;
            dgvFechasAp.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            dgvFechasAp.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvFechasAp.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvFechasAp.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvFechasAp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFechasAp.Columns.AddRange(new DataGridViewColumn[] { ColumnRevision, ColumnAlimentacion });
            dgvFechasAp.EnableHeadersVisualStyles = false;
            dgvFechasAp.Location = new Point(42, 230);
            dgvFechasAp.Margin = new Padding(3, 2, 3, 2);
            dgvFechasAp.Name = "dgvFechasAp";
            dgvFechasAp.ReadOnly = true;
            dgvFechasAp.RowHeadersVisible = false;
            dgvFechasAp.RowHeadersWidth = 51;
            dgvFechasAp.RowTemplate.Height = 29;
            dgvFechasAp.Size = new Size(929, 311);
            dgvFechasAp.TabIndex = 179;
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
            label1.Location = new Point(45, 173);
            label1.Name = "label1";
            label1.Size = new Size(61, 18);
            label1.TabIndex = 180;
            label1.Text = "Buscar: ";
            // 
            // dtpBuscarFecha
            // 
            dtpBuscarFecha.Location = new Point(109, 171);
            dtpBuscarFecha.Name = "dtpBuscarFecha";
            dtpBuscarFecha.Size = new Size(260, 23);
            dtpBuscarFecha.TabIndex = 181;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(432, 171);
            label2.Name = "label2";
            label2.Size = new Size(82, 18);
            label2.TabIndex = 182;
            label2.Text = "Buscar por:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(772, 173);
            label3.Name = "label3";
            label3.Size = new Size(51, 18);
            label3.TabIndex = 183;
            label3.Text = "Orden:";
            // 
            // cbxBuscarPor
            // 
            cbxBuscarPor.FormattingEnabled = true;
            cbxBuscarPor.Location = new Point(517, 169);
            cbxBuscarPor.Name = "cbxBuscarPor";
            cbxBuscarPor.Size = new Size(146, 23);
            cbxBuscarPor.TabIndex = 184;
            // 
            // cbcOrdenFechas
            // 
            cbcOrdenFechas.FormattingEnabled = true;
            cbcOrdenFechas.Location = new Point(826, 171);
            cbcOrdenFechas.Name = "cbcOrdenFechas";
            cbcOrdenFechas.Size = new Size(146, 23);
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
            btnActualizarAlimentacion.Location = new Point(827, 113);
            btnActualizarAlimentacion.Name = "btnActualizarAlimentacion";
            btnActualizarAlimentacion.Size = new Size(145, 34);
            btnActualizarAlimentacion.TabIndex = 186;
            btnActualizarAlimentacion.Text = "Actualizar";
            btnActualizarAlimentacion.TextAlign = ContentAlignment.MiddleRight;
            btnActualizarAlimentacion.UseVisualStyleBackColor = false;
            btnActualizarAlimentacion.Click += buttonEditarApiario_Click;
            // 
            // dtpFechaAlimentacion
            // 
            dtpFechaAlimentacion.Location = new Point(712, 79);
            dtpFechaAlimentacion.Name = "dtpFechaAlimentacion";
            dtpFechaAlimentacion.Size = new Size(260, 23);
            dtpFechaAlimentacion.TabIndex = 190;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(508, 82);
            label4.Name = "label4";
            label4.Size = new Size(203, 18);
            label4.TabIndex = 189;
            label4.Text = "Última fecha de alimentación:";
            // 
            // dtpFechaRevision
            // 
            dtpFechaRevision.Location = new Point(222, 80);
            dtpFechaRevision.Name = "dtpFechaRevision";
            dtpFechaRevision.Size = new Size(260, 23);
            dtpFechaRevision.TabIndex = 188;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(49, 82);
            label5.Name = "label5";
            label5.Size = new Size(170, 18);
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
            btnActualizarRevision.Location = new Point(336, 113);
            btnActualizarRevision.Name = "btnActualizarRevision";
            btnActualizarRevision.Size = new Size(145, 34);
            btnActualizarRevision.TabIndex = 191;
            btnActualizarRevision.Text = "Actualizar";
            btnActualizarRevision.TextAlign = ContentAlignment.MiddleRight;
            btnActualizarRevision.UseVisualStyleBackColor = false;
            // 
            // FormApiarioFecha
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(993, 562);
            Controls.Add(btnActualizarRevision);
            Controls.Add(dtpFechaAlimentacion);
            Controls.Add(label4);
            Controls.Add(dtpFechaRevision);
            Controls.Add(label5);
            Controls.Add(btnActualizarAlimentacion);
            Controls.Add(cbcOrdenFechas);
            Controls.Add(cbxBuscarPor);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dtpBuscarFecha);
            Controls.Add(label1);
            Controls.Add(dgvFechasAp);
            Controls.Add(panelTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormApiarioFecha";
            Text = "ApiBee - Historial de fechas";
            panelTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFechasAp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTitulo;
        private Label labelRegistrarP;
        private DataGridView dgvFechasAp;
        private Label label1;
        private DateTimePicker dtpBuscarFecha;
        private Label label2;
        private Label label3;
        private ComboBox cbxBuscarPor;
        private ComboBox cbcOrdenFechas;
        private DataGridViewTextBoxColumn ColumnRevision;
        private DataGridViewTextBoxColumn ColumnAlimentacion;
        private Button btnActualizarAlimentacion;
        private DateTimePicker dtpFechaAlimentacion;
        private Label label4;
        private DateTimePicker dtpFechaRevision;
        private Label label5;
        private Button btnActualizarRevision;
    }
}