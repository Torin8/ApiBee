using ApiBee.Clases;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee.FormReporte
{
    public partial class formReporteColmena : Form
    {
        public formReporteColmena()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
        }


        int idApiario;
        public string query;
        public string dato = "";

        private static string obtenerRuta(string fileName)
        {
            return clConfig.ObtenerRutaReporte(fileName);
        }

        private void formReporteColmena_Load(object sender, EventArgs e)
        {
            // Ruta del archivo .rdlc
            string reportPath = obtenerRuta("rpColmena.rdlc");
            // Configurar el informe
            rvColmena.LocalReport.ReportPath = reportPath;

            // Obtener los datos para el reporte (por ejemplo, desde la base de datos)
            DataTable datosReporte = ObtenerDatosRetiro();

            if (datosReporte != null && datosReporte.Rows.Count > 0)
            {
                // Configurar la fuente de datos
                ReportDataSource rds = new ReportDataSource("dsColmena", datosReporte);

                // Agrega la fuente de datos al ReportViewer
                rvColmena.LocalReport.DataSources.Clear(); // Limpiar las fuentes anteriores
                rvColmena.LocalReport.DataSources.Add(rds);
            }

            // Refrescar para mostrar el informe
            rvColmena.RefreshReport();
        }
        private DataTable ObtenerDatosRetiro()
        {
            // Realiza la consulta y llena un DataTable
            // Aquí un ejemplo básico:
            DataTable dt = new DataTable();
            FormVerColmenas c = new FormVerColmenas(idApiario);
            using (SqlConnection con = new SqlConnection(clConexion.conexion.miconexion))
            {

                using (var cmd = new SqlCommand(query, con))
                {
                    if (query.Contains("@dato")) cmd.Parameters.Add("@dato", System.Data.SqlDbType.NVarChar, 200).Value = dato;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
