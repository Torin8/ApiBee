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
    public partial class FormVerRetiro : Form
    {
        public FormVerRetiro()
        {
            InitializeComponent();
            cargarRetiros();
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

        private void FormVerRetiro_Load(object sender, EventArgs e)
        {

        }


        private void buttonEditarRetiro_Click(object sender, EventArgs e)
        {
            FormRetiroEditar formRetiroEditar = new FormRetiroEditar();
            formRetiroEditar.Show();
        }
    }
}
