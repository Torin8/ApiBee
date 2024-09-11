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
            dataGridViewApiario = new DataGridView();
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
            comboBoxBuscarPorApiario = new ComboBox();
            label5 = new Label();
            textBoxBuscarApiario = new TextBox();
            label4 = new Label();
            comboBoxOrdenApiarios = new ComboBox();
            label2 = new Label();
            comboBoxOrdenarApiarios = new ComboBox();
            label3 = new Label();
            comboBoxVerApiarios = new ComboBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewApiario).BeginInit();
            panelBarra.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewApiario
            // 
            dataGridViewApiario.AllowUserToDeleteRows = false;
            dataGridViewApiario.AllowUserToResizeColumns = false;
            dataGridViewApiario.BackgroundColor = Color.FromArgb(247, 225, 202);
            dataGridViewApiario.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(135, 66, 58);
            dataGridViewCellStyle1.Font = new Font("Yu Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewApiario.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewApiario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewApiario.Columns.AddRange(new DataGridViewColumn[] { idapiario, ColumnClienteA, ColumnCultivo, ColumnCobrado, ColumnFactura, ColumnMonto, ColumnEntrada, ColumnSalida });
            dataGridViewApiario.EnableHeadersVisualStyles = false;
            dataGridViewApiario.GridColor = Color.FromArgb(220, 173, 141);
            dataGridViewApiario.Location = new Point(32, 183);
            dataGridViewApiario.Margin = new Padding(3, 4, 3, 4);
            dataGridViewApiario.Name = "dataGridViewApiario";
            dataGridViewApiario.ReadOnly = true;
            dataGridViewApiario.RowHeadersVisible = false;
            dataGridViewApiario.RowHeadersWidth = 51;
            dataGridViewApiario.RowTemplate.Height = 25;
            dataGridViewApiario.Size = new Size(1527, 692);
            dataGridViewApiario.TabIndex = 15;
            // 
            // idapiario
            // 
            idapiario.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            idapiario.HeaderText = "ID";
            idapiario.MinimumWidth = 6;
            idapiario.Name = "idapiario";
            idapiario.ReadOnly = true;
            idapiario.Width = 55;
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
            buttonEditarRenta.Location = new Point(1392, 924);
            buttonEditarRenta.Margin = new Padding(3, 4, 3, 4);
            buttonEditarRenta.Name = "buttonEditarRenta";
            buttonEditarRenta.Size = new Size(118, 45);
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
            buttonInhabilitarRenta.Location = new Point(1235, 924);
            buttonInhabilitarRenta.Margin = new Padding(3, 4, 3, 4);
            buttonInhabilitarRenta.Name = "buttonInhabilitarRenta";
            buttonInhabilitarRenta.Size = new Size(150, 45);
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
            panelBarra.Margin = new Padding(3, 4, 3, 4);
            panelBarra.Name = "panelBarra";
            panelBarra.Size = new Size(1607, 76);
            panelBarra.TabIndex = 179;
            // 
            // buttonRendo
            // 
            buttonRendo.FlatAppearance.BorderSize = 0;
            buttonRendo.FlatStyle = FlatStyle.Flat;
            buttonRendo.Image = (Image)resources.GetObject("buttonRendo.Image");
            buttonRendo.Location = new Point(87, 17);
            buttonRendo.Name = "buttonRendo";
            buttonRendo.Size = new Size(65, 51);
            buttonRendo.TabIndex = 4;
            buttonRendo.UseVisualStyleBackColor = true;
            // 
            // buttonUndo
            // 
            buttonUndo.FlatAppearance.BorderSize = 0;
            buttonUndo.FlatStyle = FlatStyle.Flat;
            buttonUndo.Image = (Image)resources.GetObject("buttonUndo.Image");
            buttonUndo.Location = new Point(16, 17);
            buttonUndo.Name = "buttonUndo";
            buttonUndo.Size = new Size(65, 51);
            buttonUndo.TabIndex = 3;
            buttonUndo.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tempus Sans ITC", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(248, 241, 241);
            label1.Location = new Point(190, 17);
            label1.Name = "label1";
            label1.Size = new Size(113, 45);
            label1.TabIndex = 2;
            label1.Text = "Título";
            // 
            // comboBoxBuscarPorApiario
            // 
            comboBoxBuscarPorApiario.FormattingEnabled = true;
            comboBoxBuscarPorApiario.Location = new Point(431, 112);
            comboBoxBuscarPorApiario.Name = "comboBoxBuscarPorApiario";
            comboBoxBuscarPorApiario.Size = new Size(177, 28);
            comboBoxBuscarPorApiario.Sorted = true;
            comboBoxBuscarPorApiario.TabIndex = 189;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(321, 114);
            label5.Name = "label5";
            label5.Size = new Size(101, 22);
            label5.TabIndex = 188;
            label5.Text = "Buscar por:";
            // 
            // textBoxBuscarApiario
            // 
            textBoxBuscarApiario.Location = new Point(110, 112);
            textBoxBuscarApiario.Name = "textBoxBuscarApiario";
            textBoxBuscarApiario.Size = new Size(181, 27);
            textBoxBuscarApiario.TabIndex = 187;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(34, 114);
            label4.Name = "label4";
            label4.Size = new Size(70, 22);
            label4.TabIndex = 186;
            label4.Text = "Buscar:";
            // 
            // comboBoxOrdenApiarios
            // 
            comboBoxOrdenApiarios.FormattingEnabled = true;
            comboBoxOrdenApiarios.Location = new Point(1370, 114);
            comboBoxOrdenApiarios.Name = "comboBoxOrdenApiarios";
            comboBoxOrdenApiarios.Size = new Size(189, 28);
            comboBoxOrdenApiarios.Sorted = true;
            comboBoxOrdenApiarios.TabIndex = 185;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(1295, 117);
            label2.Name = "label2";
            label2.Size = new Size(62, 22);
            label2.TabIndex = 184;
            label2.Text = "Orden:";
            // 
            // comboBoxOrdenarApiarios
            // 
            comboBoxOrdenarApiarios.FormattingEnabled = true;
            comboBoxOrdenarApiarios.Location = new Point(1063, 113);
            comboBoxOrdenarApiarios.Name = "comboBoxOrdenarApiarios";
            comboBoxOrdenarApiarios.Size = new Size(189, 28);
            comboBoxOrdenarApiarios.Sorted = true;
            comboBoxOrdenarApiarios.TabIndex = 183;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(954, 116);
            label3.Name = "label3";
            label3.Size = new Size(108, 22);
            label3.TabIndex = 182;
            label3.Text = "Ordenar por:";
            // 
            // comboBoxVerApiarios
            // 
            comboBoxVerApiarios.FormattingEnabled = true;
            comboBoxVerApiarios.Location = new Point(750, 112);
            comboBoxVerApiarios.Name = "comboBoxVerApiarios";
            comboBoxVerApiarios.Size = new Size(177, 28);
            comboBoxVerApiarios.Sorted = true;
            comboBoxVerApiarios.TabIndex = 181;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(649, 115);
            label6.Name = "label6";
            label6.Size = new Size(94, 22);
            label6.TabIndex = 180;
            label6.Text = "Ver rentas:";
            // 
            // FormVerRenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(1607, 1033);
            Controls.Add(comboBoxBuscarPorApiario);
            Controls.Add(label5);
            Controls.Add(textBoxBuscarApiario);
            Controls.Add(label4);
            Controls.Add(comboBoxOrdenApiarios);
            Controls.Add(label2);
            Controls.Add(comboBoxOrdenarApiarios);
            Controls.Add(label3);
            Controls.Add(comboBoxVerApiarios);
            Controls.Add(label6);
            Controls.Add(panelBarra);
            Controls.Add(buttonInhabilitarRenta);
            Controls.Add(buttonEditarRenta);
            Controls.Add(dataGridViewApiario);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormVerRenta";
            Text = "ApiBee - Ver renta";
            ((System.ComponentModel.ISupportInitialize)dataGridViewApiario).EndInit();
            panelBarra.ResumeLayout(false);
            panelBarra.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dataGridViewApiario;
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
        private ComboBox comboBoxBuscarPorApiario;
        private Label label5;
        private TextBox textBoxBuscarApiario;
        private Label label4;
        private ComboBox comboBoxOrdenApiarios;
        private Label label2;
        private ComboBox comboBoxOrdenarApiarios;
        private Label label3;
        private ComboBox comboBoxVerApiarios;
        private Label label6;
    }
}