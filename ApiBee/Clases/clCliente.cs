using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using static ApiBee.Clases.clConexion;
using System.Data;

namespace ApiBee.Clases
{
    internal class clCliente
    {
        //Campos
        private int IdCliente;
        private string Nombre;
        private string Apellido;
        private string Empresa;
        private string RFC;
        private string Puesto;
        private string RazonSocial;
        private string NumeroTelefonico;
        private string Email;
        private DateTime FechaIngreso;
        
        private bool activo;

        public string Nombre1 { get => Nombre; set => Nombre = value; }
        public string Apellido1 { get => Apellido; set => Apellido = value; }
        public string Empresa1 { get => Empresa; set => Empresa = value; }
        public string RFC1 { get => RFC; set => RFC = value; }
        public string Puesto1 { get => Puesto; set => Puesto = value; }
        public string RazonSocial1 { get => RazonSocial; set => RazonSocial = value; }
        public string NumeroTelefonico1 { get => NumeroTelefonico; set => NumeroTelefonico = value; }
        public string Email1 { get => Email; set => Email = value; }
        public DateTime FechaIngreso1 { get => FechaIngreso; set => FechaIngreso = value; }
        
        public bool Activo { get => activo; set => activo = value; }
        public int IdCliente1 { get => IdCliente; set => IdCliente = value; }

        public clCliente() { } //constructor vacío


        //METODOS
        public string guardar()
        {
            return ("sp_guardar_cliente");
        }
        public string editar()
        {
            return ("sp_editar_cliente");
        }

        public string buscarCliente()
        {
            return "select ID_CLIENTE AS ID, NOMBRE, APELLIDO, ACTIVO FROM CLIENTE ";
        }

        public string buscarClienteCombo()
        {
            return "select APELLIDO, ID_CLIENTE as ID, NOMBRE FROM CLIENTE ";
        }
    }
}
