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
        public static string miconexion;
        public conexion()
        {
           miconexion = "Data Source=PC2\\SQLEXPRESS;Initial Catalog=APIBEE;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        }
    }
}
