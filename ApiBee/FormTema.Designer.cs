using System.Drawing;
using System.Windows.Forms;

namespace ApiBee
{
    partial class FormTema
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel panelTitulo = null!;
        private Label labelRegistrarP = null!;
        private Panel panelContenido = null!;
        private Button btnGuardar = null!;
        private Button btnRestaurar = null!;
        private Button btnCancelar = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTitulo = new Panel();
            labelRegistrarP = new Label();
            panelContenido = new Panel();
            btnGuardar = new Button();
            btnRestaurar = new Button();
            btnCancelar = new Button();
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
            panelTitulo.Size = new Size(690, 56);
            panelTitulo.TabIndex = 0;
            // 
            // labelRegistrarP
            // 
            labelRegistrarP.AutoSize = true;
            labelRegistrarP.Font = new Font("Yu Gothic", 15F, FontStyle.Bold);
            labelRegistrarP.ForeColor = Color.FromArgb(248, 241, 241);
            labelRegistrarP.Location = new Point(22, 13);
            labelRegistrarP.Name = "labelRegistrarP";
            labelRegistrarP.Size = new Size(250, 30);
            labelRegistrarP.TabIndex = 0;
            labelRegistrarP.Text = "Personalizar Colores";
            // 
            // panelContenido
            // 
            panelContenido.Location = new Point(0, 56);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(690, 405);
            panelContenido.TabIndex = 1;
            // 
            // btnRestaurar
            // 
            btnRestaurar.BackColor = Color.FromArgb(166, 81, 73);
            btnRestaurar.FlatAppearance.BorderSize = 0;
            btnRestaurar.FlatStyle = FlatStyle.Flat;
            btnRestaurar.Font = new Font("Yu Gothic", 9.5F, FontStyle.Bold);
            btnRestaurar.ForeColor = Color.FromArgb(248, 241, 241);
            btnRestaurar.Location = new Point(24, 472);
            btnRestaurar.Name = "btnRestaurar";
            btnRestaurar.Size = new Size(215, 40);
            btnRestaurar.TabIndex = 2;
            btnRestaurar.Text = "Restaurar originales";
            btnRestaurar.UseVisualStyleBackColor = false;
            btnRestaurar.Click += btnRestaurar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(166, 81, 73);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Yu Gothic", 9.5F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.FromArgb(248, 241, 241);
            btnCancelar.Location = new Point(365, 472);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(135, 40);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(166, 81, 73);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Yu Gothic", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.FromArgb(248, 241, 241);
            btnGuardar.Location = new Point(512, 472);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(150, 40);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar cambios";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FormTema
            // 
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 206);
            ClientSize = new Size(690, 530);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
            Controls.Add(btnRestaurar);
            Controls.Add(panelContenido);
            Controls.Add(panelTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormTema";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Personalizar Colores";
            panelTitulo.ResumeLayout(false);
            panelTitulo.PerformLayout();
            ResumeLayout(false);
        }
    }
}
