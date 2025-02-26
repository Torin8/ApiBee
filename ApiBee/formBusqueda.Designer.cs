namespace ApiBee
{
    partial class formBusqueda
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formBusqueda));
            txtBuscar = new TextBox();
            dgvBusqueda = new DataGridView();
            btnCancelar = new Button();
            btnLimpiar = new Button();
            btnAceptar = new Button();
            labelFechaCL = new Label();
            label1 = new Label();
            label2 = new Label();
            cbxBuscarEn = new ComboBox();
            cbxFiltro = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvBusqueda).BeginInit();
            SuspendLayout();
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(205, 41);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(512, 27);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dgvBusqueda
            // 
            dgvBusqueda.AllowUserToAddRows = false;
            dgvBusqueda.AllowUserToDeleteRows = false;
            dgvBusqueda.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvBusqueda.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvBusqueda.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBusqueda.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBusqueda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBusqueda.EnableHeadersVisualStyles = false;
            dgvBusqueda.GridColor = Color.FromArgb(247, 225, 202);
            dgvBusqueda.Location = new Point(52, 130);
            dgvBusqueda.Margin = new Padding(3, 4, 3, 4);
            dgvBusqueda.MultiSelect = false;
            dgvBusqueda.Name = "dgvBusqueda";
            dgvBusqueda.ReadOnly = true;
            dgvBusqueda.RowHeadersVisible = false;
            dgvBusqueda.RowHeadersWidth = 51;
            dgvBusqueda.RowTemplate.Height = 25;
            dgvBusqueda.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBusqueda.Size = new Size(665, 325);
            dgvBusqueda.TabIndex = 4;
            dgvBusqueda.CellClick += dgvBusqueda_CellClick;
            dgvBusqueda.CellDoubleClick += dgvBusqueda_CellDoubleClick;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(175, 73, 73);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnCancelar.ForeColor = SystemColors.ControlLightLight;
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(559, 486);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(113, 45);
            btnCancelar.TabIndex = 31;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(175, 73, 73);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnLimpiar.ForeColor = SystemColors.ControlLightLight;
            btnLimpiar.ImageAlign = ContentAlignment.MiddleLeft;
            btnLimpiar.Location = new Point(348, 486);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(113, 45);
            btnLimpiar.TabIndex = 32;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.FromArgb(175, 73, 73);
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnAceptar.ForeColor = SystemColors.ControlLightLight;
            btnAceptar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAceptar.Location = new Point(141, 486);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(113, 45);
            btnAceptar.TabIndex = 33;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // labelFechaCL
            // 
            labelFechaCL.AutoSize = true;
            labelFechaCL.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelFechaCL.Location = new Point(52, 43);
            labelFechaCL.Name = "labelFechaCL";
            labelFechaCL.Size = new Size(125, 22);
            labelFechaCL.TabIndex = 107;
            labelFechaCL.Text = "Dato a buscar:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(52, 87);
            label1.Name = "label1";
            label1.Size = new Size(94, 22);
            label1.TabIndex = 108;
            label1.Text = "Buscar en:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(426, 87);
            label2.Name = "label2";
            label2.Size = new Size(55, 22);
            label2.TabIndex = 109;
            label2.Text = "Filtro:";
            // 
            // cbxBuscarEn
            // 
            cbxBuscarEn.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBuscarEn.FormattingEnabled = true;
            cbxBuscarEn.Items.AddRange(new object[] { "" });
            cbxBuscarEn.Location = new Point(152, 85);
            cbxBuscarEn.Name = "cbxBuscarEn";
            cbxBuscarEn.Size = new Size(243, 28);
            cbxBuscarEn.Sorted = true;
            cbxBuscarEn.TabIndex = 110;
            // 
            // cbxFiltro
            // 
            cbxFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxFiltro.FormattingEnabled = true;
            cbxFiltro.Location = new Point(487, 85);
            cbxFiltro.Name = "cbxFiltro";
            cbxFiltro.Size = new Size(230, 28);
            cbxFiltro.Sorted = true;
            cbxFiltro.TabIndex = 111;
            // 
            // formBusqueda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(800, 552);
            Controls.Add(cbxFiltro);
            Controls.Add(cbxBuscarEn);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelFechaCL);
            Controls.Add(btnAceptar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCancelar);
            Controls.Add(dgvBusqueda);
            Controls.Add(txtBuscar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "formBusqueda";
            RightToLeft = RightToLeft.No;
            Text = "Apibee - Búsqueda";
            Load += formBusqueda_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBusqueda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBuscar;
        private DataGridView dgvBusqueda;
        private Button btnCancelar;
        private Button btnLimpiar;
        private Button btnAceptar;
        private Label labelFechaCL;
        private Label label1;
        private Label label2;
        private ComboBox cbxBuscarEn;
        private ComboBox cbxFiltro;
    }
}