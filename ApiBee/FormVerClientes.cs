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
    public partial class FormVerClientes : Form
    {
        public FormVerClientes()
        {
            InitializeComponent();
        }

        private void buttonEditarCliente_Click(object sender, EventArgs e)
        {
            FormClienteEditar formClienteEditar = new FormClienteEditar();
            formClienteEditar.Show();
        }
    }
}
