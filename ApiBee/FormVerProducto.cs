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
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace ApiBee
{
    public partial class FormVerProducto : Form
    {
        string iIdp = "";
        public static Action ActualizarDgvPr;

        public FormVerProducto()
        {
            InitializeComponent();
            CargarPro();
            ActualizarDgvPr = RefrescarTabla;
            dgvPr.ClearSelection();
        }


        //- - - - - - - - - MÉTODOS
        private void CargarPro()
        {

            using (SqlConnection connection = new SqlConnection(Clases.clConexion.conexion.miconexion))
            {
                // Query para seleccionar las columnas necesarias de la tabla CLIENTE
                string query = "SELECT ID_PRODUCTO, NOMBRE, FORMATOP, UNIDADP, CANTIDAD,  PRECIO_UNITARIO FROM PRODUCTO";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();

                try
                {
                    connection.Open();
                    adapter.Fill(dataTable);

                    // Mapeo de columnas del DataTable a las columnas del DataGridView
                    idpr.DataPropertyName = "ID_PRODUCTO";
                    nombrep.DataPropertyName = "NOMBRE";
                    ColumnFormato.DataPropertyName = "FORMATOP";
                    ColumnCa.DataPropertyName = "CANTIDAD";
                    ColumnUnidad.DataPropertyName = "UNIDADP";
                    preciounitariop.DataPropertyName = "PRECIO_UNITARIO";

                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvPr.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos: " + ex.Message);
                }
            }

        }

        private void RefrescarTabla()
        {
            CargarPro();
        }


        //- - - - - - - - - EVENTOS
        private void FormVerProducto_Load(object sender, EventArgs e)
        {
            CargarPro();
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

        private void dgvPr_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                iIdp = (dgvPr.Rows[e.RowIndex].Cells["idpr"].Value).ToString();
            }
            catch
            {

            }
        }

        //- - - - - - - - - PENDIENTES
        //inhabilitar
        //stock
        //filtrow de busqieda
        

    }
}
