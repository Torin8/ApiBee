using ApiBee.clasesT;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormRenta : Form
    {
        //variable que no permite que el MessageBox del evento closing se ejecute
        private bool val = false;
        public FormRenta()
        {
            InitializeComponent();
            fechaHoy();
        }
        private void cargarCliente()
        {
            Clases.clCliente re = new Clases.clCliente();
            cbxClienteRe.DataSource = re.cargarCliente();
            cbxClienteRe.DisplayMember = "nombre";
            cbxClienteRe.ValueMember = "id_cliente";

        }
        private void fechaHoy()
        {
            dtpEntradaRe.MinDate = DateTime.MinValue;
            dtpSalidaRe.MaxDate = DateTime.MaxValue;
            dtpSalidaRe.Value = DateTime.Today;
            dtpEntradaRe.Value = DateTime.Today;
        }
        private bool validar()
        {
            if (cbxClienteRe.Text == "" | txtLugarRe.Text == "")
            {
                MessageBox.Show("Rellena los datos obligatorios", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (nudMontoRe.Value <= 0)
            {
                MessageBox.Show("Ingresa un monto adquirido", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpEntradaRe.Value == dtpSalidaRe.Value)
            {
                MessageBox.Show("Las fechas de entrada y salida no pueden ser iguales", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpEntradaRe.Value > dtpSalidaRe.Value)
            {
                MessageBox.Show("Las fecha de entrada no puede ser mayor a la de salida", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private bool evitarGuardar()
        {
            if (cbxClienteRe.Text == "" & txtLugarRe.Text == "" & txtCultivoRe.Text == "" & nudMontoRe.Value == 0
                & chkCobradoRe.Checked == false & chkFacturaRe.Checked == false)
            {
                return true;
            }
            return false;
        }

        private void guardar()
        {
            MessageBox.Show("Renta registrada exitosamente", "Renta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void limpiar()
        {
            cbxClienteRe.SelectedIndex = -1;
            txtLugarRe.Clear();
            txtCultivoRe.Clear();
            nudMontoRe.Value = 0;
            chkCobradoRe.Checked = false;
            chkFacturaRe.Checked = false;
            fechaHoy();
        }

        private void btnGuardarRe_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                guardar();
                limpiar();
                this.Close();
            }

        }

        private void FormRenta_FormClosing(object sender, FormClosingEventArgs e)
        {
            //se ejecutará el MessageBox si el usuario cierra el form y no se guardaron los datos
            if (evitarGuardar() == false)
            {
                //Pregunta al usuario si desea cerrar el form
                DialogResult CerrarForm = MessageBox.Show("Los datos se perderán. ¿Desea guardar el registro?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
                if (CerrarForm == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {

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

        private void FormRenta_Load(object sender, EventArgs e)
        {
            cargarCliente();
            cbxClienteRe.SelectedIndex = -1;
        }
    }
}
