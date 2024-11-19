using ApiBee.Clases;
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
        bool activo = true;
        clCliente c = new clCliente();
        public static Action ActualizarTabla; //para el caso crear
        public FormVerClientes()
        {
            InitializeComponent();
            CargarDatos();
            ActualizarTabla = RefrescarTabla;
            dgvCL.ClearSelection();
        }


        //- - - - - - - - - MÉTODOS

        private void CargarDatos()
        {
            dgvCL.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "SELECT ID_CLIENTE, NOMBRE, APELLIDO, EMPRESA, RFC, PUESTO, RAZON_SOCIAL, NUMERO_TELEFONICO, EMAIL, FECHA_INGRESO FROM CLIENTE";
            SqlDataReader reader;
            
            try
                {
                    con.Open();
                    //adapter.Fill(dataTable);
                    reader = cmd.ExecuteReader();
                    while (reader.Read())
                {// Mapeo de columnas del DataTable a las columnas del DataGridView
                    string idCliente = reader.GetString(0); // ID_CLIENTE
                    string nombre = reader.GetString(1);              // NOMBRE
                    string apellido = reader.GetString(2);            // APELLIDO
                    string empresa = reader.GetString(3);             // EMPRESA
                    string rfc = reader.GetString(4);                 // RFC
                    string puesto = reader.GetString(5);              // PUESTO
                    string razonSocial = reader.GetString(6);         // RAZON_SOCIAL
                    string numeroTelefonico = reader.GetString(7);    // NUMERO_TELEFONICO
                    string email = reader.GetString(8);               // EMAIL
                    DateTime fechaIngreso = reader.GetDateTime(9);    // FECHA_INGRESO

                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvCL.Rows.Add(
                    idCliente,
                    nombre,
                    apellido,
                    fechaIngreso,
                    empresa,
                    puesto,
                    razonSocial,
                    rfc,
                    numeroTelefonico,
                    email
                    
                    );
                }
                reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos: " + ex.Message);
                }
            finally
            {
                con.Close();
            }
        }

        private void Condenar(string idCliente) //cambia el estado del cliente
        {
            activo = false;
            idCliente = iIdcte;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE CLIENTE SET ACTIVO = @Activo WHERE ID_CLIENTE = @IdCliente";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@IdCliente", idCliente); // Usar el parámetro idCliente

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        private void Matar(string idCliente)
        {
            iIdcte = idCliente;
            if (activo == false)
            {
                // Después de inhabilitarlo, actualiza la vista del DataGridView
                foreach (DataGridViewRow row in dgvCL.Rows)
                {
                    if (row.Cells["ColumnIdCliente"].Value != null && row.Cells["ColumnIdCliente"].Value.ToString() == idCliente)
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
            if (e.RowIndex >= 0 && dgvCL.Rows[e.RowIndex].Cells["ColumnIdCliente"].Value != null)
            {
                iIdcte = dgvCL.Rows[e.RowIndex].Cells["ColumnIdCliente"].Value.ToString();
            }
        }

        private void dgvCL_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonInhabilitarCliente_Click(object sender, EventArgs e)
        {
            DialogResult Inhabilitar = MessageBox.Show(
           "¿Desea inhabilitar el registro?",
           "Advertencia",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Exclamation
       );

            if (Inhabilitar == DialogResult.Yes)
            {
                Condenar(iIdcte);
                Matar(iIdcte);
            }
            else
            {

            }
        }





        //- - - - - - - - - PENDIENTES

        //recuerda la fila invisible del inicio, mexicanadaa

        //filtros de búsquedaa
        //inhabilitarE
        



    }
}
