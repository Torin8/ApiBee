using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace ApiBee.Clases
{
    /// <summary>
    /// Gestor centralizado del tema visual de ApiBee.
    /// Permite cambiar los colores de toda la aplicacion desde un solo lugar
    /// (mediante FormTema, en codigo o en appsettings.json, seccion "Paleta")
    /// usando nombres claros segun el area que pintan.
    /// </summary>
    internal static class clPaleta
    {
        // =====================================================================
        // 1. DEFINICION CENTRAL DE COLORES POR AREA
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
        private static readonly System.Reflection.PropertyInfo? _propDoubleBuffered =
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        private static bool _inicializado;
        private static Icon? _iconoApp;

        private static void ActivarDoubleBuffered(Control c)
        {
            try { _propDoubleBuffered?.SetValue(c, true, null); }
            catch { }
        }

        static clPaleta()
        {
            CargarDesdeConfiguracion();
        }

        // =====================================================================
        // 2. LECTURA Y GUARDADO EN appsettings.json + RESTAURACION POR DEFECTO
        // =====================================================================

        public static void RestaurarPredeterminados()
        {
            Fondo            = ColorTranslator.FromHtml("#F2E2CE");
            MenuLateral      = ColorTranslator.FromHtml("#F2D6B3");
            ResalteMenu      = ColorTranslator.FromHtml("#F2CC85");
            CabeceraYBotones = ColorTranslator.FromHtml("#A65149");
            LineasTabla      = ColorTranslator.FromHtml("#D9A08B");
            TextoCabecera    = ColorTranslator.FromHtml("#F8F1F1");
            TextoMenu        = ColorTranslator.FromHtml("#422802");
        }

        public static string AHex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";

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

        /// <summary>
        /// Guarda los colores actuales en el appsettings.json del ejecutable (y en el del proyecto si existe).
        /// </summary>
        public static void GuardarEnConfiguracion()
        {
            string json = GenerarJsonConfiguracion();

            string rutaEjecutable = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            File.WriteAllText(rutaEjecutable, json, new UTF8Encoding(false));

            // Si se ejecuta desde bin/Debug/..., actualizar tambien el appsettings.json del proyecto
            string? dir = AppContext.BaseDirectory;
            for (int i = 0; i < 5 && dir != null; i++)
            {
                string candidata = Path.Combine(dir, "appsettings.json");
                if (File.Exists(candidata) && !string.Equals(Path.GetFullPath(candidata), Path.GetFullPath(rutaEjecutable), StringComparison.OrdinalIgnoreCase))
                {
                    File.WriteAllText(candidata, json, new UTF8Encoding(false));
                    break;
                }
                dir = Directory.GetParent(dir)?.FullName;
            }
        }

        private static string GenerarJsonConfiguracion()
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"ConnectionStrings\": {");
            sb.AppendLine($"    \"ApiBee\": {JsonSerializer.Serialize(clConexion.conexion.miconexion)},");
            sb.AppendLine($"    \"Master\": {JsonSerializer.Serialize(clConexion.conexion.miconexionM)}");
            sb.AppendLine("  },");
            sb.AppendLine("  \"Paleta\": {");
            sb.AppendLine($"    \"Fondo\":            \"{AHex(Fondo)}\",");
            sb.AppendLine($"    \"MenuLateral\":      \"{AHex(MenuLateral)}\",");
            sb.AppendLine($"    \"ResalteMenu\":      \"{AHex(ResalteMenu)}\",");
            sb.AppendLine($"    \"CabeceraYBotones\": \"{AHex(CabeceraYBotones)}\",");
            sb.AppendLine($"    \"LineasTabla\":      \"{AHex(LineasTabla)}\",");
            sb.AppendLine($"    \"TextoCabecera\":    \"{AHex(TextoCabecera)}\",");
            sb.AppendLine($"    \"TextoMenu\":        \"{AHex(TextoMenu)}\"");
            sb.AppendLine("  }");
            sb.AppendLine("}");
            return sb.ToString();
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
        // 3. APLICACION AUTOMATICA Y REFRESCO EN TIEMPO REAL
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

        /// <summary>
        /// Fuerza el repintado inmediato de todas las ventanas abiertas con los colores actuales.
        /// </summary>
        public static void RefrescarFormulariosAbiertos()
        {
            _formulariosEstilizados.Clear();
            foreach (Form frm in Application.OpenForms)
            {
                if (frm == null || frm.IsDisposed) continue;
                AplicarTema(frm);
                RefrescarSubFormularios(frm);
                frm.Invalidate(true);
            }
        }

        private static void RefrescarSubFormularios(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                if (c is Form subForm && !subForm.IsDisposed)
                {
                    AplicarTema(subForm);
                }
                if (c.HasChildren)
                {
                    RefrescarSubFormularios(c);
                }
            }
        }

        private static void AplicarSiEsNuevo(Form frm)
        {
            if (frm.IsHandleCreated && _formulariosEstilizados.Add(frm.Handle))
            {
                if (frm.TopLevel && frm is not FormPrincipal && frm.WindowState == FormWindowState.Normal && frm.StartPosition == FormStartPosition.WindowsDefaultLocation)
                {
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    Screen pantalla = Screen.FromControl(frm);
                    Rectangle area = pantalla.WorkingArea;
                    frm.Location = new Point(
                        area.Left + Math.Max(0, (area.Width - frm.Width) / 2),
                        area.Top + Math.Max(0, (area.Height - frm.Height) / 2));
                }

                AplicarTema(frm);
                frm.ControlAdded += (s, e) =>
                {
                    if (e.Control != null) AplicarAControl(e.Control, frm is FormPrincipal);
                };
            }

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
            if (frm.TopLevel)
            {
                try
                {
                    if (_iconoApp == null)
                    {
                        string rutaIco = Path.Combine(AppContext.BaseDirectory, "Resources", "LogoMenuv2.ico");
                        if (File.Exists(rutaIco))
                            _iconoApp = new Icon(rutaIco);
                        else
                            _iconoApp = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                    }
                    if (_iconoApp != null) frm.Icon = _iconoApp;
                }
                catch { /* Ignorar si no se pudo cargar el icono */ }
            }
            frm.BackColor = Fondo;
            ActivarDoubleBuffered(frm);
            bool esMenuPrincipal = frm is FormPrincipal;

            foreach (Control c in frm.Controls)
            {
                AplicarAControl(c, esMenuPrincipal);
            }

            clTipografia.AplicarTipografia(frm);
            OrdenarTabIndex(frm);
        }

        /// <summary>
        /// Ordena automaticamente el TabIndex de los controles de arriba hacia abajo
        /// y de izquierda a derecha (agrupando por renglon visual) para que la tecla Tab
        /// recorra los campos en orden natural.
        /// </summary>
        private static void OrdenarTabIndex(Control contenedor)
        {
            if (contenedor.Controls.Count == 0) return;

            var hijos = new List<Control>(contenedor.Controls.Count);
            foreach (Control c in contenedor.Controls)
            {
                if (c != null) hijos.Add(c);
            }

            // Ordenar inicialmente por centro vertical y luego por posicion horizontal
            hijos.Sort((a, b) =>
            {
                int centroA = a.Top + (a.Height / 2);
                int centroB = b.Top + (b.Height / 2);
                int cmpY = centroA.CompareTo(centroB);
                return cmpY != 0 ? cmpY : a.Left.CompareTo(b.Left);
            });

            // Agrupar en renglones visuales (tolerancia de 18px en el centro vertical)
            var renglones = new List<List<Control>>();
            int centroRenglonActual = int.MinValue;

            foreach (Control c in hijos)
            {
                int centroY = c.Top + (c.Height / 2);
                if (renglones.Count == 0 || Math.Abs(centroY - centroRenglonActual) > 18)
                {
                    renglones.Add(new List<Control> { c });
                    centroRenglonActual = centroY;
                }
                else
                {
                    renglones[renglones.Count - 1].Add(c);
                }
            }

            int tabIndex = 0;
            foreach (var renglon in renglones)
            {
                // Dentro del mismo renglon, ordenar estrictamente de izquierda a derecha
                renglon.Sort((a, b) => a.Left.CompareTo(b.Left));

                foreach (Control c in renglon)
                {
                    c.TabIndex = tabIndex++;

                    if (c is Label || c is PictureBox)
                    {
                        c.TabStop = false;
                    }

                    if (c.HasChildren && c is not DataGridView && c is not NumericUpDown)
                    {
                        OrdenarTabIndex(c);
                    }
                }
            }
        }

        private static void AplicarAControl(Control c, bool enMenuPrincipal)
        {
            // Los paneles de muestra de color (Tag == "MuestraPaleta") conservan su propio BackColor
            if (Equals(c.Tag, "MuestraPaleta")) return;

            if (c is Form subForm)
            {
                AplicarTema(subForm);
                return;
            }

            switch (c)
            {
                case Panel pnl:
                    ActivarDoubleBuffered(pnl);
                    AplicarAPanel(pnl);
                    break;

                case PictureBox pic:
                    if (pic.Name == "pictureBoxLogoApi")
                        pic.BackColor = ResalteMenu;
                    break;

                case DataGridView dgv:
                    ActivarDoubleBuffered(dgv);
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
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = true;
            dgv.StandardTab = true;

            // Ajustar siempre las columnas al ancho disponible de la tabla para evitar barras horizontales innecesarias
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = CabeceraYBotones;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = CabeceraYBotones;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextoCabecera;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(40, 28, 12);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 246, 238);
            if (dgv.RowTemplate.Height < 28)
            {
                dgv.RowTemplate.Height = 28;
            }

            AjustarPesosColumnas(dgv);
            dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;
        }

        private static void Dgv_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is DataGridView dgv)
            {
                AjustarPesosColumnas(dgv);
            }
        }

        private static void AjustarPesosColumnas(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!col.Visible) continue;
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                if (col.MinimumWidth < 42)
                {
                    col.MinimumWidth = 42;
                }

                string header = (col.HeaderText ?? string.Empty).Trim().ToUpperInvariant();
                if (header == "ID" || header.StartsWith("ID "))
                {
                    col.FillWeight = 45F;
                    col.MinimumWidth = 38;
                }
                else if (col is DataGridViewCheckBoxColumn || header == "RENTADO" || header == "COBRADO" || header == "REINA" || header == "ALZA" || header == "FACTURA")
                {
                    col.FillWeight = 62F;
                    col.MinimumWidth = 52;
                }
                else if (header.Contains("CORREO") || header.Contains("UBICAC") || header.Contains("CLIENTE") || header.Contains("NOMBRE") || header.Contains("PRODUCTO"))
                {
                    col.FillWeight = 120F;
                }
            }
        }

        private static void AplicarABoton(Button btn, bool enMenuLateral)
        {
            string? nombrePadre = btn.Parent?.Name;

            if (nombrePadre == "panelMenu")
            {
                btn.BackColor = MenuLateral;
                btn.ForeColor = TextoMenu;
                btn.FlatAppearance.MouseOverBackColor = ResalteMenu;
            }
            else if (nombrePadre != null && nombrePadre.StartsWith("panel", StringComparison.OrdinalIgnoreCase) && enMenuLateral)
            {
                btn.ForeColor = TextoMenu;
                btn.FlatAppearance.MouseOverBackColor = ResalteMenu;
            }
            else
            {
                btn.BackColor = CabeceraYBotones;
                btn.ForeColor = TextoCabecera;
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
