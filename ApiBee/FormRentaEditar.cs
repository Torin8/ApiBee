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
    public partial class FormRentaEditar : Form
    {
        //variable que no permite que el MessageBox del evento closing se ejecute
        private bool val = false;
        public FormRentaEditar()
        {
            InitializeComponent();
        }


        private void FormRentaEditar_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardarRe_Click(object sender, EventArgs e)
        {
            //Si esta variable llega a ser igual a 
            int count = 0;
            //Validando que los campos se llenen
            if (cbxClienteRe.Text == "" | txtLugarRe.Text == "")
            {
                MessageBox.Show("Rellena los datos obligatorios", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            count++;
            if (nudMontoRe.Value == 0)
            {
                MessageBox.Show("Ingresa un monto adquirido", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            count++;
            if (dtpEntradaRe.Value == dtpSalidaRe.Value)
            {
                MessageBox.Show("Las fechas de entrada y salida no pueden ser iguales", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            count++;
            if (dtpEntradaRe.Value > dtpSalidaRe.Value)
            {
                MessageBox.Show("Las fecha de entrada no puede ser mayor a la de salida", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            count++;
            if (count == 4)
            {
                MessageBox.Show("Renta registrada exitosamente", "Renta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                val = true; this.Close();
            }
        }

        private void FormRentaEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            //se ejecutará el MessageBox si el usuario cierra el form y no se guardaron los datos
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

        private void txtCultivoRe_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // Cancelar la entrada si no es una letra
                e.Handled = true;
            }
        }
    }
}
