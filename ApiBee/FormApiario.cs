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

        //Limpiar Campos

        //Validar
        private bool validar()
        {
            if (string.IsNullOrWhiteSpace(txtNombreAp.Text) || string.IsNullOrWhiteSpace(txtUbicacionAp.Text))
            {
                MessageBox.Show("Debe llenar los campos obligatorios", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            // Validar que el campo "Capacidad" sea mayor a 0
            if (nudCapacidadAp.Value <= 0)
            {
                MessageBox.Show("La capacidad debe ser mayor a 0.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            // Validar que se haya seleccionado si el apiario es rentado o no
            if (!rbSiRenta.Checked && !rbNoRenta.Checked)
            {
                MessageBox.Show("Debe especificar si el apiario es rentado o no.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        //limpiar campos
        private void LimpiarCampos()
        {
            txtUbicacionAp.Clear();
            txtNombreAp.Clear();
            rbNoRenta.Checked = false;
            rbSiRenta.Checked = false;
            nudCapacidadAp.Value = nudCapacidadAp.Minimum;
            nudDecesos.Value = nudDecesos.Minimum;
        }

        //Para ir a renta
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            FormRenta formRenta = new FormRenta();
            formRenta.Show();
        }

        //GUARDAR
        private void buttonGuardarApiario_Click(object sender, EventArgs e)
        {
            if (validar()) // Si la validación es correcta
            {
                //Guardar()
                MessageBox.Show("Datos grabados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                txtNombreAp.Focus();
            }
        }

        private void FormApiario_Load(object sender, EventArgs e)
        {

        }

        //Botones renta
        private void rbSiRenta_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSiRenta.Checked)
            {
                rbNoRenta.Checked = false;
            }
        }
        private void rbNoRenta_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNoRenta.Checked)
            {
                rbSiRenta.Checked = false;
            }
        }

        //CERRAR
        private void FormApiario_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult CerrarForm = MessageBox.Show("Los datos se perderán. ¿Desea guardar el registro?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
            if (CerrarForm == DialogResult.Yes)
            {
                if (validar()) // Llamamos a una función que hace todas las validaciones
                {
                    MessageBox.Show("Datos grabados existosamente");
                    // Aquí puedes llamar a tu función de guardado de datos si es necesario
                }
                else
                {
                    // Cancelar el cierre si hay errores
                    e.Cancel = true;
                }
            }
            else if (CerrarForm == DialogResult.No)
            {
                // Si el usuario elige no guardar, simplemente dejamos que la ventana se cierre
            }
            else
            {
                // Cancelar el cierre si elige "Cancelar"
                e.Cancel = true;
            }
        }
    }
}
