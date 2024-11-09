using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ApiBee.Clases.clConexion;
using System.Windows.Forms;
using ApiBee.Clases;

namespace ApiBee
{
    public partial class FormPresentacion : Form
    {
        int sIdp;
        
        /*
        private FormProducto _formProducto;
        // Constructor que recibe una referencia a FormProducto
        public FormPresentacion(FormProducto formProducto)
        {
            InitializeComponent();
            _formProducto = formProducto;
        }
        */

        public FormPresentacion()
        {
            InitializeComponent();
            consecutivo();
        }

        //- - - - - - - - - METODOS
        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_PRESENTACION), 0)+ 1 as consecutivo FROM PRESENTACION\r\n";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIdp =  dr.GetInt32(0);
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
                    string query = @"INSERT INTO PRESENTACION 
                        (ID_PRESENTACION, FORMATO, UNIDAD) 
                        VALUES 
                        (@IdPresentacion, @Formato, @Unidad)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        // cmd.Parameters.AddWithValue("@IdCliente", Guid.NewGuid().ToString());
                        cmd.Parameters.AddWithValue("@IdPresentacion", sIdp);
                        cmd.Parameters.AddWithValue("@Formato", txtNombrePr.Text);
                        cmd.Parameters.AddWithValue("@Unidad", txtUnidad.Text);

                        // Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Verificar si el registro fue insertado
                        if (filasAfectadas > 0)
                        {
                            guardado = true;
                            consecutivo();
                            LimpiarCampos();
                            this.Close();
                        }

                    }
                }
                catch (Exception ex)
                {
                    // Manejar excepciones en caso de error
                    Console.WriteLine("Error al guardar la presentación: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Presentación grabada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        txtNombrePr.Focus();
                        guardado = true;
                        this.Close();
                    }
                }

            }

            return guardado;
        }

        private bool validar()
        {
            if (string.IsNullOrWhiteSpace(txtNombrePr.Text) || string.IsNullOrWhiteSpace(txtUnidad.Text))
            {
                MessageBox.Show("Debe llenar los campos obligatorios", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void LimpiarCampos()
        {
            txtNombrePr.Text = "";
            txtUnidad.Text = "";
        }

        private bool limpio() //verifica que esté vacío
        {
            if (string.IsNullOrWhiteSpace(txtNombrePr.Text) &&
                string.IsNullOrWhiteSpace(txtUnidad.Text)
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

      

       

        //- - - - - - - - - EVENTOS

        private void btnGuardarPresentación_Click(object sender, EventArgs e)
        {
            if (validar()) // Si la validación es correcta
            {
                Guardar();

                    clProducto re = new clProducto();
                  
                
                FormProducto Producto = new FormProducto();
                this.Close();
                Producto.ShowDialog();
            }
        }

        private void FormPresentacion_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (limpio())
                {
                    return; //CIERRA
                }
                else
                {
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
                        if (validar())
                        {
                            Guardar();
                            //_formProducto.Actualizarcbx();
                        }
                        else
                        {
                            e.Cancel = true; // Cancelar el cierre si la validación falla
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

            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al cerrar el formulario: " + ex.Message);
                e.Cancel = true; // Cancelar el cierre si hay un error inesperado
            }
        }

        private void FormPresentacion_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }




        //- - - - - - - - - PRENDIENTES
        //Cuando se cierre el form, el combobox del form producto debe recargarse
        //para que se le añadan las nuevas opciones y no tener que reiniciar y 
        //volverlo tedioso
    }
}
