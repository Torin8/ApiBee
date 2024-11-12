using ApiBee.clasesT;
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
            dgvCL.ClearSelection();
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

        private void Condenar(int idCliente, bool activo) //cambia el estado del cliente
        {
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE CLIENTE SET ACTIVO = @Activo WHERE ID_CLIENTE = @IdCliente";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo ? 1 : 0);
                    command.Parameters.AddWithValue("@IdCliente", idCliente);

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        private void Matar() //inhabilita el cliente cuando ya está condenado
        {
            if (dgvCL.SelectedRows.Count > 0)
            {
                // Captura el ID del cliente de la fila seleccionada
                int idCliente = Convert.ToInt32(dgvCL.SelectedRows[0].Cells["ColumnIdCliente"].Value);

                // Llama al método para actualizar en la base de datos
                Condenar(idCliente, false);

                // Después de inhabilitarlo, actualiza la vista del DataGridView
                foreach (DataGridViewRow row in dgvCL.Rows)
                {
                    if (Convert.ToInt32(row.Cells["ColumnIdCliente"].Value) == idCliente)
                    {
                        // Oculta la fila inhabilitada
                        row.Visible = false;
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente para inhabilitar.");
            }
        }

        private void RefrescarTabla()
        {
            // Aquí va la lógica para recargar los datos en dgvCL
            // Por ejemplo, si tienes un método CargarClientes() para llenar el DataGridView:
            CargarDatos();
        }


        //- - - - - - - - - EVENTOS

        private void buttonEditarCliente_Click(object sender, EventArgs e)
        {
            
            FormClienteEditar formClienteEditar = new FormClienteEditar(iIdcte);

            formClienteEditar.RegistroEditado += RefrescarTabla;

            formClienteEditar.Show(); //para que abra el form editar
        }

        private void FormVerClientes_Load(object sender, EventArgs e)
        {
            CargarDatos();
            dgvCL.ClearSelection();
        }

        private void dgvCL_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                iIdcte = (dgvCL.Rows[e.RowIndex].Cells["ColumnIdCliente"].Value).ToString();
            }
            catch
            {

            }
        }

        private void dgvCL_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonInhabilitarCliente_Click(object sender, EventArgs e)
        {
            Matar();
        }





        //- - - - - - - - - PENDIENTES

        //cuando se edita, se vuelve a abrir todo el programa
        //(se ve dos veces o más)??? pero es en el form editar


        //filtros de búsquedaa
        //inhabilitar



    }
}
