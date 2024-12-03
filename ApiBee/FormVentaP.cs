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

namespace ApiBee
{
    public partial class FormVentaP : Form
    {
        //variable que no permite que el MessageBox del evento closing se ejecute y se agrega la variable count
        private bool val = false;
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

        private void AgregarRenglon()
        {
            consecutivoDet();
            dgvVenta.Rows.Clear(); // Limpia los renglones del DataGridView

            try
            {

                string producto = cbxProductoVe.Text; // Obtener el texto seleccionado del ComboBox
                decimal importe = Convert.ToDecimal(txtTotalProductoVe.Text); // Convertir el importe a decimal
                int cantidad = (int)nudCantidadProductoVe.Value; // Obtener el valor del NumericUpDown
                decimal precioUnitario = Convert.ToDecimal(txtPrecioProductoVe.Text); // Convertir el precio unitario a decimal

                // Agregar el renglón al DataGridView
                dgvVenta.Rows.Add(IdRenglon, producto, cantidad, precioUnitario, importe);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al procesar la venta: " + ex.Message);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Por favor, revisa los campos. Hubo un error en el formato: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se produjo un error inesperado: " + ex.Message);
            }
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
            validarAgregar();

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
    }
}
