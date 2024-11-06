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
    public partial class FormVerClientes : Form
    {
        string iIdcte = "";
        public FormVerClientes()
        {
            InitializeComponent();
            CargarDatos();
        }


        //- - - - - - - - - MÉTODOS

        private void CargarDatos()
        {
            using (SqlConnection connection = new SqlConnection(Clases.clConexion.conexion.miconexion))
            {
                // Query para seleccionar las columnas necesarias de la tabla CLIENTE
                string query = "SELECT ID_CLIENTE, NOMBRE, APELLIDO, EMPRESA, RFC, PUESTO, RAZON_SOCIAL, NUMERO_TELEFONICO, EMAIL, FECHA_INGRESO FROM CLIENTE";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();

                try
                {
                    connection.Open();
                    adapter.Fill(dataTable);

                    // Mapeo de columnas del DataTable a las columnas del DataGridView
                    ColumnIdCliente.DataPropertyName = "ID_CLIENTE";
                    ColumnNombreCliente.DataPropertyName = "NOMBRE";
                    ColumnApellido.DataPropertyName = "APELLIDO";
                    ColumnEmpresa.DataPropertyName = "EMPRESA";
                    ColumnPuestoCliente.DataPropertyName = "PUESTO";
                    ColumnRazonSocial.DataPropertyName = "RAZON_SOCIAL";
                    ColumnRFC.DataPropertyName = "RFC";
                    ColumnTelCliente.DataPropertyName = "NUMERO_TELEFONICO";
                    ColumnCorreoCliente.DataPropertyName = "EMAIL";
                    ColumnFechaIngreso.DataPropertyName = "FECHA_INGRESO";

                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvCL.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos: " + ex.Message);
                }
            }
        }


        //- - - - - - - - - EVENTOS

        private void buttonEditarCliente_Click(object sender, EventArgs e)
        {
            FormClienteEditar formClienteEditar = new FormClienteEditar(iIdcte);
            formClienteEditar.Show();
        }

        private void FormVerClientes_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void dgvCL_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                iIdcte = (dgvCL.Rows[e.RowIndex].Cells[0].Value).ToString();
            }
            catch
            {

            }
        }

        private void dgvCL_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //- - - - - - - - - PENDIENTES

        
        //filtros de búsqueda
        



    }
}
