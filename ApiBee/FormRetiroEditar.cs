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
    public partial class FormRetiroEditar : Form
    {
        FormRetiro retiro = new FormRetiro();
        string sidRetiro;
        public FormRetiroEditar(string idRetiro)
        {
            
            InitializeComponent();
            cargarClientes();
            sidRetiro = idRetiro;
            cargarDatos(sidRetiro);
        }

        private void cargarClientes()
        {
            clCliente  clientes = new clCliente();
            cbxClienteRt.DataSource = clientes.cargarCliente();
            cbxClienteRt.DisplayMember = "nombre";
            cbxClienteRt.ValueMember = "id_cliente";
        }
        private void cargarDatos(string idRetiro)
        {
            string query = "SELECT * FROM RETIRO WHERE ID_RETIRO = '"+idRetiro+"'";
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader rdr;

            try
            {
                con.Open();
                rdr = cmd.ExecuteReader();
                if(rdr.Read())
                {
                    //cbxClienteRt.ValueMember = Convert.ToString(rdr.GetString(1));
                    txtLugarRt.Text = Convert.ToString(rdr.GetString(2));
                    dtpFechaRt.Value = Convert.ToDateTime(rdr.GetDateTime(3));
                    nudNumEnjambresRt.Value = Convert.ToDecimal(rdr.GetValue(4));
                    txtEstructuraRt.Text = Convert.ToString(rdr.GetValue(5));
                    txtAvanceRt.Text = Convert.ToString(rdr.GetString(6));
                    cbxEstadoRt.Text = Convert.ToString(rdr.GetString(7));
                    chkCobradoRt.Checked = Convert.ToBoolean(rdr.GetBoolean(8));
                    nudMontoRt.Value = Convert.ToDecimal(rdr.GetDecimal(9));
                    nudMontoExtraRt.Value = Convert.ToDecimal(rdr.GetDecimal(10));
                }
                rdr.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { con.Close(); }

            if(nudMontoExtraRt.Value > 0) { chkFacturaRt.Checked = true; }
        }

        private void actualizar()
        {

        }

        private void FormRetiroEditar_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardarRt_Click(object sender, EventArgs e)
        {

        }
    }
}
