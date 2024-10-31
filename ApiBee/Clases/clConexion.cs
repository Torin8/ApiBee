using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiBee.Clases
{
    internal class clConexion
    {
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
    }
}
