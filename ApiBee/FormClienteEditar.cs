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
    public partial class FormClienteEditar : Form
    {
        public FormClienteEditar()
        {
            InitializeComponent();
            dtpIngresoCL.MaxDate = DateTime.Now;
        }

        //Condición teléfono
        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // Si no es un número ni una tecla de control, cancelar el evento
                e.Handled = true;
                MessageBox.Show("Introducir únicamente números");
            }
        }

        private void FormClienteEditar_Load(object sender, EventArgs e)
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
            if (!Regex.IsMatch(txtCorrElec.Text, pattern))
            {
                MessageBox.Show("Por favor, introduce una dirección de correo electrónico válida.", "Correo Electrónico No Válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Confirmación
            DialogResult result = MessageBox.Show("¿Está seguro de que desea editar los datos?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Si el usuario está seguro, proceder con el guardado
                //GuardarCliente();
            }
            else
            {
                // Si el usuario no está seguro, no hacer nada
                MessageBox.Show("El registro no se ha guardado.", "Operación cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void FormClienteEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult CerrarForm = MessageBox.Show("¿Desea cerrar esta ventana? Los datos no se guardarán", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (CerrarForm == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
