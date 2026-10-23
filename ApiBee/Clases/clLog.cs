using System.Text;

namespace ApiBee.Clases
{
    /// <summary>
    /// Registro de errores en archivo. Nunca lanza excepciones.
    /// Ubicacion: %LocalAppData%\ApiBee\logs\apibee-AAAAMMDD.log
    /// </summary>
    internal static class clLog
    {
        private static readonly object bloqueo = new object();

        public static string Carpeta =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ApiBee", "logs");

        public static void Error(Exception ex, string? contexto = null)
        {
            try
            {
                var sb = new StringBuilder();
                sb.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append("  ERROR");
                if (!string.IsNullOrEmpty(contexto)) sb.Append("  [").Append(contexto).Append(']');
                sb.AppendLine();
                sb.AppendLine(ex.ToString());
                sb.AppendLine();

                lock (bloqueo)
                {
                    Directory.CreateDirectory(Carpeta);
                    string archivo = Path.Combine(Carpeta, "apibee-" + DateTime.Now.ToString("yyyyMMdd") + ".log");
                    File.AppendAllText(archivo, sb.ToString(), Encoding.UTF8);
                }
                System.Diagnostics.Debug.WriteLine(ex);
            }
            catch
            {
                // El registro de errores nunca debe provocar otro error.
            }
        }
    }
}
