namespace ApiBee
{
    partial class FormVerRenta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerRenta));
            dgvRe = new DataGridView();
            idapiario = new DataGridViewTextBoxColumn();
            ColumnClienteA = new DataGridViewTextBoxColumn();
            ColumnCultivo = new DataGridViewTextBoxColumn();
            ColumnCobrado = new DataGridViewTextBoxColumn();
            ColumnFactura = new DataGridViewTextBoxColumn();
            ColumnMonto = new DataGridViewTextBoxColumn();
            ColumnEntrada = new DataGridViewTextBoxColumn();
            ColumnSalida = new DataGridViewTextBoxColumn();
            buttonEditarRenta = new Button();
            buttonInhabilitarRenta = new Button();
            panelBarra = new Panel();
            buttonRendo = new Button();
            buttonUndo = new Button();
            label1 = new Label();
            cbxBuscarPorRe = new ComboBox();
            label5 = new Label();
            txtBuscarRe = new TextBox();
            label4 = new Label();
            cbxOrdenRe = new ComboBox();
            label2 = new Label();
            cbxOrdenarPorRe = new ComboBox();
            label3 = new Label();
            cbxVerRe = new ComboBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRe).BeginInit();
            panelBarra.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRe
            // 
            dgvRe.AllowUserToDeleteRows = false;
            dgvRe.AllowUserToResizeColumns = false;
            dgvRe.BackgroundColor = Color.FromArgb(247, 225, 202);
            dgvRe.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRe.Columns.AddRange(new DataGridViewColumn[] { idapiario, ColumnClienteA, ColumnCultivo, ColumnCobrado, ColumnFactura, ColumnMonto, ColumnEntrada, ColumnSalida });
            dgvRe.EnableHeadersVisualStyles = false;
            dgvRe.GridColor = Color.FromArgb(220, 173, 141);
            dgvRe.Location = new Point(28, 137);
            dgvRe.Name = "dgvRe";
            dgvRe.ReadOnly = true;
            dgvRe.RowHeadersVisible = false;
            dgvRe.RowHeadersWidth = 51;
            dgvRe.RowTemplate.Height = 25;
            dgvRe.Size = new Size(1336, 519);
            dgvRe.TabIndex = 15;
            // 
            // idapiario
            // 
            idapiario.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            idapiario.HeaderText = "ID";
            idapiario.MinimumWidth = 6;
            idapiario.Name = "idapiario";
            idapiario.ReadOnly = true;
            idapiario.Width = 45;
            // 
            // ColumnClienteA
            // 
            ColumnClienteA.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnClienteA.HeaderText = "Cliente";
            ColumnClienteA.MinimumWidth = 6;
            ColumnClienteA.Name = "ColumnClienteA";
            ColumnClienteA.ReadOnly = true;
            // 
            // ColumnCultivo
            // 
            ColumnCultivo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnCultivo.HeaderText = "Cultivo";
            ColumnCultivo.MinimumWidth = 6;
            ColumnCultivo.Name = "ColumnCultivo";
            ColumnCultivo.ReadOnly = true;
            // 
            // ColumnCobrado
            // 
            ColumnCobrado.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            ColumnCobrado.HeaderText = "Cobrado";
            ColumnCobrado.MinimumWidth = 6;
            ColumnCobrado.Name = "ColumnCobrado";
            ColumnCobrado.ReadOnly = true;
            ColumnCobrado.Width = 81;
            // 
            // ColumnFactura
            // 
            ColumnFactura.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnFactura.HeaderText = "Factura";
            ColumnFactura.MinimumWidth = 6;
            ColumnFactura.Name = "ColumnFactura";
            ColumnFactura.ReadOnly = true;
            // 
            // ColumnMonto
            // 
            ColumnMonto.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnMonto.HeaderText = "Monto adquirido";
            ColumnMonto.MinimumWidth = 6;
            ColumnMonto.Name = "ColumnMonto";
            ColumnMonto.ReadOnly = true;
            // 
            // ColumnEntrada
            // 
            ColumnEntrada.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnEntrada.HeaderText = "Fecha de entrada";
            ColumnEntrada.MinimumWidth = 6;
            ColumnEntrada.Name = "ColumnEntrada";
            ColumnEntrada.ReadOnly = true;
            // 
            // ColumnSalida
            // 
            ColumnSalida.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnSalida.HeaderText = "Fecha de salida";
            ColumnSalida.MinimumWidth = 6;
            ColumnSalida.Name = "ColumnSalida";
            ColumnSalida.ReadOnly = true;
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
            buttonEditarRenta.Location = new Point(1218, 693);
            buttonEditarRenta.Name = "buttonEditarRenta";
            buttonEditarRenta.Size = new Size(103, 34);
            buttonEditarRenta.TabIndex = 177;
            buttonEditarRenta.Text = "Editar";
            buttonEditarRenta.TextAlign = ContentAlignment.MiddleRight;
            buttonEditarRenta.UseVisualStyleBackColor = false;
            buttonEditarRenta.Click += buttonEditarApiario_Click;
            // 
            // buttonInhabilitarRenta
            // 
            buttonInhabilitarRenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonInhabilitarRenta.FlatAppearance.BorderSize = 0;
            buttonInhabilitarRenta.FlatStyle = FlatStyle.Flat;
            buttonInhabilitarRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonInhabilitarRenta.ForeColor = SystemColors.ControlLightLight;
            buttonInhabilitarRenta.Image = (Image)resources.GetObject("buttonInhabilitarRenta.Image");
            buttonInhabilitarRenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonInhabilitarRenta.Location = new Point(1081, 693);
            buttonInhabilitarRenta.Name = "buttonInhabilitarRenta";
            buttonInhabilitarRenta.Size = new Size(131, 34);
            buttonInhabilitarRenta.TabIndex = 178;
            buttonInhabilitarRenta.Text = "Inhabilitar";
            buttonInhabilitarRenta.TextAlign = ContentAlignment.MiddleRight;
            buttonInhabilitarRenta.UseVisualStyleBackColor = false;
            // 
            // panelBarra
            // 
            panelBarra.BackColor = Color.FromArgb(135, 66, 58);
            panelBarra.Controls.Add(buttonRendo);
            panelBarra.Controls.Add(buttonUndo);
            panelBarra.Controls.Add(label1);
            panelBarra.Dock = DockStyle.Top;
            panelBarra.Location = new Point(0, 0);
            panelBarra.Name = "panelBarra";
            panelBarra.Size = new Size(1213, 57);
            panelBarra.TabIndex = 179;
            // 
            // buttonRendo
            // 
            buttonRendo.FlatAppearance.BorderSize = 0;
            buttonRendo.FlatStyle = FlatStyle.Flat;
            buttonRendo.Image = (Image)resources.GetObject("buttonRendo.Image");
            buttonRendo.Location = new Point(76, 13);
            buttonRendo.Margin = new Padding(3, 2, 3, 2);
            buttonRendo.Name = "buttonRendo";
            buttonRendo.Size = new Size(57, 38);
            buttonRendo.TabIndex = 4;
            buttonRendo.UseVisualStyleBackColor = true;
            // 
            // buttonUndo
            // 
            buttonUndo.FlatAppearance.BorderSize = 0;
            buttonUndo.FlatStyle = FlatStyle.Flat;
            buttonUndo.Image = (Image)resources.GetObject("buttonUndo.Image");
            buttonUndo.Location = new Point(14, 13);
            buttonUndo.Margin = new Padding(3, 2, 3, 2);
            buttonUndo.Name = "buttonUndo";
            buttonUndo.Size = new Size(57, 38);
            buttonUndo.TabIndex = 3;
            buttonUndo.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tempus Sans ITC", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(248, 241, 241);
            label1.Location = new Point(166, 13);
            label1.Name = "label1";
            label1.Size = new Size(90, 35);
            label1.TabIndex = 2;
            label1.Text = "Título";
            // 
            // cbxBuscarPorRe
            // 
            cbxBuscarPorRe.FormattingEnabled = true;
            cbxBuscarPorRe.Location = new Point(377, 84);
            cbxBuscarPorRe.Margin = new Padding(3, 2, 3, 2);
            cbxBuscarPorRe.Name = "cbxBuscarPorRe";
            cbxBuscarPorRe.Size = new Size(155, 23);
            cbxBuscarPorRe.Sorted = true;
            cbxBuscarPorRe.TabIndex = 189;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(292, 86);
            label5.Name = "label5";
            label5.Size = new Size(82, 18);
            label5.TabIndex = 188;
            label5.Text = "Buscar por:";
            // 
            // txtBuscarRe
            // 
            txtBuscarRe.Location = new Point(96, 84);
            txtBuscarRe.Margin = new Padding(3, 2, 3, 2);
            txtBuscarRe.Name = "txtBuscarRe";
            txtBuscarRe.Size = new Size(159, 23);
            txtBuscarRe.TabIndex = 187;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(36, 86);
            label4.Name = "label4";
            label4.Size = new Size(57, 18);
            label4.TabIndex = 186;
            label4.Text = "Buscar:";
            // 
            // cbxOrdenRe
            // 
            cbxOrdenRe.FormattingEnabled = true;
            cbxOrdenRe.Location = new Point(1199, 85);
            cbxOrdenRe.Margin = new Padding(3, 2, 3, 2);
            cbxOrdenRe.Name = "cbxOrdenRe";
            cbxOrdenRe.Size = new Size(166, 23);
            cbxOrdenRe.Sorted = true;
            cbxOrdenRe.TabIndex = 185;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(1145, 87);
            label2.Name = "label2";
            label2.Size = new Size(51, 18);
            label2.TabIndex = 184;
            label2.Text = "Orden:";
            // 
            // cbxOrdenarPorRe
            // 
            cbxOrdenarPorRe.FormattingEnabled = true;
            cbxOrdenarPorRe.Location = new Point(930, 85);
            cbxOrdenarPorRe.Margin = new Padding(3, 2, 3, 2);
            cbxOrdenarPorRe.Name = "cbxOrdenarPorRe";
            cbxOrdenarPorRe.Size = new Size(166, 23);
            cbxOrdenarPorRe.Sorted = true;
            cbxOrdenarPorRe.TabIndex = 183;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(837, 87);
            label3.Name = "label3";
            label3.Size = new Size(89, 18);
            label3.TabIndex = 182;
            label3.Text = "Ordenar por:";
            // 
            // cbxVerRe
            // 
            cbxVerRe.FormattingEnabled = true;
            cbxVerRe.Location = new Point(656, 84);
            cbxVerRe.Margin = new Padding(3, 2, 3, 2);
            cbxVerRe.Name = "cbxVerRe";
            cbxVerRe.Size = new Size(155, 23);
            cbxVerRe.Sorted = true;
            cbxVerRe.TabIndex = 181;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(574, 86);
            label6.Name = "label6";
            label6.Size = new Size(78, 18);
            label6.TabIndex = 180;
            label6.Text = "Ver rentas:";
            // 
            // FormVerRenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1213, 591);
            Controls.Add(cbxBuscarPorRe);
            Controls.Add(label5);
            Controls.Add(txtBuscarRe);
            Controls.Add(label4);
            Controls.Add(cbxOrdenRe);
            Controls.Add(label2);
            Controls.Add(cbxOrdenarPorRe);
            Controls.Add(label3);
            Controls.Add(cbxVerRe);
            Controls.Add(label6);
            Controls.Add(panelBarra);
            Controls.Add(buttonInhabilitarRenta);
            Controls.Add(buttonEditarRenta);
            Controls.Add(dgvRe);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormVerRenta";
            Text = "ApiBee - Ver renta";
            ((System.ComponentModel.ISupportInitialize)dgvRe).EndInit();
            panelBarra.ResumeLayout(false);
            panelBarra.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvRe;
        private DataGridViewTextBoxColumn idapiario;
        private DataGridViewTextBoxColumn ColumnClienteA;
        private DataGridViewTextBoxColumn ColumnCultivo;
        private DataGridViewTextBoxColumn ColumnCobrado;
        private DataGridViewTextBoxColumn ColumnFactura;
        private DataGridViewTextBoxColumn ColumnMonto;
        private DataGridViewTextBoxColumn ColumnEntrada;
        private DataGridViewTextBoxColumn ColumnSalida;
        private Button buttonEditarRenta;
        private Button buttonInhabilitarRenta;
        private Panel panelBarra;
        private Button buttonRendo;
        private Button buttonUndo;
        private Label label1;
        private ComboBox cbxBuscarPorRe;
        private Label label5;
        private TextBox txtBuscarRe;
        private Label label4;
        private ComboBox cbxOrdenRe;
        private Label label2;
        private ComboBox cbxOrdenarPorRe;
        private Label label3;
        private ComboBox cbxVerRe;
        private Label label6;
    }
}