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
        clApiario a = new clApiario();
        string dato = "";
        int Idapi;
        int Idapia;
        public FormVerApiarios()
        {
            InitializeComponent();
            cbxVerAp.Text = "Habilitados";
            cbxBuscarPorAp.Text = "ID";
            cbxOrdenarAp.Text = "ID";
            cbxOrdenAp.Text = "Ascendente";
            cargar(dato);
        }



        private void cargar(string dato)
        {

            dgvAp.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = filtros();
            cmd.Parameters.AddWithValue("@IdApiario", 1);
            SqlDataReader reader;

            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    a.IdApiario1 = Convert.ToInt32(reader["a.ID_APIARIO"]);

                    a.Nombre1 = Convert.ToString(reader["NOMBRE_APIARIO"]);
                    a.fechaIngreso = Convert.ToDateTime(reader["a.FECHA_INGRESO"]);
                    a.Ubicacion1 = Convert.ToString(reader["a.UBICACION"]);
                    a.Capacidad1 = Convert.ToInt32(reader["a.CAPACIDAD"]);
                    a.NumColmenas = Convert.ToInt32(reader["NumeroColmenas"]);
                    a.ColmenasVivas = Convert.ToInt32(reader["ColmenasVivas"]);
                    a.ColmenasMuertas = Convert.ToInt32(reader["ColmenasMuertas"]);
                    a.EspaciosLibres = a.Capacidad1 - a.NumColmenas;
                    a.FechaRevi = Convert.ToDateTime(reader["UltimaRevision"]);
                    a.FechaAli = Convert.ToDateTime(reader["UltimaAlimentacion"]);
                    a.Renta1 = Convert.ToBoolean(reader["a.RENTA"]);
                    dgvAp.Rows.Add(a.IdApiario1, a.Nombre1, a.fechaIngreso, a.Ubicacion1, a.Capacidad1, a.NumColmenas, a.ColmenasVivas, a.ColmenasMuertas,
                        a.EspaciosLibres, a.FechaAli, a.FechaRevi, a.Renta1);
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
            return a.select() +" AND "+ buscarPor() + " LIKE '%" + dato + "%' AND " + verApiarios()+" " + orden();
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
                case "ID": return "a.ID_APIARIO";
                case "Nombre": return "NOMBRE_APIARIO";
                case "Fecha de creación": return "a.FECHA_INGRESO";
                case "Capacidad de colmenas": return "a.CAPACIDAD";
                case "Número de colmenas": return "NumeroColmenas";
                case "Ubicación": return "a.UBICACION";
                case "Rentado": return "a.RENTADO";
            }
            return "";
        }

        private string verApiarios()
        {
            switch (cbxVerAp.Text)
            {
                case "Rentados": return "a.ACTIVO = 1 AND a.RENTADO = 1";
                case "No rentados": return "a.ACTIVO = 1 AND a.RENTADO = 0";
                case "Habilitados": return "a.ACTIVO 1";
                case "Inhabilitados": return "a.ACTIVO = 0";
                default: return "";
            }

        }

        private string buscarPor()
        {
            switch (cbxBuscarPorAp.Text)
            {
                case "Nombre": return "NOMBRE_APIARIO";
                case "Capacidad de colmenas": return "a.CAPACIDAD";
                case "Fecha de alimentación": return "UltimaAlimentacion";
                case "Fecha de creación": return "a.FECHA_INGRESO";
                case "Fecha de revisión": return "UltimaRevision";
                case "Número de colmenas": return "NumeroColmenas";
                case "Ubicación": return "a.UBICACION";
                case "ID": return "a.ID_APIARIO";
                default: return "";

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

        private void txtBuscarAp_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = txtBuscarAp.Text;
            cargar(dato);
        }
    }
}
