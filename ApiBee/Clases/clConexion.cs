using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ApiBee.Clases.clConexion;

namespace ApiBee.Clases
{
    internal class clConexion
    {
        private SqlConnection conn;
        private SqlCommand cmd;
        private string sentencia1;

        public static class conexion
        {
            //cambio para probar
            static public string dbn = "APIBEE";
            static public string server = "COMPU1";
            static public string Password = "";
            static public string seguridad = "Integrated Security=True";
            static public string UserID = "Administrador";
            static public string miconexion = "Data Source=COMPU1\\SQLEXPRESS;Initial Catalog=APIBEE;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        }


        /*public conexion(string sentencia)
        {
            sentencia1 = sentencia;
            conexion.miconexion = @"Data Source=COMPU1\SQLEXPRESS;Initial Catalog=APIBEE;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        }
        */
    }
}
