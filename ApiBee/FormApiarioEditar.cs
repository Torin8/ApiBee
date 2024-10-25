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
    public partial class FormApiarioEditar : Form
    {
        public FormApiarioEditar()
        {
            InitializeComponent();
        }

        private bool datosGuardados = false;

        //validar campos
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
            return true;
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

        //GUARDAR
        private void btnApiario_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                //Guardar()
                MessageBox.Show("Datos editados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNombreAp.Focus();
                datosGuardados = true;
                //se deben actualizar los valores en tiempo real?
            }
        }


        private void FormApiarioEditar_Load(object sender, EventArgs e)
        {

        }

        private void FormApiarioEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!datosGuardados) // Si los cambios no han sido guardados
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
                        txtNombreAp.Focus();
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        e.Cancel = true; // Cancela el cierre de la ventana si el usuario selecciona "Cancelar"
                    }
                }
            }
        }
    }
}
