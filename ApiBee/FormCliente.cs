using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormCliente : Form
    {
        public FormCliente()
        {
            InitializeComponent();
            dtpIngresoCL.MaxDate = DateTime.Now;
        }


        //Condición para el teléfono
        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // Si no es un número ni una tecla de control, cancelar el evento
                e.Handled = true;
                MessageBox.Show("Introducir sólo números");
            }
        }



        private void FormCliente_Load(object sender, EventArgs e)
        {

        }

        //GUARDAR
        private void btnGuardarCL_Click(object sender, EventArgs e)
        {
            // Validación de que el campo "Nombre" no esté vacío
            if (string.IsNullOrWhiteSpace(txtNombreCL.Text))
            {
                MessageBox.Show("El campo 'Nombre' no puede estar vacío.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de que el campo "Apellido" no esté vacío
            if (string.IsNullOrWhiteSpace(txtApellidoCL.Text))
            {
                MessageBox.Show("El campo 'Apellido' no puede estar vacío.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de que el campo "Teléfono" no esté vacío
            if (string.IsNullOrWhiteSpace(txtTel.Text))
            {
                MessageBox.Show("El campo 'Teléfono' no puede estar vacío.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            //CORREO ELECTRÓNICO
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(txtCorreoElectronico.Text, pattern))
            {
                MessageBox.Show("Por favor, introduce una dirección de correo electrónico válida.", "Correo Electrónico No Válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }
    }
}
