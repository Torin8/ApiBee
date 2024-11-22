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
using static ApiBee.Clases.clConexion;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace ApiBee
{
    public partial class FormVerColmenas : Form
    {
        int iIdcol; //toma el id de la colmena
        int iIdcoldead; //id de colmena que ya está muerta
        bool activo = true;
        int Idapia; //id del apiario
        string numbasti;
        string estado;
        string dato = ""; //para fitlro
        clColmena r = new clColmena();


        public FormVerColmenas(int ApSelec)
        {
            InitializeComponent();
            Idapia = ApSelec;//apiario seleciconado
            dgvCo.ClearSelection();
            CargarDatos();
            //iIdcol = Convert.ToInt32(dgvCo.Rows[0].Cells["ColumnIdColmena"].Value);
            //numbasti = dgvCo.Rows[0].Cells["ColumnBastidores"].Value.ToString();
            //estado = dgvCo.Rows[0].Cells["ColumnEstado"].Value.ToString();


            //para filtro
            cbxBuscarPorCo.Text = "ID";
            cbxVerCo.Text = "Habilitadas";
            cbxOrdenarCo.Text = "ID";
            cbxOrdenCo.Text = "Ascendente";
            cargar(dato);
        }


        //- - - - - - - - - MÉTODOS

        private void CargarDatos()
        {
            dgvCo.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "SELECT C.ID_COLMENA,C.ID_APIARIO, C.FECHA_CREACION, C.REINA, " +
                    "C.BASTIDORES, C.ALZA, C.ESTADO, C.ORIGEN, " +
                    "A.NOMBRE AS NOMBRE_APIARIO FROM COLMENA C JOIN APIARIO " +
                    "A ON C.ID_APIARIO = A.ID_APIARIO WHERE A.ID_APIARIO = '" + Idapia + "'";
            SqlDataReader reader;

            try
            {
                con.Open();
                //adapter.Fill(dataTable);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    // Mapeo de columnas del DataReader a las columnas del DataGridView
                    string idColmena = reader.GetString(0);            // ID_COLMENA
                    string idApiario = reader.GetString(1);            // ID_APIARIO
                    DateTime fechaCreacion = reader.GetDateTime(2);    // FECHA_CREACION
                    bool reina = reader.GetBoolean(3);                 // REINA
                    int bastidores = reader.GetInt32(4);               // BASTIDORES
                    bool alza = reader.GetBoolean(5);                  // ALZA
                    string estado = reader.GetString(6);               // ESTADO
                    string origen = reader.GetString(7);               // ORIGEN
                    string nombreApiario = reader.GetString(8);        // NOMBRE_APIARIO


                    // Añadir los valores al DataGridView
                    dgvCo.Rows.Add(
                        idColmena,
                        idApiario,
                        nombreApiario,
                        fechaCreacion.ToString("dd/MM/yyyy"),
                        origen,
                        bastidores,
                        estado,
                        reina,
                        alza
                    );
                    lbColmenasDe.Text = "Colmenas del Apiario " + nombreApiario;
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

        public void refrescar()
        {
            cargar(dato);
        } //este método debería llevarlo a apiario, ordenarle que cierra el vercolmenas y lo vuelva a abrir

        private void Condenar(int idC)
        {
            activo = false;
            idC = iIdcol;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE COLMENA SET ACTIVO = @Activo WHERE ID_COLMENA = @IdC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@IdC", idC); // Usar el parámetro idCliente

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        private void Matar(int idC)
        {
            iIdcol = idC;
            if (activo == false)
            {
                // Después de inhabilitarlo, actualiza la vista del DataGridView
                foreach (DataGridViewRow row in dgvCo.Rows)
                {
                    if (row.Cells["ColumnIdColmena"].Value != null && Convert.ToInt32(row.Cells["ColumnIdColmena"].Value) == idC)
                    {
                        // Oculta la fila inhabilitada
                        row.Visible = false;
                        break;
                    }
                }
            }
        }

        private void Revivir(int idC)
        {
            activo = true;
            idC = iIdcol;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE COLMENA SET ACTIVO = @Activo WHERE ID_COLMENA = @IdColmena";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@IdColmena", idC);

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        //filtros

        private void cargar(string dato)
        {

            dgvCo.Rows.Clear();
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

                    r.IdColmena1 = Convert.ToInt32(reader.GetValue(0));           // ID_COLMENA
                    //id apiario
                    r.FechaCreacion1 = reader.GetDateTime(2);    // FECHA_CREACION
                    r.Reina1 = reader.GetBoolean(3);                 // REINA
                    r.Bastidores1 = reader.GetInt32(4);               // BASTIDORES
                    r.Alza1 = reader.GetBoolean(5);                  // ALZA
                    r.Estado1 = reader.GetString(6);               // ESTADO
                    r.Origen1 = reader.GetString(7);               // ORIGEN
                    //r.NombreApiario = reader.GetString(8);        // NOMBRE_APIARIO

                    dgvCo.Rows.Add(r.IdColmena1, r.FechaCreacion1, r.Reina1, r.Bastidores1, r.Alza1, r.Estado1, r.Origen1);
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
            return "SELECT * FROM COLMENA where " + buscarPor() + " LIKE '" + dato.ToString() + "'" + " and " + verProductos() + " " + orden();
            //return ""SELECT C.ID_COLMENA,C.ID_APIARIO, C.FECHA_CREACION, C.REINA, " +
            //"C.BASTIDORES, C.ALZA, C.ESTADO, C.ORIGEN, " +
            // "A.NOMBRE AS NOMBRE_APIARIO FROM COLMENA C JOIN APIARIO " +
            //"A ON C.ID_APIARIO = A.ID_APIARIO where " + buscarPor() + " LIKE '" + dato.ToString() + "'" + " and " + verProductos() + " " + orden();
        }

        private string verProductos()
        {
            switch (cbxVerCo.Text)
            {
                case "Inhabilitadas": return "ACTIVO = 0";
                case "Habilitadas": return "ACTIVO = 1";
                case "Con Reina": return "REINA = 1 AND ACTIVO = 1";
                case "Sin Reina": return "REINA = 0 AND ACTIVO = 1";
                case "Con Alza": return "ALZA = 1 aND ACTIVO = 1";
                case "Sin Alza": return "ALZA = 0 AND ACTIVO = 1";
                default: return "ACTIVO = 1"; // Valor por defecto (habilitados)
            }

        }

        private string orden()
        {
            switch (cbxOrdenCo.Text)
            {
                case "Ascendente": return "ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return "ORDER BY " + ordenarPor() + " DESC";
                default: return ""; // Si no hay un orden especificado
            }
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarCo.Text)
            {
                case "Alza": return "ALZA";
                case "Bastidores": return "BASTIDORES";
                case "Estado": return "UNIDADP";
                case "Fecha de Creación": return "FECHA_CREACION";
                case "ID": return "ID_COLMENA";
                case "Origen": return "ORIGEN";
                case "Reina": return "REINA";
            }
            return "";
        }

        private string buscarPor()
        {
            switch (cbxBuscarPorCo.Text)
            {
                case "Alza": return "ALZA";
                case "Bastidores": return "BASTIDORES";
                case "Estado": return "UNIDADP";
                case "Fecha de Creación": return "FECHA_CREACION";
                case "ID": return "ID_COLMENA";
                case "Origen": return "ORIGEN";
                case "Reina": return "REINA";
                default: return "";
            }
        }

        //- - - - - - - - - EVENTOS

        private void FormVerColmenas_Load(object sender, EventArgs e)
        {
            InitializeComponent();
            CargarDatos();
            dgvCo.ClearSelection();
        }

        private void buttonEditarColmena_Click(object sender, EventArgs e)
        {
            dgvCo.ClearSelection();
            if (estado == "Eliminada")
            {
                FormColmenaEditar formColmenaEditar = new FormColmenaEditar(iIdcoldead);
                formColmenaEditar.RegistroEditado += refrescar;
                formColmenaEditar.Show();
            }
            else
            {
                FormColmenaEditar formColmenaEditar = new FormColmenaEditar(iIdcol);
                //formColmenaEditar.RegistroEditado += CargarDatos; //para el caso editar
                formColmenaEditar.RegistroEditado += refrescar;
                formColmenaEditar.Show();
            }
        }

        private void dgvCo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvCo.ClearSelection();
            if (e.RowIndex >= 0 && dgvCo.Rows[e.RowIndex].Cells["ColumnIdColmena"].Value != null)
            {
                iIdcol = Convert.ToInt32(dgvCo.Rows[e.RowIndex].Cells["ColumnIdColmena"].Value);
                iIdcoldead = Convert.ToInt32(dgvCo.Rows[e.RowIndex].Cells["ColumnIdColmena"].Value);
                numbasti = dgvCo.Rows[e.RowIndex].Cells["ColumnBastidores"].Value.ToString();
                estado = dgvCo.Rows[e.RowIndex].Cells["ColumnEstado"].Value.ToString();
            }
        }

        private void buttonDivision_Click(object sender, EventArgs e)
        {

            int coldivi = iIdcol; //TOMA EL ID de la colmena dividida
            string Division = "División";
            if (Convert.ToInt32(numbasti) < 2)
            {
                MessageBox.Show("Cantidad de bastidores insuficientes para dividir.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (estado == "Eliminada")
            {
                MessageBox.Show("Imposible dividir una colmena muerta o eliminada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                FormColmena formColmena = new FormColmena(coldivi);
                formColmena.Show();
            }


        } //Botón dividir

        private void labelRegistrarP_Click(object sender, EventArgs e)
        {

        }

        private void buttonInhabilitarColmena_Click(object sender, EventArgs e)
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
                    Condenar(iIdcol);
                    Matar(iIdcol);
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

        private void dgvCo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            iIdcol = Convert.ToInt32(dgvCo.Rows[e.RowIndex].Cells["ColumnIdColmena"].Value);

            if (cbxVerCo.Text == "Inhabilitadas")
            {
                DialogResult Habilitar = MessageBox.Show(
           "¿Desea habilitar el registro?",
           "Advertencia",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Exclamation
            );

                if (Habilitar == DialogResult.Yes)
                {
                    Revivir(iIdcol);
                    refrescar();
                }
                else
                {

                }
            }
            else { }
        }


        //filtros
        private void txtBuscarCo_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = txtBuscarCo.Text;
            cargar(dato);
        }

        private void cbxVerCo_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarCo.Text;
            cargar(dato);
        }

        private void cbxOrdenarCo_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarCo.Text;
            cargar(dato);
        }

        private void cbxOrdenCo_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarCo.Text;
            cargar(dato);
        }





        //- - - - - - - - - PENDIENTES


        //filtros de búsqueda
        //debería de cambiarse el estado a eliminada cuando se inhabilita?
        //debería sugerir inhabilitar cuando se cambia el estado a eliminada?
        //NO INHABILITA
        //se ve feo abajo
        //opción de abrir todas las colmenas?????
        //No refresca la fakin tabla de los co, quizá deba hacerlo en apiario y no en vcolema


    }
}
