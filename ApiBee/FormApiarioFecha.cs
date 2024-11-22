using ApiBee.Clases;
using ApiBee.clasesT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormApiarioFecha : Form
    {
        int ApiarioId;
        int FechaId;
        string Tabla;
        bool guardado;

        clApiario a = new clApiario();
        public FormApiarioFecha(int IdApiario)
        {
            InitializeComponent();
            ApiarioId = IdApiario;
            fechaHoy();
            cbcOrdenFechas.Text = "Ascendente";
            Tabla = "REVISION";
            cargarRegistro(Tabla, FechaId, a.FechaMovimiento);
            Tabla = "ALIMENTACION";
            cargarRegistro(Tabla, FechaId, a.FechaMovimiento);
        }

        private void fechaHoy()
        {
            dtpFechaRevision.MaxDate = DateTime.Today;
            dtpFechaAlimentacion.MaxDate = DateTime.Today;
            dtpFechaAlimentacion.Value = DateTime.Today;
            dtpFechaRevision.Value = DateTime.Today;
        }

        private int consecutivo(string tabla, int id)
        {
            SqlConnection con = new SqlConnection(clasesT.conexion.clconexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_" + tabla + "), 0) + 1 as Consecutivo from " + tabla;
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    id = Convert.ToInt32(dr.GetValue(0));
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo obtener el folio " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return id;
        }

        private void cargarRegistro(string tabla, int id, DateTime fecha)
        {
            switch(tabla)
            {
                case "REVISION": dgvFechasR.Rows.Clear(); break;
                case "ALIMENTACION": dgvFechasA.Rows.Clear(); break;
            }
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "SELECT * FROM " + tabla + " WHERE FECHA_" + tabla + " BETWEEN '" + dtpBuscarDesde.Value.ToString("yyyy-MM-dd") + "' " +
                "AND '" + dtpBuscarHasta.Value.ToString("yyyy-MM-dd") + "' " +
                "AND ID_APIARIO = " + ApiarioId + " ORDER BY FECHA_" + tabla + " " + orden();
            SqlDataReader reader;

            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    id = Convert.ToInt32(reader.GetValue(0));
                    fecha = Convert.ToDateTime(reader.GetValue(2));
                    if (tabla == "REVISION")
                    {
                        dgvFechasR.Rows.Add(id, fecha.ToString("dd/MM/yyyy"));
                    }
                    else
                    {
                        dgvFechasA.Rows.Add(id, fecha.ToString("dd/MM/yyyy"));
                    }

                }
                reader.Close();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }
        }

        private string orden()
        {
            switch (cbcOrdenFechas.Text)
            {
                case "Ascendente": return "ASC";
                case "Descendente": return "DESC";
                default: return "";
            }
        }

        private void actualizarFecha(int id, string tabla, DateTime fecha)
        {
            string query = "INSERT INTO " + tabla + "(ID_" + tabla + ", ID_APIARIO, FECHA_" + tabla + ") " +
                "VALUES (@Id, @IdApiario, @Fecha)";
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand(query, con);
            try
            {
                con.Open();
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@IdApiario", ApiarioId);
                cmd.Parameters.AddWithValue("@Fecha", fecha);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    guardado = true;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                    fechaHoy();
                }
            }
        }

        private void btnActualizarRevision_Click(object sender, EventArgs e)
        {
            Tabla = "REVISION";
            FechaId = consecutivo(Tabla, FechaId);
            actualizarFecha(FechaId, Tabla, dtpFechaRevision.Value);
            cargarRegistro(Tabla, FechaId, a.FechaMovimiento);
        }

        private void btnActualizarAlimentacion_Click(object sender, EventArgs e)
        {
            Tabla = "ALIMENTACION";
            FechaId = consecutivo(Tabla, FechaId);
            actualizarFecha(FechaId, Tabla, dtpFechaAlimentacion.Value);
            cargarRegistro(Tabla, FechaId, a.FechaMovimiento);
        }

        private void dtpBuscarDesde_ValueChanged(object sender, EventArgs e)
        {
            Tabla = "REVISION";
            cargarRegistro(Tabla, FechaId, a.FechaMovimiento);
            Tabla = "ALIMENTACION";
            cargarRegistro(Tabla, FechaId, a.FechaMovimiento);
        }

        private void dtpBuscarHasta_ValueChanged(object sender, EventArgs e)
        {
            Tabla = "REVISION";
            cargarRegistro(Tabla, FechaId, a.FechaMovimiento);
            Tabla = "ALIMENTACION";
            cargarRegistro(Tabla, FechaId, a.FechaMovimiento);
        }
    }
}
