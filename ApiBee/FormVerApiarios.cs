using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Serialization;
using ApiBee.Clases;

namespace ApiBee
{
    public partial class FormVerApiarios : Form
    {


        int Idapi;
        int Idapia;
        public FormVerApiarios()
        {
            InitializeComponent();
            dgvAp.ClearSelection();
        }

        clApiario a = new clApiario();
        string dato;

        private void cargar(string dato)
        {

            dgvAp.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = filtros();
            SqlDataReader reader;

            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    a.IdApiario1 = Convert.ToInt32(reader["ID_APIARIO"]);
                    a.Nombre1 = reader["NOMBRE"].ToString();
                    a.fechaIngreso = Convert.ToDateTime(reader["FECHA_INGRESO"]);
                    a.Ubicacion1 = reader["UBICACION"].ToString();
                    a.Capacidad1 = Convert.ToInt32(reader["CAPACIDAD"]);
                    numeroColmenas();
                    a.EspaciosLibres = a.Capacidad1 - a.NumColmenas;
                    a.Renta1 = Convert.ToBoolean(reader["RENTA"]);
                }
                reader.Close();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }
        }

        private string filtros()
        {
            if (cbxVerAp.Text == "Todos")
            {
                return "SELECT * FROM APIARIO WHERE ACTIVO = 1 AND " + buscarPor() + " LIKE '" + dato.ToString() + "' " + orden();
            }
            else
            {
                return "SELECT * FROM APIARIO WHERE " + buscarPor() + " LIKE '" + dato.ToString() + "'" + " and " + verRetiros() + " " + orden();
            }

        }

        private string orden()
        {
            switch (cbxOrdenAp.Text)
            {
                case "Ascendente": return "ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return "ORDER BY " + ordenarPor() + " DESC";
            }
            return "";
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarAp.Text)
            {
                case "Cliente": return "ID_CLIENTE";
                case "Estatus": return "ESTATUS";
                case "Estructura": return "ESTRUCTURA";
                case "Grado de avance": return "GRADO_AVANCE";
                case "ID": return "ID_RETIRO";
                case "Monto adquirido": return "MONTO_ADQUIRIDO";
                case "Número de enjambres retirados": return "NUMERO_ENJAMBRES";
                case "Ubicación": return "UBICACION";
            }
            return "";
        }

        private string verRetiros()
        {
            switch (cbxVerAp.Text)
            {
                case "Cobrados": return "COBRADO = 1";
                case "No cobrados": return "COBRADO = 0";
                case "Con factura": return "FACTURA > 0";
                case "Inhabilitados": return "ACTIVO = 0";
                default: return "";
            }

        }

        private string buscarPor()
        {
            switch (cbxBuscarPorAp.Text)
            {
                case "Cliente": return "NOMBRE";
                case "Estatus": return "ESTATUS";
                case "Estructura": return "ESTRUCTURA";
                case "Grado de avance": return "GRADO_AVANCE";
                case "ID": return "ID_RETIRO";
                case "Monto adquirido": return "MONTO_ADQUIRIDO";
                case "Número de enjambres retirados": return "NUMERO_ENJAMBRES";
                case "Ubicación": return "UBICACION";
                default: return "";

            }
        }

        private void numeroColmenas()
        {
            string query = "SELECT COUNT(*) AS TotalColmenas, " +
                "COUNT(CASE WHEN ESTADO = 'v' then 1 end) AS colmenasVivas, " +
                "COUNT(CASE WHEN ESTADO = 'm' then 1 end) AS colmenasMuertas " +
                "FROM COLMENA WHERE ID_APIARIO = '" + a.IdApiario1 + "'";
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader read;
            try
            {
                con.Open();
                read = cmd.ExecuteReader();
                if (read.Read())
                {
                    a.NumColmenas = Convert.ToInt32(read["TotalColmenas"]);
                    a.ColmenasVivas = Convert.ToInt32(read["colmenasVivas"]);
                    a.ColmenasMuertas = Convert.ToInt32(read["colmenasMuertas"]);
                }
                read.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }
        }

        private void buttonEditarApiario_Click(object sender, EventArgs e)
        {
            FormApiarioEditar formApiarioEditar = new FormApiarioEditar(Idapi);
            formApiarioEditar.Show();
        }

        private void dataGridViewApiario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Idapia = Convert.ToInt32(dgvAp.Rows[e.RowIndex].Cells["idapiario"].Value);
        }

        private void dataGridViewApiario_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                Idapia = Convert.ToInt32(dgvAp.Rows[e.RowIndex].Cells["idapiario"].Value);
                FormVerColmenas formColmenas = new FormVerColmenas(Idapia);
                formColmenas.Show();
            }
            catch
            {

            }
            
            
        }



        private void buttonHistorialFechas_Click(object sender, EventArgs e)
        {
            FormApiarioFecha formApiarioFecha = new FormApiarioFecha(Idapia);
            formApiarioFecha.Show();
        }

        private void buttonVerRenta_Click(object sender, EventArgs e)
        {
            FormVerRenta formVerRenta = new FormVerRenta();
            formVerRenta.Show();
        }

        private void dgvAp_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvAp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                Idapi = Convert.ToInt32(dgvAp.Rows[e.RowIndex].Cells["idapiario"].Value);
            }
            catch { }
        }
    }
}
