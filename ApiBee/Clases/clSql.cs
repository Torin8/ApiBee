using System.Globalization;

namespace ApiBee.Clases
{
    /// <summary>
    /// Utilidades para incrustar de forma segura valores escritos por el usuario
    /// en consultas SQL y filtros de DataView que se arman como texto.
    /// </summary>
    internal static class clSql
    {
        /// <summary>
        /// Escapa un valor para usarlo DENTRO de un literal entre comillas simples ('...').
        /// Duplica las comillas simples para que no se pueda salir del literal.
        /// </summary>
        public static string Texto(string? valor)
        {
            return (valor ?? string.Empty).Replace("'", "''");
        }

        /// <summary>
        /// Convierte un valor a entero y lo devuelve como texto, para usarlo sin comillas.
        /// Lanza una excepcion si no es un numero entero valido.
        /// </summary>
        public static string Entero(object? valor)
        {
            return Convert.ToInt32(valor, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Escapa un valor para DataView.RowFilter dentro de un literal de texto ('...').
        /// Si esLike es true tambien neutraliza los comodines (* % [ ]).
        /// </summary>
        public static string FiltroTexto(string? valor, bool esLike)
        {
            string s = (valor ?? string.Empty).Replace("'", "''");
            if (!esLike) return s;

            var sb = new System.Text.StringBuilder();
            foreach (char c in s)
            {
                if (c == '*' || c == '%' || c == '[' || c == ']') sb.Append('[').Append(c).Append(']');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>Convierte un texto a fecha y la devuelve en el formato que exige RowFilter (MM/dd/yyyy).</summary>
        public static string FiltroFecha(string? valor)
        {
            DateTime fecha = DateTime.Parse(valor ?? string.Empty, CultureInfo.CurrentCulture);
            return fecha.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
        }

        /// <summary>Convierte un texto a numero y lo devuelve en formato invariante para RowFilter.</summary>
        public static string FiltroNumero(string? valor)
        {
            decimal numero = decimal.Parse(valor ?? string.Empty, CultureInfo.CurrentCulture);
            return numero.ToString(CultureInfo.InvariantCulture);
        }
    }
}
