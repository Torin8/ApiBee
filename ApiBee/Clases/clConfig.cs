using System;
using System.IO;
using Microsoft.Data.SqlClient;

namespace ApiBee.Clases
{
    internal static class clConfig
    {
        private static string? _rutaBackup;

        public static string ObtenerRutaBackupPredeterminada()
        {
            if (!string.IsNullOrWhiteSpace(_rutaBackup))
                return _rutaBackup;

            // 1. Intentar consultar la ruta por defecto configurada en la instancia de SQL Server
            try
            {
                using (var conn = new SqlConnection(clConexion.conexion.miconexion))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS NVARCHAR(512))", conn))
                    {
                        var res = cmd.ExecuteScalar() as string;
                        if (!string.IsNullOrWhiteSpace(res) && Directory.Exists(res))
                        {
                            _rutaBackup = res.TrimEnd('\\', '/');
                            return _rutaBackup;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clLog.Error(ex, "Consultar ruta backup de SQL Server");
            }

            // 2. Si no, buscar la carpeta Backup más reciente en Program Files\\Microsoft SQL Server
            try
            {
                string sqlRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft SQL Server");
                if (Directory.Exists(sqlRoot))
                {
                    var backupDirs = Directory.GetDirectories(sqlRoot, "Backup", SearchOption.AllDirectories);
                    if (backupDirs.Length > 0)
                    {
                        Array.Sort(backupDirs, (a, b) => string.Compare(b, a, StringComparison.OrdinalIgnoreCase));
                        _rutaBackup = backupDirs[0];
                        return _rutaBackup;
                    }
                }
            }
            catch (Exception ex)
            {
                clLog.Error(ex, "Buscar carpetas de Backup en SQL Server");
            }

            // 3. Fallback a MSSQL16 si existe o la carpeta estándar
            string fallback = @"C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\Backup";
            _rutaBackup = fallback;
            return _rutaBackup;
        }
    }
}