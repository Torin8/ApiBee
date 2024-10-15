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
            dtpCreacionAp.MaxDate = DateTime.Now;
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
            // Validar que el campo "Nombre" no esté vacío
            if (string.IsNullOrWhiteSpace(txtNombreAp.Text))
            {
                MessageBox.Show("El campo 'Nombre' no puede estar vacío.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar que el campo "Ubicación" no esté vacío
            if (string.IsNullOrWhiteSpace(txtUbicacionAp.Text))
            {
                MessageBox.Show("El campo 'Ubicación' no puede estar vacío.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar que el campo "Capacidad" sea mayor a 0
            if (nudCapacidadAp.Value <= 0)
            {
                MessageBox.Show("La capacidad debe ser mayor a 0.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar que se haya seleccionado si el apiario es rentado o no
            if (!rbSiRenta.Checked && !rbNoRenta.Checked)
            {
                MessageBox.Show("Debe especificar si el apiario es rentado o no.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Si todas las validaciones pasan, proceder a guardar
            //GuardarApiario();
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
    }
}
