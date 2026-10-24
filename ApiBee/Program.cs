namespace ApiBee
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Errores no controlados: se registran en archivo y se avisa al usuario sin cerrar la app.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                Clases.clLog.Error(e.Exception, "Error no controlado (interfaz)");
                MessageBox.Show("Ocurrió un error inesperado. Se guardó en el registro:\n" + Clases.clLog.Carpeta,
                    "ApiBee", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex) Clases.clLog.Error(ex, "Error no controlado (fatal)");
            };

            // Aplica automaticamente los colores de clPaleta / appsettings.json a todos los formularios.
            Clases.clPaleta.ActivarTemaAutomatico();

            Application.Run(new FormInicioSesion());
        }
    }
}
