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


        //Condición para RFC


        //Condición para el teléfono
        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // Si no es un número ni una tecla de control, cancelar el evento
                e.Handled = true;
            }
        }

        private void txtRFC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtRFC.Text.Length < 12 || txtRFC.Text.Length > 13)
            {
                return;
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
                return;
            }

            // Validación de que el campo "Apellido" no esté vacío
            if (string.IsNullOrWhiteSpace(txtApellidoCL.Text))
            {
                return;
            }

            // Validación de que el campo "Teléfono" no esté vacío
            if (string.IsNullOrWhiteSpace(txtTel.Text))
            {
                return;
            }


            //CORREO ELECTRÓNICO
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(txtCorrElec.Text, pattern))
            {
                return;
            }

        }


        //CERRAR VENTANA
        private void FormCliente_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult CerrarForm = MessageBox.Show("¿Desea cerrar esta ventana? Los datos no se guardarán", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (CerrarForm == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
