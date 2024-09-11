namespace ApiBee
{
    partial class FormApiarioEditar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormApiarioEditar));
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            buttonGuardarApiario = new Button();
            groupBoxGeneralApiarios = new GroupBox();
            dateTimePickerCreacionA = new DateTimePicker();
            labelCreacion = new Label();
            numericUpDownDecesos = new NumericUpDown();
            labelDecesos = new Label();
            numericUpDownCapacidadApiario = new NumericUpDown();
            labelNombre = new Label();
            labelUbicacion = new Label();
            textBoxNombreA = new TextBox();
            labelCapacidadA = new Label();
            textBoxUbicacionA = new TextBox();
            radioButtonNoRenta = new RadioButton();
            radioButtonSiRenta = new RadioButton();
            labelRentado = new Label();
            panelTitulo.SuspendLayout();
            groupBoxGeneralApiarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDecesos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCapacidadApiario).BeginInit();
            SuspendLayout();
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(135, 66, 58);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(581, 83);
            panelTitulo.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Fill;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(581, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "EDITAR APIARIO";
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
            buttonGuardarApiario.Location = new Point(441, 481);
            buttonGuardarApiario.Margin = new Padding(3, 4, 3, 4);
            buttonGuardarApiario.Name = "buttonGuardarApiario";
            buttonGuardarApiario.Size = new Size(128, 34);
            buttonGuardarApiario.TabIndex = 185;
            buttonGuardarApiario.Text = "Guardar";
            buttonGuardarApiario.TextAlign = ContentAlignment.MiddleRight;
            buttonGuardarApiario.UseVisualStyleBackColor = false;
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
            groupBoxGeneralApiarios.Location = new Point(27, 104);
            groupBoxGeneralApiarios.Name = "groupBoxGeneralApiarios";
            groupBoxGeneralApiarios.Size = new Size(527, 326);
            groupBoxGeneralApiarios.TabIndex = 184;
            groupBoxGeneralApiarios.TabStop = false;
            // 
            // dateTimePickerCreacionA
            // 
            dateTimePickerCreacionA.Enabled = false;
            dateTimePickerCreacionA.Location = new Point(180, 22);
            dateTimePickerCreacionA.Name = "dateTimePickerCreacionA";
            dateTimePickerCreacionA.Size = new Size(324, 32);
            dateTimePickerCreacionA.TabIndex = 106;
            // 
            // labelCreacion
            // 
            labelCreacion.AutoSize = true;
            labelCreacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCreacion.Location = new Point(18, 28);
            labelCreacion.Name = "labelCreacion";
            labelCreacion.Size = new Size(156, 22);
            labelCreacion.TabIndex = 66;
            labelCreacion.Text = "Fecha de creación:";
            // 
            // numericUpDownDecesos
            // 
            numericUpDownDecesos.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            numericUpDownDecesos.Location = new Point(180, 228);
            numericUpDownDecesos.Name = "numericUpDownDecesos";
            numericUpDownDecesos.Size = new Size(324, 32);
            numericUpDownDecesos.TabIndex = 178;
            // 
            // labelDecesos
            // 
            labelDecesos.AutoSize = true;
            labelDecesos.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelDecesos.Location = new Point(91, 230);
            labelDecesos.Name = "labelDecesos";
            labelDecesos.Size = new Size(83, 22);
            labelDecesos.TabIndex = 177;
            labelDecesos.Text = "Decesos:";
            // 
            // numericUpDownCapacidadApiario
            // 
            numericUpDownCapacidadApiario.Location = new Point(180, 177);
            numericUpDownCapacidadApiario.Name = "numericUpDownCapacidadApiario";
            numericUpDownCapacidadApiario.Size = new Size(324, 32);
            numericUpDownCapacidadApiario.TabIndex = 109;
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombre.Location = new Point(96, 76);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(78, 22);
            labelNombre.TabIndex = 107;
            labelNombre.Text = "Nombre:";
            // 
            // labelUbicacion
            // 
            labelUbicacion.AutoSize = true;
            labelUbicacion.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelUbicacion.Location = new Point(81, 129);
            labelUbicacion.Name = "labelUbicacion";
            labelUbicacion.Size = new Size(93, 22);
            labelUbicacion.TabIndex = 67;
            labelUbicacion.Text = "Ubicación:";
            // 
            // textBoxNombreA
            // 
            textBoxNombreA.Location = new Point(180, 72);
            textBoxNombreA.Margin = new Padding(3, 4, 3, 4);
            textBoxNombreA.Name = "textBoxNombreA";
            textBoxNombreA.Size = new Size(324, 32);
            textBoxNombreA.TabIndex = 108;
            // 
            // labelCapacidadA
            // 
            labelCapacidadA.AutoSize = true;
            labelCapacidadA.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCapacidadA.Location = new Point(77, 181);
            labelCapacidadA.Name = "labelCapacidadA";
            labelCapacidadA.Size = new Size(97, 22);
            labelCapacidadA.TabIndex = 68;
            labelCapacidadA.Text = "Capacidad:";
            // 
            // textBoxUbicacionA
            // 
            textBoxUbicacionA.Location = new Point(180, 124);
            textBoxUbicacionA.Margin = new Padding(3, 4, 3, 4);
            textBoxUbicacionA.Name = "textBoxUbicacionA";
            textBoxUbicacionA.Size = new Size(324, 32);
            textBoxUbicacionA.TabIndex = 69;
            // 
            // radioButtonNoRenta
            // 
            radioButtonNoRenta.AutoSize = true;
            radioButtonNoRenta.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            radioButtonNoRenta.Location = new Point(317, 278);
            radioButtonNoRenta.Name = "radioButtonNoRenta";
            radioButtonNoRenta.Size = new Size(49, 24);
            radioButtonNoRenta.TabIndex = 98;
            radioButtonNoRenta.TabStop = true;
            radioButtonNoRenta.Text = "No";
            radioButtonNoRenta.UseVisualStyleBackColor = true;
            // 
            // radioButtonSiRenta
            // 
            radioButtonSiRenta.AutoSize = true;
            radioButtonSiRenta.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            radioButtonSiRenta.Location = new Point(181, 278);
            radioButtonSiRenta.Name = "radioButtonSiRenta";
            radioButtonSiRenta.Size = new Size(43, 24);
            radioButtonSiRenta.TabIndex = 97;
            radioButtonSiRenta.TabStop = true;
            radioButtonSiRenta.Text = "Si";
            radioButtonSiRenta.UseVisualStyleBackColor = true;
            // 
            // labelRentado
            // 
            labelRentado.AutoSize = true;
            labelRentado.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelRentado.Location = new Point(94, 278);
            labelRentado.Name = "labelRentado";
            labelRentado.Size = new Size(80, 22);
            labelRentado.TabIndex = 96;
            labelRentado.Text = "Rentado:";
            // 
            // FormApiarioEditar
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(581, 545);
            Controls.Add(buttonGuardarApiario);
            Controls.Add(groupBoxGeneralApiarios);
            Controls.Add(panelTitulo);
            Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormApiarioEditar";
            Text = "ApiBee - Editar apiario";
            panelTitulo.ResumeLayout(false);
            groupBoxGeneralApiarios.ResumeLayout(false);
            groupBoxGeneralApiarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDecesos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCapacidadApiario).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTitulo;
        private Label labelRegistrarP;
        private Button buttonGuardarApiario;
        private GroupBox groupBoxGeneralApiarios;
        private DateTimePicker dateTimePickerCreacionA;
        private Label labelCreacion;
        private NumericUpDown numericUpDownDecesos;
        private Label labelDecesos;
        private NumericUpDown numericUpDownCapacidadApiario;
        private Label labelNombre;
        private Label labelUbicacion;
        private TextBox textBoxNombreA;
        private Label labelCapacidadA;
        private TextBox textBoxUbicacionA;
        private RadioButton radioButtonNoRenta;
        private RadioButton radioButtonSiRenta;
        private Label labelRentado;
    }
}