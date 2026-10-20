using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ApiBee.Clases.clConexion;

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
            static public string miconexion = "Data Source=(local)\\SQLEXPRESS;Initial Catalog=APIBEE;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
            static public string miconexionM = "Data Source=(local)\\SQLEXPRESS;Initial Catalog=MASTER;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        }

        private string mFieldValue;
        internal string FieldValue
        {
            get { return mFieldValue; }
        }
        internal bool Execute(string SQL, int ColumnNumberToRetrive, string sql2)
        {
            DataSet ds = new DataSet();
            DataSet ds2 = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(SQL, clConexion.conexion.miconexion);
            SqlDataAdapter da2 = new SqlDataAdapter(sql2, clConexion.conexion.miconexion);
            da.Fill(ds, "Table");
            da2.Fill(ds2, "Table");

            formBusqueda formBusqueda = new formBusqueda();
            formBusqueda.mColNumber = ColumnNumberToRetrive;
            formBusqueda.mDS = ds;
            formBusqueda.mDS2 = ds2;
            ds = null;
            ds2 = null;
            DialogResult resultado = formBusqueda.ShowDialog();
            if (resultado == DialogResult.OK)
            {
                mFieldValue = formBusqueda.ReturnValue;
                return true;
            }
            else
            {
                return false;
            }

        }
    }
}
