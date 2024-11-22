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
        string dato;
        int Idapi;
        int Idapia;
        public FormVerApiarios()
        {
            InitializeComponent();
            cbxVerAp.Text = "Habilitados";
            cbxBuscarPorAp.Text = "ID";
            cbxOrdenarAp.Text = "ID";
            cbxOrdenAp.Text = "Ascendente";
        }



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

                    a.IdApiario1 = Convert.ToInt32(reader.GetValue(0));
                    a.Nombre1 = Convert.ToString(reader.GetValue(2));
                    a.fechaIngreso = Convert.ToDateTime(reader.GetValue(3));
                    a.Ubicacion1 = Convert.ToString(reader.GetValue(4));
                    a.Capacidad1 = Convert.ToInt32(reader.GetValue(5));
                    a.NumColmenas = Convert.ToInt32(reader.GetValue(6));
                    a.ColmenasVivas = Convert.ToInt32(reader.GetValue(7));
                    a.ColmenasMuertas = Convert.ToInt32(reader.GetValue(8));
                    a.EspaciosLibres = a.Capacidad1 - a.NumColmenas;

                    if (reader.GetValue(9) == DBNull.Value) { a.FechaRevi = DateTime.MinValue; }
                    else { a.FechaRevi = Convert.ToDateTime(reader.GetValue(9)); }

                    if (reader.GetValue(10) == DBNull.Value) { a.FechaAli = DateTime.MinValue; }
                    else { a.FechaAli = Convert.ToDateTime(reader.GetValue(10)); }

                    a.Renta1 = Convert.ToBoolean(reader.GetValue(11));
                    dgvAp.Rows.Add(a.IdApiario1, a.Nombre1, a.fechaIngreso, a.Ubicacion1, a.Capacidad1, a.NumColmenas, a.ColmenasVivas, a.ColmenasMuertas,
                        a.EspaciosLibres, fechaVacio(a.FechaAli), fechaVacio(a.FechaRevi), a.Renta1);
                }
                reader.Close();
            }
            catch (SqlException ex) { }
            finally
            {
                con.Close();
            }
        }

        private string fechaVacio(DateTime fecha)
        {
            if (fecha == DateTime.MinValue)
            {
                return "";
            }
            return fecha.ToString("dd/MM/yyyy");
        }

        private string filtros()
        {
            return a.select() + buscarPor() + " like '%" + dato + "%' and " + verApiarios() + " " + orden();
        }

        private string orden()
        {
            switch (cbxOrdenAp.Text)
            {
                case "Ascendente": return "ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return "ORDER BY " + ordenarPor() + " DESC";
            }
            return "ORDER BY "+ordenarPor()+" ASC";
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarAp.Text)
            {
                case "ID": return "a.ID_APIARIO";
                case "Nombre": return "a.NOMBRE";
                case "Fecha de creación": return "a.FECHA_INGRESO";
                case "Capacidad de colmenas": return "a.CAPACIDAD";
                case "Número de colmenas": return "NumeroColmenas";
                case "Ubicación": return "a.UBICACION";
                case "Rentado": return "a.RENTA";
            }
            return "a.ID_APIARIO";
        }

        private string verApiarios()
        {
            switch (cbxVerAp.Text)
            {
                case "Rentados": return "a.ACTIVO = 1 AND a.RENTA = 1";
                case "No rentados": return "a.ACTIVO = 1 AND a.RENTA = 0";
                case "Habilitados": return "a.ACTIVO = 1";
                case "Inhabilitados": return "a.ACTIVO = 0";
                default: return "a.ACTIVO = 1";
            }

        }

        private string buscarPor()
        {
            switch (cbxBuscarPorAp.Text)
            {
                case "Nombre": return "a.NOMBRE";
                case "Capacidad de colmenas": return "a.CAPACIDAD";
                case "Ubicación": return "a.UBICACION";
                case "ID": return "a.ID_APIARIO";
                default: return "a.ID_APIARIO";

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
                Idapia = Convert.ToInt32((dgvAp.Rows[e.RowIndex].Cells[0].Value));

            }
            catch
            {

            }
            FormVerColmenas formColmenas = new FormVerColmenas(Idapia);
            formColmenas.Show();

        }



        private void buttonHistorialFechas_Click(object sender, EventArgs e)
        {
            FormApiarioFecha formApiarioFecha = new FormApiarioFecha(Idapi);
            formApiarioFecha.Show();
        }

        private void buttonVerRenta_Click(object sender, EventArgs e)
        {
            FormVerRenta formVerRenta = new FormVerRenta();
            formVerRenta.Show();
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

        private void cbxVerAp_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarAp.Text;
            cargar(dato);
        }

        private void cbxOrdenarAp_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarAp.Text;
            cargar(dato);
        }

        private void cbxOrdenAp_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarAp.Text;
            cargar(dato);
        }
    }
}
