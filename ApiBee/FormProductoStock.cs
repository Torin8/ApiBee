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
            fechaHoy();
        }

        private bool validar()
        {
            if (nudStock.Value <= 0)
            {
                MessageBox.Show("Ingresa el stock", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void fechaHoy()
        {
            dtpFechaStock.MaxDate = DateTime.Today;
            dtpBuscarDeStock.MaxDate = DateTime.Today;
            dtpBuscarHastaStock.MaxDate = DateTime.Today;
            dtpFechaStock.Value = DateTime.Today;
            dtpBuscarDeStock.Value = DateTime.Today;
            dtpBuscarHastaStock.Value = DateTime.Today;

        }
        private void guardar()
        {
            MessageBox.Show("Stock registrado exitosamente", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void buscar()
        {

        }
        private void limpiar()
        {
            nudStock.Value = 0;
        }

        private void FormProductoStock_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregarStock_Click(object sender, EventArgs e)
        {
            if(validar())
            {
                guardar();
                limpiar();
            }
        }
    }
}
