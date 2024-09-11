using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormVerVentas : Form
    {
        public FormVerVentas()
        {
            InitializeComponent();
        }

        private void buttonEditarVenta_Click(object sender, EventArgs e)
        {
            FormVentaDetalle formVentaDetalle = new FormVentaDetalle();
            formVentaDetalle.ShowDialog();
        }
    }
}
