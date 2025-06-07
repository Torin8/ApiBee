namespace ApiBee
{
    partial class FormRestaurar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRestaurar));
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            txtRuta = new TextBox();
            btnGuardar = new Button();
            label1 = new Label();
            btnRuta = new Button();
            panelTitulo.SuspendLayout();
            SuspendLayout();
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(135, 66, 58);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(723, 83);
            panelTitulo.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Top;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(723, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "RESTAURACIONES";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtRuta
            // 
            txtRuta.Enabled = false;
            txtRuta.Location = new Point(51, 95);
            txtRuta.Name = "txtRuta";
            txtRuta.Size = new Size(608, 27);
            txtRuta.TabIndex = 188;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(175, 73, 73);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardar.ForeColor = SystemColors.ControlLightLight;
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(559, 244);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(147, 41);
            btnGuardar.TabIndex = 187;
            btnGuardar.Text = "Restaurar";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 98);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 186;
            label1.Text = "Ruta:";
            // 
            // btnRuta
            // 
            btnRuta.BackColor = Color.FromArgb(175, 73, 73);
            btnRuta.FlatAppearance.BorderSize = 0;
            btnRuta.FlatStyle = FlatStyle.Flat;
            btnRuta.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRuta.ForeColor = SystemColors.ControlLightLight;
            btnRuta.Image = (Image)resources.GetObject("btnRuta.Image");
            btnRuta.ImageAlign = ContentAlignment.MiddleLeft;
            btnRuta.Location = new Point(665, 93);
            btnRuta.Margin = new Padding(3, 4, 3, 4);
            btnRuta.Name = "btnRuta";
            btnRuta.Size = new Size(41, 33);
            btnRuta.TabIndex = 189;
            btnRuta.TextAlign = ContentAlignment.MiddleRight;
            btnRuta.UseVisualStyleBackColor = false;
            btnRuta.Click += btnRuta_Click;
            // 
            // FormRestaurar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 225, 202);
            ClientSize = new Size(723, 298);
            Controls.Add(btnRuta);
            Controls.Add(txtRuta);
            Controls.Add(btnGuardar);
            Controls.Add(label1);
            Controls.Add(panelTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormRestaurar";
            Text = "ApiBee - Restaurar datos";
            panelTitulo.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTitulo;
        private Label labelRegistrarP;
        private TextBox txtRuta;
        private Button btnGuardar;
        private Label label1;
        private Button btnRuta;
    }
}