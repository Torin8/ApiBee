namespace ApiBee
{
    partial class FormRentaEditar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRentaEditar));
            panel1 = new Panel();
            labelRegistrarP = new Label();
            buttonGuardarRenta = new Button();
            groupBoxFechasRenta = new GroupBox();
            dateTimePickerSalida = new DateTimePicker();
            label12 = new Label();
            label11 = new Label();
            dateTimePickerEntrada = new DateTimePicker();
            groupBoxGeneralRenta = new GroupBox();
            numericUpDownMontoRenta = new NumericUpDown();
            labelCliente = new Label();
            labelLugar = new Label();
            comboBoxClienteR = new ComboBox();
            textBoxLugarR = new TextBox();
            textBoxCultivoR = new TextBox();
            labelCultivo = new Label();
            labelMonto = new Label();
            checkBoxCobradoRenta = new CheckBox();
            checkBoxFacturaRenta = new CheckBox();
            panel1.SuspendLayout();
            groupBoxFechasRenta.SuspendLayout();
            groupBoxGeneralRenta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMontoRenta).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarP);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(473, 62);
            panel1.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(473, 62);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "EDITAR RENTA";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonGuardarRenta
            // 
            buttonGuardarRenta.BackColor = Color.FromArgb(175, 73, 73);
            buttonGuardarRenta.FlatAppearance.BorderSize = 0;
            buttonGuardarRenta.FlatStyle = FlatStyle.Flat;
            buttonGuardarRenta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonGuardarRenta.ForeColor = SystemColors.ControlLightLight;
            buttonGuardarRenta.Image = (Image)resources.GetObject("buttonGuardarRenta.Image");
            buttonGuardarRenta.ImageAlign = ContentAlignment.MiddleLeft;
            buttonGuardarRenta.Location = new Point(330, 454);
            buttonGuardarRenta.Name = "buttonGuardarRenta";
            buttonGuardarRenta.Size = new Size(115, 37);
            buttonGuardarRenta.TabIndex = 186;
            buttonGuardarRenta.Text = "Guardar";
            buttonGuardarRenta.TextAlign = ContentAlignment.MiddleRight;
            buttonGuardarRenta.UseVisualStyleBackColor = false;
            // 
            // groupBoxFechasRenta
            // 
            groupBoxFechasRenta.Controls.Add(dateTimePickerSalida);
            groupBoxFechasRenta.Controls.Add(label12);
            groupBoxFechasRenta.Controls.Add(label11);
            groupBoxFechasRenta.Controls.Add(dateTimePickerEntrada);
            groupBoxFechasRenta.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxFechasRenta.Location = new Point(38, 335);
            groupBoxFechasRenta.Margin = new Padding(3, 2, 3, 2);
            groupBoxFechasRenta.Name = "groupBoxFechasRenta";
            groupBoxFechasRenta.Padding = new Padding(3, 2, 3, 2);
            groupBoxFechasRenta.Size = new Size(407, 94);
            groupBoxFechasRenta.TabIndex = 185;
            groupBoxFechasRenta.TabStop = false;
            groupBoxFechasRenta.Text = "Fechas";
            // 
            // dateTimePickerSalida
            // 
            dateTimePickerSalida.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dateTimePickerSalida.Location = new Point(128, 56);
            dateTimePickerSalida.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerSalida.Name = "dateTimePickerSalida";
            dateTimePickerSalida.Size = new Size(262, 27);
            dateTimePickerSalida.TabIndex = 115;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label12.Location = new Point(48, 26);
            label12.Name = "label12";
            label12.Size = new Size(63, 18);
            label12.TabIndex = 112;
            label12.Text = "Entrada:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(60, 60);
            label11.Name = "label11";
            label11.Size = new Size(53, 18);
            label11.TabIndex = 113;
            label11.Text = "Salida:";
            // 
            // dateTimePickerEntrada
            // 
            dateTimePickerEntrada.Enabled = false;
            dateTimePickerEntrada.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dateTimePickerEntrada.Location = new Point(128, 22);
            dateTimePickerEntrada.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerEntrada.Name = "dateTimePickerEntrada";
            dateTimePickerEntrada.Size = new Size(262, 27);
            dateTimePickerEntrada.TabIndex = 114;
            // 
            // groupBoxGeneralRenta
            // 
            groupBoxGeneralRenta.Controls.Add(checkBoxFacturaRenta);
            groupBoxGeneralRenta.Controls.Add(checkBoxCobradoRenta);
            groupBoxGeneralRenta.Controls.Add(numericUpDownMontoRenta);
            groupBoxGeneralRenta.Controls.Add(labelCliente);
            groupBoxGeneralRenta.Controls.Add(labelLugar);
            groupBoxGeneralRenta.Controls.Add(comboBoxClienteR);
            groupBoxGeneralRenta.Controls.Add(textBoxLugarR);
            groupBoxGeneralRenta.Controls.Add(textBoxCultivoR);
            groupBoxGeneralRenta.Controls.Add(labelCultivo);
            groupBoxGeneralRenta.Controls.Add(labelMonto);
            groupBoxGeneralRenta.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxGeneralRenta.Location = new Point(38, 74);
            groupBoxGeneralRenta.Margin = new Padding(3, 2, 3, 2);
            groupBoxGeneralRenta.Name = "groupBoxGeneralRenta";
            groupBoxGeneralRenta.Padding = new Padding(3, 2, 3, 2);
            groupBoxGeneralRenta.Size = new Size(407, 241);
            groupBoxGeneralRenta.TabIndex = 184;
            groupBoxGeneralRenta.TabStop = false;
            groupBoxGeneralRenta.Text = "Información general";
            // 
            // numericUpDownMontoRenta
            // 
            numericUpDownMontoRenta.Location = new Point(147, 150);
            numericUpDownMontoRenta.Margin = new Padding(3, 2, 3, 2);
            numericUpDownMontoRenta.Name = "numericUpDownMontoRenta";
            numericUpDownMontoRenta.Size = new Size(242, 29);
            numericUpDownMontoRenta.TabIndex = 113;
            // 
            // labelCliente
            // 
            labelCliente.AutoSize = true;
            labelCliente.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCliente.Location = new Point(82, 27);
            labelCliente.Name = "labelCliente";
            labelCliente.Size = new Size(59, 18);
            labelCliente.TabIndex = 81;
            labelCliente.Text = "Cliente:";
            // 
            // labelLugar
            // 
            labelLugar.AutoSize = true;
            labelLugar.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelLugar.Location = new Point(91, 69);
            labelLugar.Name = "labelLugar";
            labelLugar.Size = new Size(49, 18);
            labelLugar.TabIndex = 82;
            labelLugar.Text = "Lugar:";
            // 
            // comboBoxClienteR
            // 
            comboBoxClienteR.Enabled = false;
            comboBoxClienteR.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            comboBoxClienteR.FormattingEnabled = true;
            comboBoxClienteR.Location = new Point(147, 23);
            comboBoxClienteR.Margin = new Padding(3, 2, 3, 2);
            comboBoxClienteR.Name = "comboBoxClienteR";
            comboBoxClienteR.Size = new Size(242, 24);
            comboBoxClienteR.TabIndex = 112;
            // 
            // textBoxLugarR
            // 
            textBoxLugarR.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            textBoxLugarR.Location = new Point(147, 66);
            textBoxLugarR.Name = "textBoxLugarR";
            textBoxLugarR.Size = new Size(243, 27);
            textBoxLugarR.TabIndex = 85;
            // 
            // textBoxCultivoR
            // 
            textBoxCultivoR.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            textBoxCultivoR.Location = new Point(147, 105);
            textBoxCultivoR.Name = "textBoxCultivoR";
            textBoxCultivoR.Size = new Size(242, 27);
            textBoxCultivoR.TabIndex = 94;
            // 
            // labelCultivo
            // 
            labelCultivo.AutoSize = true;
            labelCultivo.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCultivo.Location = new Point(82, 108);
            labelCultivo.Name = "labelCultivo";
            labelCultivo.Size = new Size(58, 18);
            labelCultivo.TabIndex = 88;
            labelCultivo.Text = "Cultivo:";
            // 
            // labelMonto
            // 
            labelMonto.AutoSize = true;
            labelMonto.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelMonto.Location = new Point(16, 152);
            labelMonto.Name = "labelMonto";
            labelMonto.Size = new Size(119, 18);
            labelMonto.TabIndex = 90;
            labelMonto.Text = "Monto adquirido:";
            // 
            // checkBoxCobradoRenta
            // 
            checkBoxCobradoRenta.AutoSize = true;
            checkBoxCobradoRenta.Location = new Point(147, 202);
            checkBoxCobradoRenta.Name = "checkBoxCobradoRenta";
            checkBoxCobradoRenta.Size = new Size(95, 22);
            checkBoxCobradoRenta.TabIndex = 115;
            checkBoxCobradoRenta.Text = "COBRADO";
            checkBoxCobradoRenta.UseVisualStyleBackColor = true;
            // 
            // checkBoxFacturaRenta
            // 
            checkBoxFacturaRenta.AutoSize = true;
            checkBoxFacturaRenta.Enabled = false;
            checkBoxFacturaRenta.Location = new Point(299, 202);
            checkBoxFacturaRenta.Name = "checkBoxFacturaRenta";
            checkBoxFacturaRenta.Size = new Size(91, 22);
            checkBoxFacturaRenta.TabIndex = 116;
            checkBoxFacturaRenta.Text = "FACTURA";
            checkBoxFacturaRenta.UseVisualStyleBackColor = true;
            // 
            // FormRentaEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(473, 509);
            Controls.Add(buttonGuardarRenta);
            Controls.Add(groupBoxFechasRenta);
            Controls.Add(groupBoxGeneralRenta);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FormRentaEditar";
            Text = "ApiBee - Editar renta";
            Load += FormRentaEditar_Load;
            panel1.ResumeLayout(false);
            groupBoxFechasRenta.ResumeLayout(false);
            groupBoxFechasRenta.PerformLayout();
            groupBoxGeneralRenta.ResumeLayout(false);
            groupBoxGeneralRenta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMontoRenta).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label labelRegistrarP;
        private Button buttonGuardarRenta;
        private GroupBox groupBoxFechasRenta;
        private DateTimePicker dateTimePickerSalida;
        private Label label12;
        private Label label11;
        private DateTimePicker dateTimePickerEntrada;
        private GroupBox groupBoxGeneralRenta;
        private NumericUpDown numericUpDownMontoRenta;
        private Label labelCliente;
        private Label labelLugar;
        private ComboBox comboBoxClienteR;
        private TextBox textBoxLugarR;
        private TextBox textBoxCultivoR;
        private Label labelCultivo;
        private Label labelMonto;
        private CheckBox checkBoxFacturaRenta;
        private CheckBox checkBoxCobradoRenta;
    }
}