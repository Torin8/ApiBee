using ApiBee.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ApiBee.Clases.clVenta;

namespace ApiBee
{
    public partial class FormVentaP : Form
    {
        //variable que no permite que el MessageBox del evento closing se ejecute y se agrega la variable count
        private bool val = false;
        bool cliente = false;
        private int count = 0; //para medir cuantas veces se ha hecho un registro
        int IdRenglon;
        int IdVen;
        int IdFac;
        int sIdStock;
        decimal iva;
        int TOTALSTa; // variable que representa el stock del producto agregado al momento
        bool primerren = false;
        bool guardado = false;
        private int stockTemporal = 0;
        public event Action Registrado;


        public FormVentaP()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            clProducto.AsegurarHistorialVentasStock();
            cargarProducto();
            cbxProductoVe.SelectedIndex = -1;
            dtpFechaV.MaxDate = DateTime.Today;
            dtpFechaV.Value = DateTime.Today;
            consecutivo();
            consecutivoDet();
            txtStock.Text = "Stock";

        }

        private void cargarProducto()
        {
            Clases.clProducto producto = new Clases.clProducto();
            cbxProductoVe.DataSource = producto.cargarProducto();
            cbxProductoVe.DisplayMember = "nombre";
            cbxProductoVe.ValueMember = "id_producto";


        }

