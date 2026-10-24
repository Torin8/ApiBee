namespace ApiBee
{
    partial class FormRespaldar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRespaldar));
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            label1 = new Label();
            lblUltimoRespaldo = new Label();
            btnGuardar = new Button();
            txtRuta = new TextBox();
            panelTitulo.SuspendLayout();
            SuspendLayout();
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(166, 81, 73);
            panelTitulo.Controls.Add(labelRegistrarP);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Location = new Point(0, 0);
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(684, 83);
            panelTitulo.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Top;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold, GraphicsUnit.Point);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(684, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "RESPALDOS";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 124);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 177;
            label1.Text = "Ruta:";
            // 
            // lblUltimoRespaldo
            // 
            lblUltimoRespaldo.AutoSize = true;
            lblUltimoRespaldo.Location = new Point(98, 151);
            lblUltimoRespaldo.Name = "lblUltimoRespaldo";
            lblUltimoRespaldo.Size = new Size(119, 20);
            lblUltimoRespaldo.TabIndex = 178;
            lblUltimoRespaldo.Text = "Último respaldo:";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(166, 81, 73);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Yu Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuardar.ForeColor = SystemColors.ControlLightLight;
            btnGuardar.Image = (Image)resources.GetObject("btnGuardar.Image");
            btnGuardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuardar.Location = new Point(524, 252);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(131, 41);
            btnGuardar.TabIndex = 184;
            btnGuardar.Text = "Guardar";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtRuta
            // 
            txtRuta.Enabled = false;
            txtRuta.Location = new Point(98, 121);
            txtRuta.Name = "txtRuta";
            txtRuta.Size = new Size(557, 27);
            txtRuta.TabIndex = 185;
            txtRuta.Text = "C:\\Program Files\\Microsoft SQL Server\\MSSQL16.SQLEXPRESS\\MSSQL\\Backup";
            // 
            // FormRespaldar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(684, 324);
            Controls.Add(txtRuta);
            Controls.Add(btnGuardar);
            Controls.Add(lblUltimoRespaldo);
            Controls.Add(label1);
            Controls.Add(panelTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormRespaldar";
            Text = "ApiBee - Realizar respaldo de datos";
            Load += FormRespaldar_Load;
            panelTitulo.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTitulo;
        private Label labelRegistrarP;
        private Label label1;
        private Label lblUltimoRespaldo;
        private Button btnGuardar;
        private TextBox txtRuta;
    }
}