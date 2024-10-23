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
    public partial class FormVentaP : Form
    {
        //variable que no permite que el MessageBox del evento closing se ejecute y se agrega la variable count
        private bool val = false;
        private int count = 0;
        public FormVentaP()
        {
            InitializeComponent();
        }

        private void FormVentaP_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormVentaP_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (val == false)
            {
                //Pregunta al usuario si desea cerrar el form
                DialogResult CerrarForm = MessageBox.Show("¿Desea cerrar esta ventana? Los datos no se guardarán", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (CerrarForm == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void btnAgregarVe_Click(object sender, EventArgs e)
        {
            
            if (cbxClienteVe.Text == "" | cbxProductoVe.Text == "")
            {
                MessageBox.Show("Rellena los datos obligatorios", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            count++;
            if (nudCantidadProductoVe.Value == 0)
            {
                MessageBox.Show("Ingresa la cantidad", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            count++;
            if (count == 2)
            {
                MessageBox.Show("listo");
            }
        }

        private void btnGuardarVe_Click(object sender, EventArgs e)
        {
            if(count<2)
            {
                MessageBox.Show("Agrega mínimo una venta", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            DialogResult CerrarForm = MessageBox.Show("¿Seguro de guardar la venta?", "Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (CerrarForm == DialogResult.No)
            {
                return;
            }
            else
            {
                MessageBox.Show("Venta registrada exitosamente", "Venta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                val = true; this.Close();
            }
        }
    }
}
