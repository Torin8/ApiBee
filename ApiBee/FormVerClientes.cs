using ApiBee.Clases;
using ApiBee.clasesT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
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
        public static Action ActualizarTabla; //para el caso crear
        string dato = ""; //para fitlro

        clCliente r = new clCliente();
        public FormVerClientes()
        {
            InitializeComponent();

            ActualizarTabla = RefrescarTabla;
            dgvCL.ClearSelection();

            //para filtro
            cbxBuscarPorCL.Text = "Nombre";
            cbxVerCL.Text = "Habilitados";
            cbxOrdenarCL.Text = "Nombre";
            cbxOrdenPr.Text = "Ascendente";
            cargar(dato);
        }


        //- - - - - - - - - MÉTODOS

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
            cargar(dato);
        }

        private void Revivir(int idCliente)
        {
            activo = true;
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

        private void cambioBtn()
        {
            if (cbxVerCL.Text == "Inhabilitados")
            {
                btnHabilitar.Location = new Point(127, 4);
                btnHabilitar.Visible = true;
                buttonInhabilitarCliente.Visible = false;
                buttonInhabilitarCliente.Location = new Point(287, 4);
            }
            else
            {
                btnHabilitar.Location = new Point(287, 4);
                btnHabilitar.Visible = false;
                buttonInhabilitarCliente.Visible = true;
                buttonInhabilitarCliente.Location = new Point(127, 3);
            }
        }

        //filtros

        private void cargar(string dato)
        {

            dgvCL.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = filtros();
            cmd.Parameters.Add("@dato", System.Data.SqlDbType.NVarChar, 200).Value = dato;
            SqlDataReader reader;
            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    r.IdCliente1 = Convert.ToInt32(reader["ID_Cliente"]);
                    r.Nombre1 = reader.GetString(1);
                    r.Apellido1 = reader.GetString(2);
                    r.Empresa1 = reader.GetString(3);
                    r.RFC1 = reader.GetString(4);
                    r.Puesto1 = reader.GetString(5);
                    r.RazonSocial1 = reader.GetString(6);
                    r.NumeroTelefonico1 = reader.GetString(7);
                    r.Email1 = reader.GetString(8);
                    r.FechaIngreso1 = reader.GetDateTime(9);
                    r.Activo = reader.GetBoolean(10);
                    activo = reader.GetBoolean(10);

                    dgvCL.Rows.Add(r.IdCliente1, r.Nombre1, r.Apellido1, r.FechaIngreso1.ToString("dd/MM/yyyy"), r.Empresa1, r.Puesto1, r.RazonSocial1, r.RFC1, r.NumeroTelefonico1, r.Email1);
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
            return "SELECT ID_CLIENTE, NOMBRE, APELLIDO, EMPRESA, RFC, PUESTO, RAZON_SOCIAL, NUMERO_TELEFONICO, EMAIL, FECHA_INGRESO, ACTIVO FROM CLIENTE where " + buscarPor() + " LIKE '%' + @dato + '%'" + " and " + verClientes() + " " + orden();

        }

        private string verClientes()
        {
            switch (cbxVerCL.Text)
            {
                case "Inhabilitados": return "ACTIVO = 0";
                case "Habilitados": return "ACTIVO = 1";
                case "Con empresa": return "ACTIVO = 1 AND EMPRESA <> ''";
                case "Sin empresa": return "ACTIVO = 1 AND EMPRESA = ''";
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
                case "Apellido": return "APELLIDO";
                case "Empresa": return "EMPRESA";
                case "RFC": return "RFC";
                case "Puesto": return "PUESTO";
                case "Razón Social": return "RAZON_SOCIAL";
                case "Teléfono": return "NUMERO_TELEFONICO";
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
            if(iIdcte > 0)
            {
                FormClienteEditar formClienteEditar = new FormClienteEditar(iIdcte);

                formClienteEditar.RegistroEditado += RefrescarTabla;

                formClienteEditar.Show(); //para que abra el form editar
            }
            else
            {
                MessageBox.Show("Seleccione un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

           
        }

        private void FormVerClientes_Load(object sender, EventArgs e)
        {
            cargar(dato);
            dgvCL.CurrentCell = null;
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
                    Condenar(iIdcte);
                    Matar(iIdcte);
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

        private void dgvCL_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && dgvCL.Rows[e.RowIndex].Cells["ColumnIdCliente"].Value != null)
            {
                iIdcte = Convert.ToInt32(dgvCL.Rows[e.RowIndex].Cells["ColumnIdCliente"].Value);
            }

            if (cbxVerCL.Text == "Inhabilitados")
            {
                DialogResult Habilitar = MessageBox.Show(
           "¿Desea habilitar el registro?",
           "Advertencia",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Exclamation
            );

                if (Habilitar == DialogResult.Yes)
                {
                    Revivir(iIdcte);
                    RefrescarTabla();
                }
                else
                {

                }
            }
            else { }
        }

        //filtros
        private void txtBuscarCL_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = txtBuscarCL.Text;
            cargar(dato);
        }

        private void cbxVerCL_SelectedIndexChanged(object sender, EventArgs e)
        {
            cambioBtn();
            dato = txtBuscarCL.Text;
            cargar(dato);
        }

        private void cbxOrdenarCL_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarCL.Text;
            cargar(dato);
        }

        private void cbxOrdenPr_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarCL.Text;
            cargar(dato);
        }

        private void btnHabilitar_Click(object sender, EventArgs e)
        {
            if(iIdcte > 0)
            {
                Revivir(iIdcte);
                cargar(dato);
            }
            else
            {
                MessageBox.Show("Seleccione un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }








        //- - - - - - - - - PENDIENTES

        //recuerda la fila invisible del inicio, mexicanadaa

    }
}
