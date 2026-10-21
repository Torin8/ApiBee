using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ApiBee.Clases
{
    internal class clProducto
    {

        private int idProduto;
        private string Nombre;
        private decimal Cantidad;
        private decimal PrecioUnitario;
        private string UnidadP;
        private string FormatoP;

        public string Nombre1 { get => Nombre; set => Nombre = value; }
        public decimal Cantidad1 { get => Cantidad; set => Cantidad = value; }
        public decimal PrecioUnitario1 { get => PrecioUnitario; set => PrecioUnitario = value; }
        public string UnidadP1 { get => UnidadP; set => UnidadP = value; }
        public string FormatoP1 { get => FormatoP; set => FormatoP = value; }
        public int IdProduto { get => idProduto; set => idProduto = value; }
        public int stock { get; set; }
        public int stockID { get; set; }
        public DateTime fechaStock { get; set; }

        public clProducto()
        {

        }



        public DataTable cargarProducto() //para verproducto
        {

            DataTable dtp = new DataTable();
            using (SqlConnection con = new SqlConnection(clConexion.conexion.miconexion))
            {
                string query = "select id_producto,nombre,precio_unitario from producto";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dtp);
            }
            return dtp;
        }

        public DataTable cargarPre() //CARGA LA PRESENTACIÓN
        {
            SqlDataAdapter da = new SqlDataAdapter("select ID_PRESENTACION, FORMATO, UNIDAD from PRESENTACION", Clases.clConexion.conexion.miconexion);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public string selectProducto()
        {
            return "select * from vtaStockProducto where ";
        }

        public string selectProducto1()
        {
            return "select p.ID_PRODUCTO," +
                "p.NOMBRE," +
                "p.CANTIDAD," +
                "p.PRECIO_UNITARIO," +
                "p.UNIDADP," +
                "p.FORMATOP," +
                "SUM(s.STOCK) as STOCK " +
                "from STOCK s right join PRODUCTO p on s.ID_PRODUCTO = p.ID_PRODUCTO WHERE ";
        }
        public string agruparConsulta()
        {
            return "group by p.ID_PRODUCTO, p.NOMBRE, p.CANTIDAD, p.PRECIO_UNITARIO, p.UNIDADP, p.FORMATOP ";
        }

    }
}
