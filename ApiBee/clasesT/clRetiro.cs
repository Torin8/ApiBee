using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;


namespace ApiBee.clasesT
{
    internal class clRetiro
    {
        private string retiroID;
        private string clienteID;
        private string clienteN;
        private string ubicacionRetiro;
        private DateTime fechaRetiro;
        private int numeroEnjambres;
        private string estructura;
        private string gradoAvance;
        private char estatus;
        private bool cobrado;
        private decimal montoAdquirido;
        private decimal montoExtra;
        private int factura;
        public clRetiro() 
        {
            
        }

        

        public string RetiroID { get => retiroID; set => retiroID = value; }
        public string ClienteID { get => clienteID; set => clienteID = value; }
        public string ClienteN { get => clienteN; set => clienteN = value; }
        public string UbicacionRetiro { get => ubicacionRetiro; set => ubicacionRetiro = value; }
        public DateTime FechaRetiro { get => fechaRetiro; set => fechaRetiro = value; }
        public int NumeroEnjambres { get => numeroEnjambres; set => numeroEnjambres = value; }
        public string Estructura { get => estructura; set => estructura = value; }
        public string GradoAvance { get => gradoAvance; set => gradoAvance = value; }
        public char Estatus { get => estatus; set => estatus = value; }
        public bool Cobrado { get => cobrado; set => cobrado = value; }
        public decimal MontoAdquirido { get => montoAdquirido; set => montoAdquirido = value; }
        public decimal MontoExtra { get => montoExtra; set => montoExtra = value; }
        public int Factura { get => factura; set => factura = value; }



        public string consultaFactura(int id)
        {
            return "select f.ID_FACTURA," +
                "f.FECHA," +
                "f.TOTAL," +
                "CONCAT(c.NOMBRE, ' ', c.APELLIDO) as Cliente," +
                "f.ID_RETIRO," +
                "r.UBICACION," +
                "r.NUMERO_ENJAMBRES," +
                "r.ESTRUCTURA," +
                "r.MONTO_ADQUIRIDO," +
                "r.DINERO_EXTRA " +
                "from FACTURA f join CLIENTE c on f.ID_CLIENTE = c.ID_CLIENTE " +
                "join RETIRO r on f.ID_RETIRO = r.ID_RETIRO " +
                "where f.ID_RETIRO = " + id;
        }
        
    }
}
