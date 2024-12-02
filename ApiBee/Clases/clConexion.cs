using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
            static public string miconexion = "Data Source=COMPU1\\SQLEXPRESS;Initial Catalog=APIBEE;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        }

        private string mFieldValue;
        internal string FieldValue
        {
            get { return mFieldValue; }
        }
        internal bool Execute(string SQL, int ColumnNumberToRetrive)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(SQL, clConexion.conexion.miconexion);
            da.Fill(ds, "Table");

            formBusqueda formBusqueda = new formBusqueda();
            formBusqueda.mColNumber = ColumnNumberToRetrive;
            formBusqueda.mDS = ds;
            ds = null;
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
