namespace ApiBee
{
    partial class FormApiario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormApiario));
            textBoxUbicacionA = new TextBox();
            labelCapacidadA = new Label();
            labelUbicacion = new Label();
            labelCreacion = new Label();
            radioButtonNoRenta = new RadioButton();
            radioButtonSiRenta = new RadioButton();
            labelRentado = new Label();
            dateTimePickerCreacionA = new DateTimePicker();
            textBoxNombreA = new TextBox();
            labelNombre = new Label();
            groupBoxGeneralApiarios = new GroupBox();
            numericUpDownDecesos = new NumericUpDown();
            labelDecesos = new Label();
            numericUpDownCapacidadApiario = new NumericUpDown();
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            buttonGuardarApiario = new Button();
            groupBoxGeneralApiarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDecesos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCapacidadApiario).BeginInit();
            panelTitulo.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxUbicacionA
            // 
            textBoxUbicacionA.Location = new Point(158, 93);
            textBoxUbicacionA.Name = "textBoxUbicacionA";
            textBoxUbicacionA.Size = new Size(272, 27);
            textBoxUbicacionA.TabIndex = 69;
            // 
            // labelCapacidadA
            // 
            labelCapacidadA.AutoSize = true;
            labelCapacidadA.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCapacidadA.Location = new Point(67, 136);
            labelCapacidadA.Name = "labelCapacidadA";
            labelCapacidadA.Size = new Size(81, 18);
            labelCapacidadA.TabIndex = 68;
            labelCapacidadA.Text = "Capacidad:";
            // 
            // labelUbicacion
            // 
            labelUbicacion.AutoSize = true;
            labelUbicacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelUbicacion.Location = new Point(71, 97);
            labelUbicacion.Name = "labelUbicacion";
            labelUbicacion.Size = new Size(76, 18);
            labelUbicacion.TabIndex = 67;
            labelUbicacion.Text = "Ubicación:";
            // 
            // labelCreacion
            // 
            labelCreacion.AutoSize = true;
            labelCreacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCreacion.Location = new Point(16, 21);
            labelCreacion.Name = "labelCreacion";
            labelCreacion.Size = new Size(130, 18);
            labelCreacion.TabIndex = 66;
            labelCreacion.Text = "Fecha de creación:";
            // 
            // radioButtonNoRenta
            // 
            radioButtonNoRenta.AutoSize = true;
            radioButtonNoRenta.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            radioButtonNoRenta.Location = new Point(277, 208);
            radioButtonNoRenta.Margin = new Padding(3, 2, 3, 2);
            radioButtonNoRenta.Name = "radioButtonNoRenta";
            radioButtonNoRenta.Size = new Size(41, 20);
            radioButtonNoRenta.TabIndex = 98;
            radioButtonNoRenta.TabStop = true;
            radioButtonNoRenta.Text = "No";
            radioButtonNoRenta.UseVisualStyleBackColor = true;
            // 
            // radioButtonSiRenta
            // 
            radioButtonSiRenta.AutoSize = true;
            radioButtonSiRenta.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            radioButtonSiRenta.Location = new Point(158, 208);
            radioButtonSiRenta.Margin = new Padding(3, 2, 3, 2);
            radioButtonSiRenta.Name = "radioButtonSiRenta";
            radioButtonSiRenta.Size = new Size(36, 20);
            radioButtonSiRenta.TabIndex = 97;
            radioButtonSiRenta.TabStop = true;
            radioButtonSiRenta.Text = "Si";
            radioButtonSiRenta.UseVisualStyleBackColor = true;
            radioButtonSiRenta.Click += radioButton2_CheckedChanged;
            // 
            // labelRentado
            // 
            labelRentado.AutoSize = true;
            labelRentado.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelRentado.Location = new Point(82, 208);
            labelRentado.Name = "labelRentado";
            labelRentado.Size = new Size(66, 18);
            labelRentado.TabIndex = 96;
            labelRentado.Text = "Rentado:";
            // 
            // dateTimePickerCreacionA
            // 
            dateTimePickerCreacionA.Location = new Point(158, 16);
            dateTimePickerCreacionA.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerCreacionA.Name = "dateTimePickerCreacionA";
            dateTimePickerCreacionA.Size = new Size(272, 27);
            dateTimePickerCreacionA.TabIndex = 106;
            // 
            // textBoxNombreA
            // 
            textBoxNombreA.Location = new Point(158, 54);
            textBoxNombreA.Name = "textBoxNombreA";
            textBoxNombreA.Size = new Size(272, 27);
            textBoxNombreA.TabIndex = 108;
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombre.Location = new Point(84, 57);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(63, 18);
            labelNombre.TabIndex = 107;
            labelNombre.Text = "Nombre:";
            // 
            // groupBoxGeneralApiarios
            // 
            groupBoxGeneralApiarios.Controls.Add(dateTimePickerCreacionA);
            groupBoxGeneralApiarios.Controls.Add(labelCreacion);
            groupBoxGeneralApiarios.Controls.Add(numericUpDownDecesos);
            groupBoxGeneralApiarios.Controls.Add(labelDecesos);
            groupBoxGeneralApiarios.Controls.Add(numericUpDownCapacidadApiario);
            groupBoxGeneralApiarios.Controls.Add(labelNombre);
            groupBoxGeneralApiarios.Controls.Add(labelUbicacion);
            groupBoxGeneralApiarios.Controls.Add(textBoxNombreA);
            groupBoxGeneralApiarios.Controls.Add(labelCapacidadA);
            groupBoxGeneralApiarios.Controls.Add(textBoxUbicacionA);
            groupBoxGeneralApiarios.Controls.Add(radioButtonNoRenta);
            groupBoxGeneralApiarios.Controls.Add(radioButtonSiRenta);
            groupBoxGeneralApiarios.Controls.Add(labelRentado);
            groupBoxGeneralApiarios.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            groupBoxGeneralApiarios.Location = new Point(24, 78);
            groupBoxGeneralApiarios.Margin = new Padding(3, 2, 3, 2);
            groupBoxGeneralApiarios.Name = "groupBoxGeneralApiarios";
            groupBoxGeneralApiarios.Padding = new Padding(3, 2, 3, 2);
            groupBoxGeneralApiarios.Size = new Size(441, 244);
            groupBoxGeneralApiarios.TabIndex = 115;
            groupBoxGeneralApiarios.TabStop = false;
            // 
            // numericUpDownDecesos
            // 
            numericUpDownDecesos.Enabled = false;
            numericUpDownDecesos.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            numericUpDownDecesos.Location = new Point(158, 171);
            numericUpDownDecesos.Margin = new Padding(3, 2, 3, 2);
            numericUpDownDecesos.Name = "numericUpDownDecesos";
            numericUpDownDecesos.Size = new Size(271, 27);
            numericUpDownDecesos.TabIndex = 178;
            // 
            // labelDecesos
            // 
            labelDecesos.AutoSize = true;
            labelDecesos.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelDecesos.Location = new Point(80, 172);
            labelDecesos.Name = "labelDecesos";
            labelDecesos.Size = new Size(67, 18);
            labelDecesos.TabIndex = 177;
            labelDecesos.Text = "Decesos:";
            // 
            // numericUpDownCapacidadApiario
            // 
            numericUpDownCapacidadApiario.Location = new Point(158, 133);
            numericUpDownCapacidadApiario.Margin = new Padding(3, 2, 3, 2);
            numericUpDownCapacidadApiario.Name = "numericUpDownCapacidadApiario";
            numericUpDownCapacidadApiario.Size = new Size(271, 27);
            numericUpDownCapacidadApiario.TabIndex = 109;
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(135, 66, 58);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Margin = new Padding(3, 2, 3, 2);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(487, 62);
            panelTitulo.TabIndex = 175;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(487, 62);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "AGREGAR APIARIO";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonGuardarApiario
            // 
            buttonGuardarApiario.BackColor = Color.FromArgb(175, 73, 73);
            buttonGuardarApiario.FlatAppearance.BorderSize = 0;
            buttonGuardarApiario.FlatStyle = FlatStyle.Flat;
            buttonGuardarApiario.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonGuardarApiario.ForeColor = SystemColors.ControlLightLight;
            buttonGuardarApiario.Image = (Image)resources.GetObject("buttonGuardarApiario.Image");
            buttonGuardarApiario.ImageAlign = ContentAlignment.MiddleLeft;
            buttonGuardarApiario.Location = new Point(350, 344);
            buttonGuardarApiario.Name = "buttonGuardarApiario";
            buttonGuardarApiario.Size = new Size(115, 31);
            buttonGuardarApiario.TabIndex = 183;
            buttonGuardarApiario.Text = "Guardar";
            buttonGuardarApiario.TextAlign = ContentAlignment.MiddleRight;
            buttonGuardarApiario.UseVisualStyleBackColor = false;
            buttonGuardarApiario.Click += buttonGuardarApiario_Click;
            // 
            // FormApiario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(487, 398);
            Controls.Add(buttonGuardarApiario);
            Controls.Add(panelTitulo);
            Controls.Add(groupBoxGeneralApiarios);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FormApiario";
            Text = "ApiBee - Agregar apiario";
            groupBoxGeneralApiarios.ResumeLayout(false);
            groupBoxGeneralApiarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDecesos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCapacidadApiario).EndInit();
            panelTitulo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TextBox textBoxUbicacionA;
        private Label labelCapacidadA;
        private Label labelUbicacion;
        private Label labelCreacion;
        private Label label1;
        private RadioButton radioButtonNoRenta;
        private RadioButton radioButtonSiRenta;
        private Label labelRentado;
        private DateTimePicker dateTimePickerCreacionA;
        private TextBox textBoxNombreA;
        private Label labelNombre;
        private GroupBox groupBoxGeneralApiarios;
        private Panel panelTitulo;
        private Label labelRegistrarP;
        private NumericUpDown numericUpDownCapacidadApiario;
        private NumericUpDown numericUpDownDecesos;
        private Label labelDecesos;
        private Button buttonGuardarApiario;
    }
}