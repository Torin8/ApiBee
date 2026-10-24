using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormInicioSesion : Form
    {
        public FormInicioSesion()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
        }

        private bool validar()
        {
            try
            {
                using SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
                using SqlCommand cmd = new SqlCommand("select USUARIO_ID, CONTRASEÑA from usuario where nombre = @Usuario", con);
                cmd.Parameters.Add("@Usuario", System.Data.SqlDbType.VarChar, 30).Value = txtUsuario.Text;
                con.Open();
                using SqlDataReader dr = cmd.ExecuteReader();
                if (!dr.Read()) return false;

                short usuarioId = dr.GetInt16(0);
                string guardada = dr.GetString(1);
                dr.Close();

                if (!Clases.clSeguridad.Verificar(txtContraseña.Text, guardada)) return false;

                // Si la contrasena aun estaba en texto plano, se convierte a hash al iniciar sesion.
                if (!Clases.clSeguridad.EsHash(guardada))
                {
                    using SqlCommand upd = new SqlCommand("update usuario set CONTRASEÑA = @Hash where USUARIO_ID = @Id", con);
                    upd.Parameters.Add("@Hash", System.Data.SqlDbType.VarChar, 200).Value = Clases.clSeguridad.CrearHash(txtContraseña.Text);
                    upd.Parameters.Add("@Id", System.Data.SqlDbType.SmallInt).Value = usuarioId;
                    upd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error de inicio de sesion: " + ex);
                MessageBox.Show("No se pudo conectar con la base de datos. Verifique que SQL Server este en ejecucion.", "Error de conexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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
