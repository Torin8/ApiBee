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
        int iIdcte;
        bool activo = true;
        clCliente c = new clCliente();
        public static Action ActualizarTabla; //para el caso crear
        string dato = "%%"; //para fitlro
        clCliente r = new clCliente();
        public FormVerClientes()
        {
            InitializeComponent();
            CargarDatos();
            ActualizarTabla = RefrescarTabla;
            dgvCL.ClearSelection();

            //para filtro
            cbxBuscarPorCL.Text = "ID";
            cbxVerCL.Text = "Habilitados";
            cbxOrdenarCL.Text = "ID";
            cbxOrdenPr.Text = "Ascendente";
            cargar(dato);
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
                    int idCliente = Convert.ToInt32(reader.GetValue(0)); // ID_CLIENTE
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

        private void Condenar(int idCliente) //cambia el estado del cliente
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

        private void Matar(int idCliente)
        {
            iIdcte = idCliente;
            if (activo == false)
            {
                // Después de inhabilitarlo, actualiza la vista del DataGridView
                foreach (DataGridViewRow row in dgvCL.Rows)
                {
                    if (row.Cells["ColumnIdCliente"].Value != null && Convert.ToInt32(row.Cells["ColumnIdCliente"].Value) == idCliente)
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

        //filtros

        private void cargar(string dato)
        {

            dgvCL.Rows.Clear();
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
                    r.Nombre1 = reader.GetString(0);                   
                    r.Apellido1 = reader.GetString(1);                    
                    r.Empresa1 = reader.GetString(2);  
                    r.RFC1 = reader.GetString(3);  
                    r.Puesto1 = reader.GetString(4);                   
                    r.RazonSocial1 = reader.GetString(5);               
                    r.NumeroTelefonico1 = reader.GetString(6);
                    r.Email1 = reader.GetString(7);
                    r.FechaIngreso1 = reader.GetDateTime(8);
                    r.Estado1 = reader.GetString(9);
                    

                    dgvCL.Rows.Add(r.Nombre1, r.Apellido1, r.Empresa1, r.RFC1, r.Puesto1, r.RazonSocial1, r.NumeroTelefonico1, r.Email1, r.FechaIngreso1, r.Estado1);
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
            return "SELECT * FROM CLIENTE where " + buscarPor() + " LIKE '" + dato.ToString() + "'" + " and " + verClientes() + " " + orden();

        }

        private string verClientes()
        {
            switch (cbxVerCL.Text)
            {
                case "Inhabilitados": return "ACTIVO = 0";
                case "Habilitados": return "ACTIVO > 0";
                case "Con Empresa":
                case "Sin Empresa":
                default: return "ACTIVO > 0"; // Valor por defecto (habilitados)
            }

        }

        private string orden()
        {
            switch (cbxOrdenPr.Text)
            {
                case "Ascendente": return "ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return "ORDER BY " + ordenarPor() + " DESC";
                default: return ""; // Si no hay un orden especificado
            }
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarCL.Text)
            {
                case "Nombre": return "NOMBRE";
                case "Contenido": return "APELLIDO";
                case "Precio Unitario": return "EMPRESA";
                case "Unidad": return "RFC";
                case "Formato": return "PUESTO";
                case "Razón Social": return "RAZON_SOCIAL";
                case "Número Telefónico": return "NUMERO_TELEFONICO";
                case "Correo Electrónico": return "EMAIL";
                case "Fecha de Ingreso": return "FECHA_INGRESO";
                case "Estado": return "ESTADO";
            }
            return "";
        }

        private string buscarPor()
        {
            switch (cbxBuscarPorCL.Text)
            {
                case "Nombre": return "NOMBRE";
                case "Contenido": return "APELLIDO";
                case "Precio Unitario": return "EMPRESA";
                case "Unidad": return "RFC";
                case "Formato": return "PUESTO";
                case "Razón Social": return "RAZON_SOCIAL";
                case "Número Telefónico": return "NUMERO_TELEFONICO";
                case "Correo Electrónico": return "EMAIL";
                case "Fecha de Ingreso": return "FECHA_INGRESO";
                case "Estado": return "ESTADO";
                default: return "";
            }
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
                iIdcte = Convert.ToInt32(dgvCL.Rows[e.RowIndex].Cells["ColumnIdCliente"].Value);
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
