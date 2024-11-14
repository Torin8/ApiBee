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
        private string IdApiario;
        private string IdCliente;
        private string Nombre;
        private int Capacidad;
        private string Ubicacion;
        private DateTime FechaEntrada;
        private DateTime FechaSalida;
        private int Decesos;
        private bool Renta;
        private decimal MontoRenta;

        public int NumColmenas { get; set; }
        public int ColmenasMuertas { get; set; }
        public int ColmenasVivas { get; set; }
        public int EspaciosLibres { get; set; }
        public string IdApiario1 { get => IdApiario; set => IdApiario = value; }
        public string IdCliente1 { get => IdCliente; set => IdCliente = value; }
        public string Nombre1 { get => Nombre; set => Nombre = value; }
        public int Capacidad1 { get => Capacidad; set => Capacidad = value; }
        public string Ubicacion1 { get => Ubicacion; set => Ubicacion = value; }
        public DateTime FechaEntrada1 { get => FechaEntrada; set => FechaEntrada = value; }
        public DateTime FechaSalida1 { get => FechaSalida; set => FechaSalida = value; }
        public int Decesos1 { get => Decesos; set => Decesos = value; }
        public bool Renta1 { get => Renta; set => Renta = value; }
        public decimal MontoRenta1 { get => MontoRenta; set => MontoRenta = value; }



        public clApiario() { } //constructor vacío

        public void espacioLibre()
        {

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
