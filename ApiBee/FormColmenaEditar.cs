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
            dtpCreacionCo.MaxDate = DateTime.Now;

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


        //Condiciones sobre la edición (no se pueden retirar los datos... etc)

        private void FormColmenaEditar_Load(object sender, EventArgs e)
        {

        }

        //GUARDAR
        private void btnGuardarCo_Click(object sender, EventArgs e)
        {

            // Verificar que se haya seleccionado un apiario
            if (cbxApiarioCo.SelectedItem == null)
            {
                //MessageBox.Show("Debe seleccionar un apiario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verificar que se haya seleccionado un origen
            if (cbxOrigenCo.SelectedItem == null)
            {
                // MessageBox.Show("Debe seleccionar un origen.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verificar que se haya seleccionado un estado
            if (cbxEstadoCo.SelectedItem == null)
            {
                //MessageBox.Show("Debe seleccionar un estado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verificar que se haya seleccionado una opción de abeja reina
            if (!rbSiReina.Checked && !rbNoReina.Checked)
            {
                MessageBox.Show("Debe seleccionar si la colmena tiene o no una abeja reina.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verificar que se haya seleccionado una opción de alza
            if (!rbSiAlza.Checked && !rbNoAlza.Checked)
            {
                MessageBox.Show("Debe seleccionar si la colmena tiene o no una alza.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void FormColmenaEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult CerrarForm = MessageBox.Show("¿Desea cerrar esta ventana? Los datos no se guardarán", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (CerrarForm == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
