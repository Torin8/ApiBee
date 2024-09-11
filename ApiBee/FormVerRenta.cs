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
    public partial class FormVerRenta : Form
    {
        public FormVerRenta()
        {
            InitializeComponent();
        }

        private void buttonEditarApiario_Click(object sender, EventArgs e)
        {
            FormRentaEditar formRentaEditar = new FormRentaEditar();
            formRentaEditar.ShowDialog();
        }
    }
}
