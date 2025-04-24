using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormInicioSesion : Form
    {
        string usuario;
        string contraseña;

        public FormInicioSesion()
        {
            InitializeComponent();
        }

        private bool validar()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("select * from usuario where nombre = @Usuario and contraseña = @Contrasena", con);
            SqlDataReader dr;
            cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text);
            cmd.Parameters.AddWithValue("@Contrasena", txtContraseña.Text);
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            con.Close();
            return false;
        }

        private void btnInciarSesion_Click(object sender, EventArgs e)
        {
            if (validar() == true)
            {
                FormPrincipal formPrincipal = new FormPrincipal();
                formPrincipal.FormClosed += (s, args) => this.Close();

                this.Hide();
                formPrincipal.Show();
            }
            else
            {
                labelError.Visible = true;
            }
        }

        private void chkMostrarC_CheckedChanged(object sender, EventArgs e)
        {
            if(chkMostrarC.Checked == true)
            {
                txtContraseña.PasswordChar = '\0';
            }
            else
            {
                txtContraseña.PasswordChar = '*';
            }
        }
    }
}
