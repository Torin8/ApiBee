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
    public partial class FormProductoStock : Form
    {
        public FormProductoStock()
        {
            InitializeComponent();
            dtpFechaStock.MaxDate = DateTime.Now;
        }

        private void FormProductoStock_Load(object sender, EventArgs e)
        {

        }
    }
}
