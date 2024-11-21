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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ApiBee
{
    public partial class FormProductoStock : Form
    {
        clProducto p = new clProducto();
        bool guardado;
        int sIdStock;
        int sProductoId;
        public FormProductoStock(int IdProducto)
        {
            InitializeComponent();
            fechaHoy();
            sProductoId = IdProducto;
        }

        private bool validar()
        {
            if (nudStock.Value <= 0)
            {
                MessageBox.Show("Ingresa el stock", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void fechaHoy()
        {
            dtpFechaStock.MaxDate = DateTime.Today;
            dtpBuscarDeStock.MaxDate = DateTime.Today;
            dtpBuscarHastaStock.MaxDate = DateTime.Today;
            dtpFechaStock.Value = DateTime.Today;
            dtpBuscarDeStock.Value = DateTime.Today;
            dtpBuscarHastaStock.Value = DateTime.Today;

        }

        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_STOCK), 0)+ 1 as consecutivo FROM STOCK";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIdStock = dr.GetInt32(0);
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo obtener el folio " + ex.Message);

            }
            finally
            {
                con.Close();

            }
        }

        private void guardar()
        {
            consecutivo();
            string query = "INSERT INTO STOCK (ID_STOCK, ID_PRODUCTO, FECHA_MOVIMIENTO, STOCK) " +
                "VALUES (@IdStock, @IdProducto, @Fecha, @Stock)";
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@IdStock", sIdStock);
                    cmd.Parameters.AddWithValue("@IdProducto", sProductoId);
                    cmd.Parameters.AddWithValue("@Fecha", dtpFechaStock.Value);
                    cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(nudStock.Value));

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    // Verificar si el registro fue insertado
                    if (filasAfectadas > 0)
                    {
                        guardado = true;

                    }
                }


            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                    MessageBox.Show("Producto registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    fechaHoy();
                    nudStock.Value = 0;

                }
            }
        }
        private void cargarStock()
        {
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "SELECT * FROM STOCK WHERE ID_PRODUCTO = " + sProductoId + " AND " +
                "FECHA_MOVIMIENTO BETWEEN '" + dtpBuscarDeStock.Value.ToString("yyyy-MM-dd") + "' AND " +
                "'" + dtpBuscarHastaStock.Value.ToString("yyyy-MM-dd") + "' ORDER BY FECHA_MOVIMIENTO " + orden();
            SqlDataReader reader;

            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    p.stock = Convert.ToInt32(reader["STOCK"]);
                    p.fechaStock = Convert.ToDateTime(reader["FECHA_MOVIMIENTO"]);
                    dgvStock.Rows.Add(p.stock, p.fechaStock);
                }
                reader.Close();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }
        }

        private string orden()
        {
            switch (cbxOrdenStock.Text)
            {
                case "Ascendente": return "ASC";
                case "Descendente": return "DESC";
                default: return "";
            }
        }

        private void limpiar()
        {
            nudStock.Value = 0;
        }

        private void FormProductoStock_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregarStock_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                guardar();
                limpiar();
            }
        }
    }
}
