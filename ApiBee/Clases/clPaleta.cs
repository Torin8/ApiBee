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
    /// (en codigo o en appsettings.json, seccion "Paleta") sin editar los archivos Designer.cs.
    /// </summary>
    internal static class clPaleta
    {
        // =====================================================================
        // 1. DEFINICION CENTRAL DE COLORES (modifica aqui o en appsettings.json)
        // =====================================================================

        /// <summary>Amarillo Miel (#F2CC85): Resaltes de menu (hover), recuadro de logo y acentos calidos.</summary>
        public static Color AmarilloMiel { get; set; } = ColorTranslator.FromHtml("#F2CC85");

        /// <summary>Beige Nectar (#F2D6B3): Barra lateral de navegacion y botones de categoria del menu.</summary>
        public static Color BeigeNectar { get; set; } = ColorTranslator.FromHtml("#F2D6B3");

        /// <summary>Crema Suave (#F2E2CE): Fondo principal de formularios, tablas (DataGridView) y submenus.</summary>
        public static Color CremaSuave { get; set; } = ColorTranslator.FromHtml("#F2E2CE");

        /// <summary>Tierra Rosada (#D9A08B): Lineas de cuadricula (GridColor) y separadores.</summary>
        public static Color TierraRosada { get; set; } = ColorTranslator.FromHtml("#D9A08B");

        /// <summary>Rojo Ladrillo (#A65149): Cabeceras de formularios, encabezados de tablas y botones de accion.</summary>
        public static Color RojoLadrillo { get; set; } = ColorTranslator.FromHtml("#A65149");

        /// <summary>Texto claro (#F8F1F1): Titulos sobre cabeceras y botones oscuros.</summary>
        public static Color TextoClaro { get; set; } = ColorTranslator.FromHtml("#F8F1F1");

        /// <summary>Texto de menu (#422802): Texto sobre botones del menu lateral.</summary>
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

                AmarilloMiel = LeerColor(p, "AmarilloMiel", AmarilloMiel);
                BeigeNectar  = LeerColor(p, "BeigeNectar",  BeigeNectar);
                CremaSuave   = LeerColor(p, "CremaSuave",   CremaSuave);
                TierraRosada = LeerColor(p, "TierraRosada", TierraRosada);
                RojoLadrillo = LeerColor(p, "RojoLadrillo", RojoLadrillo);
                TextoClaro   = LeerColor(p, "TextoClaro",   TextoClaro);
                TextoMenu    = LeerColor(p, "TextoMenu",    TextoMenu);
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
            frm.BackColor = CremaSuave;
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
                        pic.BackColor = AmarilloMiel;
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
                    pnl.BackColor = RojoLadrillo;
                    break;

                case "panelMenu":
                    pnl.BackColor = BeigeNectar;
                    break;

                case "panelLogo":
                    pnl.BackColor = AmarilloMiel;
                    break;

                case "panelFormHijo":
                case "panelApiarios":
                case "panelVentas":
                case "panelRetiros":
                case "panelClientes":
                case "panelProductos":
                case "panelRespaldos":
                    pnl.BackColor = CremaSuave;
                    break;
            }
        }

        private static void AplicarADataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = CremaSuave;
            dgv.GridColor = TierraRosada;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = RojoLadrillo;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = RojoLadrillo;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.Window;
        }

        private static void AplicarABoton(Button btn, bool enMenuLateral)
        {
            string? nombrePadre = btn.Parent?.Name;

            if (nombrePadre == "panelMenu")
            {
                // Botones principales de categoria en el menu lateral
                btn.BackColor = BeigeNectar;
                btn.ForeColor = TextoMenu;
                btn.FlatAppearance.MouseOverBackColor = AmarilloMiel;
            }
            else if (nombrePadre != null && nombrePadre.StartsWith("panel", StringComparison.OrdinalIgnoreCase) && enMenuLateral)
            {
                // Botones de submenu desplegable
                btn.ForeColor = TextoMenu;
                btn.FlatAppearance.MouseOverBackColor = AmarilloMiel;
            }
            else
            {
                // Botones de accion en todos los formularios
                btn.BackColor = RojoLadrillo;
            }
        }

        private static void AplicarALabel(Label lbl)
        {
            if (lbl.Name == "lbColmenasDe")
            {
                lbl.BackColor = RojoLadrillo;
                lbl.ForeColor = TextoClaro;
            }
            else if (lbl.Parent is Panel p && (p.Name == "panelTitulo" || p.Name == "panel1" || p.Name == "panelBarra"))
            {
                lbl.ForeColor = TextoClaro;
            }
        }
    }
}
