namespace ApiBee
{
    partial class FormApiarioUltimaFecha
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormApiarioUltimaFecha));
            panel1 = new Panel();
            labelRegistrarVenta = new Label();
            btnRegistrarFechas = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(135, 66, 58);
            panel1.Controls.Add(labelRegistrarVenta);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(528, 62);
            panel1.TabIndex = 178;
            // 
            // labelRegistrarVenta
            // 
            labelRegistrarVenta.Dock = DockStyle.Fill;
            labelRegistrarVenta.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarVenta.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarVenta.Location = new Point(0, 0);
            labelRegistrarVenta.Name = "labelRegistrarVenta";
            labelRegistrarVenta.Size = new Size(528, 62);
            labelRegistrarVenta.TabIndex = 137;
            labelRegistrarVenta.Text = "REGISTRAR FECHAS";
            labelRegistrarVenta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnRegistrarFechas
            // 
            btnRegistrarFechas.BackColor = Color.FromArgb(175, 73, 73);
            btnRegistrarFechas.FlatAppearance.BorderSize = 0;
            btnRegistrarFechas.FlatStyle = FlatStyle.Flat;
            btnRegistrarFechas.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRegistrarFechas.ForeColor = SystemColors.ControlLightLight;
            btnRegistrarFechas.Image = (Image)resources.GetObject("btnRegistrarFechas.Image");
            btnRegistrarFechas.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarFechas.Location = new Point(376, 214);
            btnRegistrarFechas.Name = "btnRegistrarFechas";
            btnRegistrarFechas.Size = new Size(115, 34);
            btnRegistrarFechas.TabIndex = 186;
            btnRegistrarFechas.Text = "Guardar";
            btnRegistrarFechas.TextAlign = ContentAlignment.MiddleRight;
            btnRegistrarFechas.UseVisualStyleBackColor = false;
            // 
            // FormApiarioUltimaFecha
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(528, 265);
            Controls.Add(btnRegistrarFechas);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FormApiarioUltimaFecha";
            Text = "ApiBee - Registrar última fecha";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label labelRegistrarVenta;
        private Button btnRegistrarFechas;
    }
}