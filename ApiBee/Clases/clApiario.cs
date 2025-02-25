using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiBee.Clases
{
    internal class clApiario
    {
        //CAMPOS
        private int IdApiario;
        private int IdCliente;
        private string Nombre;
        private int Capacidad;
        private string Ubicacion;
        private DateTime FechaEntrada;
        private DateTime FechaSalida;
        private int Decesos;
        private bool Renta;
        private decimal MontoRenta;

        public DateTime fechaIngreso {  get; set; }
        public int NumColmenas { get; set; }
        public int ColmenasMuertas { get; set; }
        public int ColmenasVivas { get; set; }
        public int EspaciosLibres { get; set; }
        public int IdApiario1 { get => IdApiario; set => IdApiario = value; }
        public int IdCliente1 { get => IdCliente; set => IdCliente = value; }
        public string Nombre1 { get => Nombre; set => Nombre = value; }
        public int Capacidad1 { get => Capacidad; set => Capacidad = value; }
        public string Ubicacion1 { get => Ubicacion; set => Ubicacion = value; }
        public DateTime FechaEntrada1 { get => FechaEntrada; set => FechaEntrada = value; }
        public DateTime FechaSalida1 { get => FechaSalida; set => FechaSalida = value; }
        public int Decesos1 { get => Decesos; set => Decesos = value; }
        public bool Renta1 { get => Renta; set => Renta = value; }
        public decimal MontoRenta1 { get => MontoRenta; set => MontoRenta = value; }
        public DateTime FechaMovimiento { get; set; } 
        public DateTime FechaAli {  get; set; }
        public DateTime FechaRevi {  get; set; }
        public string NombreCliente { get; set; }
        public bool Cobrado { get; set; }
        public int Factura { get; set; }
        public bool FacturaCheck { get; set; }
        public string Cultivo { get; set; }



        public clApiario() { } //constructor vacío

        public string select()
        {
            return "SELECT a.ID_APIARIO," +
                " a.ID_CLIENTE," +
                "a.NOMBRE AS NOMBRE_APIARIO," +
                " a.FECHA_INGRESO," +
                " a.UBICACION," +
                " a.CAPACIDAD," +
                " COUNT(c.ID_COLMENA) AS NumeroColmenas," +
                " SUM(CASE WHEN c.ESTADO = 'Viva' THEN 1 ELSE 0 END) AS ColmenasVivas," +
                " SUM(CASE WHEN c.ESTADO = 'Eliminada' THEN 1 ELSE 0 END) AS ColmenasMuertas," +
                " MAX(r.FECHA_REVISION) AS UltimaRevision," +
                " MAX(al.FECHA_ALIMENTACION) AS UltimaAlimentacion," +
                "a.RENTA," +
                "a.ACTIVO " +
                "FROM Apiario a LEFT JOIN Colmena c ON c.ID_APIARIO = a.ID_APIARIO AND c.ACTIVO = 1 " +
                "LEFT JOIN Revision r ON r.ID_APIARIO = a.ID_APIARIO " +
                "LEFT JOIN Alimentacion al ON al.ID_APIARIO = a.ID_APIARIO " +
                "WHERE a.ID_APIARIO > 0 and ";
        }

        public string grupoApiario()
        {
            return "GROUP BY a.ID_APIARIO, a.ID_CLIENTE, a.NOMBRE, a.FECHA_INGRESO, a.UBICACION," +
                " a.CAPACIDAD, a.RENTA, a.ACTIVO ";
        }

        public string selectRentas()
        {
            return "select a.ID_APIARIO," +
                " a.ID_CLIENTE," +
                "concat(c.NOMBRE,' ',c.APELLIDO) as Cliente," +
                "a.COBRADO," +
                " a.MONTO_RENTA," +
                " a.FECHA_ENTRADA," +
                " a.FECHA_SALIDA," +
                " a.ACTIVO, a.CULTIVO," +
                " a.ID_FACTURA " +
                "from APIARIO a " +
                "JOIN CLIENTE c on c.ID_CLIENTE = a.ID_CLIENTE ";
        }

        public string selectEditarApiario(int id)
        {
            return "SELECT " +
                "a.ID_APIARIO," +
                "a.ID_CLIENTE," +
                "c.NOMBRE AS NOMBRE_CLIENTE,"+
                "a.NOMBRE AS NOMBRE_APIARIO," +
                "a.FECHA_INGRESO," +
                "a.UBICACION," +
                "a.CAPACIDAD," +
                "a.RENTA," +
                "a.CULTIVO,"+
                "a.MONTO_RENTA,"+
                "a.COBRADO,"+
                "a.ID_FACTURA,"+
                "a.FECHA_ENTRADA,"+
                "a.FECHA_SALIDA,"+
                "a.ACTIVO FROM APIARIO a on r.ID_APIARIO = a.ID_APIARIO " +
                "LEFT JOIN CLIENTE c on c.ID_CLIENTE = a.ID_CLIENTE " +
                "WHERE a.ID_APIARIO = " + id;
        }

        public string buscarApiario()
        {
            return "SELECT ID_APIARIO AS ID, NOMBRE, ACTIVO FROM APIARIO ";
        }

        public string buscarApiarioCombo()
        {
            return "SELECT ID_APIARIO AS ID, NOMBRE FROM APIARIO ";
        }

        public string consultaFactura(int id)
        {
            return "select a.ID_APIARIO," +
                "f.ID_FACTURA," +
                "f.FECHA," +
                "f.ID_CLIENTE," +
                "CONCAT(c.NOMBRE, ' ', c.APELLIDO) as Cliente," +
                "a.MONTO_RENTA," +
                "f.ID_APIARIO," +
                "a.ACTIVO " +
                "from FACTURA f join APIARIO a on f.ID_APIARIO = a.ID_APIARIO " +
                "join CLIENTE c on f.ID_CLIENTE = c.ID_CLIENTE " +
                "where f.id_apiario = "+id;
        }

        //METODOS
        public string guardar()
        {
            return ("sp_guardar_apiario");
        }
        public string editar()
        {
            return ("sp_editar_apiario");
        }

    }
}
