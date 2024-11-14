using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ApiBee.Clases
{
    internal class clProducto
    {

        private string Nombre;
        private string Cantidad;
        private string PrecioUnitario;
        private string UnidadP;
        private string FormatoP;

        public string Nombre1 { get => Nombre; set => Nombre = value; }
        public string Cantidad1 { get => Cantidad; set => Cantidad = value; }
        public string PrecioUnitario1 { get => PrecioUnitario; set => PrecioUnitario = value; }
        public string UnidadP1 { get => UnidadP; set => UnidadP = value; }
        public string FormatoP1 { get => FormatoP; set => FormatoP = value; }

        public clProducto()
        {
            
        }

        public clProducto(string nombre, string cantidad, string precioUnitario, string unidadP, string formatoP)
        {
            Nombre = nombre;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            UnidadP = unidadP;
            FormatoP = formatoP;
        }

        public DataTable cargarProducto() //para verproducto
        {
            SqlDataAdapter da = new SqlDataAdapter("select id_producto,nombre,precio_unitario from producto", clasesT.conexion.clconexion.miconexion);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable cargarPre() //CARGA LA PRESENTACIÓN
        {
            SqlDataAdapter da = new SqlDataAdapter("select ID_PRESENTACION, FORMATO, UNIDAD from PRESENTACION", Clases.clConexion.conexion.miconexion);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }


    }
}
