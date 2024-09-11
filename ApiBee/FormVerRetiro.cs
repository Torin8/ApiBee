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
    public partial class FormVerRetiro : Form
    {
        public FormVerRetiro()
        {
            InitializeComponent();
        }

        private void FormVerRetiro_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void buttonEditarRetiro_Click(object sender, EventArgs e)
        {
            FormRetiroEditar formRetiroEditar = new FormRetiroEditar();
            formRetiroEditar.Show();
        }
    }
}
