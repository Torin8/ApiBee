using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace ApiBee
{
    public partial class FormVerApiarios : Form
    {
        public FormVerApiarios()
        {
            InitializeComponent();
        }

        private void dataGridViewApiario_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            FormVerColmenas formVerColmenas = new FormVerColmenas();
            formVerColmenas.Show();
        }

        private void dataGridViewApiario_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            FormVerColmenas formVerColmenas = new FormVerColmenas();
            formVerColmenas.Show();
        }

        private void buttonEditarApiario_Click(object sender, EventArgs e)
        {
            FormApiarioEditar formApiarioEditar = new FormApiarioEditar();
            formApiarioEditar.Show();
        }

        private void buttonHistorialFechas_Click(object sender, EventArgs e)
        {
            FormApiarioFecha formApiarioFecha = new FormApiarioFecha();
            formApiarioFecha.Show();
        }

        private void buttonVerRenta_Click(object sender, EventArgs e)
        {
            FormVerRenta formVerRenta = new FormVerRenta();
            formVerRenta.Show();
        }
    }
}
