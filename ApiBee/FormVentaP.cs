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
        int totalSt;
        public FormVentaP()
        {
            InitializeComponent();
            cargarProducto();
            cbxProductoVe.SelectedIndex = -1;
            dtpFechaV.MaxDate = DateTime.Today;
            consecutivo();
            consecutivoDet();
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
            cmd.CommandText = "SELECT ISNULL(MAX(ID_renglon), 0)+ 0 as consecutivo FROM VENTADETALLE";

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
            IdRenglon++;
            try
            {
                // Obtener los valores ingresados
                string producto = cbxProductoVe.Text;
                decimal importe = Convert.ToDecimal(txtTotalProductoVe.Text);
                int cantidad = (int)nudCantidadProductoVe.Value;
                decimal precioUnitario = Convert.ToDecimal(txtPrecioProductoVe.Text);

                // Crear y agregar un nuevo renglón a la lista
                var renglon = new VentaRenglon
                {
                    IdRenglon = IdRenglon,
                    Producto = producto,
                    Cantidad = cantidad,
                    PrecioUnitario = precioUnitario,
                    Importe = importe
                };
                renglonesVenta.Add(renglon); // Guardar en la lista

                // Agregar el renglón al DataGridView
                dgvVenta.Rows.Add(renglon.IdRenglon, renglon.Producto, renglon.Cantidad, renglon.PrecioUnitario, renglon.Importe);

                // Calcular el total y mostrarlo
                ActualizarTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ActualizarTotal()
        {
            decimal total = renglonesVenta.Sum(r => r.Importe); // Suma los importes de todos los renglones

            if (chkFacturaVe.Checked)
            {
                total *= 1.16m; // Agrega el 16% de IVA
            }

            txtTotalVe.Text = total.ToString("F2"); // Mostrar el total con 2 decimales
        }

        private bool validarAgregar()
        {
            if (cbxProductoVe.Text == "")
            {
                MessageBox.Show("Rellena los datos obligatorios", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false;
            }

            if (nudCantidadProductoVe.Value == 0)
            {
                MessageBox.Show("Ingresa la cantidad", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false;
            }
            return true;
        }

        private bool validarGuardar()
        {
            if (validarAgregar() == false)
            {
                MessageBox.Show("Agrega mínimo una venta", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false;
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

        //condiciónproducto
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

        //- - - - - - - - EVENTOS

        private void FormVentaP_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (val == false)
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
            validarGuardar();
        }

        private void cbxProductoVe_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string query = "select precio_unitario from PRODUCTO where ID_PRODUCTO = " + cbxProductoVe.SelectedValue + "";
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
            ActualizarTotal();
        }

        private void cbxProductoVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            condicionproducto();
        }

        private void btnBorrarVe_Click(object sender, EventArgs e)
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
                        int nuevoId = IdRenglon;
                        foreach (var renglon in renglonesVenta)
                        {
                            renglon.IdRenglon = nuevoId++;
                        }

                        // Reflejar los cambios en el DataGridView
                        dgvVenta.Rows.Clear();
                        foreach (var renglon in renglonesVenta)
                        {
                            dgvVenta.Rows.Add(renglon.IdRenglon, renglon.Producto, renglon.Cantidad, renglon.PrecioUnitario, renglon.Importe);
                        }

                        // Recalcular el total
                        ActualizarTotal();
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
    }
}
