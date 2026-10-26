using ApiBee.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ApiBee
{
    public partial class FormApiarioFecha : Form
    {
        int ApiarioId;
        int RevisionID;
        int AlimentacionID;
        int i;
        string Tabla;
        bool guardado;
        public event Action Registrado;
        private bool val = false;
        List<DateTime> fechas;

        clApiario a = new clApiario();
        public FormApiarioFecha(int IdApiario)
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            fechas = new List<DateTime>();
            ApiarioId = IdApiario;
            fechaHoy();
            dtpBuscarDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpBuscarHasta.Value = DateTime.Today;
            cbcOrdenFechas.Text = "Ascendente";
            Tabla = "REVISION";
            cargarRegistro(Tabla, RevisionID, a.FechaMovimiento);
            Tabla = "ALIMENTACION";
            cargarRegistro(Tabla, AlimentacionID, a.FechaMovimiento);
            i = 0;
        }

        private void fechaHoy()
        {
            dtpBuscarDesde.MaxDate = DateTime.Today;
            dtpBuscarHasta.MaxDate = DateTime.Today;
            dtpFechaRevision.MaxDate = DateTime.Today;
            dtpFechaAlimentacion.MaxDate = DateTime.Today;
            dtpFechaAlimentacion.Value = DateTime.Today;
            dtpFechaRevision.Value = DateTime.Today;
        }

        private int consecutivo(string tabla, int id)
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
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

        private bool validarFecha(string tabla, DateTime dtpFecha)
        {
            string query = $"SELECT COUNT(1) FROM {tabla} WHERE ID_APIARIO = @IdApiario AND CAST(FECHA_{tabla} AS DATE) = @Fecha";
            using (SqlConnection con = new SqlConnection(clConexion.conexion.miconexion))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@IdApiario", ApiarioId);
                cmd.Parameters.AddWithValue("@Fecha", dtpFecha.Date);
                con.Open();
                int existe = Convert.ToInt32(cmd.ExecuteScalar());
                return existe == 0;
            }
        }

        private void cargarRegistro(string tabla, int id, DateTime fecha)
        {

            switch (tabla)
            {
                case "REVISION": dgvFechasR.Rows.Clear(); break;
                case "ALIMENTACION": dgvFechasA.Rows.Clear(); break;
            }
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "SELECT * FROM " + tabla + " WHERE FECHA_" + tabla + " BETWEEN '" + dtpBuscarDesde.Value.ToString("yyyy-MM-dd") + "' " +
                "AND '" + dtpBuscarHasta.Value.ToString("yyyy-MM-dd") + "' " +
                "AND ID_APIARIO = " + ApiarioId;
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
                    fechas.Add(fecha);
                    i++;
                }
                reader.Close();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }
        }

        private void orden(DataGridView tabla, DataGridViewColumn columna, string orden)
        {
            if (tabla == null || columna == null || tabla.Rows.Count == 0)
                return;

            // Configurar el modo de ordenación
            tabla.Sort(columna, orden == "Ascendente" ?
                System.ComponentModel.ListSortDirection.Ascending :
                System.ComponentModel.ListSortDirection.Descending);

            // Actualizar los encabezados de columna para mostrar la dirección de ordenación
            foreach (DataGridViewColumn c in tabla.Columns)
            {
                c.HeaderCell.SortGlyphDirection = System.Windows.Forms.SortOrder.None;
            }
            columna.HeaderCell.SortGlyphDirection =
                orden == "Ascendente" ?
                System.Windows.Forms.SortOrder.Ascending :
                System.Windows.Forms.SortOrder.Descending;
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
        private void borrarFecha(string tabla, int id)
        {
            DialogResult message = MessageBox.Show("¿Estás seguro de borrar este registro?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (message == DialogResult.Yes)
            {
                string query = "DELETE FROM " + tabla + " WHERE ID_" + tabla + " = " + id;
                SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
                SqlCommand cmd = new SqlCommand(query, con);
                try
                {
                    con.Open();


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
                        FormVerApiarios.ActualizarTabla?.Invoke();
                    }
                }
            }
            else
            {
                return;
            }

        }

        private void btnActualizarRevision_Click(object sender, EventArgs e)
        {
            Tabla = "REVISION";
            RevisionID = consecutivo(Tabla, RevisionID);
            if (validarFecha(Tabla, dtpFechaRevision.Value) == true)
            {
                actualizarFecha(RevisionID, Tabla, dtpFechaRevision.Value.Date);
                fechas.Clear();
                cargarRegistro(Tabla, RevisionID, a.FechaMovimiento);
                FormVerApiarios.ActualizarTabla?.Invoke();
            }
            else
            {
                MessageBox.Show("Ya existe esta fecha de revisión en los registros.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

        }

        private void btnActualizarAlimentacion_Click(object sender, EventArgs e)
        {
            Tabla = "ALIMENTACION";
            AlimentacionID = consecutivo(Tabla, AlimentacionID);
            if (validarFecha(Tabla, dtpFechaAlimentacion.Value) == true)
            {
                actualizarFecha(AlimentacionID, Tabla, dtpFechaAlimentacion.Value.Date);
                fechas.Clear();
                cargarRegistro(Tabla, AlimentacionID, a.FechaMovimiento);
                FormVerApiarios.ActualizarTabla?.Invoke();
            }
            else
            {
                MessageBox.Show("Ya existe esta fecha de alimentación en los registros.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void dtpBuscarDesde_ValueChanged(object sender, EventArgs e)
        {
            Tabla = "REVISION";
            cargarRegistro(Tabla, RevisionID, a.FechaMovimiento);
            Tabla = "ALIMENTACION";
            cargarRegistro(Tabla, AlimentacionID, a.FechaMovimiento);
        }

        private void dtpBuscarHasta_ValueChanged(object sender, EventArgs e)
        {
            Tabla = "REVISION";
            cargarRegistro(Tabla, RevisionID, a.FechaMovimiento);
            Tabla = "ALIMENTACION";
            cargarRegistro(Tabla, AlimentacionID, a.FechaMovimiento);
        }

        private void cbcOrdenFechas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbcOrdenFechas.SelectedItem == null) return;

            string ordenSeleccionado = cbcOrdenFechas.SelectedItem.ToString();

            // Ordenar ambos DataGridViews
            if (dgvFechasA.Columns.Count > 1 && dgvFechasA.Rows.Count > 0)
            {
                orden(dgvFechasA, dgvFechasA.Columns[1], ordenSeleccionado);
            }

            if (dgvFechasR.Columns.Count > 1 && dgvFechasR.Rows.Count > 0)
            {
                orden(dgvFechasR, dgvFechasR.Columns[1], ordenSeleccionado);
            }


        }

        private void dgvFechasR_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                RevisionID = Convert.ToInt32(dgvFechasR.Rows[e.RowIndex].Cells[0].Value);
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }

        }

        private void btnBorrarRevision_Click(object sender, EventArgs e)
        {
            if (RevisionID == 0)
            {
                MessageBox.Show("Selecciona una fecha de revisión.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Tabla = "REVISION";
                borrarFecha(Tabla, RevisionID);
                fechas.Clear();
                dgvFechasA.ClearSelection();
                cargarRegistro(Tabla, RevisionID, a.FechaMovimiento);
                FormVerApiarios.ActualizarTabla?.Invoke();
            }

        }

        private void btnBorrarAlimentacion_Click(object sender, EventArgs e)
        {
            if (AlimentacionID == 0)
            {
                MessageBox.Show("Selecciona una fecha de alimentación.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Tabla = "ALIMENTACION";
                borrarFecha(Tabla, AlimentacionID);
                fechas.Clear();
                dgvFechasA.ClearSelection();
                cargarRegistro(Tabla, AlimentacionID, a.FechaMovimiento);
                FormVerApiarios.ActualizarTabla?.Invoke();
            }

        }

        private void dgvFechasA_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                AlimentacionID = Convert.ToInt32((dgvFechasA.Rows[e.RowIndex].Cells[0].Value));
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }

        }

        private void FormApiarioFecha_Load(object sender, EventArgs e)
        {

            dgvFechasA.CurrentCell = null;
            dgvFechasR.CurrentCell = null;

        }

        private void dgvFechasR_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }
    }
}
