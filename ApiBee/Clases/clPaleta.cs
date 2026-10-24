using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace ApiBee.Clases
{
    /// <summary>
    /// Gestor centralizado del tema visual de ApiBee.
    /// Permite cambiar los colores de toda la aplicacion desde un solo lugar
    /// (en codigo o en appsettings.json, seccion "Paleta") usando nombres segun el area que pintan.
    /// </summary>
    internal static class clPaleta
    {
        // =====================================================================
        // 1. DEFINICION CENTRAL DE COLORES POR AREA (modifica aqui o en appsettings.json)
        // =====================================================================

        /// <summary>Fondo general de formularios, fondos de tablas (DataGridView) y submenus (#F2E2CE).</summary>
        public static Color Fondo { get; set; } = ColorTranslator.FromHtml("#F2E2CE");

        /// <summary>Barra lateral de navegacion y botones principales del menu (#F2D6B3).</summary>
        public static Color MenuLateral { get; set; } = ColorTranslator.FromHtml("#F2D6B3");

        /// <summary>Resalte al pasar el mouse en el menu (hover) y recuadro superior del logotipo (#F2CC85).</summary>
        public static Color ResalteMenu { get; set; } = ColorTranslator.FromHtml("#F2CC85");

        /// <summary>Cabeceras de formularios, encabezados de tablas y botones de accion (#A65149).</summary>
        public static Color CabeceraYBotones { get; set; } = ColorTranslator.FromHtml("#A65149");

        /// <summary>Lineas de cuadricula de las tablas (GridColor) y bordes suaves (#D9A08B).</summary>
        public static Color LineasTabla { get; set; } = ColorTranslator.FromHtml("#D9A08B");

        /// <summary>Texto claro para los titulos de cabeceras y etiquetas sobre fondo oscuro (#F8F1F1).</summary>
        public static Color TextoCabecera { get; set; } = ColorTranslator.FromHtml("#F8F1F1");

        /// <summary>Texto oscuro de los botones del menu lateral y submenus (#422802).</summary>
        public static Color TextoMenu { get; set; } = ColorTranslator.FromHtml("#422802");

        private static readonly HashSet<IntPtr> _formulariosEstilizados = new HashSet<IntPtr>();
        private static bool _inicializado;

        static clPaleta()
        {
            CargarDesdeConfiguracion();
        }

        // =====================================================================
        // 2. LECTURA OPCIONAL DESDE appsettings.json
        // =====================================================================

        public static void CargarDesdeConfiguracion()
        {
            try
            {
                string ruta = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (!File.Exists(ruta)) return;

                using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(ruta));
                if (!doc.RootElement.TryGetProperty("Paleta", out JsonElement p)) return;

                Fondo            = LeerColor(p, "Fondo",            Fondo);
                MenuLateral      = LeerColor(p, "MenuLateral",      MenuLateral);
                ResalteMenu      = LeerColor(p, "ResalteMenu",      ResalteMenu);
                CabeceraYBotones = LeerColor(p, "CabeceraYBotones", CabeceraYBotones);
                LineasTabla      = LeerColor(p, "LineasTabla",      LineasTabla);
                TextoCabecera    = LeerColor(p, "TextoCabecera",    TextoCabecera);
                TextoMenu        = LeerColor(p, "TextoMenu",        TextoMenu);
            }
            catch (Exception ex)
            {
                clLog.Error(ex, "Cargar paleta desde appsettings.json");
            }
        }

        private static Color LeerColor(JsonElement padre, string nombre, Color porDefecto)
        {
            if (padre.TryGetProperty(nombre, out JsonElement el))
            {
                string? hex = el.GetString();
                if (!string.IsNullOrWhiteSpace(hex))
                {
                    try { return ColorTranslator.FromHtml(hex.Trim()); }
                    catch { /* Ignorar formato invalido y conservar color por defecto */ }
                }
            }
            return porDefecto;
        }

        // =====================================================================
        // 3. APLICACION AUTOMATICA A TODOS LOS FORMULARIOS DE LA APP
        // =====================================================================

        /// <summary>
        /// Activa un gancho global en el bucle de eventos de Windows Forms para que
        /// cualquier formulario o panel hijo que se abra reciba automaticamente la paleta.
        /// Se llama una sola vez en Program.cs.
        /// </summary>
        public static void ActivarTemaAutomatico()
        {
            if (_inicializado) return;
            _inicializado = true;

            Application.Idle += (s, e) =>
            {
                foreach (Form frm in Application.OpenForms)
                {
                    if (frm == null || frm.IsDisposed) continue;
                    AplicarSiEsNuevo(frm);
                }
            };
        }

        private static void AplicarSiEsNuevo(Form frm)
        {
            if (frm.IsHandleCreated && _formulariosEstilizados.Add(frm.Handle))
            {
                AplicarTema(frm);
                frm.ControlAdded += (s, e) =>
                {
                    if (e.Control != null) AplicarAControl(e.Control, frm is FormPrincipal);
                };
            }

            // Revisar formularios incrustados dentro de paneles (ej. panelFormHijo en FormPrincipal)
            RevisarFormulariosHijos(frm);
        }

        private static void RevisarFormulariosHijos(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                if (c is Form subForm && subForm.IsHandleCreated && _formulariosEstilizados.Add(subForm.Handle))
                {
                    AplicarTema(subForm);
                }
                if (c.HasChildren)
                {
                    RevisarFormulariosHijos(c);
                }
            }
        }

        /// <summary>
        /// Aplica la paleta de colores al formulario indicado y a todos sus controles hijos.
        /// </summary>
        public static void AplicarTema(Form frm)
        {
            frm.BackColor = Fondo;
            bool esMenuPrincipal = frm is FormPrincipal;

            foreach (Control c in frm.Controls)
            {
                AplicarAControl(c, esMenuPrincipal);
            }
        }

        private static void AplicarAControl(Control c, bool enMenuPrincipal)
        {
            switch (c)
            {
                case Panel pnl:
                    AplicarAPanel(pnl);
                    break;

                case PictureBox pic:
                    if (pic.Name == "pictureBoxLogoApi")
                        pic.BackColor = ResalteMenu;
                    break;

                case DataGridView dgv:
                    AplicarADataGridView(dgv);
                    break;

                case Button btn:
                    AplicarABoton(btn, enMenuPrincipal);
                    break;

                case Label lbl:
                    AplicarALabel(lbl);
                    break;
            }

            foreach (Control hijo in c.Controls)
            {
                // Si dentro de un panel hay un Form incrustado, usa las reglas de formulario normal
                bool hijoEnMenu = enMenuPrincipal && !(hijo is Form) && c.Name != "panelFormHijo";
                AplicarAControl(hijo, hijoEnMenu);
            }
        }

        private static void AplicarAPanel(Panel pnl)
        {
            switch (pnl.Name)
            {
                case "panelTitulo":
                case "panel1":
                case "panelBarra":
                    pnl.BackColor = CabeceraYBotones;
                    break;

                case "panelMenu":
                    pnl.BackColor = MenuLateral;
                    break;

                case "panelLogo":
                    pnl.BackColor = ResalteMenu;
                    break;

                case "panelFormHijo":
                case "panelApiarios":
                case "panelVentas":
                case "panelRetiros":
                case "panelClientes":
                case "panelProductos":
                case "panelRespaldos":
                    pnl.BackColor = Fondo;
                    break;
            }
        }

        private static void AplicarADataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Fondo;
            dgv.GridColor = LineasTabla;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = CabeceraYBotones;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = CabeceraYBotones;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.Window;
        }

        private static void AplicarABoton(Button btn, bool enMenuLateral)
        {
            string? nombrePadre = btn.Parent?.Name;

            if (nombrePadre == "panelMenu")
            {
                // Botones principales de categoria en el menu lateral
                btn.BackColor = MenuLateral;
                btn.ForeColor = TextoMenu;
                btn.FlatAppearance.MouseOverBackColor = ResalteMenu;
            }
            else if (nombrePadre != null && nombrePadre.StartsWith("panel", StringComparison.OrdinalIgnoreCase) && enMenuLateral)
            {
                // Botones de submenu desplegable
                btn.ForeColor = TextoMenu;
                btn.FlatAppearance.MouseOverBackColor = ResalteMenu;
            }
            else
            {
                // Botones de accion en todos los formularios
                btn.BackColor = CabeceraYBotones;
            }
        }

        private static void AplicarALabel(Label lbl)
        {
            if (lbl.Name == "lbColmenasDe")
            {
                lbl.BackColor = CabeceraYBotones;
                lbl.ForeColor = TextoCabecera;
            }
            else if (lbl.Parent is Panel p && (p.Name == "panelTitulo" || p.Name == "panel1" || p.Name == "panelBarra"))
            {
                lbl.ForeColor = TextoCabecera;
            }
        }
    }
}
