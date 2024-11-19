using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiBee.Clases
{
    internal class clColmena
    {
        //CAMPOS
        private string IdColmena;
        private string IdApiario;
        private DateTime FechaCreacion;
        private string Origen;
        private bool Reina;
        private int Bastidores;
        private string Estado;
        private bool Alza;
        private bool Division;
        private DateTime FechaRevision;
        private DateTime FechaAlimentacion;

        public string IdColmena1 { get => IdColmena; set => IdColmena = value; }
        public string IdApiario1 { get => IdApiario; set => IdApiario = value; }
        public DateTime FechaCreacion1 { get => FechaCreacion; set => FechaCreacion = value; }
        public string Origen1 { get => Origen; set => Origen = value; }
        public bool Reina1 { get => Reina; set => Reina = value; }
        public int Bastidores1 { get => Bastidores; set => Bastidores = value; }
        public string Estado1 { get => Estado; set => Estado = value; }
        public bool Alza1 { get => Alza; set => Alza = value; }
        public bool Division1 { get => Division; set => Division = value; }
        public DateTime FechaRevision1 { get => FechaRevision; set => FechaRevision = value; }
        public DateTime FechaAlimentacion1 { get => FechaAlimentacion; set => FechaAlimentacion = value; }

        public DataTable cargarApiario(string idcol) //carga los apiarios en las opciones (crear)
        {
            SqlDataAdapter da = new SqlDataAdapter("select id_APIARIO,nombre from APIARIO WHERE ID_APIARIO LIKE '%" + idcol + "%'", clConexion.conexion.miconexion);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable cargarApiario1()
        {
            DataTable dtApiarios = new DataTable();
            using (SqlConnection con = new SqlConnection(clConexion.conexion.miconexion))
            {
                string query = "SELECT ID_APIARIO, NOMBRE FROM APIARIO";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dtApiarios);
            }
            return dtApiarios;
        }



        public DataTable TomaApi(string IDA) //carga los apiarios en las opciones (crear)
        {
            SqlDataAdapter da = new SqlDataAdapter("select id_APIARIO from COLMENA WHERE ID_APIARIO = '" + IDA + "'", clConexion.conexion.miconexion);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }




        public clColmena() { } //constructor vacío

        //METODOS
        public string guardar()
        {
            return ("sp_guardar_colmena");
        }
        public string editar()
        {
            return ("sp_editar_colmena");
        }

    }
}
