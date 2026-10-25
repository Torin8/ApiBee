using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ApiBee.Clases;

namespace ApiBee
{
    /// <summary>
    /// Formulario interactivo para que el usuario personalice los colores de cada area de la aplicacion
    /// con vista previa en tiempo real y guardado en appsettings.json.
    /// </summary>
    public partial class FormTema : Form
    {
        private sealed class FilaColor
        {
            public required string Titulo { get; init; }
            public required string Descripcion { get; init; }
            public required Func<Color> Obtener { get; init; }
            public required Action<Color> Asignar { get; init; }
            public Panel? PanelMuestra { get; set; }
            public TextBox? TxtHex { get; set; }
        }

        private readonly List<FilaColor> _filas = new List<FilaColor>();
        private bool _actualizandoControles;

        // Respaldo de los colores que habia al abrir la ventana por si el usuario cancela
        private readonly Color _respaldoFondo;
        private readonly Color _respaldoMenuLateral;
        private readonly Color _respaldoResalteMenu;
        private readonly Color _respaldoCabeceraYBotones;
        private readonly Color _respaldoLineasTabla;
        private readonly Color _respaldoTextoCabecera;
        private readonly Color _respaldoTextoMenu;
        private bool _guardado;

        public FormTema()
        {
            _respaldoFondo            = clPaleta.Fondo;
            _respaldoMenuLateral      = clPaleta.MenuLateral;
            _respaldoResalteMenu      = clPaleta.ResalteMenu;
            _respaldoCabeceraYBotones = clPaleta.CabeceraYBotones;
            _respaldoLineasTabla      = clPaleta.LineasTabla;
            _respaldoTextoCabecera    = clPaleta.TextoCabecera;
            _respaldoTextoMenu        = clPaleta.TextoMenu;

            InitializeComponent();
            ConstruirFilas();
            ActualizarMuestras();
            clPaleta.AplicarTema(this);
        }

        private void ConstruirFilas()
        {
            _filas.AddRange(new[]
            {
                new FilaColor
                {
                    Titulo      = "Fondo general",
                    Descripcion = "Fondo de ventanas, tablas y submenús desplegables",
                    Obtener     = () => clPaleta.Fondo,
                    Asignar     = c => clPaleta.Fondo = c
                },
                new FilaColor
                {
                    Titulo      = "Menú lateral",
                    Descripcion = "Barra izquierda de navegación y botones de categoría",
                    Obtener     = () => clPaleta.MenuLateral,
                    Asignar     = c => clPaleta.MenuLateral = c
                },
                new FilaColor
                {
                    Titulo      = "Resalte de menú",
                    Descripcion = "Color al pasar el cursor por el menú y fondo del logotipo",
                    Obtener     = () => clPaleta.ResalteMenu,
                    Asignar     = c => clPaleta.ResalteMenu = c
                },
                new FilaColor
                {
                    Titulo      = "Cabecera y botones",
                    Descripcion = "Barras superiores de título, encabezados de tabla y botones",
                    Obtener     = () => clPaleta.CabeceraYBotones,
                    Asignar     = c => clPaleta.CabeceraYBotones = c
                },
                new FilaColor
                {
                    Titulo      = "Líneas de tabla",
                    Descripcion = "Cuadrícula divisoria de celdas en todas las tablas",
                    Obtener     = () => clPaleta.LineasTabla,
                    Asignar     = c => clPaleta.LineasTabla = c
                },
                new FilaColor
                {
                    Titulo      = "Texto de cabecera",
                    Descripcion = "Títulos claros sobre las barras superiores y botones",
                    Obtener     = () => clPaleta.TextoCabecera,
                    Asignar     = c => clPaleta.TextoCabecera = c
                },
                new FilaColor
                {
                    Titulo      = "Texto de menú",
                    Descripcion = "Letras de los botones del menú lateral y submenús",
                    Obtener     = () => clPaleta.TextoMenu,
                    Asignar     = c => clPaleta.TextoMenu = c
                }
            });

            int y = 18;
            foreach (FilaColor fila in _filas)
            {
                var lblTitulo = new Label
                {
                    Text      = fila.Titulo,
                    Font      = new Font("Yu Gothic", 10.5F, FontStyle.Bold),
                    Location  = new Point(24, y),
                    Size      = new Size(340, 22),
                    AutoEllipsis = true
                };

                var lblDesc = new Label
                {
                    Text      = fila.Descripcion,
                    Font      = new Font("Yu Gothic", 8.5F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(80, 60, 50),
                    Location  = new Point(24, y + 22),
                    Size      = new Size(360, 20),
                    AutoEllipsis = true
                };

                var pnlMuestra = new Panel
                {
                    Tag         = "MuestraPaleta",
                    BorderStyle = BorderStyle.FixedSingle,
                    Location    = new Point(395, y + 6),
                    Size        = new Size(44, 32),
                    Cursor      = Cursors.Hand
                };

                var txtHex = new TextBox
                {
                    Font      = new Font("Consolas", 10.5F, FontStyle.Regular),
                    Location  = new Point(450, y + 8),
                    Size      = new Size(92, 28),
                    MaxLength = 7
                };

                var btnElegir = new Button
                {
                    Text      = "Elegir...",
                    Font      = new Font("Yu Gothic", 9F, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Location  = new Point(552, y + 5),
                    Size      = new Size(105, 34),
                    Cursor    = Cursors.Hand
                };
                btnElegir.FlatAppearance.BorderSize = 0;

                FilaColor filaCapturada = fila;
                pnlMuestra.Click += (s, e) => ElegirConDialogo(filaCapturada);
                btnElegir.Click  += (s, e) => ElegirConDialogo(filaCapturada);
                txtHex.Leave     += (s, e) => AplicarHexManual(filaCapturada);
                txtHex.KeyDown   += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter)
                    {
                        e.SuppressKeyPress = true;
                        AplicarHexManual(filaCapturada);
                    }
                };

                fila.PanelMuestra = pnlMuestra;
                fila.TxtHex       = txtHex;

                panelContenido.Controls.Add(lblTitulo);
                panelContenido.Controls.Add(lblDesc);
                panelContenido.Controls.Add(pnlMuestra);
                panelContenido.Controls.Add(txtHex);
                panelContenido.Controls.Add(btnElegir);

                y += 54;
            }
        }

