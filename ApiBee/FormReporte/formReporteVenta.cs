using ApiBee.clasesT;
using System;
using System.Collections.Generic;
using Microsoft.Reporting.WinForms;
using System.ComponentModel;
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
    public partial class formReporteVenta : Form
    {
        public formReporteVenta()
        {
            InitializeComponent();
        }
        public string query;
        public string dato = "";

        private static string obtenerRuta(string fileName)
        {
            string userDocumentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string[] files = Directory.GetFiles(userDocumentsPath, fileName, SearchOption.AllDirectories);

            if (files.Length > 0)
            {
                return files[0]; // Retorna la primera ruta encontrada
            }

            return string.Empty; // Retorna vacío si no se encuentra el archivo
        }

        private void formReporteVenta_Load(object sender, EventArgs e)
        {
            // Ruta del archivo .rdlc
            string reportPath = obtenerRuta("rpVenta.rdlc");
            // Configurar el informe
            rvVenta.LocalReport.ReportPath = reportPath;

            // Obtener los datos para el reporte (por ejemplo, desde la base de datos)
            DataTable datosReporte = ObtenerDatosVenta();

            if (datosReporte != null && datosReporte.Rows.Count > 0)
            {
                // Configurar la fuente de datos
                ReportDataSource rds = new ReportDataSource("dsVentas", datosReporte);

                // Agrega la fuente de datos al ReportViewer
                rvVenta.LocalReport.DataSources.Clear(); // Limpiar las fuentes anteriores
                rvVenta.LocalReport.DataSources.Add(rds);
            }

            // Refrescar para mostrar el informe
            rvVenta.RefreshReport();
        }
        private DataTable ObtenerDatosVenta()
        {
            // Realiza la consulta y llena un DataTable
            // Aquí un ejemplo básico:
            DataTable dt = new DataTable();
            FormVerVentas v = new FormVerVentas();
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
