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
    public partial class FormProducto : Form
    {
        public FormProducto()
        {
            InitializeComponent();
        }

        //Limpia campos
        private void LimpiarCampos()
        {

            txtNombrePr.Clear();
            cbxFormatoPr.SelectedIndex = -1; 
            cbxUnidadPr.SelectedIndex = -1;  
            nudPrecioPr.Value = nudPrecioPr.Minimum;
            nudCantidadPr.Value = nudCantidadPr.Minimum;
        }

        //validar campos
        private bool validar()
        {
            // Verificar 
            if (string.IsNullOrWhiteSpace(txtNombrePr.Text) || cbxFormatoPr.SelectedItem == null || cbxUnidadPr.SelectedIndex == -1)
            {
                MessageBox.Show("Debe llenar los campos obligatorios", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Verificar que el "precio unitario" sea mayor a 0
            if (nudPrecioPr.Value == 0)
            {
                MessageBox.Show("Indique el precio unitario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        //GUARDAR
        private void btnGuardarPr_Click(object sender, EventArgs e)
        {
            if (validar()) // Si la validación es correcta
            {
                //Guardar()
                MessageBox.Show("Producto registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                txtNombrePr.Focus();
            }

        }

        //Combo box de unidades (ml, l, gr, kl)
        private void cbxFormatoPr_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Limpiar las opciones anteriores en el ComboBox de Unidad
            cbxUnidadPr.Items.Clear();

            // Obtener la opción seleccionada en el ComboBox de Formato
            string formatoSelec = cbxFormatoPr.SelectedItem.ToString();

            // Dependiendo del formato seleccionado, añadir las opciones correspondientes en Unidad
            switch (formatoSelec)
            {
                case "Chico":
                case "Mediano":
                case "Grande":
                    // Si el formato es Chico, Mediano o Grande, añadir estas unidades
                    cbxUnidadPr.Enabled = true;
                    cbxUnidadPr.Items.Clear();
                    cbxUnidadPr.Items.Add("Litros");
                    cbxUnidadPr.Items.Add("Mililitros");
                    cbxUnidadPr.Items.Add("Gramos");
                    cbxUnidadPr.Items.Add("Kilogramos");
                    break;

                case "Organismo":
                case "Unidad":
                    // Si el formato es Organismo o Unidad, no añadir opciones
                    cbxUnidadPr.Items.Clear();
                    cbxUnidadPr.Items.Add("-");
                    break;

                default:
                    // En caso de que no haya una selección válida
                    MessageBox.Show("Formato no válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }

        }

        private void FormProducto_Load(object sender, EventArgs e)
        {

        }

        //CERRAR VENTANA
        private void FormProducto_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult CerrarForm = MessageBox.Show("Los datos se perderán. ¿Desea guardar el registro?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
            if (CerrarForm == DialogResult.Yes)
            {
                if (validar()) 
                {
                    //Guardar()
                    MessageBox.Show("Producto registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    txtNombrePr.Focus();
                }
                else
                {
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