        private void ElegirConDialogo(FilaColor fila)
        {
            using var dlg = new ColorDialog
            {
                Color        = fila.Obtener(),
                FullOpen     = true,
                AnyColor     = true,
                CustomColors = new[]
                {
                    ColorTranslator.ToOle(clPaleta.Fondo),
                    ColorTranslator.ToOle(clPaleta.MenuLateral),
                    ColorTranslator.ToOle(clPaleta.ResalteMenu),
                    ColorTranslator.ToOle(clPaleta.CabeceraYBotones),
                    ColorTranslator.ToOle(clPaleta.LineasTabla),
                    ColorTranslator.ToOle(clPaleta.TextoCabecera),
                    ColorTranslator.ToOle(clPaleta.TextoMenu)
                }
            };

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                fila.Asignar(dlg.Color);
                ActualizarMuestras();
                clPaleta.RefrescarFormulariosAbiertos();
            }
        }

        private void AplicarHexManual(FilaColor fila)
        {
            if (_actualizandoControles || fila.TxtHex == null) return;

            string texto = fila.TxtHex.Text.Trim();
            if (!texto.StartsWith("#", StringComparison.Ordinal))
                texto = "#" + texto;

            try
            {
                Color c = ColorTranslator.FromHtml(texto);
                fila.Asignar(c);
                ActualizarMuestras();
                clPaleta.RefrescarFormulariosAbiertos();
            }
            catch
            {
                ActualizarMuestras();
            }
        }

        private void ActualizarMuestras()
        {
            _actualizandoControles = true;
            try
            {
                foreach (FilaColor fila in _filas)
                {
                    Color c = fila.Obtener();
                    if (fila.PanelMuestra != null) fila.PanelMuestra.BackColor = c;
                    if (fila.TxtHex != null)       fila.TxtHex.Text = clPaleta.AHex(c);
                }
            }
            finally
            {
                _actualizandoControles = false;
            }
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            clPaleta.RestaurarPredeterminados();
            ActualizarMuestras();
            clPaleta.RefrescarFormulariosAbiertos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                clPaleta.GuardarEnConfiguracion();
                clPaleta.RefrescarFormulariosAbiertos();
                _guardado = true;
                MessageBox.Show("La paleta de colores se guardó correctamente.", "Personalizar Colores",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                clLog.Error(ex, "Guardar paleta personalizada");
                MessageBox.Show("No se pudo guardar la configuración: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_guardado)
            {
                // Revertir la vista previa si el usuario cerro sin guardar
                clPaleta.Fondo            = _respaldoFondo;
                clPaleta.MenuLateral      = _respaldoMenuLateral;
                clPaleta.ResalteMenu      = _respaldoResalteMenu;
                clPaleta.CabeceraYBotones = _respaldoCabeceraYBotones;
                clPaleta.LineasTabla      = _respaldoLineasTabla;
                clPaleta.TextoCabecera    = _respaldoTextoCabecera;
                clPaleta.TextoMenu        = _respaldoTextoMenu;
                clPaleta.RefrescarFormulariosAbiertos();
            }
            base.OnFormClosing(e);
        }
    }
}
