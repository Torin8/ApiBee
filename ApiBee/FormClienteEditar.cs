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

        private bool datosGuardados = false;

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

        //validar campos
        private bool validar()
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";


            // Validación de campos obligatorios
            if (string.IsNullOrWhiteSpace(txtApellidoCL.Text) || string.IsNullOrWhiteSpace(txtNombreCL.Text) || string.IsNullOrWhiteSpace(txtTel.Text))
            {
                MessageBox.Show("Debe llenar los campos obligatorios", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Validación RFC
            if (txtRFC.Text.Length < 12 || txtRFC.Text.Length > 13)
            {
                MessageBox.Show("RFC de 12 o 13 caracteres", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Validación del correo electrónico
            if (!Regex.IsMatch(txtCorrElec.Text, pattern))
            {
                MessageBox.Show("Correo electrónico inválido", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Si todo es correcto, devolvemos true
            return true;
        }

        //GUARDAR
        private void btnGuardarCL_Click(object sender, EventArgs e)
        {
            if (validar()) 
            {
                //Guardar()
                MessageBox.Show("Datos editados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                datosGuardados = true;
                txtNombreCL.Focus();
            }
        }

        //CERRAR
        private void FormClienteEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Verificar si todos los campos están vacíos
            if (string.IsNullOrWhiteSpace(txtRFC.Text) &&
                string.IsNullOrWhiteSpace(txtApellidoCL.Text) &&
                string.IsNullOrWhiteSpace(txtNombreCL.Text) &&
                string.IsNullOrWhiteSpace(txtEmpresa.Text) &&
                string.IsNullOrWhiteSpace(txtPuesto.Text) &&
                string.IsNullOrWhiteSpace(txtTel.Text) &&
                string.IsNullOrWhiteSpace(txtRSocial.Text) &&
                string.IsNullOrWhiteSpace(txtCorrElec.Text) &&
                dtpIngresoCL.Value == DateTime.Today)
            {
                return;
            }

            if (!datosGuardados) // Si los cambios no han sido guardados
            {
                DialogResult result = MessageBox.Show("¿Desea guardar los cambios antes de salir?", "Guardar Cambios", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    
                    validar();
                    //Guardar()
                    MessageBox.Show("Datos editados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    datosGuardados = true;
                    txtNombreCL.Focus();
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true; // Cancela el cierre de la ventana si el usuario selecciona "Cancelar"
                }
            }
        }
    }
}
