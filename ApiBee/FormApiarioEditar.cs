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
using static ApiBee.Clases.clConexion;
using ApiBee.Clases;

namespace ApiBee
{
    public partial class FormApiarioEditar : Form
    {
        int Idapi;
        bool editado = false;
        public FormApiarioEditar(int sIdapi)
        {
            InitializeComponent();
            apiarioInicial();
            Idapi = sIdapi;
            cargarfolio(Idapi);
        }

        private void apiarioInicial()
        {
            dtpCreacionAp.MaxDate = DateTime.Today;
            dtpCreacionAp.Value = DateTime.Today;
            this.Size = new Size(575, 578);
            btnGuardar.Location = new Point(400, 459);
            groupBoxRenta.Visible = false;
            groupBoxFechasRenta.Visible = false;
        }

        private void mostrarRenta()
        {
            this.Size = new Size(1159, 686);
            btnGuardar.Location = new Point(962, 576);
            groupBoxFechasRenta.Visible = true;
            groupBoxRenta.Visible = true;
        }

        public void cargarfolio(int id_apiario)
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT * FROM APIARIO WHERE ID_APIARIO = " + id_apiario;

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dtpCreacionAp.Value = Convert.ToDateTime(dr.GetValue(11));
                    txtNombreAp.Text = Convert.ToString(dr.GetString(2)); // Nombre
                    nudCapacidadAp.Value = Convert.ToInt32(dr.GetValue(3)); // Capacidad
                    txtUbicacionAp.Text = Convert.ToString(dr.GetValue(4)); // Ubicación
                    bool esRenta = dr.GetBoolean(7); // Renta
                    rbSiRenta.Checked = esRenta;
                    rbNoRenta.Checked = !esRenta;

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
                mostrarRenta();
                rbNoRenta.Checked = false;
            }
        }
        private void rbNoRenta_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNoRenta.Checked)
            {
                apiarioInicial();
                rbSiRenta.Checked = false;
            }
        }



        private bool datosGuardados = false;

        public bool Editar(string id_apiario)
        {
            bool editado = false;
            string cadenaConexion = conexion.miconexion;

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Consulta SQL para actualizar la tabla APIARIO
                    string query = @"UPDATE APIARIO SET 
                ID_CLIENTE = @IdCliente,
                NOMBRE = @Nombre,
                CAPACIDAD = @Capacidad,
                UBICACION = @Ubicacion,
                FECHA_ENTRADA = @FechaEntrada,
                DECESOS = @Decesos,
                RENTA = @Renta,
                MONTO_RENTA = @MontoRenta
                WHERE ID_APIARIO = @IdApiario";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        cmd.Parameters.AddWithValue("@IdApiario", id_apiario); //tualiza eel ID existente 
                        cmd.Parameters.AddWithValue("@IdCliente", DBNull.Value);
                        cmd.Parameters.AddWithValue("@Nombre", txtNombreAp.Text);
                        cmd.Parameters.AddWithValue("@Capacidad", (int)nudCapacidadAp.Value);
                        cmd.Parameters.AddWithValue("@Ubicacion", txtUbicacionAp.Text);
                        cmd.Parameters.AddWithValue("@FechaEntrada", dtpCreacionAp.Value);
                        cmd.Parameters.AddWithValue("@Renta", rbSiRenta.Checked ? 1 : 0);

                        // Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Verificar si el registro fue editado
                        if (filasAfectadas > 0)
                        {
                            editado = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Manejar excepciones en caso de error
                    Console.WriteLine("Error al editar el apiario: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Datos de apiario editados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtNombreAp.Focus();
                        editado = true;
                        //argarfolio();
                    }
                }
            }

            return editado;
        }

        //EDITAR
        private void btnApiario_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                //Editar();
                //cargarfolio();
                editado = true;
            }
        }

        //CARGAR FOLIO
        private void FormApiarioEditar_Load(object sender, EventArgs e)
        {
            //cargarfolio();

        }

        //CERRAR
        private void FormApiarioEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (editado == false) // si el formulario ya está editado, cerrarlo sin confirmación
            {
                e.Cancel = false; // Permitir el cierre
                return;
            }
            else
            {
                // Si no está editado, preguntar al usuario
                DialogResult CerrarForm = MessageBox.Show(
                    "¿Desea guardar el registro?",
                    "Advertencia",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Exclamation
                );

                // Según respuesta del usuario
                if (CerrarForm == DialogResult.Yes)
                {
                    if (validar()) // Si la validación pasa
                    {
                        //editar(); // Aquí llamas al método que guarda los cambios
                    }
                    else
                    {
                        e.Cancel = true; // Cancelamos el cierre si la validación falla
                    }
                }
                else if (CerrarForm == DialogResult.No)
                {
                    e.Cancel = false; // Permitir el cierre sin guardar
                }
                else
                {
                    e.Cancel = true; // Elige Cancel y evitamos el cierre.
                }
            }
        }
    }
}
