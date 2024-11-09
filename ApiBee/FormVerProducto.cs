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
    public partial class FormVerProducto : Form
    {
        public FormVerProducto()
        {
            InitializeComponent();
            CargarDatos();
            dgvPr.ClearSelection();
        }


        //- - - - - - - - - MÉTODOS
        private void CargarDatos()
        {
            using (SqlConnection connection = new SqlConnection(Clases.clConexion.conexion.miconexion))
            {
                // Query para seleccionar las columnas necesarias de la tabla PRODUCTO, incluyendo detalles de presentación
                string query = @"
                    SELECT 
                        P.ID_PRODUCTO, 
                        P.NOMBRE, 
                        P.PRECIO_UNITARIO, 
                        PR.FORMATO AS FORMATO, 
                        PR.UNIDAD AS UNIDAD, 
                        P.CANTIDAD AS CANTIDAD_STOCK 
                    FROM PRODUCTO P
                    INNER JOIN PRESENTACION PR ON P.ID_PRESENTACION = PR.ID_PRESENTACION";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();

                try
                {
                    connection.Open();
                    adapter.Fill(dataTable);

                    // Mapeo de columnas del DataTable a las columnas del DataGridView
                    idpr.DataPropertyName = "ID_PRODUCTO";
                    nombrep.DataPropertyName = "NOMBRE";
                    preciounitariop.DataPropertyName = "PRECIO_UNITARIO";
                    ColumnFormato.DataPropertyName = "FORMATO";
                    ColumnUnidad.DataPropertyName = "UNIDAD";
                    cantidadstockp.DataPropertyName = "CANTIDAD_STOCK";

                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvPr.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos: " + ex.Message);
                }
            }
        }



        //- - - - - - - - - EVENTOS
        private void FormVerProducto_Load(object sender, EventArgs e)
        {
            CargarDatos();
            dgvPr.ClearSelection();
        }

        private void buttonStockProducto_Click(object sender, EventArgs e)
        {
            FormProductoStock formProductoStock = new FormProductoStock();
            formProductoStock.Show();
        }

        private void dgvPr_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        //- - - - - - - - - PENDIENTES
            //Primero que guarde producto, después ver esto

    }
}
