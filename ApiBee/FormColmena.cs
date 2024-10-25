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
    public partial class FormColmena : Form
    {
        public FormColmena()
        {
            InitializeComponent();
        }

        private void FormColmena_Load(object sender, EventArgs e)
        {

        }

        //Limpiar Campos
        private void LimpiarCampos()
        {
            textBoxCapacidadC.Clear();
            rbSiReina.Checked = false;
            rbNoReina.Checked = false;
            rbSiAlza.Checked = false;
            rbNoAlza.Checked = false;
            cbxApiarioCo.SelectedIndex = -1;
            cbxOrigenCo.SelectedIndex = -1;
            cbxEstadoCo.SelectedIndex = -1;
            dtpCreacionCo.Value = DateTime.Now;
            nudBastidoresCo.Value = nudBastidoresCo.Minimum;
        }

        //Validar
        private bool validar()
        {
            if (cbxApiarioCo.SelectedItem == null || cbxOrigenCo.SelectedItem == null || cbxEstadoCo.SelectedItem == null)
            {
                MessageBox.Show("Datos grabados exitosamente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            //verificar bastidores
            if (nudBastidoresCo.Value <= 0)
            {
                MessageBox.Show("La capacidad debe ser mayor a 0.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Verificar que se haya seleccionado una opción de abeja reina
            if (!rbSiReina.Checked && !rbNoReina.Checked)
            {
                MessageBox.Show("Seleccione si la colmena tiene o no una abeja reina.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            // Verificar que se haya seleccionado una opción de alza
            if (!rbSiAlza.Checked && !rbNoAlza.Checked)
            {
                MessageBox.Show("Seleccione si la colmena tiene o no una alza.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        //Botones Reina
        private void rbSiReina_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSiReina.Checked)
            {
                rbNoReina.Checked = false;
            }
        }
        private void rbNoReina_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNoReina.Checked)
            {
                rbSiReina.Checked = false;
            }
        }

        //Botones Alza
        private void rbSiAlza_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSiAlza.Checked)
            {
                rbNoAlza.Checked = false;
            }
        }
        private void rbNoAlza_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNoAlza.Checked)
            {
                rbSiAlza.Checked = false;
            }
        }

        //GUARDAR
        private void btnGuardarCo_Click(object sender, EventArgs e)
        {
            if (validar()) // Si la validación es correcta
            {
                //Guardar()
                MessageBox.Show("Datos grabados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
        }

        //CERRAR
        private void FormColmena_FormClosing(object sender, FormClosingEventArgs e)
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
