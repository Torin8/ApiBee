using System;
using System.Drawing;
using System.Windows.Forms;

namespace ApiBee.Clases
{
    /// <summary>
    /// Configuracion centralizada de las fuentes tipograficas del sistema.
    /// Uso exclusivo para el programador: modifica aqui las familias, tamanos o estilos
    /// y se aplicaran automaticamente en todos los formularios de ApiBee.
    /// </summary>
    internal static class clTipografia
    {
        // =====================================================================
        // 1. FAMILIAS TIPOGRAFICAS BASE (Cambia el nombre aqui para todo el sistema)
        // =====================================================================

        /// <summary>Fuente para los titulos grandes de las cabeceras superiores.</summary>
        public const string FamiliaTitulos = "Tempus Sans ITC";

        /// <summary>Fuente general para menus, botones, etiquetas, tablas y campos de captura.</summary>
        public const string FamiliaGeneral = "Yu Gothic";

        // =====================================================================
        // 2. FUENTES POR AREA DE LA APLICACION (Familia, Tamano en pt, Estilo)
        // =====================================================================

        /// <summary>Titulos de la barra superior (ej. "APIARIOS", "CLIENTES", "Agregar venta").</summary>
        public static Font TituloCabecera { get; set; } = new Font(FamiliaTitulos, 15F, FontStyle.Bold, GraphicsUnit.Point);

        /// <summary>Botones principales del menu lateral izquierdo.</summary>
        public static Font MenuLateral { get; set; } = new Font(FamiliaGeneral, 13.8F, FontStyle.Regular, GraphicsUnit.Point);

        /// <summary>Botones desplegables de los submenus del menu lateral.</summary>
        public static Font SubMenuLateral { get; set; } = new Font(FamiliaGeneral, 10.8F, FontStyle.Regular, GraphicsUnit.Point);

        /// <summary>Botones de accion dentro de los formularios (Guardar, Editar, Inhabilitar, etc.).</summary>
        public static Font BotonesAccion { get; set; } = new Font(FamiliaGeneral, 9.75F, FontStyle.Bold, GraphicsUnit.Point);

        /// <summary>Encabezados de las columnas de todas las tablas (DataGridView).</summary>
        public static Font EncabezadoTabla { get; set; } = new Font(FamiliaGeneral, 9F, FontStyle.Bold, GraphicsUnit.Point);

        /// <summary>Celdas y filas de todas las tablas (DataGridView).</summary>
        public static Font CeldasTabla { get; set; } = new Font(FamiliaGeneral, 9F, FontStyle.Regular, GraphicsUnit.Point);

        /// <summary>Etiquetas descriptivas (Labels) en formularios y barras de filtro.</summary>
        public static Font Etiquetas { get; set; } = new Font(FamiliaGeneral, 10F, FontStyle.Regular, GraphicsUnit.Point);

        /// <summary>Campos de captura (TextBox, ComboBox, NumericUpDown, DateTimePicker, CheckBox, RadioButton).</summary>
        public static Font CamposEntrada { get; set; } = new Font(FamiliaGeneral, 9.5F, FontStyle.Regular, GraphicsUnit.Point);

        // =====================================================================
        // 3. APLICACION AUTOMATICA A FORMULARIOS Y CONTROLES
        // =====================================================================

        /// <summary>
        /// Aplica las fuentes configuradas a todos los controles del formulario sin alterar su AutoScale.
        /// </summary>
        public static void AplicarTipografia(Form frm)
        {
            if (frm is FormTema) return;

            bool esMenuPrincipal = frm is FormPrincipal;
            foreach (Control c in frm.Controls)
            {
                AplicarAControl(c, esMenuPrincipal);
            }
        }

        public static void AplicarAControl(Control c, bool enMenuPrincipal)
        {
            switch (c)
            {
                case DataGridView dgv:
                    dgv.ColumnHeadersDefaultCellStyle.Font = EncabezadoTabla;
                    dgv.DefaultCellStyle.Font = CeldasTabla;
                    dgv.RowsDefaultCellStyle.Font = CeldasTabla;
                    dgv.AlternatingRowsDefaultCellStyle.Font = CeldasTabla;
                    break;

                case Button btn:
                    string? nombrePadre = btn.Parent?.Name;
                    if (nombrePadre == "panelMenu")
                    {
                        btn.Font = MenuLateral;
                    }
                    else if (nombrePadre != null && nombrePadre.StartsWith("panel", StringComparison.OrdinalIgnoreCase) && enMenuPrincipal)
                    {
                        btn.Font = SubMenuLateral;
                    }
                    else
                    {
                        btn.Font = BotonesAccion;
                    }
                    break;

                case Label lbl:
                    if (EsTituloCabecera(lbl))
                    {
                        lbl.Font = TituloCabecera;
                    }
                    else
                    {
                        lbl.Font = Etiquetas;
                    }
                    break;

                case TextBox:
                case ComboBox:
                case NumericUpDown:
                case DateTimePicker:
                case CheckBox:
                case RadioButton:
                    c.Font = CamposEntrada;
                    break;
            }

            foreach (Control hijo in c.Controls)
            {
                if (hijo is Form) continue;
                bool hijoEnMenu = enMenuPrincipal && c.Name != "panelFormHijo";
                AplicarAControl(hijo, hijoEnMenu);
            }
        }

        private static bool EsTituloCabecera(Label lbl)
        {
            if (lbl.Name == "lblTituloBarra" || lbl.Name == "lbColmenasDe")
                return true;

            if (lbl.Parent is Panel p)
            {
                if (p.Name == "panelTitulo" || p.Name == "panelBarra")
                    return true;

                if (p.Name == "panel1" && (p.Dock == DockStyle.Top || p.Top == 0))
                    return true;
            }

            return false;
        }
    }
}
