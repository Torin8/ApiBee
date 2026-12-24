using ApiBee.Clases;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ApiBee
{
    public partial class FormProductoStock : Form
    {
        clProducto p = new clProducto();
        bool guardado;
        int sIdStock;
        int sProductoId;
        public int TOTALST;
    
        public FormProductoStock(int IdProducto)
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            sProductoId = IdProducto;
            clProducto.AsegurarHistorialVentasStock();
            fechaHoy();
            dtpBuscarHastaStock.Value = DateTime.Today;
            dtpBuscarDeStock.Value = ObtenerFechaInicialBusqueda();
            cbxOrdenStock.Text = "Ascendente";
            cargarNombreProducto();
            cargarStock();
            consecutivo();
        }

        private DateTime ObtenerFechaInicialBusqueda()
        {
            DateTime inicioMesActual = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            try
            {
                using (SqlConnection con = new SqlConnection(clConexion.conexion.miconexion))
                using (SqlCommand cmd = new SqlCommand("SELECT MIN(CAST(FECHA_MOVMIENTO AS DATE)) FROM STOCK WHERE ID_PRODUCTO = @IdProducto", con))
                {
                    cmd.Parameters.AddWithValue("@IdProducto", sProductoId);
                    con.Open();
                    object res = cmd.ExecuteScalar();
                    if (res != null && res != DBNull.Value)
                    {
                        DateTime minFecha = Convert.ToDateTime(res).Date;
                        if (minFecha <= DateTime.Today)
                            return minFecha;
                    }
                }
            }
            catch { }
            return inicioMesActual;
        }

        //- - - - - - - - metodos

        private bool validar()
        {
            if (nudStock.Value <= 0)
            {
                MessageBox.Show("Ingresa el stock.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void fechaHoy()
        {
            dtpBuscarDeStock.MaxDate = DateTime.Today;
            dtpBuscarHastaStock.MaxDate = DateTime.Today;
            dtpFechaStock.MaxDate = DateTime.Today;
            dtpFechaStock.Value = DateTime.Today;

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

            string query = "INSERT INTO STOCK (ID_STOCK, ID_PRODUCTO, FECHA_MOVMIENTO, STOCK) " +
                "VALUES (@IdStock, @IdProducto, @Fecha, @Stock)";
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@IdStock", sIdStock);
                    cmd.Parameters.AddWithValue("@IdProducto", sProductoId);
                    cmd.Parameters.AddWithValue("@Fecha", dtpFechaStock.Value.Date.Add(DateTime.Now.TimeOfDay));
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
                    MessageBox.Show("Stock agregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    fechaHoy();
                    nudStock.Value = 0;

                }
            }
        } //para cuando agrega

        private void quitar()
        {

            string query = "INSERT INTO STOCK (ID_STOCK, ID_PRODUCTO, FECHA_MOVMIENTO, STOCK) " +
                "VALUES (@IdStock, @IdProducto, @Fecha, @Stock)";
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@IdStock", sIdStock);
                    cmd.Parameters.AddWithValue("@IdProducto", sProductoId);
                    cmd.Parameters.AddWithValue("@Fecha", dtpFechaStock.Value.Date.Add(DateTime.Now.TimeOfDay));
                    cmd.Parameters.AddWithValue("@Stock", -1 * Convert.ToInt32(nudStock.Value));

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
                    MessageBox.Show("Stock retirado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    fechaHoy();
                    nudStock.Value = 0;

                }
            }
        } //para cuando quita

        

        private void cargarStock()
        {
            if (sProductoId <= 0) return;
            consecutivo();
            dgvStock.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            string dirOrden = orden();
            if (string.IsNullOrEmpty(dirOrden)) dirOrden = "ASC";
            cmd.CommandText = @"SELECT s.ID_STOCK,
                                       s.STOCK,
                                       s.FECHA_MOVMIENTO,
                                       s.ID_VENTA,
                                       CONCAT(c.NOMBRE, ' ', c.APELLIDO) AS CLIENTE
                                FROM STOCK s
                                LEFT JOIN VENTA v ON s.ID_VENTA = v.ID_VENTA
                                LEFT JOIN CLIENTE c ON v.ID_CLIENTE = c.ID_CLIENTE
                                WHERE s.ID_PRODUCTO = @IdProducto
                                  AND CAST(s.FECHA_MOVMIENTO AS DATE) BETWEEN @Desde AND @Hasta
                                ORDER BY CAST(s.FECHA_MOVMIENTO AS DATE) " + dirOrden + ", s.ID_STOCK " + dirOrden;
            cmd.Parameters.AddWithValue("@IdProducto", sProductoId);
            cmd.Parameters.AddWithValue("@Desde", dtpBuscarDeStock.Value.Date);
            cmd.Parameters.AddWithValue("@Hasta", dtpBuscarHastaStock.Value.Date);
            SqlDataReader reader;

            try
            {
                con.Open();

                // Ejecutar la consulta principal para llenar el DataGridView
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    p.stockID = Convert.ToInt32(reader["ID_STOCK"]);
                    p.stock = Convert.ToInt32(reader["STOCK"]);
                    p.fechaStock = Convert.ToDateTime(reader["FECHA_MOVMIENTO"]);

                    string movimiento;
                    if (reader["ID_VENTA"] != DBNull.Value)
                    {
                        int idVenta = Convert.ToInt32(reader["ID_VENTA"]);
                        string cliente = reader["CLIENTE"] != DBNull.Value ? reader["CLIENTE"].ToString().Trim() : "";
                        string prefijo = p.stock > 0 ? $"Cancelación Venta #{idVenta}" : $"Venta #{idVenta}";
                        movimiento = string.IsNullOrEmpty(cliente)
                            ? prefijo
                            : $"{prefijo} - {cliente}";
                    }
                    else if (p.stock >= 0)
                    {
                        movimiento = "Entrada manual";
                    }
                    else
                    {
                        movimiento = "Retiro manual";
                    }

                    string fechaTexto = p.fechaStock.TimeOfDay == TimeSpan.Zero
                        ? p.fechaStock.ToString("dd/MM/yyyy")
                        : p.fechaStock.ToString("dd/MM/yyyy HH:mm:ss");

                    dgvStock.Rows.Add(p.stockID, movimiento, p.stock, fechaTexto);
                }
                reader.Close();

                // Nueva funcionalidad: Calcular el stock total
                cmd.CommandText = "SELECT SUM(STOCK) AS TOTAL_STOCK FROM STOCK WHERE ID_PRODUCTO = @ID_PRODUCTO";
                cmd.Parameters.Clear(); // Limpia parámetros para evitar conflictos
                cmd.Parameters.AddWithValue("@ID_PRODUCTO", sProductoId);

                object totalStock = cmd.ExecuteScalar();
                textBoxStockTotal.Text = totalStock != DBNull.Value ? totalStock.ToString() : "0";

               
                    TOTALST = Convert.ToInt32(textBoxStockTotal.Text);

                
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
                Pintar();
            }
        }

        private void cargarNombreProducto()
        {
            string query = "SELECT NOMBRE FROM PRODUCTO WHERE ID_PRODUCTO = @IdProducto";
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@IdProducto", sProductoId);

                    object resultado = cmd.ExecuteScalar(); // Obtener un solo valor

                    if (resultado != null)
                    {
                        labelRegistrarP.Text = "Stock de " + resultado.ToString(); // Asignar el nombre al label
                    }
                    else
                    {
                        labelRegistrarP.Text = "Stock";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el nombre del producto: {ex.Message}");
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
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

        private void Pintar()
        {
            foreach (DataGridViewRow fila in dgvStock.Rows)
            {
                // Asegúrate de que la columna se llama "ColumnStock"
                if (fila.Cells["ColumnStock"].Value != null &&
                    int.TryParse(fila.Cells["ColumnStock"].Value.ToString(), out int valorStock) &&
                    valorStock < 0)
                {
                    fila.Cells["ColumnStock"].Style.ForeColor = Color.Red; // Fuente roja
                }
                else
                {
                    fila.Cells["ColumnStock"].Style.ForeColor = Color.Black; // Fuente negra (por defecto)
                }
            }
        }

        

        //- - - - - - - - EVENTOS


        private void FormProductoStock_Load(object sender, EventArgs e)
        {
            dgvStock.CurrentCell = null;
        }

        private void btnAgregarStock_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                guardar();
                limpiar();
                cargarStock();
                FormVerProducto.ActualizarDgvPr?.Invoke();
            }
        }

        private void dtpBuscarDeStock_ValueChanged(object sender, EventArgs e)
        {
            cargarStock();
        }

        private void dtpBuscarHastaStock_ValueChanged(object sender, EventArgs e)
        {
            cargarStock();
        }

        private void cbxOrdenStock_SelectedIndexChanged(object sender, EventArgs e)
        {
            cargarStock();
        }

        private void btnInhabilitarStock_Click(object sender, EventArgs e)
        {
            if (!validar())
            {
                
            }
            else if (TOTALST >= nudStock.Value)
            {
                quitar();
                limpiar();
                cargarStock();
                FormVerProducto.ActualizarDgvPr?.Invoke();
            }
            else
            {
                MessageBox.Show("El total del stock excede el valor permitido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudStock.Value = 0;
            }
            

        }

        private void FormProductoStock_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

      
    }
}
