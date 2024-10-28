using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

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



        //EDITAR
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

        //CARGAR FOLIO
        private void FormApiarioEditar_Load(object sender, EventArgs e)
        {
            void cargarfolio(int idApiario)
            {
                // Consulta SQL para obtener los datos de un apiario específico
                string sql = "SELECT IdCliente, Nombre, Capacidad, Ubicacion, FechaEntrada, FechaSalida, Decesos, Renta FROM Apiarios WHERE IdApiario = @idApiario";

                using (SqlConnection conn = new SqlConnection(Clases.clConexion.conexion.miconexion))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    // Asignación del parámetro para el IdApiario
                    cmd.Parameters.AddWithValue("@idApiario", idApiario);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Asignar los valores de la base de datos a los controles del formulario
                        txtNombreAp.Text = reader["Nombre"].ToString();
                        nudCapacidadAp.Value = Convert.ToInt32(reader["Capacidad"]);
                        txtUbicacionAp.Text = reader["Ubicacion"].ToString();
                        dtpCreacionAp.Value = Convert.ToDateTime(reader["FechaEntrada"]);
                        nudDecesos.Value = Convert.ToInt32(reader["Decesos"]);
                        //según el valor de "Renta"
                        bool renta = Convert.ToBoolean(reader["Renta"]);
                        rbSiRenta.Checked = renta;
                        rbNoRenta.Checked = !renta;
                    }
                    else
                    {
                        MessageBox.Show("Registro no encontrado.");
                    }

                    reader.Close();
                }
            }
        }

        //CERRAR
        private void FormApiarioEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!datosGuardados) // Si los cambios no han sido guardados
            {
                if (datosGuardados == false) // Si los cambios no han sido guardados
                {
                    DialogResult result = MessageBox.Show("¿Desea guardar los cambios antes de salir?", "Guardar Cambios", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        if (validar()) // Si la validación es correcta
                        {
                            //Guardar()
                            MessageBox.Show("Datos grabados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            datosGuardados = true;
                            txtNombreAp.Focus();
                        }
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
