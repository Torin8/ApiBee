using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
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
        string sIdcliente;
        public FormCliente()
        {
            InitializeComponent();
            consecutivo();
            dtpIngresoCL.MaxDate = DateTime.Today;
            dtpIngresoCL.Value = DateTime.Today;
        }

        private void FormCliente_Load(object sender, EventArgs e)
        {
            consecutivo();
        }

        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT  CAST((ISNULL(MAX(ID_CLIENTE),'0')+ 1) AS varchar) as consecutivo FROM CLIENTE";
           
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIdcliente = Convert.ToString(dr.GetString(0));
                }
                dr.Close();
            }
            catch(Exception ex) {
                MessageBox.Show( "No se pudo obtener el folio " + ex.Message);
              
            }
            finally
            { 
                con.Close();
               
            }
           

        }
        
        //guarda los campos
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

                    // Consulta SQL para insertar el cliente en la base de datos
                    string query = @"INSERT INTO CLIENTE 
                        (ID_CLIENTE, NOMBRE, APELLIDO, EMPRESA, RFC, PUESTO, RAZON_SOCIAL, NUMERO_TELEFONICO, EMAIL) 
                        VALUES 
                        (@IdCliente, @Nombre, @Apellido, @Empresa, @RFC, @Puesto, @RazonSocial, @NumeroTelefonico, @Email)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                       // cmd.Parameters.AddWithValue("@IdCliente", Guid.NewGuid().ToString());
                        cmd.Parameters.AddWithValue("@IdCliente", sIdcliente);
                        cmd.Parameters.AddWithValue("@Nombre", txtNombreCL.Text);
                        cmd.Parameters.AddWithValue("@Apellido", txtApellidoCL.Text);
                        cmd.Parameters.AddWithValue("@Empresa", (object) txtEmpresa.Text ?? DBNull.Value); // Permitir valores NULL
                        cmd.Parameters.AddWithValue("@RFC", (object)txtRFC.Text ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Puesto", (object) txtPuesto.Text ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@RazonSocial", (object) txtRSocial.Text ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@NumeroTelefonico", txtTel.Text);
                        cmd.Parameters.AddWithValue("@Email", (object) txtCorrElec.Text ?? DBNull.Value);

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
                        MessageBox.Show("Datos grabados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        txtNombreCL.Focus();
                    }
                }

            }

            return guardado;
        }

        //valida los campos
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

        //limpia campos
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

        //GUARDAR
        private void btnGuardarCL_Click(object sender, EventArgs e)
        {
            if (validar()) // Si la validación es correcta
            {
                Guardar();
            }
        }

        //CERRAR VENTANA
        private void FormCliente_FormClosing(object sender, FormClosingEventArgs e)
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

            // Mostrar mensaje de confirmación si hay datos en alguno de los campos
            DialogResult CerrarForm = MessageBox.Show("Los datos se perderán. ¿Desea guardar el registro?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);

            if (CerrarForm == DialogResult.Yes)
            {
                if (validar()) // Llamamos a una función que hace todas las validaciones
                {
                    Guardar();
                }
                else
                {
                    // Cancelar el cierre si hay errores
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
            if (!char.IsDigit(e.KeyChar) && !char.IsUpper(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

    }
}
