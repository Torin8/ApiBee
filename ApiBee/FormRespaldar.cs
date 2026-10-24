using Microsoft.CodeAnalysis;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormRespaldar : Form
    {
        public FormRespaldar()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
        }

        private void ultimoRespaldo()
        {
            SqlConnection conn = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("select max(fecha) as ultimafecha from historial_respaldo", conn);
            SqlDataReader rdr;
            try
            {
                conn.Open();
                rdr = cmd.ExecuteReader();
                if(rdr.Read())
                {
                    lblUltimoRespaldo.Text = "Último respaldo: "+ rdr.GetDateTime(0).ToString("dd/MM/yyyy HH:mm:ss");
                }
                
            }
            catch (Exception ex) { Clases.clLog.Error(ex); }
        }

        private void respaldar()
        {
            SqlConnection conn = new SqlConnection(Clases.clConexion.conexion.miconexion);
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_realizar_respaldo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ruta", txtRuta.Text + "/ApibeeDB.bak");
                cmd.ExecuteNonQuery();
                MessageBox.Show("Respaldo realizado en: " + txtRuta.Text, "Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar respaldo: " + ex.Message);
            }
            conn.Close();
        }

        private void fecha()
        {
            SqlConnection conn = new SqlConnection(Clases.clConexion.conexion.miconexion);
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_historial_respaldo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ruta", txtRuta.Text);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Clases.clLog.Error(ex); }
            conn.Close();
        }

        private void FormRespaldar_Load(object sender, EventArgs e)
        {
            ultimoRespaldo();
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            respaldar();
            fecha();
            ultimoRespaldo();
        }
    }
}
