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
    public partial class FormRetiro : Form
    {
        //variable que no permite que el MessageBox del evento closing se ejecute
        private bool val = false;
        public FormRetiro()
        {
            InitializeComponent();
        }

        private void btnGuardarRt_Click(object sender, EventArgs e)
        {
            //Si esta variable llega a ser igual a 
            int count = 0;
            //Validando que los campos se llenen
            if (cbxClienteRt.Text == "" | txtLugarRt.Text == "" | txtEstructuraRt.Text == "" | txtAvanceRt.Text == "" | cbxEstadoRt.Text == "")
            {
                MessageBox.Show("Rellena los datos obligatorios", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            count++;
            if (nudNumEnjambresRt.Value == 0)
            {
                MessageBox.Show("Ingresa el número de ejambres retirados", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            count++;
            if (count == 2)
            {
                MessageBox.Show("Renta registrada exitosamente", "Retiro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                val = true; this.Close();
            }
        }

        private void FormRetiro_FormClosing(object sender, FormClosingEventArgs e)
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

        private void chkCobradoRt_CheckedChanged(object sender, EventArgs e)
        {
            //Si se marca que se cobró, los campos monto y monto extra se habilitarán. Si se desmarcán se inhabilitará de nuevo
            if (chkCobradoRt.Checked)
            {
                nudMontoExtraRt.Enabled = true;
                nudMontoRt.Enabled = true;
            }
            else
            {
                nudMontoExtraRt.Enabled = false;
                nudMontoRt.Enabled = false;
                nudMontoRt.Value = 0;
                nudMontoExtraRt.Value = 0;
            }
        }
    }
}
