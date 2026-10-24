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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormApiarioFecha));
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            dgvFechasR = new DataGridView();
            ColumnIdRevision = new DataGridViewTextBoxColumn();
            ColumnRevision = new DataGridViewTextBoxColumn();
            label1 = new Label();
            dtpBuscarDesde = new DateTimePicker();
            label3 = new Label();
            cbcOrdenFechas = new ComboBox();
            btnActualizarAlimentacion = new Button();
            dtpFechaAlimentacion = new DateTimePicker();
            label4 = new Label();
            dtpFechaRevision = new DateTimePicker();
            label5 = new Label();
            btnActualizarRevision = new Button();
            dgvFechasA = new DataGridView();
            ColumnIdAlimentacion = new DataGridViewTextBoxColumn();
            ColumnAlimentacion = new DataGridViewTextBoxColumn();
            dtpBuscarHasta = new DateTimePicker();
            label2 = new Label();
            btnBorrarAlimentacion = new Button();
            btnBorrarRevision = new Button();
            panelTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFechasR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFechasA).BeginInit();
            SuspendLayout();
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(166, 81, 73);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(1135, 76);
            panelTitulo.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(1135, 76);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "HISTORIAL DE FECHAS";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvFechasR
            // 
            dgvFechasR.AllowUserToAddRows = false;
            dgvFechasR.AllowUserToDeleteRows = false;
            dgvFechasR.AllowUserToResizeRows = false;
            dgvFechasR.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvFechasR.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFechasR.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvFechasR.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvFechasR.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvFechasR.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvFechasR.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFechasR.Columns.AddRange(new DataGridViewColumn[] { ColumnIdRevision, ColumnRevision });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvFechasR.DefaultCellStyle = dataGridViewCellStyle2;
            dgvFechasR.EnableHeadersVisualStyles = false;
            dgvFechasR.GridColor = Color.FromArgb(217, 160, 139);
            dgvFechasR.Location = new Point(24, 285);
            dgvFechasR.MultiSelect = false;
            dgvFechasR.Name = "dgvFechasR";
            dgvFechasR.ReadOnly = true;
            dgvFechasR.RowHeadersVisible = false;
            dgvFechasR.RowHeadersWidth = 51;
            dgvFechasR.RowTemplate.Height = 29;
            dgvFechasR.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFechasR.Size = new Size(530, 440);
            dgvFechasR.TabIndex = 179;
            dgvFechasR.CellClick += dgvFechasR_CellClick;
            dgvFechasR.ColumnHeaderMouseClick += dgvFechasR_ColumnHeaderMouseClick;
            // 
            // ColumnIdRevision
            // 
            ColumnIdRevision.HeaderText = "ID";
            ColumnIdRevision.MinimumWidth = 6;
            ColumnIdRevision.Name = "ColumnIdRevision";
            ColumnIdRevision.ReadOnly = true;
            ColumnIdRevision.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnIdRevision.Visible = false;
            // 
            // ColumnRevision
            // 
            ColumnRevision.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRevision.HeaderText = "Fecha de revisión";
            ColumnRevision.MinimumWidth = 60;
            ColumnRevision.Name = "ColumnRevision";
            ColumnRevision.ReadOnly = true;
            ColumnRevision.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(24, 231);
            label1.Name = "label1";
            label1.Size = new Size(127, 22);
            label1.TabIndex = 180;
            label1.Text = "Buscar desde: ";
            // 
            // dtpBuscarDesde
            // 
            dtpBuscarDesde.Location = new Point(155, 228);
            dtpBuscarDesde.Margin = new Padding(3, 4, 3, 4);
            dtpBuscarDesde.Name = "dtpBuscarDesde";
            dtpBuscarDesde.Size = new Size(295, 27);
            dtpBuscarDesde.TabIndex = 181;
            dtpBuscarDesde.ValueChanged += dtpBuscarDesde_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(474, 231);
            label2.Name = "label2";
            label2.Size = new Size(61, 22);
            label2.TabIndex = 193;
            label2.Text = "Hasta:";
            // 
            // dtpBuscarHasta
            // 
            dtpBuscarHasta.Location = new Point(540, 228);
            dtpBuscarHasta.Margin = new Padding(3, 4, 3, 4);
            dtpBuscarHasta.Name = "dtpBuscarHasta";
            dtpBuscarHasta.Size = new Size(295, 27);
            dtpBuscarHasta.TabIndex = 194;
            dtpBuscarHasta.ValueChanged += dtpBuscarHasta_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(860, 231);
            label3.Name = "label3";
            label3.Size = new Size(62, 22);
            label3.TabIndex = 183;
            label3.Text = "Orden:";
            // 
            // cbcOrdenFechas
            // 
            cbcOrdenFechas.DisplayMember = "0";
            cbcOrdenFechas.DropDownStyle = ComboBoxStyle.DropDownList;
            cbcOrdenFechas.FormattingEnabled = true;
            cbcOrdenFechas.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cbcOrdenFechas.Location = new Point(925, 228);
            cbcOrdenFechas.Margin = new Padding(3, 4, 3, 4);
            cbcOrdenFechas.Name = "cbcOrdenFechas";
            cbcOrdenFechas.Size = new Size(186, 28);
            cbcOrdenFechas.TabIndex = 185;
            cbcOrdenFechas.SelectedIndexChanged += cbcOrdenFechas_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(24, 109);
            label5.Name = "label5";
            label5.Size = new Size(203, 22);
            label5.TabIndex = 187;
            label5.Text = "Última fecha de revisión:";
            // 
            // dtpFechaRevision
            // 
            dtpFechaRevision.Location = new Point(257, 106);
            dtpFechaRevision.Margin = new Padding(3, 4, 3, 4);
            dtpFechaRevision.Name = "dtpFechaRevision";
            dtpFechaRevision.Size = new Size(297, 27);
            dtpFechaRevision.TabIndex = 188;
            // 
            // btnBorrarRevision
            // 
            btnBorrarRevision.BackColor = Color.FromArgb(166, 81, 73);
            btnBorrarRevision.FlatAppearance.BorderSize = 0;
            btnBorrarRevision.FlatStyle = FlatStyle.Flat;
            btnBorrarRevision.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnBorrarRevision.ForeColor = SystemColors.ControlLightLight;
            btnBorrarRevision.Image = (Image)resources.GetObject("btnBorrarRevision.Image");
            btnBorrarRevision.ImageAlign = ContentAlignment.MiddleLeft;
            btnBorrarRevision.Location = new Point(257, 151);
            btnBorrarRevision.Name = "btnBorrarRevision";
            btnBorrarRevision.Size = new Size(119, 45);
            btnBorrarRevision.TabIndex = 196;
            btnBorrarRevision.Text = "Borrar";
            btnBorrarRevision.TextAlign = ContentAlignment.MiddleRight;
            btnBorrarRevision.UseVisualStyleBackColor = false;
            btnBorrarRevision.Click += btnBorrarRevision_Click;
            // 
            // btnActualizarRevision
            // 
            btnActualizarRevision.BackColor = Color.FromArgb(166, 81, 73);
            btnActualizarRevision.FlatAppearance.BorderSize = 0;
            btnActualizarRevision.FlatStyle = FlatStyle.Flat;
            btnActualizarRevision.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnActualizarRevision.ForeColor = SystemColors.ControlLightLight;
            btnActualizarRevision.Image = (Image)resources.GetObject("btnActualizarRevision.Image");
            btnActualizarRevision.ImageAlign = ContentAlignment.MiddleLeft;
            btnActualizarRevision.Location = new Point(388, 151);
            btnActualizarRevision.Margin = new Padding(3, 4, 3, 4);
            btnActualizarRevision.Name = "btnActualizarRevision";
            btnActualizarRevision.Size = new Size(166, 45);
            btnActualizarRevision.TabIndex = 191;
            btnActualizarRevision.Text = "Actualizar";
            btnActualizarRevision.TextAlign = ContentAlignment.MiddleRight;
            btnActualizarRevision.UseVisualStyleBackColor = false;
            btnActualizarRevision.Click += btnActualizarRevision_Click;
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
            // dtpFechaAlimentacion
            // 
            dtpFechaAlimentacion.Location = new Point(822, 106);
            dtpFechaAlimentacion.Margin = new Padding(3, 4, 3, 4);
            dtpFechaAlimentacion.Name = "dtpFechaAlimentacion";
            dtpFechaAlimentacion.Size = new Size(289, 27);
            dtpFechaAlimentacion.TabIndex = 190;
            // 
            // btnBorrarAlimentacion
            // 
            btnBorrarAlimentacion.BackColor = Color.FromArgb(166, 81, 73);
            btnBorrarAlimentacion.FlatAppearance.BorderSize = 0;
            btnBorrarAlimentacion.FlatStyle = FlatStyle.Flat;
            btnBorrarAlimentacion.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnBorrarAlimentacion.ForeColor = SystemColors.ControlLightLight;
            btnBorrarAlimentacion.Image = (Image)resources.GetObject("btnBorrarAlimentacion.Image");
            btnBorrarAlimentacion.ImageAlign = ContentAlignment.MiddleLeft;
            btnBorrarAlimentacion.Location = new Point(814, 151);
            btnBorrarAlimentacion.Name = "btnBorrarAlimentacion";
            btnBorrarAlimentacion.Size = new Size(119, 45);
            btnBorrarAlimentacion.TabIndex = 195;
            btnBorrarAlimentacion.Text = "Borrar";
            btnBorrarAlimentacion.TextAlign = ContentAlignment.MiddleRight;
            btnBorrarAlimentacion.UseVisualStyleBackColor = false;
            btnBorrarAlimentacion.Click += btnBorrarAlimentacion_Click;
            // 
            // btnActualizarAlimentacion
            // 
            btnActualizarAlimentacion.BackColor = Color.FromArgb(166, 81, 73);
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
            btnActualizarAlimentacion.Click += btnActualizarAlimentacion_Click;
            // 
            // dgvFechasA
            // 
            dgvFechasA.AllowUserToAddRows = false;
            dgvFechasA.AllowUserToDeleteRows = false;
            dgvFechasA.AllowUserToResizeRows = false;
            dgvFechasA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvFechasA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFechasA.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvFechasA.BackgroundColor = Color.FromArgb(242, 226, 206);
            dgvFechasA.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle3.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = SystemColors.Window;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(166, 81, 73);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvFechasA.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvFechasA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFechasA.Columns.AddRange(new DataGridViewColumn[] { ColumnIdAlimentacion, ColumnAlimentacion });
            dgvFechasA.EnableHeadersVisualStyles = false;
            dgvFechasA.GridColor = Color.FromArgb(217, 160, 139);
            dgvFechasA.Location = new Point(581, 285);
            dgvFechasA.MultiSelect = false;
            dgvFechasA.Name = "dgvFechasA";
            dgvFechasA.ReadOnly = true;
            dgvFechasA.RowHeadersVisible = false;
            dgvFechasA.RowHeadersWidth = 51;
            dgvFechasA.RowTemplate.Height = 29;
            dgvFechasA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFechasA.Size = new Size(530, 440);
            dgvFechasA.TabIndex = 192;
            dgvFechasA.CellClick += dgvFechasA_CellClick;
            // 
            // ColumnIdAlimentacion
            // 
            ColumnIdAlimentacion.HeaderText = "ID";
            ColumnIdAlimentacion.MinimumWidth = 6;
            ColumnIdAlimentacion.Name = "ColumnIdAlimentacion";
            ColumnIdAlimentacion.ReadOnly = true;
            ColumnIdAlimentacion.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColumnIdAlimentacion.Visible = false;
            // 
            // ColumnAlimentacion
            // 
            ColumnAlimentacion.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnAlimentacion.HeaderText = "Fecha de alimentación";
            ColumnAlimentacion.MinimumWidth = 60;
            ColumnAlimentacion.Name = "ColumnAlimentacion";
            ColumnAlimentacion.ReadOnly = true;
            ColumnAlimentacion.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // FormApiarioFecha
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(1135, 749);
            Controls.Add(btnBorrarRevision);
            Controls.Add(btnBorrarAlimentacion);
            Controls.Add(dtpBuscarHasta);
            Controls.Add(label2);
            Controls.Add(dgvFechasA);
            Controls.Add(btnActualizarRevision);
            Controls.Add(dtpFechaAlimentacion);
            Controls.Add(label4);
            Controls.Add(dtpFechaRevision);
            Controls.Add(label5);
            Controls.Add(btnActualizarAlimentacion);
            Controls.Add(cbcOrdenFechas);
            Controls.Add(label3);
            Controls.Add(dtpBuscarDesde);
            Controls.Add(label1);
            Controls.Add(dgvFechasR);
            Controls.Add(panelTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormApiarioFecha";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApiBee - Historial de fechas";
            Load += FormApiarioFecha_Load;
            panelTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFechasR).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFechasA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTitulo;
        private Label labelRegistrarP;
        private DataGridView dgvFechasR;
        private Label label1;
        private DateTimePicker dtpBuscarDesde;
        private Label label3;
        private ComboBox cbcOrdenFechas;
        private Button btnActualizarAlimentacion;
        private DateTimePicker dtpFechaAlimentacion;
        private Label label4;
        private DateTimePicker dtpFechaRevision;
        private Label label5;
        private Button btnActualizarRevision;
        private DataGridView dgvFechasA;
        private DateTimePicker dtpBuscarHasta;
        private Label label2;
        private Button btnBorrarAlimentacion;
        private Button btnBorrarRevision;
        private DataGridViewTextBoxColumn ColumnIdRevision;
        private DataGridViewTextBoxColumn ColumnRevision;
        private DataGridViewTextBoxColumn ColumnIdAlimentacion;
        private DataGridViewTextBoxColumn ColumnAlimentacion;
    }
}
