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

        //GUARDAR
        private void btnGuardarPr_Click(object sender, EventArgs e)
        {
            // Verificar que el campo "nombre" esté lleno
            if (string.IsNullOrWhiteSpace(txtNombrePr.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verificar que el campo "formato" tenga un valor seleccionado
            if (cbxFormatoPr.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un formato para el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verificar que el "precio unitario" sea mayor a 0
            if (nudPrecioPr.Value == 0)
            {
                MessageBox.Show("El precio unitario debe ser mayor a 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Si todas las validaciones pasan, proceder con el guardado
            MessageBox.Show("Registro guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Aquí iría el código para guardar el producto
        }

        //Combo box de unidades
        private void cbxFormatoPr_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Limpiar las opciones anteriores en el ComboBox de Unidad
            cbxUnidadPr.Items.Clear();

            // Obtener la opción seleccionada en el ComboBox de Formato
            string formatoSelec = cbxFormatoPr.SelectedItem.ToString();

            // Dependiendo del formato seleccionado, añadir las opciones correspondientes en Unidad
            switch (formatoSelec)
            {
                case "Chico":case "Mediano":case "Grande":
                    // Si el formato es Chico, Mediano o Grande, añadir estas unidades
                    cbxUnidadPr.Enabled = true;
                    cbxUnidadPr.Items.Clear();
                    cbxUnidadPr.Items.Add("Litros");
                    cbxUnidadPr.Items.Add("Mililitros");
                    cbxUnidadPr.Items.Add("Gramos");
                    cbxUnidadPr.Items.Add("Kilogramos");
                    break;

                case "Organismo":case "Unidad":
                    // Si el formato es Organismo o Unidad, no añadir opciones
                    cbxUnidadPr.Enabled = false;
                    break;

                default:
                    // En caso de que no haya una selección válida
                    MessageBox.Show("Formato no válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }

        }
    }
}
