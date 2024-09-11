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
    public partial class FormApiario : Form
    {
        public FormApiario()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            FormRenta formRenta = new FormRenta();
            formRenta.Show();
        }

        private void buttonGuardarApiario_Click(object sender, EventArgs e)
        {
            FormRentaEditar formRentaEditar = new FormRentaEditar();
            formRentaEditar.Show();
        }
    }
}
