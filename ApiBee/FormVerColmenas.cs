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
    public partial class FormVerColmenas : Form
    {
        public FormVerColmenas()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            using (SqlConnection connection = new SqlConnection(Clases.clConexion.conexion.miconexion))
            {
                // Query para seleccionar las columnas necesarias de la tabla COLMENA
                string query = "SELECT ID_COLMENA, FECHA_REVISION AS FECHA_AGREGADO, ID_APIARIO AS LUGAR_APIARIO, DIVISION AS ORIGEN, CAPACIDAD AS BASTIDORES, REINA, ALZA, ESTADO FROM COLMENA";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();

                try
                {
                    connection.Open();
                    adapter.Fill(dataTable);

                    // Mapeo de columnas del DataTable a las columnas del DataGridView
                    ColumnIdColmena.DataPropertyName = "ID_COLMENA";
                    ColumnFechaAgregado.DataPropertyName = "FECHA_AGREGADO";
                    ColumnLugarApiario.DataPropertyName = "LUGAR_APIARIO";
                    ColumnOrigen.DataPropertyName = "ORIGEN";
                    ColumnBastidores.DataPropertyName = "BASTIDORES";
                    ColumnReina.DataPropertyName = "REINA";
                    ColumnAlza.DataPropertyName = "ALZA";
                    ColumnEstado.DataPropertyName = "ESTADO";

                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvCo.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos: " + ex.Message);
                }
            }
        }



        private void dataGridViewColmenas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonEditarColmena_Click(object sender, EventArgs e)
        {
            FormColmenaEditar formColmenaEditar = new FormColmenaEditar();
            formColmenaEditar.Show();
        }

        private void FormVerColmenas_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }
    }
}
