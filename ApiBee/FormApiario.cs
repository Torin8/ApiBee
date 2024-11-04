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
using static ApiBee.Clases.clConexion;

namespace ApiBee
{
    public partial class FormApiario : Form
    {
        string sIdapiario;
        public FormApiario()
        {
            InitializeComponent();
            consecutivo();
            dtpCreacionAp.MaxDate = DateTime.Today;
            dtpCreacionAp.Value = DateTime.Today;
        }

        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT  CAST((ISNULL(MAX(ID_APIARIO),'0')+ 1) AS varchar) as consecutivo FROM APIARIO";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIdapiario = Convert.ToString(dr.GetString(0));
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo obtener el folio " + ex.Message);

            }
            finally
            {
                con.Close();

            }


        }

        //guardar
        public bool Guardar()
        {
            bool guardado = false;
            string cadenaConexion = conexion.miconexion;

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Consulta SQL para insertar en la tabla APIARIO
                    string query = @"INSERT INTO APIARIO 
                (ID_APIARIO, NOMBRE, CAPACIDAD, UBICACION, FECHA_ENTRADA, DECESOS, RENTA) 
                VALUES 
                (@IdApiario, @Nombre, @Capacidad, @Ubicacion, @FechaEntrada, @Decesos, @Renta)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        //Parámetros para la consulta SQL
                        //cmd.Parameters.AddWithValue("@IdApiario", Guid.NewGuid().ToString()); // Genera un ID
                        cmd.Parameters.AddWithValue("@IdApiario", sIdapiario);
                        cmd.Parameters.AddWithValue("@Nombre", txtNombreAp.Text);
                        cmd.Parameters.AddWithValue("@Capacidad", (int)nudCapacidadAp.Value);
                        cmd.Parameters.AddWithValue("@Ubicacion", txtUbicacionAp.Text);
                        cmd.Parameters.AddWithValue("@FechaEntrada", dtpCreacionAp.Value);
                        cmd.Parameters.AddWithValue("@Decesos", (int)nudDecesos.Value);
                        cmd.Parameters.AddWithValue("@Renta", rbSiRenta.Checked ? 1 : 0); // RENTA es tipo bit

                        //Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        //Verificar si el registro fue insertado
                        if (filasAfectadas > 0)
                        {
                            guardado = true;
                            consecutivo();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Manejar excepciones en caso de error
                    Console.WriteLine("Error al guardar el apiario: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Apiario guardado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        txtNombreAp.Focus();
                    }
                }
            }

            return guardado;
        }

        //Validar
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
            // Validar que se haya seleccionado si el apiario es rentado o no
            if (!rbSiRenta.Checked && !rbNoRenta.Checked)
            {
                MessageBox.Show("Debe especificar si el apiario es rentado o no.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        //verifica que este vacío
        private bool limpio()
        {
            if (string.IsNullOrWhiteSpace(txtUbicacionAp.Text) &&
                    !rbSiRenta.Checked && !rbNoRenta.Checked && // Ningún RadioButton seleccionado
                    string.IsNullOrWhiteSpace(txtNombreAp.Text) &&
                    nudCapacidadAp.Value == nudCapacidadAp.Minimum &&
                    nudDecesos.Value == nudDecesos.Minimum)
            {
                // Todos los campos están vacíos, cerrar
                return true;
            }
            else
            {
                return false;
            }
        }


        //limpiar campos
        private void LimpiarCampos()
        {
            txtUbicacionAp.Clear();
            txtNombreAp.Clear();
            rbNoRenta.Checked = false;
            rbSiRenta.Checked = false;
            nudCapacidadAp.Value = nudCapacidadAp.Minimum;
            nudDecesos.Value = nudDecesos.Minimum;
            dtpCreacionAp.Value = DateTime.Today;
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
            if (validar()) // Si la validación es correcta
            {
                Guardar();
            }
        }

        private void FormApiario_Load(object sender, EventArgs e)
        {
            consecutivo();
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

        

        //CERRAR
        private void FormApiario_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (limpio())
                {
                    return; //CIERRA
                }

                // Si hay datos
                DialogResult CerrarForm = MessageBox.Show(
                    "Los datos se perderán. ¿Desea guardar el registro?",
                    "Advertencia",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Exclamation
                );

                //Según respuesta del usuario
                if (CerrarForm == DialogResult.Yes)
                {
                    if (validar()) // Si la validación pasa
                    {
                        Guardar();
                    }
                    else
                    {
                        e.Cancel = true; // Cancelamos el cierre si la validación falla
                    }
                }
                else if (CerrarForm == DialogResult.No)
                {
                    // Permitir el cierre sin guardar.
                    // e.Cancel queda en false
                }
                else
                {
                    e.Cancel = true; // Elige Cancel y evitamos el cierre.
                }
            }
            catch (Exception ex)
            {
                // Manejar excepciones que puedan ocurrir durante el cierre
                MessageBox.Show("Error al cerrar el formulario: " + ex.Message);
                e.Cancel = true; // Cancelamos el cierre si hay un error inesperado
            }
        }
    }
}
