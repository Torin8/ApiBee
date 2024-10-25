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
    public partial class FormColmenaEditar : Form
    {
        public FormColmenaEditar()
        {
            InitializeComponent();
            //Condiciones
        }

        private bool datosGuardados = false;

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

        //Validar
        private bool validar()
        {
            if (cbxApiarioCo.SelectedItem == "" || cbxOrigenCo.SelectedItem == "" || cbxEstadoCo.SelectedItem == "")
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

        private void FormColmenaEditar_Load(object sender, EventArgs e)
        {

        }

        //GUARDAR
        private void btnGuardarCo_Click(object sender, EventArgs e)
        {
            if (validar()) // Si la validación es correcta
            {
                //Guardar()
                MessageBox.Show("Datos editados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                datosGuardados = true;
            }
        }

        //CERRAR
        private void FormColmenaEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (datosGuardados == false) // Si los cambios no han sido guardados
            {
                DialogResult result = MessageBox.Show("¿Desea guardar los cambios antes de salir?", "Guardar Cambios", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    //Guardar()
                    validar();
                    MessageBox.Show("Datos editados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    datosGuardados = true;
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true; // Cancela el cierre de la ventana si el usuario selecciona "Cancelar"
                }
            }
           
        }
    }
    
}
