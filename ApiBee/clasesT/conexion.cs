using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ApiBee.clasesT.conexion;

namespace ApiBee.clasesT
{
    internal class conexion
    {
        public static class clconexion
        {
            //cambio para probar
            static public string dbn = "APIBEE";
            static public string server = "COMPU1";
            static public string Password = "";
            static public string seguridad = "Integrated Security=True";
            static public string UserID = "Administrador";
            static public string miconexion = "Data Source=(local)\\SQLEXPRESS;Initial Catalog=APIBEE;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        }
    }
}
