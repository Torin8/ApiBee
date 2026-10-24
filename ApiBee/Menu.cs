using ApiBee.FormReporte;
using System.Xml.Serialization;
namespace ApiBee
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            customDesign();
        }

        private void customDesign()
        {
            panelApiarios.Visible = false;
            panelProductos.Visible = false;
            panelVentas.Visible = false;
            panelClientes.Visible = false;
            panelRetiros.Visible = false;
            panelRespaldos.Visible = false;
        }
        private void ocultarSubMenus()
        {
            if (panelApiarios.Visible == true) { panelApiarios.Visible = false; }
            if (panelClientes.Visible == true) { panelClientes.Visible = false; }
            if (panelProductos.Visible == true) { panelProductos.Visible = false; }
            if (panelVentas.Visible == true) { panelVentas.Visible = false; }
            if (panelRetiros.Visible == true) { panelRetiros.Visible = false; }
            if (panelRespaldos.Visible == true) { panelRespaldos.Visible = false; }
        }
        private void mostrarSubMenus(Panel SubMenu)
        {
            if (SubMenu.Visible == false) { ocultarSubMenus(); SubMenu.Visible = true; }
            else { SubMenu.Visible = false; }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonApiarios_Click(object sender, EventArgs e)
        {
            mostrarSubMenus(panelApiarios);
        }

        private void buttonVentas_Click(object sender, EventArgs e)
        {
            mostrarSubMenus(panelVentas);
        }

        private void buttonRetiros_Click(object sender, EventArgs e)
        {
            mostrarSubMenus(panelRetiros);
        }

        private void buttonClientes_Click(object sender, EventArgs e)
        {
            mostrarSubMenus(panelClientes);
        }

        private void buttonProductos_Click(object sender, EventArgs e)
        {
            mostrarSubMenus(panelProductos);
        }

        public void abrirPanel(object formHijo)
        {
            Form fh = formHijo as Form;
            if (fh == null) return;

            this.panelFormHijo.SuspendLayout();
            Clases.clPaleta.AplicarTema(fh);

            lblTituloBarra.Text = fh switch
            {
                FormVerApiarios => "APIARIOS",
                FormVerClientes => "CLIENTES",
                FormVerProducto => "PRODUCTOS",
                FormVerRetiro   => "RETIROS",
                FormVerVentas   => "VENTAS",
                _               => "APIBEE"
            };

            fh.TopLevel = false;
            fh.Dock = DockStyle.Fill;

            while (this.panelFormHijo.Controls.Count > 0)
            {
                Control anterior = this.panelFormHijo.Controls[0];
                this.panelFormHijo.Controls.RemoveAt(0);
                anterior.Dispose();
            }

            this.panelFormHijo.Controls.Add(fh);
            this.panelFormHijo.Tag = fh;
            fh.Show();
            this.panelFormHijo.ResumeLayout(true);
        }

        private void buttonAgregarColmena_Click(object sender, EventArgs e)
        {
            FormColmena formColmena = new FormColmena();
            formColmena.Show();
        }

        private void buttonAgregarRetiro_Click(object sender, EventArgs e)
        {
            FormRetiro formRetiro = new FormRetiro();
            formRetiro.Show();
        }

        private void buttonVerApiarios_Click(object sender, EventArgs e)
        {
            abrirPanel(new FormVerApiarios());
        }

        private void buttonCrearApiario_Click(object sender, EventArgs e)
        {
            FormApiario formApiario = new FormApiario();
            formApiario.Show();
        }

        private void buttonAgregarCliente_Click(object sender, EventArgs e)
        {
            FormCliente formCliente = new FormCliente();
            formCliente.Show();
        }

        private void buttonAgregarProducto_Click(object sender, EventArgs e)
        {
            FormProducto formProducto = new FormProducto();
            formProducto.Show();
        }

        private void buttonAgregarVenta_Click(object sender, EventArgs e)
        {
            FormVentaP formVentaP = new FormVentaP();
            formVentaP.Show();
        }

        private void buttonVerClientes_Click(object sender, EventArgs e)
        {
            abrirPanel(new FormVerClientes());
        }



        private void buttonVerRetiros_Click(object sender, EventArgs e)
        {
            abrirPanel(new FormVerRetiro());

        }

        private void buttonVerProductos_Click(object sender, EventArgs e)
        {
            abrirPanel(new FormVerProducto());

        }

        private void buttonVerVenta_Click(object sender, EventArgs e)
        {
            abrirPanel(new FormVerVentas());

        }

        private void btnRespaldos_Click_1(object sender, EventArgs e)
        {
            mostrarSubMenus(panelRespaldos);
        }

        private void btnRespaldar_Click(object sender, EventArgs e)
        {
            FormRespaldar formRespaldar = new FormRespaldar();
            formRespaldar.ShowDialog();
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            FormRestaurar formRestaurar = new FormRestaurar();
            formRestaurar.ShowDialog();
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            ocultarSubMenus();
            using FormTema formTema = new FormTema();
            formTema.ShowDialog(this);
        }
    }
}
