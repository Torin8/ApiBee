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
    public partial class FormVentaDetalle : Form
    {

        int iIdv; //id de la venta
        public FormVentaDetalle(int VenSelec)
        {
            InitializeComponent();
            iIdv = VenSelec;//apiario seleciconado
            dgvDetalleVe.ClearSelection();
            cargar();
        }
        clVenta r = new clVenta();

        //- - - - - - - - - metodos

        private void cargar()
        {
            
            dgvDetalleVe.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "SELECT * from VentaDetalle where id_venta = '"+ iIdv +"'";
            SqlDataReader reader;
            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    r.IdRenglon11 = Convert.ToInt32(reader["ID_renglon"]);
                    r.Idp1 = Convert.ToInt32(reader.GetValue(4));
                    r.PrecioUnitario11 = reader.GetDecimal(2);
                    r.Cantidad11 = Convert.ToInt32(reader.GetValue(1));
                    r.Total = reader.GetDecimal(3);
                    labelRegistrarVenta.Text = "Detalles de venta [ " + Convert.ToInt32(reader.GetValue(5)) + " ]";

                    dgvDetalleVe.Rows.Add(r.IdVenta1, r.Idp1, r.PrecioUnitario11, r.Cantidad11, r.Total);
                }
                reader.Close();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }

        }
    }
}
