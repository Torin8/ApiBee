using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ApiBee.Clases.clConexion;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Security.Cryptography;

namespace ApiBee
{
    public partial class FormCliente : Form
    {
        int sIdcliente;
        bool guardado = false;
        public event Action Registrado;
        public FormCliente()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            consecutivo();
            Empresa();
            dtpIngresoCL.MaxDate = DateTime.Today;
            dtpIngresoCL.Value = DateTime.Today;
        }



        //- - - - - - - - - METODOS

        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_CLIENTE), 0)+ 1 as consecutivo FROM CLIENTE";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIdcliente = dr.GetInt32(0);
                    dr.Close();
                }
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

        public bool Guardar()
        {
            bool guardado = false;
            string cadenaConexion = conexion.miconexion;
            consecutivo();
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Consulta SQL para insertar el cliente en la base de datos
                    string query = @"INSERT INTO CLIENTE 
                        (ID_CLIENTE, NOMBRE, APELLIDO, EMPRESA, RFC, PUESTO, RAZON_SOCIAL, NUMERO_TELEFONICO, EMAIL, FECHA_INGRESO, ACTIVO) 
                        VALUES 
                        (@IdCliente, @Nombre, @Apellido, @Empresa, @RFC, @Puesto, @RazonSocial, @NumeroTelefonico, @Email, @FechaIngreso, @ACT)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        // cmd.Parameters.AddWithValue("@IdCliente", Guid.NewGuid().ToString());
                        cmd.Parameters.AddWithValue("@IdCliente", System.Data.SqlDbType.Int).Value = sIdcliente;
                        cmd.Parameters.AddWithValue("@Nombre", txtNombreCL.Text);
                        cmd.Parameters.AddWithValue("@Apellido", txtApellidoCL.Text);
                        cmd.Parameters.AddWithValue("@Empresa", (object)txtEmpresa.Text); // Permitir valores NULL
                        cmd.Parameters.AddWithValue("@RFC", (object)txtRFC.Text);
                        cmd.Parameters.AddWithValue("@Puesto", (object)txtPuesto.Text);
                        cmd.Parameters.AddWithValue("@RazonSocial", (object)txtRSocial.Text);
                        cmd.Parameters.AddWithValue("@NumeroTelefonico", txtTel.Text);
                        cmd.Parameters.AddWithValue("@Email", (object)txtCorrElec.Text);
                        cmd.Parameters.AddWithValue("@FechaIngreso", (object)dtpIngresoCL.Value);
                        cmd.Parameters.AddWithValue("@ACT", 1);

                        // Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Verificar si el registro fue insertado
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
                    Console.WriteLine("Error al guardar el cliente: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Cliente grabado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        txtNombreCL.Focus();
                        FormVerClientes.ActualizarTabla?.Invoke();
                    }
                }

            }

            return guardado;
        }

        private bool validar()
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";


            // Validación de campos obligatorios
            if (string.IsNullOrWhiteSpace(txtApellidoCL.Text) || string.IsNullOrWhiteSpace(txtNombreCL.Text) || string.IsNullOrWhiteSpace(txtTel.Text))
            {
                MessageBox.Show("Debe llenar los campos obligatorios.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Validación RFC
            if (txtRFC.Text != "")
            {
                if (txtRFC.Text.Length < 12 || txtRFC.Text.Length > 13)
                {
                    MessageBox.Show("RFC de 12 o 13 caracteres.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
           
            

            // Validación del correo electrónico
            if (!Regex.IsMatch(txtCorrElec.Text, pattern))
            {
                MessageBox.Show("Correo electrónico inválido.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Si todo es correcto, devolvemos true
            return true;
        }

        private void LimpiarCampos()
        {
            txtRFC.Clear();
            txtApellidoCL.Clear();
            txtNombreCL.Clear();
            txtEmpresa.Clear();
            txtPuesto.Clear();
            txtTel.Clear();
            txtRSocial.Clear();
            txtCorrElec.Clear();
            dtpIngresoCL.Value = DateTime.Today;
        }

        private bool limpio() //verifica que esté vacío
        {
            if (string.IsNullOrWhiteSpace(txtRFC.Text) &&
                string.IsNullOrWhiteSpace(txtApellidoCL.Text) &&
                string.IsNullOrWhiteSpace(txtNombreCL.Text) &&
                string.IsNullOrWhiteSpace(txtEmpresa.Text) &&
                string.IsNullOrWhiteSpace(txtPuesto.Text) &&
                string.IsNullOrWhiteSpace(txtTel.Text) &&
                string.IsNullOrWhiteSpace(txtRSocial.Text) &&
                string.IsNullOrWhiteSpace(txtCorrElec.Text)
                )
            {
                // Todos los campos están vacíos, cerrar
                return true;
            }
            else
            {
                return false;
            }

        }

        private void Empresa()
        {
            if (string.IsNullOrWhiteSpace(txtEmpresa.Text))
            {
                txtPuesto.Enabled = false;
                txtRSocial.Enabled = false;
            }
        }

        //- - - - - - - - - EVENTOS

        //Botón Guardar
        private void btnGuardarCL_Click(object sender, EventArgs e)
        {
            if (validar()) // Si la validación es correcta
            {
                Guardar();
            }
        }

        //CERRAR
        private void FormCliente_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (limpio())
                {
                    return; //CIERRA
                }

                // Si hay datos
                DialogResult CerrarForm = MessageBox.Show(
                    "¿Desea guardar el registro?",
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

        private void FormCliente_Load(object sender, EventArgs e)
        {
            consecutivo();
        }


        //- - - - - - - - - CONDICIONES

        //telefono condición
        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        //RFC mayus
        private void txtRFC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
            else
            {
                txtRFC.CharacterCasing = CharacterCasing.Upper;
            }
        }

        private void txtEmpresa_TextChanged(object sender, EventArgs e)
        {
            if (txtEmpresa.Text == "")
            {
                Empresa();
            }
            else
            {
                txtRSocial.Enabled = true;
                txtPuesto.Enabled = true;
            }

        }
    }
}
