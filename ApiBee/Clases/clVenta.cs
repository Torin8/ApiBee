using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ApiBee.Clases
{
    internal class clVenta
    {

        private List<VentaRenglon> renglonesVenta = new List<VentaRenglon>();

        public class VentaRenglon
        {
            public VentaRenglon(int idRenglon, string producto, int idp, int cantidad, decimal precioUnitario, decimal importe)
            {
                IdRenglon = idRenglon;
                Producto = producto;
                this.idp = idp;
                if (cantidad == null | cantidad == 0)
                {
                    cantidad = 0;
                }
                else
                {
                    Cantidad = cantidad;
                }
                Cantidad = cantidad;
                PrecioUnitario = precioUnitario;
                Importe = importe;
            }

            public int IdRenglon { get; set; }
            public string Producto { get; set; }
            public int idp { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Importe { get; set; }



        }

        public int IdRenglon11 { get => IdRenglon1; set => IdRenglon1 = value; }
        public int IdVenta1 { get => IdVenta; set => IdVenta = value; }
        public decimal Total { get => total; set => total = value; }
        public int Factura { get => factura; set => factura = value; }
        public decimal Subtotal { get => subtotal; set => subtotal = value; }
        public string Producto11 { get => Producto1; set => Producto1 = value; }
        public int Idp1 { get => idp1; set => idp1 = value; }
        public int Idc1 { get => idc1; set => idc1 = value; }
        public int Cantidad11 { get => Cantidad1; set => Cantidad1 = value; }
        public decimal PrecioUnitario11 { get => PrecioUnitario1; set => PrecioUnitario1 = value; }
        public decimal Importe11 { get => Importe1; set => Importe1 = value; }
        public DateTime Fecha1 { get => Fecha; set => Fecha = value; }
        public bool Activo { get => activo; set => activo = value; }
        public string Nofac { get => nofac; set => nofac = value; }
        public string Nombrepr { get => nombrepr; set => nombrepr = value; }
        public string Nombrec { get => nombrec; set => nombrec = value; }

        private int IdRenglon1;
        private int IdVenta;
        private decimal total;
        private DateTime Fecha;
        private int factura;
        private string nofac;
        private decimal subtotal;
        private string Producto1;
        private int idp1;
        private string nombrepr;
        private int idc1;
        private int Cantidad1;
        private decimal PrecioUnitario1;
        private decimal Importe1;
        private bool activo;
        private string nombrec;

        public string reporteVenta()
        {
            return "c.EMPRESA," +
                "c.RFC," +
                "c.NUMERO_TELEFONICO," +
                "ve.UNIDADES_VENDIDAS," +
                "ve.PRECIO_PRODUCTO," +
                "ve.IMPORTE," +
                "p.NOMBRE as Producto";
        }

        public string groupBy()
        {
            return "v.ID_venta, v.id_factura, v.fecha, v.total, v.id_cliente, c.nombre, c.apellido, v.ACTIVO," +
                "c.empresa, c.rfc, c.numero_telefonico, ve.unidades_vendidas, ve.precio_producto, ve.importe, p.nombre ";
        }

        public string generarConsulta()
        {
            return "SELECT " +
                   "v.ID_venta, " +
                   "v.id_factura, " +
                   "v.fecha, " +
                   "v.total, " +
                   "v.id_cliente, " +
                   "CONCAT(c.nombre, ' ', c.apellido) AS Cliente, " +
                   "v.ACTIVO, " +
                   "c.EMPRESA, " +
                   "c.RFC, " +
                   "c.NUMERO_TELEFONICO, " +
                   "MAX(ve.ID_RENGLON) AS ID_RENGLON, " +
                   "SUM(ve.UNIDADES_VENDIDAS) AS UNIDADES_VENDIDAS, " +
                   "AVG(ve.PRECIO_PRODUCTO) AS PRECIO_PRODUCTO, " +
                   "SUM(ve.IMPORTE) AS IMPORTE, " +
                   "MAX(p.NOMBRE) AS Producto " +
                   "FROM " +
                   "ventadetalle ve " +
                   "JOIN venta v ON ve.id_venta = v.id_venta " +
                   "JOIN cliente c ON c.id_cliente = v.id_cliente " +
                   "JOIN producto p ON ve.id_producto = p.id_producto " +
                   "GROUP BY " +
                   "v.ID_venta, " +
                   "v.id_factura, " +
                   "v.fecha, " +
                   "v.total, " +
                   "v.id_cliente, " +
                   "c.nombre, " +
                   "c.apellido, " +
                   "v.ACTIVO, " +
                   "c.EMPRESA, " +
                   "c.RFC, " +
                   "c.NUMERO_TELEFONICO ";
        }
        

    }
}
