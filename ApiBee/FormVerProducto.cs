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
    public partial class FormVerProducto : Form
    {
        public FormVerProducto()
        {
            InitializeComponent();
        }

        private void FormVerProducto_Load(object sender, EventArgs e)
        {

        }

        private void buttonStockProducto_Click(object sender, EventArgs e)
        {
            FormProductoStock formProductoStock = new FormProductoStock();
            formProductoStock.Show();
        }
    }
}
