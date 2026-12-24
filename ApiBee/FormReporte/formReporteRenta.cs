using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Reporting.WinForms;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ApiBee.Clases;

namespace ApiBee.FormReporte
{
    public partial class formReporteRenta : Form
    {
        public formReporteRenta()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
        }

        public string query;
        public string dato = "";

        private static string obtenerRuta(string fileName)
        {
            return clConfig.ObtenerRutaReporte(fileName);
        }

        private void formReporteRenta_Load(object sender, EventArgs e)
        {
            // Ruta del archivo .rdlc
            string reportPath = obtenerRuta("rpRentas.rdlc");
            // Configurar el informe
            rvRenta.LocalReport.ReportPath = reportPath;

            // Obtener los datos para el reporte (por ejemplo, desde la base de datos)
            DataTable datosReporte = ObtenerDatosVenta();

            if (datosReporte != null && datosReporte.Rows.Count > 0)
            {
                // Configurar la fuente de datos
                ReportDataSource rds = new ReportDataSource("dsRentas", datosReporte);

                // Agrega la fuente de datos al ReportViewer
                rvRenta.LocalReport.DataSources.Clear(); // Limpiar las fuentes anteriores
                rvRenta.LocalReport.DataSources.Add(rds);
            }

            // Refrescar para mostrar el informe
            rvRenta.RefreshReport();
        }

        private DataTable ObtenerDatosVenta()
        {
            // Realiza la consulta y llena un DataTable
            // Aquí un ejemplo básico:
            DataTable dt = new DataTable();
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
