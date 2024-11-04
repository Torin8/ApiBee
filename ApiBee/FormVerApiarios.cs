using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace ApiBee
{
    public partial class FormVerApiarios : Form
    {



        public FormVerApiarios()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            using (SqlConnection connection = new SqlConnection(Clases.clConexion.conexion.miconexion))
            {
                string query = "SELECT ID_APIARIO, NOMBRE, UBICACION, CAPACIDAD, FECHA_ENTRADA, DECESOS, RENTA, MONTO_RENTA FROM APIARIO";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();

                try
                {
                    connection.Open();
                    adapter.Fill(dataTable);

                    // Asignación de columnas del DataTable a cada columna del DataGridView
                    idapiario.DataPropertyName = "ID_APIARIO"; //ID
                    nombreapi.DataPropertyName = "NOMBRE"; //Nombre
                    fechadecreacionap.DataPropertyName = "FECHA_ENTRADA"; //Fecha de creación
                    ubicacionap.DataPropertyName = "UBICACION"; //Ubicación
                    capacidadcolmenasap.DataPropertyName = "CAPACIDAD"; //capacidad de colmenas
                    //numero de colmenas
                    //colmenas vivas
                    ColumnColmenasMuertas.DataPropertyName = "DECESOS"; //colmenas muertas
                    //espacios libres
                    //fecha alimentacion
                    //fecha revision
                    ColumnRentado.DataPropertyName = "RENTA";

                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvAp.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos: " + ex.Message);
                }
            }
        }

        private void dataGridViewApiario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            FormVerColmenas formVerColmenas = new FormVerColmenas();
            formVerColmenas.Show();
        }

        private void dataGridViewApiario_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            FormVerColmenas formVerColmenas = new FormVerColmenas();
            formVerColmenas.Show();
        }

        private void buttonEditarApiario_Click(object sender, EventArgs e)
        {
            FormApiarioEditar formApiarioEditar = new FormApiarioEditar();
            formApiarioEditar.Show();
        }

        private void buttonHistorialFechas_Click(object sender, EventArgs e)
        {
            FormApiarioFecha formApiarioFecha = new FormApiarioFecha();
            formApiarioFecha.Show();
        }

        private void buttonVerRenta_Click(object sender, EventArgs e)
        {
            FormVerRenta formVerRenta = new FormVerRenta();
            formVerRenta.Show();
        }
    }
}
