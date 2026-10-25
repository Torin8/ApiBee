namespace ApiBee
{
    partial class FormInicioSesion
    {
        // Required designer variable.
        private System.ComponentModel.IContainer components = null;
        // Clean up any resources being used.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        // Required method for Designer support - do not modify
        // the contents of this method with the code editor.
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInicioSesion));
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            labelNombre = new Label();
            txtUsuario = new TextBox();
            label1 = new Label();
            txtContraseña = new TextBox();
            chkMostrarC = new CheckBox();
            btnInciarSesion = new Button();
            labelError = new Label();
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
            panelTitulo.Size = new Size(648, 83);
            panelTitulo.TabIndex = 176;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.Dock = DockStyle.Top;
            labelRegistrarP.Font = new Font("Tempus Sans ITC", 15F, FontStyle.Bold);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(0, 0);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(648, 83);
            labelRegistrarP.TabIndex = 137;
            labelRegistrarP.Text = "INCIAR SESIÓN";
            labelRegistrarP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.BackColor = Color.Transparent;
            labelNombre.Font = new Font("Yu Gothic", 10.2F);
            labelNombre.Location = new Point(172, 151);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(79, 22);
            labelNombre.TabIndex = 177;
            labelNombre.Text = "Usuario*";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(172, 177);
            txtUsuario.Margin = new Padding(3, 4, 3, 4);
            txtUsuario.MaxLength = 50;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(310, 27);
            txtUsuario.TabIndex = 178;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Yu Gothic", 10.2F);
            label1.Location = new Point(172, 225);
            label1.Name = "label1";
            label1.Size = new Size(108, 22);
            label1.TabIndex = 179;
            label1.Text = "Contraseña*";
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(172, 251);
            txtContraseña.Margin = new Padding(3, 4, 3, 4);
            txtContraseña.MaxLength = 50;
            txtContraseña.Name = "txtContraseña";
            txtContraseña.PasswordChar = '*';
            txtContraseña.Size = new Size(310, 27);
            txtContraseña.TabIndex = 180;
            // 
            // chkMostrarC
            // 
            chkMostrarC.AutoSize = true;
            chkMostrarC.BackColor = Color.Transparent;
            chkMostrarC.Location = new Point(172, 294);
            chkMostrarC.Name = "chkMostrarC";
            chkMostrarC.Size = new Size(158, 24);
            chkMostrarC.TabIndex = 181;
            chkMostrarC.Text = "Mostrar contraseña";
            chkMostrarC.UseVisualStyleBackColor = false;
            chkMostrarC.CheckedChanged += chkMostrarC_CheckedChanged;
            // 
            // btnInciarSesion
            // 
            btnInciarSesion.BackColor = Color.FromArgb(166, 81, 73);
            btnInciarSesion.FlatAppearance.BorderSize = 0;
            btnInciarSesion.FlatStyle = FlatStyle.Flat;
            btnInciarSesion.Font = new Font("Yu Gothic", 12F, FontStyle.Bold);
            btnInciarSesion.ForeColor = SystemColors.ControlLightLight;
            btnInciarSesion.ImageAlign = ContentAlignment.MiddleLeft;
            btnInciarSesion.Location = new Point(172, 351);
            btnInciarSesion.Margin = new Padding(3, 4, 3, 4);
            btnInciarSesion.Name = "btnInciarSesion";
            btnInciarSesion.Size = new Size(310, 41);
            btnInciarSesion.TabIndex = 184;
            btnInciarSesion.Text = "Iniciar sesión";
            btnInciarSesion.UseVisualStyleBackColor = false;
            btnInciarSesion.Click += btnInciarSesion_Click;
            // 
            // labelError
            // 
            labelError.AutoSize = true;
            labelError.BackColor = Color.Transparent;
            labelError.Font = new Font("Yu Gothic", 10.2F);
            labelError.ForeColor = Color.Red;
            labelError.Location = new Point(193, 115);
            labelError.Name = "labelError";
            labelError.Size = new Size(271, 22);
            labelError.TabIndex = 185;
            labelError.Text = "Usuario o contraseña incorrectos";
            labelError.Visible = false;
            // 
            // FormInicioSesion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(648, 415);
            Controls.Add(labelError);
            Controls.Add(btnInciarSesion);
            Controls.Add(chkMostrarC);
            Controls.Add(label1);
            Controls.Add(txtContraseña);
            Controls.Add(labelNombre);
            Controls.Add(txtUsuario);
            Controls.Add(panelTitulo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormInicioSesion";
            Text = "ApiBee - Iniciar Sesión";
            panelTitulo.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panelTitulo;
        private Label labelRegistrarP;
        private Label labelNombre;
        private TextBox txtUsuario;
        private Label label1;
        private TextBox txtContraseña;
        private CheckBox chkMostrarC;
        private Button btnInciarSesion;
        private Label labelError;
    }
}