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
        string iIdcol = ""; //toma el id de la colmena
        string Idapia;
        public FormVerColmenas(string ApSelec)
        {
            InitializeComponent();
            Idapia = ApSelec;//apiario seleciconado
            dgvCo.ClearSelection();

            
            CargarDatos();

            
        }


        //- - - - - - - - - MÉTODOS

        private void CargarDatos()
        {
            try
            {
                DataTable dataTable = new DataTable();

                string query = "SELECT C.ID_COLMENA,C.ID_APIARIO, C.FECHA_CREACION, C.REINA, " +
                    "C.BASTIDORES, C.ALZA, C.ESTADO, C.ORIGEN, " +
                    "A.NOMBRE AS NOMBRE_APIARIO FROM COLMENA C JOIN APIARIO " +
                    "A ON C.ID_APIARIO = A.ID_APIARIO WHERE A.ID_APIARIO = '" + Idapia + "'";

                using (SqlConnection connection = new SqlConnection(Clases.clConexion.conexion.miconexion))
                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(dataTable);
                }

                // Crear columnas adicionales para mostrar "Sí" o "No"
                dataTable.Columns.Add("ReinaText", typeof(string));
                dataTable.Columns.Add("AlzaText", typeof(string));

                // Mapeo de columnas del DataTable a las columnas del DataGridView
                ColumnIdColmena.DataPropertyName = "ID_COLMENA";
                ColumnIdApiario.DataPropertyName = "ID_APIARIO"; //ID APIARIO
                ColumnFechaAgregado.DataPropertyName = "FECHA_CREACION";
                ColumnReina.DataPropertyName = "ReinaText"; // Usar columna de texto
                ColumnBastidores.DataPropertyName = "BASTIDORES";
                ColumnAlza.DataPropertyName = "AlzaText";   // Usar columna de texto
                ColumnEstado.DataPropertyName = "ESTADO";
                ColumnOrigen.DataPropertyName = "ORIGEN";
                ColumnLugarApiario.DataPropertyName = "NOMBRE_APIARIO"; //VER el nombre del apiario






                // Asignar el DataTable al DataGridView
                dgvCo.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }  //metodo MIO

        private void CargarDatos0()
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
                    // Mapeo de columnas del DataReader a las columnas del DataGridView
                    string idColmena = reader.GetString(0);       // ID_COLMENA
                    string idApiario = reader.GetString(1);       // ID_APIARIO
                    DateTime fechaCreacion = reader.GetDateTime(2);  // FECHA_CREACION
                    bool reina = reader.GetBoolean(3);            // REINA
                    int bastidores = reader.GetInt32(4);         // BASTIDORES
                    bool alza = reader.GetBoolean(5);             // ALZA
                    char estado = reader.GetChar(6);              // ESTADO
                    char origen = reader.GetChar(7);              // ORIGEN
                    string nombreApiario = reader.GetString(8);   // NOMBRE_APIARIO

                    // Añadir los valores al DataGridView
                    dgvCo.Rows.Add(
                        idColmena,
                        idApiario,
                        nombreApiario,
                        fechaCreacion.ToString("dd/MM/yyyy"),
                        reina ? "Sí" : "No",  // Mostrar Sí/No para Reina
                        bastidores,
                        alza ? "Sí" : "No",   // Mostrar Sí/No para Alza
                        estado.ToString(),    // Mostrar el valor de Estado
                        origen.ToString()     // Mostrar el valor de Origen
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
        } //metodo hector

        //restabasti() el método que hará que al dividir se reste un bastidor de la colmena
        //original


        //- - - - - - - - - EVENTOS

        //Carga
        private void FormVerColmenas_Load(object sender, EventArgs e)
        {
            InitializeComponent();
            dgvCo.ClearSelection();
            
            
            

            CargarDatos();

            
        }

        //Botón editar
        private void buttonEditarColmena_Click(object sender, EventArgs e)
        {
            FormColmenaEditar formColmenaEditar = new FormColmenaEditar(iIdcol);
            formColmenaEditar.Show();

        }

        //celda de tabla
        private void dgvCo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvCo.ClearSelection();
            try
            {
                iIdcol = (dgvCo.Rows[e.RowIndex].Cells["ColumnIdColmena"].Value).ToString(); 
            }
            catch
            {

            }
        }

        //Botón dividir
        private void buttonDivision_Click(object sender, EventArgs e)
        {

            string coldivi = iIdcol.ToString(); //TOMA EL ID de la colmena dividida
            string Division = "División";
            FormColmena formColmena = new FormColmena(Division);
            formColmena.Show();
        }



        //- - - - - - - - - PENDIENTES

        //al dividir tengo que hacer que la colmena de la que se dividió se le reste un bastidor
        //filtros de búsqueda
        //Inhabilitar
        //si una colmena está eliminada, al editarla debe deshabilitarse el estado y además prohibiri que se divida (???)
        //se ve raro cuando recarga la tabla
        //se ve feo abajo
        //opción de abrir todas las colmenas?????
        //REFRESCAR LA TABLAAAA
        //poner en un txt el apiario perteneciente en vez de ponerlo en la tabla??s
        //que seleccione la primera fila de buenas a primeras

    }
}
