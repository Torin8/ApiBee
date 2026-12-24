using ApiBee.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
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
        clCliente c = new clCliente();
        int idcliente;
        bool editado = false;
        public event Action RegistroEditado;


        public FormClienteEditar(int sIdcliente)
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            idcliente = sIdcliente;
            cargarcliente(idcliente);
        }


        //- - - - - - - - - - - - - - CONDICIONES

        //Condición teléfono
        private void txtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // Si no es un número ni una tecla de control, cancelar el evento
                e.Handled = true;
                MessageBox.Show("Introducir únicamente números.");
            }
        }



        //- - - - - - - - - - - - - - METODOS

        private void cargarcliente(int id_cliente) //CARGA EL FOLIO
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT NOMBRE, APELLIDO, EMPRESA, RFC, PUESTO, RAZON_SOCIAL, " +
                "NUMERO_TELEFONICO, EMAIL, FECHA_INGRESO FROM Cliente WHERE ID_CLIENTE='" + id_cliente + "'";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNombreCL.Text = Convert.ToString(dr.GetString(0));
                    txtApellidoCL.Text = Convert.ToString(dr.GetString(1));
                    txtEmpresa.Text = Convert.ToString(dr.GetString(2));
                    txtRFC.Text = Convert.ToString(dr.GetString(3));
                    txtPuesto.Text = Convert.ToString(dr.GetString(4));
                    txtRSocial.Text = Convert.ToString(dr.GetString(5));
                    txtTel.Text = Convert.ToString(dr.GetString(6));
                    txtCorrElec.Text = Convert.ToString(dr.GetString(7));
                    dtpIngresoCL.Value = (dr.GetDateTime(8));
                    datosIguales();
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
        private void datosIguales()
        {
            c.Nombre1 = txtNombreCL.Text;
            c.Apellido1 = txtApellidoCL.Text;
            c.RFC1 = txtRFC.Text;
            c.Puesto1 = txtPuesto.Text;
            c.RazonSocial1 = txtRSocial.Text;
            c.NumeroTelefonico1 = txtTel.Text;
            c.Email1 = txtCorrElec.Text;
            c.Empresa1 = txtEmpresa.Text;
        }
        private bool evitarGuardar()
        {
            if(c.Nombre1 == txtNombreCL.Text & c.Apellido1 == txtApellidoCL.Text & c.RFC1 == txtRFC.Text
                & c.Puesto1 == txtPuesto.Text & c.RazonSocial1 == txtRSocial.Text & c.NumeroTelefonico1 == txtTel.Text
                & c.Email1 == txtCorrElec.Text & c.Empresa1 == txtEmpresa.Text)
            {
                return true;
            }
            else
            {
                return false;
            }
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
            if (txtRFC.Text.Length < 12 || txtRFC.Text.Length > 13)
            {
                MessageBox.Show("RFC de 12 o 13 caracteres.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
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

        public bool Editar(int id_cliente)
        {
            bool editado = false;
            string cadenaConexion = Clases.clConexion.conexion.miconexion;

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Consulta SQL para actualizar la tabla APIARIO
                    string query = @"UPDATE CLIENTE SET 
                             NOMBRE = @Nombre,
                             APELLIDO = @Apellido,
                             EMPRESA = @Empresa,
                             RFC = @RFC,
                             RAZON_SOCIAL = @RS,
                             NUMERO_TELEFONICO = @NT,
                             EMAIL = @Email,
                             FECHA_INGRESO = @FI
                             WHERE ID_CLIENTE = @IdCliente";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        cmd.Parameters.AddWithValue("@IdCliente", id_cliente);
                        cmd.Parameters.AddWithValue("@Nombre", txtNombreCL.Text);
                        cmd.Parameters.AddWithValue("@Apellido", txtApellidoCL.Text);
                        cmd.Parameters.AddWithValue("@Empresa", txtEmpresa.Text);
                        cmd.Parameters.AddWithValue("@RFC", txtRFC.Text);
                        cmd.Parameters.AddWithValue("@RS", txtRSocial.Text);
                        cmd.Parameters.AddWithValue("@NT", txtTel.Text);
                        cmd.Parameters.AddWithValue("@Email", txtCorrElec.Text);
                        cmd.Parameters.AddWithValue("@FI", dtpIngresoCL.Value);

                        // Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Verificar si el registro fue editado
                        if (filasAfectadas > 0)
                        {
                            editado = true;
                            datosIguales();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Manejar excepciones en caso de error
                    Console.WriteLine("Error al editar el cliente: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Datos de cliente editados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtNombreCL.Focus();
                        editado = true;


                    }
                }
            }

            return editado;
        }



        //- - - - - - - - - - - - - - EVENTOS

        private void FormClienteEditar_Load(object sender, EventArgs e)
        {
            cargarcliente(idcliente);
        }

        //Botón Editar
        private void btnGuardarCL_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                Editar(idcliente);
                
                RegistroEditado?.Invoke(); // notificar que se debe refrescar dgvCL

                this.Refresh(); //REFRESCA EL REGISTRO

            }
        }

        //CERRAR
        private void FormClienteEditar_FormClosing(object sender, FormClosingEventArgs e)
        {

            if (editado == false & evitarGuardar() == true) // si el formulario ya está editado, cerrarlo sin confirmación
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
                        Editar(idcliente);
                        RegistroEditado?.Invoke();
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

        private void FormClienteEditar_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }

    
}
