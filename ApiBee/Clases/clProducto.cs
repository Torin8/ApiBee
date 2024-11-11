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
        public clProducto()
        {
            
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
