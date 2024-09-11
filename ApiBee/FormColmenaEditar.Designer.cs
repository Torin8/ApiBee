namespace ApiBee
{
    partial class FormColmenaEditar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormColmenaEditar));
            panel1 = new Panel();
            labelRegistrarP = new Label();
            buttonGuardarColmena = new Button();
            groupBox3 = new GroupBox();
            labelAlza = new Label();
            radioButtonSiA = new RadioButton();
            radioButtonNoA = new RadioButton();
            groupBox2 = new GroupBox();
            radioButtonSiR = new RadioButton();
            labelReina = new Label();
            radioButtonNoR = new RadioButton();
            groupBox1 = new GroupBox();
            comboBoxEstado = new ComboBox();
            labelEstado = new Label();
            comboBoxOrigen = new ComboBox();
            label1 = new Label();
            numericUpDownBastidoresColmena = new NumericUpDown();
            labelCreacionC = new Label();
            labelApiario = new Label();
            dateTimePickerCreacionC = new DateTimePicker();
            labelCapacidadC = new Label();
            comboBoxApiarioC = new ComboBox();
            panel1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownBastidoresColmena).BeginInit();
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
            panel1.Size = new Size(559, 62);
            panel1.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(559, 62);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "EDITAR COLMENA";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonGuardarColmena
            // 
            buttonGuardarColmena.BackColor = Color.FromArgb(175, 73, 73);
            buttonGuardarColmena.FlatAppearance.BorderSize = 0;
            buttonGuardarColmena.FlatStyle = FlatStyle.Flat;
            buttonGuardarColmena.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            buttonGuardarColmena.ForeColor = SystemColors.ControlLightLight;
            buttonGuardarColmena.Image = (Image)resources.GetObject("buttonGuardarColmena.Image");
            buttonGuardarColmena.ImageAlign = ContentAlignment.MiddleLeft;
            buttonGuardarColmena.Location = new Point(414, 334);
            buttonGuardarColmena.Name = "buttonGuardarColmena";
            buttonGuardarColmena.Size = new Size(115, 34);
            buttonGuardarColmena.TabIndex = 186;
            buttonGuardarColmena.Text = "Guardar";
            buttonGuardarColmena.TextAlign = ContentAlignment.MiddleRight;
            buttonGuardarColmena.UseVisualStyleBackColor = false;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(labelAlza);
            groupBox3.Controls.Add(radioButtonSiA);
            groupBox3.Controls.Add(radioButtonNoA);
            groupBox3.Location = new Point(290, 256);
            groupBox3.Margin = new Padding(3, 2, 3, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 2, 3, 2);
            groupBox3.Size = new Size(239, 52);
            groupBox3.TabIndex = 185;
            groupBox3.TabStop = false;
            // 
            // labelAlza
            // 
            labelAlza.AutoSize = true;
            labelAlza.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelAlza.Location = new Point(11, 20);
            labelAlza.Name = "labelAlza";
            labelAlza.Size = new Size(39, 18);
            labelAlza.TabIndex = 89;
            labelAlza.Text = "Alza:";
            // 
            // radioButtonSiA
            // 
            radioButtonSiA.AutoSize = true;
            radioButtonSiA.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            radioButtonSiA.Location = new Point(69, 20);
            radioButtonSiA.Margin = new Padding(3, 2, 3, 2);
            radioButtonSiA.Name = "radioButtonSiA";
            radioButtonSiA.Size = new Size(36, 20);
            radioButtonSiA.TabIndex = 96;
            radioButtonSiA.TabStop = true;
            radioButtonSiA.Text = "Si";
            radioButtonSiA.UseVisualStyleBackColor = true;
            // 
            // radioButtonNoA
            // 
            radioButtonNoA.AutoSize = true;
            radioButtonNoA.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            radioButtonNoA.Location = new Point(162, 20);
            radioButtonNoA.Margin = new Padding(3, 2, 3, 2);
            radioButtonNoA.Name = "radioButtonNoA";
            radioButtonNoA.Size = new Size(41, 20);
            radioButtonNoA.TabIndex = 97;
            radioButtonNoA.TabStop = true;
            radioButtonNoA.Text = "No";
            radioButtonNoA.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radioButtonSiR);
            groupBox2.Controls.Add(labelReina);
            groupBox2.Controls.Add(radioButtonNoR);
            groupBox2.Location = new Point(25, 256);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(260, 52);
            groupBox2.TabIndex = 184;
            groupBox2.TabStop = false;
            // 
            // radioButtonSiR
            // 
            radioButtonSiR.AutoSize = true;
            radioButtonSiR.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            radioButtonSiR.Location = new Point(114, 20);
            radioButtonSiR.Margin = new Padding(3, 2, 3, 2);
            radioButtonSiR.Name = "radioButtonSiR";
            radioButtonSiR.Size = new Size(36, 20);
            radioButtonSiR.TabIndex = 94;
            radioButtonSiR.TabStop = true;
            radioButtonSiR.Text = "Si";
            radioButtonSiR.UseVisualStyleBackColor = true;
            // 
            // labelReina
            // 
            labelReina.AccessibleDescription = "";
            labelReina.AutoSize = true;
            labelReina.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelReina.Location = new Point(5, 20);
            labelReina.Name = "labelReina";
            labelReina.Size = new Size(90, 18);
            labelReina.TabIndex = 87;
            labelReina.Text = "Abeja Reina:";
            // 
            // radioButtonNoR
            // 
            radioButtonNoR.AutoSize = true;
            radioButtonNoR.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            radioButtonNoR.Location = new Point(206, 20);
            radioButtonNoR.Margin = new Padding(3, 2, 3, 2);
            radioButtonNoR.Name = "radioButtonNoR";
            radioButtonNoR.Size = new Size(41, 20);
            radioButtonNoR.TabIndex = 95;
            radioButtonNoR.TabStop = true;
            radioButtonNoR.Text = "No";
            radioButtonNoR.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(comboBoxEstado);
            groupBox1.Controls.Add(labelEstado);
            groupBox1.Controls.Add(comboBoxOrigen);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(numericUpDownBastidoresColmena);
            groupBox1.Controls.Add(labelCreacionC);
            groupBox1.Controls.Add(labelApiario);
            groupBox1.Controls.Add(dateTimePickerCreacionC);
            groupBox1.Controls.Add(labelCapacidadC);
            groupBox1.Controls.Add(comboBoxApiarioC);
            groupBox1.Location = new Point(25, 67);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(504, 183);
            groupBox1.TabIndex = 183;
            groupBox1.TabStop = false;
            // 
            // comboBoxEstado
            // 
            comboBoxEstado.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            comboBoxEstado.FormattingEnabled = true;
            comboBoxEstado.Location = new Point(150, 120);
            comboBoxEstado.Margin = new Padding(3, 2, 3, 2);
            comboBoxEstado.Name = "comboBoxEstado";
            comboBoxEstado.Size = new Size(326, 24);
            comboBoxEstado.TabIndex = 181;
            // 
            // labelEstado
            // 
            labelEstado.AutoSize = true;
            labelEstado.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelEstado.Location = new Point(85, 122);
            labelEstado.Name = "labelEstado";
            labelEstado.Size = new Size(57, 18);
            labelEstado.TabIndex = 180;
            labelEstado.Text = "Estado:";
            // 
            // comboBoxOrigen
            // 
            comboBoxOrigen.Enabled = false;
            comboBoxOrigen.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            comboBoxOrigen.FormattingEnabled = true;
            comboBoxOrigen.Location = new Point(150, 89);
            comboBoxOrigen.Margin = new Padding(3, 2, 3, 2);
            comboBoxOrigen.Name = "comboBoxOrigen";
            comboBoxOrigen.Size = new Size(326, 24);
            comboBoxOrigen.TabIndex = 107;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(85, 92);
            label1.Name = "label1";
            label1.Size = new Size(59, 18);
            label1.TabIndex = 106;
            label1.Text = "Origen: ";
            // 
            // numericUpDownBastidoresColmena
            // 
            numericUpDownBastidoresColmena.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            numericUpDownBastidoresColmena.Location = new Point(150, 150);
            numericUpDownBastidoresColmena.Margin = new Padding(3, 2, 3, 2);
            numericUpDownBastidoresColmena.Name = "numericUpDownBastidoresColmena";
            numericUpDownBastidoresColmena.Size = new Size(326, 27);
            numericUpDownBastidoresColmena.TabIndex = 105;
            // 
            // labelCreacionC
            // 
            labelCreacionC.AutoSize = true;
            labelCreacionC.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCreacionC.Location = new Point(10, 26);
            labelCreacionC.Name = "labelCreacionC";
            labelCreacionC.Size = new Size(130, 18);
            labelCreacionC.TabIndex = 78;
            labelCreacionC.Text = "Fecha de creación:";
            // 
            // labelApiario
            // 
            labelApiario.AutoSize = true;
            labelApiario.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelApiario.Location = new Point(86, 61);
            labelApiario.Name = "labelApiario";
            labelApiario.Size = new Size(58, 18);
            labelApiario.TabIndex = 79;
            labelApiario.Text = "Apiario:";
            // 
            // dateTimePickerCreacionC
            // 
            dateTimePickerCreacionC.Enabled = false;
            dateTimePickerCreacionC.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dateTimePickerCreacionC.Location = new Point(150, 22);
            dateTimePickerCreacionC.Margin = new Padding(3, 2, 3, 2);
            dateTimePickerCreacionC.Name = "dateTimePickerCreacionC";
            dateTimePickerCreacionC.Size = new Size(326, 27);
            dateTimePickerCreacionC.TabIndex = 104;
            // 
            // labelCapacidadC
            // 
            labelCapacidadC.AutoSize = true;
            labelCapacidadC.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelCapacidadC.Location = new Point(60, 152);
            labelCapacidadC.Name = "labelCapacidadC";
            labelCapacidadC.Size = new Size(82, 18);
            labelCapacidadC.TabIndex = 80;
            labelCapacidadC.Text = "Bastidores:";
            // 
            // comboBoxApiarioC
            // 
            comboBoxApiarioC.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
            comboBoxApiarioC.FormattingEnabled = true;
            comboBoxApiarioC.Location = new Point(150, 58);
            comboBoxApiarioC.Margin = new Padding(3, 2, 3, 2);
            comboBoxApiarioC.Name = "comboBoxApiarioC";
            comboBoxApiarioC.Size = new Size(326, 24);
            comboBoxApiarioC.TabIndex = 103;
            // 
            // FormColmenaEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(559, 380);
            Controls.Add(buttonGuardarColmena);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FormColmenaEditar";
            Text = "ApiBee - Editar colmena";
            panel1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownBastidoresColmena).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label labelRegistrarP;
        private Button buttonGuardarColmena;
        private GroupBox groupBox3;
        private Label labelAlza;
        private RadioButton radioButtonSiA;
        private RadioButton radioButtonNoA;
        private GroupBox groupBox2;
        private RadioButton radioButtonSiR;
        private Label labelReina;
        private RadioButton radioButtonNoR;
        private GroupBox groupBox1;
        private ComboBox comboBoxEstado;
        private Label labelEstado;
        private ComboBox comboBoxOrigen;
        private Label label1;
        private NumericUpDown numericUpDownBastidoresColmena;
        private Label labelCreacionC;
        private Label labelApiario;
        private DateTimePicker dateTimePickerCreacionC;
        private Label labelCapacidadC;
        private ComboBox comboBoxApiarioC;
    }
}