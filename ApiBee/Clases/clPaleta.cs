using System.Drawing;

namespace ApiBee.Clases
{
    /// <summary>
    /// Paleta oficial de colores armonizada de ApiBee.
    /// </summary>
    internal static class clPaleta
    {
        // Amarillo Miel (#F2CC85): Resaltes de menu (hover), cabeceras de submenus y acentos calidos
        public static readonly Color AmarilloMiel = Color.FromArgb(242, 204, 133);

        // Beige Nectar (#F2D6B3): Barra lateral de navegacion y contenedores secundarios
        public static readonly Color BeigeNectar = Color.FromArgb(242, 214, 179);

        // Crema Suave (#F2E2CE): Fondo principal de formularios y fondos de tablas (DataGridView)
        public static readonly Color CremaSuave = Color.FromArgb(242, 226, 206);

        // Tierra Rosada (#D9A08B): Lineas de cuadricula (GridColor), separadores y bordes suaves
        public static readonly Color TierraRosada = Color.FromArgb(217, 160, 139);

        // Rojo Ladrillo (#A65149): Cabeceras de formularios, encabezados de tablas y botones principales
        public static readonly Color RojoLadrillo = Color.FromArgb(166, 81, 73);
    }
}