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

namespace ApiBee
{
    public partial class FormVentaDetalle : Form
    {

        int iIdv; //id de la venta
        public FormVentaDetalle(int VenSelec)
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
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
            cmd.CommandText = "SELECT ve.Id_renglon, ve.unidades_vendidas, " +
                "ve.Precio_producto, ve.Importe, ve.Id_Producto, p.nombre, ve.Id_venta, SUM(ve.importe) as total, " +
                "CONCAT(c.NOMBRE, ' ', c.APELLIDO) AS NombreCliente " +
                "from VentaDetalle ve join Producto p on ve.id_producto = p.id_producto " +
                "left join VENTA v on ve.Id_venta = v.ID_VENTA " +
                "left join CLIENTE c on v.ID_CLIENTE = c.ID_CLIENTE " +
                "where ve.id_venta = '" + iIdv + "' " +
                "GROUP BY ve.Id_renglon, ve.unidades_vendidas, ve.Precio_producto, " +
                "ve.Importe, ve.Id_Producto, p.nombre, ve.Id_venta, c.NOMBRE, c.APELLIDO";

            SqlDataReader reader;
            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                decimal totalVenta = 0;
                while (reader.Read())
                {
                    r.IdRenglon11 = Convert.ToInt32(reader["Id_renglon"]);
                    r.Nombrepr = reader["nombre"].ToString();
                    r.PrecioUnitario11 = reader.GetDecimal(2);
                    r.Cantidad11 = Convert.ToInt32(reader.GetValue(1));
                    r.Total = reader.GetDecimal(3);
                    int idVenta = Convert.ToInt32(reader["Id_venta"]);
                    string nombreCliente = reader["NombreCliente"] != DBNull.Value ? reader["NombreCliente"].ToString().Trim() : "";
                    labelRegistrarVenta.Text = string.IsNullOrEmpty(nombreCliente)
                        ? "Detalles de venta [ " + idVenta + " ]"
                        : "Detalles de venta [ " + idVenta + " - " + nombreCliente + " ]";
                    this.Text = string.IsNullOrEmpty(nombreCliente)
                        ? "ApiBee - Detalle de venta [" + idVenta + "]"
                        : "ApiBee - Detalle de venta [" + idVenta + " - " + nombreCliente + "]";
                    totalVenta += r.Total;  // Acumulamos el total de la venta
                    dgvDetalleVe.Rows.Add(r.IdRenglon11, r.Nombrepr, r.PrecioUnitario11, r.Cantidad11, r.Total);
                }
                txtTotalVe.Text = totalVenta.ToString("F2");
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
