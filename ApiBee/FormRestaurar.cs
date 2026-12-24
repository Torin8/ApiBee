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
    public partial class FormRestaurar : Form
    {
        public FormRestaurar()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
        }

        private void btnRuta_Click(object sender, EventArgs e)
        {
            OpenFileDialog diag = new OpenFileDialog();
            diag.Title = "Selecciona el archivo";
            diag.InitialDirectory = Clases.clConfig.ObtenerRutaBackupPredeterminada();
            diag.Filter = "Backup files (*.bak)|*.bak";
            diag.FileName = "ApibeeDB.bak"; // Nombre por defecto

            // Fuerza al usuario a seleccionar únicamente "ApibeeDB.bak"
            diag.ValidateNames = true; // Habilita validación de nombres
            diag.CheckFileExists = true; // Asegura que el archivo exista

            if (diag.ShowDialog() == DialogResult.OK)
            {
                // Validación adicional del nombre del archivo
                if (Path.GetFileName(diag.FileName).Equals("ApibeeDB.bak", StringComparison.OrdinalIgnoreCase))
                {
                    txtRuta.Text = diag.FileName; // Asigna la ruta al TextBox
                }
                else
                {
                    MessageBox.Show("Solo se permite seleccionar 'ApibeeDB.bak'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(Clases.clConexion.conexion.miconexionM);
            try
            {
                conn.Open();
                
                SqlCommand cmd = new SqlCommand("sp_realizar_restauracion", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ruta", txtRuta.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Restauracion realizada con éxito.","Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar respaldo: " + ex.Message);
            }
            conn.Close();
        }
    }
}
