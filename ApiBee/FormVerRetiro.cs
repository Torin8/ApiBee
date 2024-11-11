using ApiBee.Clases;
using ApiBee.clasesT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormVerRetiro : Form
    {
        clRetiro r = new clRetiro();
        string idRetiro;
        public FormVerRetiro()
        {
            InitializeComponent();
            cargar();

        }
        private void cargar()
        {
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "select * from retiro";
            SqlDataReader reader;
            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    r.RetiroID = reader.GetValue(0).ToString();
                    r.ClienteID = reader.GetValue(1).ToString();
                    r.UbicacionRetiro = reader.GetValue(2).ToString();
                    r.FechaRetiro = Convert.ToDateTime(reader.GetValue(3));
                    r.NumeroEnjambres = reader.GetInt32(4);
                    r.Estructura = reader.GetValue(5).ToString();
                    r.GradoAvance = reader.GetString(6).ToString();
                    r.Estatus = Convert.ToChar(reader.GetValue(7));
                    r.Cobrado = Convert.ToBoolean(reader.GetValue(8));
                    r.MontoAdquirido = reader.GetDecimal(9);
                    r.MontoExtra = reader.GetDecimal(10);
                    r.Factura = reader.GetDecimal(11);
                    dgvRt.Rows.Add(r.RetiroID, r.ClienteID, r.FechaRetiro, r.NumeroEnjambres, r.UbicacionRetiro, r.Estructura, r.GradoAvance, r.Estatus, r.Cobrado, r.Factura, r.MontoAdquirido, r.MontoExtra);
                }

            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
        }

        private void cargarRetiros()
        {
            string query = "SELECT * FROM RETIRO";
            using (SqlConnection conn = new SqlConnection(clConexion.conexion.miconexion))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dataTable = new DataTable();
                try
                {
                    conn.Open();
                    adapter.Fill(dataTable);

                    // Mapeo de columnas del DataTable a las columnas del DataGridView
                    ColumnIdRetiro.DataPropertyName = "ID_RETIRO";
                    ColumnCliente.DataPropertyName = "ID_CLIENTE";
                    ColumnFecha.DataPropertyName = "FECHA_RETIRO";
                    ColumnEnjambresRetirados.DataPropertyName = "NUMERO_ENJAMBRES";
                    ColumnUbicacion.DataPropertyName = "UBICACION";
                    ColumnEstructura.DataPropertyName = "ESTRUCTURA";
                    ColumnGradoAvance.DataPropertyName = "GRADO_AVANCE";
                    ColumnEstatus.DataPropertyName = "ESTATUS";
                    ColumnCobrado.DataPropertyName = "COBRADO";
                    ColumnMontoAdquirido.DataPropertyName = "MONTO_ADQUIRIDO";
                    ColumnMontoExtra.DataPropertyName = "DINERO_EXTRA";
                    ColumnFactura.DataPropertyName = "FACTURA";

                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvRt.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos: " + ex.Message);
                }

            }
        }

        private void buscar(string dato)
        {
            dgvRt.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "SELECT * FROM RETIRO WHERE ID_RETIRO LIKE '"+ dato.ToString() + "' or id_cliente like '" + dato.ToString() + "' or ubicacion like '" + dato.ToString()
                + "' or monto_adquirido like '" + dato.ToString()+"'";
            SqlDataReader reader;
            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    r.RetiroID = reader.GetValue(0).ToString();
                    r.ClienteID = reader.GetValue(1).ToString();
                    r.UbicacionRetiro = reader.GetValue(2).ToString();
                    r.FechaRetiro = Convert.ToDateTime(reader.GetValue(3));
                    r.NumeroEnjambres = reader.GetInt32(4);
                    r.Estructura = reader.GetValue(5).ToString();
                    r.GradoAvance = reader.GetString(6).ToString();
                    r.Estatus = Convert.ToChar(reader.GetValue(7));
                    r.Cobrado = Convert.ToBoolean(reader.GetValue(8));
                    r.MontoAdquirido = reader.GetDecimal(9);
                    r.MontoExtra = reader.GetDecimal(10);
                    r.Factura = reader.GetDecimal(11);
                    dgvRt.Rows.Add(r.RetiroID, r.ClienteID, r.FechaRetiro, r.NumeroEnjambres, r.UbicacionRetiro, r.Estructura, r.GradoAvance, r.Estatus, r.Cobrado, r.Factura, r.MontoAdquirido, r.MontoExtra);
                }

            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
            if(txtBuscarRt.Text == "")
            {
                cargar();
            }
        }

        private void FormVerRetiro_Load(object sender, EventArgs e)
        {

        }


        private void buttonEditarRetiro_Click(object sender, EventArgs e)
        {
            if (idRetiro == null)
            {
                MessageBox.Show("Selecciona un retiro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                FormRetiroEditar formRetiroEditar = new FormRetiroEditar(idRetiro);
                formRetiroEditar.Show();

            }

        }

        private void dgvRt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idRetiro = (dgvRt.Rows[e.RowIndex].Cells[0].Value).ToString();
        }

        private void txtBuscarRt_KeyDown(object sender, KeyEventArgs e)
        {
            string dato = "%"+txtBuscarRt.Text+"%";
            buscar(dato);
        }
    }
}
/*Pendiente
 -Programar campo ver retiros
-Programar campo ordenar por
-programar orden
  */
