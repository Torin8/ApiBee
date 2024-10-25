using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using static ApiBee.Clases.clConexion;

namespace ApiBee.Clases
{
    internal class clCliente
    {
        // Atributos de la clase Cliente que corresponden a los campos de la base de datos
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Empresa { get; set; }
        public string RFC { get; set; }
        public string Puesto { get; set; }
        public string RazonSocial { get; set; }
        public string NumeroTelefonico { get; set; }
        public string Email { get; set; }

       
       
    }
}