        private void cargarCliente()
        {
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("SELECT CONCAT(NOMBRE, ' ', APELLIDO) AS NombreCompleto FROM CLIENTE WHERE ID_CLIENTE = @IdCliente", con);
            SqlDataReader dr;
            cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text);
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNombreCliente.Text = dr["NombreCompleto"].ToString();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_vENTA), 0)+ 1 as consecutivo FROM VENTA";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    IdVen = dr.GetInt32(0);
                    labelRegistrarVenta.Text = "Agregar venta [ " + IdVen + " ]";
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

        private void consecutivoF()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_Factura), 0)+ 1 as consecutivo FROM FACTURA";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read() || chkFacturaVe.Checked == true)
                {
                    IdFac = dr.GetInt32(0);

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


        private void consecutivoDet()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_renglon), 0)+ 1 as consecutivo FROM VENTADETALLE";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    IdRenglon = dr.GetInt32(0);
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

        private List<VentaRenglon> renglonesVenta = new List<VentaRenglon>();
        private void AgregarRenglon()
        {
            if (dgvVenta.Rows.Count > 0)
            {
                // Obtener el valor del último registro de la columna "ColumnIdVentaDetalle"
                var lastValue = dgvVenta.Rows[dgvVenta.Rows.Count - 1].Cells["ColumnIdVentaDetalle"].Value;

                // Convertir el valor a entero y sumar 1
                if (lastValue != null && int.TryParse(lastValue.ToString(), out int lastId))
                {
                    IdRenglon = lastId + 1;
                }
            }
            try
            {
                // Obtener los valores ingresados
                string producto = cbxProductoVe.Text;
                int idprod = Convert.ToInt32(cbxProductoVe.SelectedValue);
                decimal importe = Convert.ToDecimal(txtTotalProductoVe.Text);
                int cantidad = (int)nudCantidadProductoVe.Value;
                decimal precioUnitario = Convert.ToDecimal(txtPrecioProductoVe.Text);

                // Crear y agregar un nuevo renglón a la lista
                var renglon = new VentaRenglon(IdRenglon, producto, idprod, cantidad, precioUnitario, importe);

                renglonesVenta.Add(renglon); // Guardar en la lista

                // Agregar el renglón al DataGridView
                dgvVenta.Rows.Add(renglon.IdRenglon, renglon.Producto, renglon.idp, renglon.PrecioUnitario, renglon.Cantidad, renglon.Importe);

                // Calcular el total y mostrarlo
                ActualizarTotal();

                primerren = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public bool Guardar()
        {
            guardado = false;
            string cadenaConexion = Clases.clConexion.conexion.miconexion;
            consecutivo();
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Consulta SQL para insertar en la tabla PRODUCTO
                    string queryp = @"INSERT INTO VENTA
                    (ID_venta, ID_FACTURA, FECHA, TOTAL, ID_CLIENTE, ACTIVO) 
                    VALUES 
                    (@Idv, @Idf, @Fecha, @Total, @Idc, @ACT)";

                    using (SqlCommand cmd = new SqlCommand(queryp, con))
                    {
                        // Parámetros para la consulta SQL    
                        cmd.Parameters.AddWithValue("@Idv", System.Data.SqlDbType.Int).Value = IdVen;
                        cmd.Parameters.AddWithValue("@Idf", (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Fecha", dtpFechaV.Value); // Valor del DateTimePicker
                        cmd.Parameters.AddWithValue("@Total", Convert.ToDecimal(txtTotalVe.Text)); // Convertir el texto a decimal
                        cmd.Parameters.AddWithValue("@Idc", int.Parse(txtIdCliente.Text)); // Convertir el texto a entero
                        cmd.Parameters.AddWithValue("@ACT", 1); // Siempre activo (1)
                        // Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Verificar si el registro fue insertado
                        if (filasAfectadas > 0)
                        {
                            guardado = true;

                        }
                    }

                }
                catch (Exception ex)
                {
                    // Manejar excepciones en caso de error
                    Console.WriteLine("Error al guardar el producto: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Venta agregada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormVerVentas.ActualizarTabla?.Invoke();
                        val = true;
                    }
                }
            }

            return guardado;
        }

        private void GuardarRenglon()
        {
            try
            {
                // Cadena de conexión a la base de datos
                using (SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion))
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction()) // Inicia una transacción
                    {
                        try
                        {
                            foreach (var renglon in renglonesVenta)
                            {
                                // Comando SQL para insertar los datos en la tabla VENTADETALLE
                                string query = @"INSERT INTO VENTADETALLE 
                                         (ID_RENGLON, UNIDADES_VENDIDAS, PRECIO_PRODUCTO, IMPORTE, ID_PRODUCTO, ID_VENTA) 
                                         VALUES (@IdRenglon, @Cantidad, @PrecioUnitario, @Importe, @IdProducto, @IdVenta)";

                                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                                {
                                    // Asignar parámetros
                                    cmd.Parameters.AddWithValue("@IdRenglon", renglon.IdRenglon);
                                    cmd.Parameters.AddWithValue("@Cantidad", renglon.Cantidad);
                                    cmd.Parameters.AddWithValue("@PrecioUnitario", renglon.PrecioUnitario);
                                    cmd.Parameters.AddWithValue("@Importe", renglon.Importe);
                                    cmd.Parameters.AddWithValue("@IdProducto", renglon.idp);
                                    cmd.Parameters.AddWithValue("@IdVenta", IdVen); // ID de la venta
                                    //quitarstock(renglon);
                                    // Ejecutar el comando
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Si todo se ejecutó correctamente, confirma la transacción
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            // Si ocurre algún error, se revierte la transacción
                            transaction.Rollback();
                            MessageBox.Show("Error al guardar los renglones: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
            }
        }

        private bool guardarFactura()
        {
            guardado = false;
            string cadenaConexion = Clases.clConexion.conexion.miconexion;
            consecutivoF();
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Consulta SQL para insertar en la tabla PRODUCTO
                    string queryp = @"INSERT INTO FACTURA
                    (ID_FACTURA, FECHA, TOTAL, ID_CLIENTE, ID_VENTA, ACTIVO) 
                    VALUES 
                    (@Idf, @Fecha, @Total, @Idc, @Idv, @ACT)";

                    using (SqlCommand cmd = new SqlCommand(queryp, con))
                    {
                        // Parámetros para la consulta SQL    
                        cmd.Parameters.AddWithValue("@Idv", System.Data.SqlDbType.Int).Value = IdVen;
                        cmd.Parameters.AddWithValue("@Idf", IdFac);
                        cmd.Parameters.AddWithValue("@Fecha", dtpFechaV.Value); // Valor del DateTimePicker
                        cmd.Parameters.AddWithValue("@Total", decimal.Parse(txtTotalVe.Text)); // Convertir el texto a decimal
                        cmd.Parameters.AddWithValue("@Idc", int.Parse(txtIdCliente.Text)); // Convertir el texto a entero
                        cmd.Parameters.AddWithValue("@ACT", 1); // Siempre activo (1)
                        // Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Verificar si el registro fue insertado
                        if (filasAfectadas > 0)
                        {
                            guardado = true;

                        }
                    }

                }
                catch (Exception ex)
                {
                    // Manejar excepciones en caso de error
                    Console.WriteLine("Error al guardar el producto: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        FormVerVentas.ActualizarTabla?.Invoke();
                        val = true;
                    }
                }
            }

            return guardado;
        }

        private void guardarRenglonFactura()
        {
            try
            {
                // Cadena de conexión a la base de datos
                using (SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion))
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction()) // Inicia una transacción
                    {
                        try
                        {
                            foreach (var renglon in renglonesVenta)
                            {
                                // Comando SQL para insertar los datos en la tabla VENTADETALLE
                                string query = @"INSERT INTO FACTURADETALLE 
                                         (ID_RENGLON, UNIDADES_VENDIDAS, PRECIO_PRODUCTO, IMPORTE, ID_PRODUCTO, ID_FACTURA) 
                                         VALUES (@IdRenglon, @Cantidad, @PrecioUnitario, @Importe, @IdProducto, @IdFactura)";

                                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                                {
                                    // Asignar parámetros
                                    cmd.Parameters.AddWithValue("@IdRenglon", renglon.IdRenglon);
                                    cmd.Parameters.AddWithValue("@Cantidad", renglon.Cantidad);
                                    cmd.Parameters.AddWithValue("@PrecioUnitario", renglon.PrecioUnitario);
                                    cmd.Parameters.AddWithValue("@Importe", renglon.Importe);
                                    cmd.Parameters.AddWithValue("@IdProducto", renglon.idp);
                                    cmd.Parameters.AddWithValue("@IdFactura", IdFac); // ID de la venta
                                    // Ejecutar el comando
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Si todo se ejecutó correctamente, confirma la transacción
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            // Si ocurre algún error, se revierte la transacción
                            transaction.Rollback();
                            MessageBox.Show("Error al guardar los renglones: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
            }
        }

        private void ponerFactura()
        {
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            try
            {
                con.Open();
                cmd.CommandText = "UPDATE VENTA SET ID_FACTURA = @IdFactura WHERE ID_VENTA = @IdVenta";
                cmd.Parameters.AddWithValue("@IdFactura", IdFac);
                cmd.Parameters.AddWithValue("@IdVenta", IdVen);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Clases.clLog.Error(ex); }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }

            }
        }

        private void ActualizarTotal()
        {
            decimal total = renglonesVenta.Sum(r => r.Importe); // Suma los importes de todos los renglones

            if (chkFacturaVe.Checked == true)
            {
                iva = total * 0.16m;
                total += iva; // Agrega el 16% de IVA
                txtTotalVe.Text = total.ToString("F2");
                txtIvaVe.Text = iva.ToString("F2");
                txtSubtotalVe.Text = (total - iva).ToString("F2");
            }
            else
            {
                txtTotalVe.Text = total.ToString("F2"); // Mostrar el total con 2 decimales
                txtSubtotalVe.Text = total.ToString("F2");
                txtIvaVe.Text = "0.00";
            }
        }

        private bool validarAgregar()
        {
            if (cbxProductoVe.Text == "")
            {
                MessageBox.Show("Rellena los datos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false;
            }

            if (nudCantidadProductoVe.Value == 0)
            {
                MessageBox.Show("Ingresa la cantidad.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false;
            }
            return true;
        }

        private bool validarGuardar()
        {
            if (primerren == false | dgvVenta.RowCount == 0)
            {
                MessageBox.Show("Agrega mínimo una venta.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false;
            }

            return true;
        }

        private void condicioncliente()
        {
            if (cliente == true)
            {
                txtNombreCliente.Enabled = false;
                txtIdCliente.Enabled = false;
                btnBuscarCliente.Enabled = false;
            }
        }


        private void cargarStock()
        {
            using (SqlConnection con = new SqlConnection(clConexion.conexion.miconexion))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    SqlDataReader r;
                    try
                    {
                        con.Open();

                        if (cbxProductoVe.SelectedValue != null && int.TryParse(cbxProductoVe.SelectedValue.ToString(), out int idProducto))
                        {
                            // Consultar stock en la base de datos
                            cmd.CommandText = "SELECT SUM(STOCK) AS TOTAL_STOCK FROM STOCK WHERE ID_PRODUCTO = @IdProducto";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@IdProducto", idProducto);

                            r = cmd.ExecuteReader();
                            int stockBD = 0;

                            if (r.Read())
                            {
                                stockBD = r["TOTAL_STOCK"] != DBNull.Value ? Convert.ToInt32(r["TOTAL_STOCK"]) : 0;
                            }
                            r.Close();

                            // Calcular stock temporal basado en las filas activas en dgvVenta
                            stockTemporal = 0;

                            foreach (DataGridViewRow row in dgvVenta.Rows)
                            {
                                if (row.Cells["ColumnIdP"].Value != null &&
                                    Convert.ToInt32(row.Cells["ColumnIdP"].Value) == idProducto)
                                {
                                    stockTemporal += Convert.ToInt32(row.Cells["ColumnCantidadVenta"].Value);
                                }
                            }

                            // Ajustar el stock total con base en el cálculo temporal
                            TOTALSTa = stockBD - stockTemporal;

                            // Log para depuración
                            Console.WriteLine($"Stock BD: {stockBD}, Stock Temporal: {stockTemporal}, Stock Final: {TOTALSTa}");

                            txtStock.Text = TOTALSTa.ToString();
                        }
                        else
                        {
                            txtStock.Text = "0"; // Sin producto seleccionado
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error al cargar el stock: " + ex.Message);
                    }
                }
            }
        }


        private void condicionproducto()
        {
            if (cbxProductoVe.Text == "")
            {
                nudCantidadProductoVe.Enabled = false;
            }
            else
            {
                nudCantidadProductoVe.Enabled = true;
            }
        }

        private void limpiarDet()
        {
            // Limpia el ComboBox
            cbxProductoVe.SelectedIndex = -1;

            // Limpia el TextBox del precio
            txtPrecioProductoVe.Clear();


        }

        private void limpiarRenglones()
        {
            try
            {
                // Verificar si hay una fila seleccionada
                if (dgvVenta.CurrentRow != null)
                {
                    // Obtener el IdRenglon de la fila seleccionada
                    int idSeleccionado = Convert.ToInt32(dgvVenta.CurrentRow.Cells["ColumnIdVentaDetalle"].Value);

                    // Eliminar el renglón de la lista en memoria
                    var renglonAEliminar = renglonesVenta.FirstOrDefault(r => r.IdRenglon == idSeleccionado);
                    if (renglonesVenta.Remove(renglonAEliminar)) // Si fue eliminado con éxito
                    {
                        // Eliminar la fila del DataGridView
                        dgvVenta.Rows.Remove(dgvVenta.CurrentRow);

                        // Reorganizar los IdRenglon en la lista
                        consecutivoDet();
                        int nuevoId = IdRenglon;
                        foreach (var renglon in renglonesVenta)
                        {
                            renglon.IdRenglon = nuevoId++;
                        }

                        // Actualizar DataGridView con la lista restante
                        dgvVenta.Rows.Clear();
                        foreach (var renglon in renglonesVenta)
                        {
                            dgvVenta.Rows.Add(renglon.IdRenglon, renglon.Producto, renglon.idp, renglon.PrecioUnitario, renglon.Cantidad, renglon.Importe);
                        }

                        // Recalcular el total
                        ActualizarTotal();

                        // *** Forzar la recarga del stock basado en el producto seleccionado ***
                        if (cbxProductoVe.SelectedValue != null)
                        {
                            cargarStock();
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el renglón.");
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona un renglón para borrar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar borrar el renglón: " + ex.Message);
            }
        }

        private void limpiarCampos()
        {
            dtpFechaV.Value = DateTime.Today;
            txtIdCliente.Clear();
            txtNombreCliente.Clear();
            cbxProductoVe.SelectedIndex = -1;
            txtPrecioProductoVe.Clear();
            nudCantidadProductoVe.Value = 0;
            txtTotalProductoVe.Clear();
            chkFacturaVe.Checked = false;
            txtTotalVe.Clear();
        }

        private void consecutivoSt()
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

        private void quitarstock(VentaRenglon renglon)
        {
            consecutivoSt();
            string query = "INSERT INTO STOCK (ID_STOCK, ID_PRODUCTO, FECHA_MOVMIENTO, STOCK) " +
                "VALUES (@IdStock, @IdProducto, @Fecha, @Stock)";
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@IdStock", sIdStock);
                    cmd.Parameters.AddWithValue("@IdProducto", renglon.idp);
                    cmd.Parameters.AddWithValue("@Fecha", dtpFechaV.Value);
                    cmd.Parameters.AddWithValue("@Stock", -1 * renglon.Cantidad);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void condicionstock()
        {
            if (TOTALSTa < nudCantidadProductoVe.Value)
            {
                MessageBox.Show("Stock insuficiente: " + TOTALSTa + ".", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                nudCantidadProductoVe.Value = 0;
            }
            else { }
        }

        //- - - - - - - - EVENTOS

        private void FormVentaP_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (val == true || cbxProductoVe.SelectedItem != null || !string.IsNullOrEmpty(txtNombreCliente.Text))
            {
                //Pregunta al usuario si desea cerrar el form
                DialogResult CerrarForm = MessageBox.Show("¿Desea cerrar esta ventana? Los datos no se guardarán", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (CerrarForm == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void btnAgregarVe_Click(object sender, EventArgs e)
        {
            if (validarAgregar())
            {
                AgregarRenglon();
                if (!string.IsNullOrWhiteSpace(txtIdCliente.Text))
                {
                    cliente = true;
                }
                else
                {
                    cliente = false;
                }

                condicioncliente();
                limpiarDet();
            }
            else
            {
                condicioncliente();
            }


        }

        private void btnGuardarVe_Click(object sender, EventArgs e)
        {
            if (txtIdCliente.Text == "")
            {
                MessageBox.Show("Seleccione un cliente.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (validarGuardar() == true)
                {
                    Guardar();
                    GuardarRenglon();
                    if (chkFacturaVe.Checked == true)
                    {
                        guardarFactura();
                        guardarRenglonFactura();
                        ponerFactura();
                    }
                    limpiarRenglones();
                    limpiarCampos();

                    // Invocar el evento para actualizar la tabla en FormVerVentas y FormVerProducto
                    FormVerVentas.ActualizarTabla?.Invoke();
                    FormVerProducto.ActualizarDgvPr?.Invoke();
                }
            }

        }

        private void cbxProductoVe_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string query = "select precio_unitario from PRODUCTO where ID_PRODUCTO = " + Clases.clSql.Entero(cbxProductoVe.SelectedValue) + "";
            using (SqlConnection conn = new SqlConnection(Clases.clConexion.conexion.miconexion))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader;

                try
                {
                    conn.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtPrecioProductoVe.Text = reader["PRECIO_UNITARIO"].ToString();
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
                finally
                {
                    conn.Close();

                }
            }
        }

        private void nudCantidadProductoVe_ValueChanged(object sender, EventArgs e)
        {
            decimal total = nudCantidadProductoVe.Value * decimal.Parse(txtPrecioProductoVe.Text);
            txtTotalProductoVe.Text = total.ToString();
            condicionstock();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            Clases.clCliente obe = new Clases.clCliente();
            clConexion conexion = new clConexion();
            if (conexion.Execute(obe.buscarCliente(), 0, obe.buscarClienteCombo()) == true)
            {
                if (conexion.FieldValue != "")
                {
                    txtIdCliente.Text = conexion.FieldValue;
                    cargarCliente();
                }
            }
        }

        private void chkFacturaVe_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFacturaVe.Checked == true)
            {
                ActualizarTotal();
                consecutivoF();
            }
            else
            {
                IdFac = 0;
                ActualizarTotal();
            }
        }

        private void cbxProductoVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            condicionproducto();
            cargarStock();
            nudCantidadProductoVe.Value = 0;
        }

        private void btnBorrarVe_Click(object sender, EventArgs e)
        {
            limpiarRenglones();
        }

        private void nudCantidadProductoVe_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Si el usuario presiona una tecla numérica o borra
            if (char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back || nudCantidadProductoVe.Value == null)
            {
                // Simular la tecla Enter
                SendKeys.Send("{ENTER}");
            }
        }

        private void FormVentaP_Load(object sender, EventArgs e)
        {
            dgvVenta.CurrentCell = null;
        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            FormCliente formCliente = new FormCliente();
            formCliente.ShowDialog();
        }
    }
}
