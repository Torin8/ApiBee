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

            dgvPr.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "SELECT ID_PRODUCTO, NOMBRE, FORMATOP, UNIDADP, CANTIDAD,  PRECIO_UNITARIO FROM PRODUCTO";
            SqlDataReader reader;

            try
            {
                con.Open();
                //adapter.Fill(dataTable);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                 // Mapeo de columnas del DataReader a las columnas del DataGridView
                    string idProducto = reader.GetString(0);        // ID_PRODUCTO
                    string nombre = reader.GetString(1);            // NOMBRE
                    string formatoP = reader.GetString(2);          // FORMATOP
                    string unidadP = reader.GetString(3);           // UNIDADP
                    string cantidad = reader.GetString(4);          // CANTIDAD
                    string precioUnitario = reader.GetString(5);    // PRECIO_UNITARIO
                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvPr.Rows.Add(
                idProducto,
                nombre,
                formatoP,
                unidadP,
                cantidad,
                precioUnitario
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
        //filtrow de busqiedaA
        

    }
}
