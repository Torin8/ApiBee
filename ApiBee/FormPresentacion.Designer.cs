namespace ApiBee
{
    partial class FormPresentacion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPresentacion));
            textBox1 = new TextBox();
            label1 = new Label();
            txtNombrePr = new TextBox();
            labelNombreP = new Label();
            panel1 = new Panel();
            labelRegistrarVenta = new Label();
            btnGuardarPresentación = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(149, 188);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.MaxLength = 50;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(310, 27);
            textBox1.TabIndex = 194;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(70, 191);
            label1.Name = "label1";
            label1.Size = new Size(71, 22);
            label1.TabIndex = 193;
            label1.Text = "Unidad:";
            // 
            // txtNombrePr
            // 
            txtNombrePr.Location = new Point(149, 143);
            txtNombrePr.Margin = new Padding(3, 4, 3, 4);
            txtNombrePr.MaxLength = 50;
            txtNombrePr.Name = "txtNombrePr";
            txtNombrePr.Size = new Size(310, 27);
            txtNombrePr.TabIndex = 192;
            // 
            // labelNombreP
            // 
            labelNombreP.AutoSize = true;
            labelNombreP.Font = new Font("Yu Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelNombreP.Location = new Point(61, 145);
            labelNombreP.Name = "labelNombreP";
            labelNombreP.Size = new Size(80, 22);
            labelNombreP.TabIndex = 191;
            labelNombreP.Text = "Formato:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarVenta);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(538, 83);
            panel1.TabIndex = 196;
            // 
            // labelRegistrarVenta
            // 
            labelRegistrarVenta.Dock = DockStyle.Fill;
            labelRegistrarVenta.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarVenta.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarVenta.Location = new Point(0, 0);
            labelRegistrarVenta.Name = "labelRegistrarVenta";
            labelRegistrarVenta.Size = new Size(538, 83);
            labelRegistrarVenta.TabIndex = 137;
            labelRegistrarVenta.Text = "REGISTRAR PRESENTACIÓN";
            labelRegistrarVenta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnGuardarPresentación
            // 
            btnGuardarPresentación.BackColor = Color.FromArgb(175, 73, 73);
            btnGuardarPresentación.FlatAppearance.BorderSize = 0;
            btnGuardarPresentación.FlatStyle = FlatStyle.Flat;
            btnGuardarPresentación.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardarPresentación.ForeColor = SystemColors.ControlLightLight;
            btnGuardarPresentación.Image = (Image)resources.GetObject("btnGuardarPresentación.Image");
            btnGuardarPresentación.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardarPresentación.Location = new Point(328, 264);
            btnGuardarPresentación.Margin = new Padding(3, 4, 3, 4);
            btnGuardarPresentación.Name = "btnGuardarPresentación";
            btnGuardarPresentación.Size = new Size(131, 45);
            btnGuardarPresentación.TabIndex = 197;
            btnGuardarPresentación.Text = "Guardar";
            btnGuardarPresentación.TextAlign = ContentAlignment.MiddleRight;
            btnGuardarPresentación.UseVisualStyleBackColor = false;
            // 
            // FormPresentacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(538, 353);
            Controls.Add(btnGuardarPresentación);
            Controls.Add(panel1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(txtNombrePr);
            Controls.Add(labelNombreP);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormPresentacion";
            Text = "ApiBee - Registrar presentación";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private TextBox txtNombrePr;
        private Label labelNombreP;
        private Panel panel1;
        private Label labelRegistrarVenta;
        private Button btnGuardarPresentación;
    }
}