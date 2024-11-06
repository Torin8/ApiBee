using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;


namespace ApiBee.clasesT
{
    internal class clRetiro
    {
        private string retiroID;
        private string clienteID;
        private string ubicacionRetiro;
        private DateTime fechaRetiro;
        private int numeroEnjambres;
        private string estructura;
        private string gradoAvance;
        private char estatus;
        private bool cobrado;
        private decimal montoAdquirido;
        private decimal montoExtra;
        private decimal factura;
        public clRetiro() 
        {
            
        }

        public DataTable cargarCliente()
        {
            SqlDataAdapter da = new SqlDataAdapter("select id_cliente,nombre from cliente", clasesT.conexion.clconexion.miconexion);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public string RetiroID { get => retiroID; set => retiroID = value; }
        public string ClienteID { get => clienteID; set => clienteID = value; }
        public string UbicacionRetiro { get => ubicacionRetiro; set => ubicacionRetiro = value; }
        public DateTime FechaRetiro { get => fechaRetiro; set => fechaRetiro = value; }
        public int NumeroEnjambres { get => numeroEnjambres; set => numeroEnjambres = value; }
        public string Estructura { get => estructura; set => estructura = value; }
        public string GradoAvance { get => gradoAvance; set => gradoAvance = value; }
        public char Estatus { get => estatus; set => estatus = value; }
        public bool Cobrado { get => cobrado; set => cobrado = value; }
        public decimal MontoAdquirido { get => montoAdquirido; set => montoAdquirido = value; }
        public decimal MontoExtra { get => montoExtra; set => montoExtra = value; }
        public decimal Factura { get => factura; set => factura = value; }
    }
}
