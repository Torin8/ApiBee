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
    public partial class FormVerColmenas : Form
    {
        public FormVerColmenas()
        {
            InitializeComponent();
        }

        private void dataGridViewColmenas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonEditarColmena_Click(object sender, EventArgs e)
        {
            FormColmenaEditar formColmenaEditar = new FormColmenaEditar();
            formColmenaEditar.Show();
        }
    }
}
