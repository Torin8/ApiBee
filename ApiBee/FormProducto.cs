using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ApiBee.Clases.clConexion;

namespace ApiBee
{
    public partial class FormProducto : Form
    {
        string sIdproducto;
        string sIdpresentacion;
        public FormProducto()
        {
            InitializeComponent();
            consecutivo();
        }

        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT  CAST((ISNULL(MAX(ID_PRODUCTO),'0')+ 1) AS varchar) as consecutivo FROM PRODUCTO";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIdproducto = Convert.ToString(dr.GetString(0));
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

        //Limpia campos
        private void LimpiarCampos()
        {

            txtNombrePr.Clear();
            //cbxFormatoPr.SelectedIndex = -1; 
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

                    string query = @"INSERT INTO PRESENTACION
        (ID_PRESENTACION, UNIDAD, FORMATO) 
        VALUES 
        (@IdPresentacion, @Unidad, @Formato)";

                    // Consulta SQL para insertar en la tabla PRODUCTO
                    string queryp = @"INSERT INTO PRODUCTO 
        (ID_PRODUCTO, ID_PRESENTACION, NOMBRE, CANTIDAD, PRECIO_UNITARIO) 
        VALUES 
        (@IdProducto, @IdPresentacion, @Nombre, @Cantidad, @PrecioUnitario)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        //cmd.Parameters.AddWithValue("@IdProducto", Guid.NewGuid().ToString()); // Genera un ID para el producto 
                        cmd.Parameters.AddWithValue("@IdPresentacion", sIdpresentacion);
                        cmd.Parameters.AddWithValue("@Unidad", cbxUnidadPr.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Formato", cbxFormatoPr.SelectedItem.ToString());

                        // Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Verificar si el registro fue insertado
                        if (filasAfectadas > 0)
                        {
                            guardado = true;
                            consecutivo();
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(queryp, con))
                    {
                        // Parámetros para la consulta SQL
                        //cmd.Parameters.AddWithValue("@IdProducto", Guid.NewGuid().ToString()); // Genera un ID para el producto
                        cmd.Parameters.AddWithValue("@IdProducto", sIdproducto);
                        cmd.Parameters.AddWithValue("@IdPresentacion", cbxFormatoPr.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Nombre", txtNombrePr.Text);
                        cmd.Parameters.AddWithValue("@Cantidad", nudCantidadPr.Value);
                        cmd.Parameters.AddWithValue("@PrecioUnitario", nudPrecioPr.Value);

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
                    Console.WriteLine("Error al guardar el producto: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Datos guardados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        txtNombrePr.Focus();
                    }
                }
            }

            return guardado;
        }

        //verifica que esté vacío
        private bool limpio()
        {
            if (string.IsNullOrWhiteSpace(txtNombrePr.Text) &&
                //dateTimePickerAgregarP.Value == dateTimePickerAgregarP.MinDate &&
                cbxUnidadPr.SelectedIndex == -1 &&
                nudPrecioPr.Value == nudPrecioPr.Minimum &&
                nudCantidadPr.Value == nudCantidadPr.Minimum)
            {
                // Todos los campos están vacíos, cerrar la ventana sin preguntar
                return true;
            }
            else
            {
                return false;
            }
        }

        //GUARDAR
        private void btnGuardarPr_Click(object sender, EventArgs e)
        {
            if (validar()) // Si la validación es correcta
            {
                Guardar();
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
            consecutivo();
        }

        //CERRAR VENTANA
        private void FormProducto_FormClosing(object sender, FormClosingEventArgs e)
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
    }
}
