using ApiBee.Clases;
using Microsoft.Reporting.WinForms;
using System;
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
    public partial class formFacturaRetiro : Form
    {
        public formFacturaRetiro()
        {
            InitializeComponent();
        }
        public string query;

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
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        private void formFacturaRetiro_Load(object sender, EventArgs e)
        {
            // Ruta del archivo .rdlc
            string reportPath = obtenerRuta("rpFacturaRetiro.rdlc");
            // Configurar el informe
            rvFacturaRetiro.LocalReport.ReportPath = reportPath;

            // Obtener los datos para el reporte (por ejemplo, desde la base de datos)
            DataTable datosReporte = ObtenerDatosVenta();

            if (datosReporte != null && datosReporte.Rows.Count > 0)
            {
                // Configurar la fuente de datos
                ReportDataSource rds = new ReportDataSource("dsFacturaRetiro", datosReporte);

                // Agrega la fuente de datos al ReportViewer
                rvFacturaRetiro.LocalReport.DataSources.Clear(); // Limpiar las fuentes anteriores
                rvFacturaRetiro.LocalReport.DataSources.Add(rds);
            }

            // Refrescar para mostrar el informe
            rvFacturaRetiro.RefreshReport();
        }
    }
}
