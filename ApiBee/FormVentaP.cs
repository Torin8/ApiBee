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
        private int count = 0;
        public FormVentaP()
        {
            InitializeComponent();
            cargarCliente();
            cargarProducto();
            cbxProductoVe.SelectedIndex = -1;
            cbxClienteVe.SelectedIndex = -1;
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
            Clases.clCliente re = new Clases.clCliente();
            cbxClienteVe.DataSource = re.cargarCliente();
            cbxClienteVe.DisplayMember = "nombre";
            cbxClienteVe.ValueMember = "id_cliente";
        }

        private void ventaTemporal()
        {

        }

        private bool validarAgregar()
        {
            if (cbxClienteVe.Text == "" | cbxProductoVe.Text == "")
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

        private void FormVentaP_Load(object sender, EventArgs e)
        {

        }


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
    }
}
