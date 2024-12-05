using ApiBee.Clases;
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
    public partial class FormVerVentas : Form
    {
        int iIdv;
        bool activo = true;
        public static Action ActualizarTabla; //para el caso crear
        string dato = ""; //para fitlro
        bool fac = false;
        decimal total = 0;
        decimal subtotal = 0;
        clVenta r = new clVenta();
        public FormVerVentas()
        {
            InitializeComponent();
            ActualizarTabla = RefrescarTabla;


            //para filtro
            cbxBuscarPorVe.Text = "ID";
            cbxVerVe.Text = "Habilitadas";
            cbxOrdenarVe.Text = "ID";
            cbxOrdenVe.Text = "Ascendente";
            cargar(dato);
        }

        //- - - - - - - - - - METODOS

        private void Condenar(int idv) //cambia el estado del cliente
        {
            activo = false;
            idv = iIdv;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE venta SET ACTIVO = @Activo WHERE ID_venta = @Idv";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@Idve", idv); // Usar el parámetro idCliente

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        private void Matar(int idv)
        {
            iIdv = idv;
            if (activo == false)
            {
                // Después de inhabilitarlo, actualiza la vista del DataGridView
                foreach (DataGridViewRow row in dgvVe.Rows)
                {
                    if (row.Cells["ColumnId"].Value != null && Convert.ToInt32(row.Cells["ColumnId"].Value) == idv)
                    {
                        // Oculta la fila inhabilitada
                        row.Visible = false;
                        break;
                    }
                }
            }
        }

        private void RefrescarTabla()
        {
            cargar(dato);
        }

        //filtros

        private void cargar(string dato)
        {
            fac = false;
            dgvVe.Rows.Clear();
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
                    r.IdVenta1 = Convert.ToInt32(reader["ID_Venta"]);

                    if (reader.GetValue(1) == DBNull.Value)
                    {
                        r.Factura = 0;
                        if (r.Factura == 0)
                        {
                            r.Nofac = "-";
                        }
                        else
                        {
                            fac = false;
                            r.Nofac = Convert.ToString(r.Factura);
                        }

                    }
                    else
                    { r.Factura = Convert.ToInt32(reader.GetValue(1)); fac = true; }

                    r.Fecha1 = Convert.ToDateTime(reader.GetValue(2));
                    r.Total = reader.GetDecimal(3);
                    total = reader.GetDecimal(3);
                    r.Idc1 = Convert.ToInt32(reader.GetValue(4));
                    r.Activo = reader.GetBoolean(5);
                    if (fac == true)
                    {
                        subtotal = ((total * 100) / 116);
                    }
                    else
                    {
                        subtotal = total;
                    }

                    dgvVe.Rows.Add(r.IdVenta1, r.Fecha1.ToString("dd/MM/yyyy"), r.Idc1, subtotal, r.Nofac, r.Total);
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
            return "SELECT ID_venta, id_factura, fecha, total, id_cliente, ACTIVO FROM venta where " + buscarPor() + " LIKE '%" + dato + "%'" + " and " + verV() + " " + orden();

        }

        private string verV()
        {
            switch (cbxVerVe.Text)
            {
                case "Inhabilitadas": return "ACTIVO = 0" ;
                case "Habilitadas": return "ACTIVO = 1";
                case "Con Factura": return "ACTIVO = 1 AND FACTURA <> ''";
                case "Sin Factura": return "ACTIVO = 1 AND FACTURA = ''";
                default: return "ACTIVO > 0"; // Valor por defecto (habilitados)
            }

        }

        private string orden()
        {
            switch (cbxOrdenVe.Text)
            {
                case "Ascendente": return "ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return "ORDER BY " + ordenarPor() + " DESC";
                default: return ""; // Si no hay un orden especificado
            }
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarVe.Text)
            {
                case "ID": return "ID_VENTA";
                case "FACTURA": return "ID_FACTURA";
                case "FECHA": return "FECHA";
                case "TOTAL": return "TOTAL";
                case "CLIENTE": return "ID_CLIENTE";
            }
            return "";
        }

        private string buscarPor()
        {
            switch (cbxBuscarPorVe.Text)
            {
                case "ID": return "ID_VENTA";
                case "FACTURA": return "ID_FACTURA";
                case "FECHA": return "FECHA";
                case "TOTAL": return "TOTAL";
                case "CLIENTE": return "ID_CLIENTE";
                default: return "";
            }
        }




        private void Revivir(int idv)
        {
            activo = true;
            idv = iIdv;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE venta SET ACTIVO = @Activo WHERE ID_venta = @Idv";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@Idv", idv);

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        //- - - - - - - - - - EVENTOS
        private void buttonEditarVenta_Click(object sender, EventArgs e)
        {

            if (iIdv != 0 & iIdv != null)
            {
                FormVentaDetalle formVD = new FormVentaDetalle(iIdv);
                formVD.Show();
            }

        }

        private void dgvVe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvVe.Rows[e.RowIndex].Cells["ColumnId"].Value != null)
            {
                iIdv = Convert.ToInt32(dgvVe.Rows[e.RowIndex].Cells["ColumnId"].Value);
            }
        }

        private void buttonInhabilitarVenta_Click(object sender, EventArgs e)
        {
            if (activo == true)
            {
                DialogResult Inhabilitar = MessageBox.Show(
                           "¿Desea inhabilitar el registro?",
                           "Advertencia",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Exclamation
                            );

                if (Inhabilitar == DialogResult.Yes)
                {
                    Condenar(iIdv);
                    Matar(iIdv);
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("Este registro ya está inhabilitado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvVe_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvVe.Rows[e.RowIndex].Cells["ColumnId"].Value != null)
            {
                iIdv = Convert.ToInt32(dgvVe.Rows[e.RowIndex].Cells["ColumnId"].Value);
            }

            if (cbxVerVe.Text == "Inhabilitadas")
            {
                DialogResult Habilitar = MessageBox.Show(
           "¿Desea habilitar el registro?",
           "Advertencia",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Exclamation
            );

                if (Habilitar == DialogResult.Yes)
                {
                    Revivir(iIdv);
                    RefrescarTabla();
                }
                else
                {

                }
            }
            else { }
        }

        private void txtBuscarVe_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = txtBuscarVe.Text;
            cargar(dato);
        }

        private void cbxVerVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarVe.Text;
            cargar(dato);
        }

        private void cbxOrdenarVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarVe.Text;
            cargar(dato);
        }

        private void cbxOrdenVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarVe.Text;
            cargar(dato);
        }
    }
}
