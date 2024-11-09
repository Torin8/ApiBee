using ApiBee.Clases;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace ApiBee
{
    public partial class FormProducto : Form
    {
        string sIdproducto;


        public FormProducto()
        {
            InitializeComponent();
            consecutivo();
            cbxFormatoPr.SelectedIndexChanged += cbxFormatoPr_SelectedIndexChanged;
        }



        //- - - - - - - - - - MÉTODOS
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

        private void cargarPre() //carga la presentación
        {
            
            clProducto re = new clProducto();
            cbxFormatoPr.DataSource = re.cargarPre();
            cbxFormatoPr.DisplayMember = "Formato";
            cbxFormatoPr.ValueMember = "Formato";
        }

        private void LimpiarCampos()
        {

            txtNombrePr.Clear();
            cbxFormatoPr.SelectedIndex = -1;
            nudPrecioPr.Value = nudPrecioPr.Minimum;
            nudCantidadPr.Value = nudCantidadPr.Minimum;
        }

        private bool validar()
        {
            // Verificar 
            if (string.IsNullOrWhiteSpace(txtNombrePr.Text) || cbxFormatoPr.SelectedItem == null)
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

                    // Consulta SQL para insertar en la tabla PRODUCTO
                    string queryp = @"INSERT INTO PRODUCTO 
        (ID_PRODUCTO, ID_PRESENTACION, NOMBRE, CANTIDAD, PRECIO_UNITARIO) 
        VALUES 
        (@IdProducto, @IdPre, @Nombre, @Cantidad, @PrecioUni)";

                    using (SqlCommand cmd = new SqlCommand(queryp, con))
                    {
                        // Parámetros para la consulta SQL
                        //cmd.Parameters.AddWithValue("@IdProducto", Guid.NewGuid().ToString()); // Genera un ID para el producto 
                        cmd.Parameters.AddWithValue("@IdProducto", sIdproducto);
                        cmd.Parameters.AddWithValue("@IdPre", cbxFormatoPr.SelectedValue);
                        cmd.Parameters.AddWithValue("@Nombre", txtNombrePr.Text);
                        cmd.Parameters.AddWithValue("@Unidad", txtUnidad.Text);
                        cmd.Parameters.AddWithValue("@Cantidad", (int)nudCantidadPr.Value);
                        cmd.Parameters.AddWithValue("@PrecioUni", (int)nudPrecioPr.Value);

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
                        MessageBox.Show("Producto registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        txtNombrePr.Focus();
                    }
                }
            }

            return guardado;
        }

        private bool limpio()
        {
            if (string.IsNullOrWhiteSpace(txtNombrePr.Text) &&
                //dateTimePickerAgregarP.Value == dateTimePickerAgregarP.MinDate &&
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
        }  //verifica que el form esté vacío

        /*
        public void Actualizarcbx()
        {
            string connectionString = conexion.miconexion;  // Reemplaza con tu cadena de conexión

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Consulta para seleccionar los datos de la tabla PRESENTACION
                string query = "SELECT Formato FROM PRESENTACION ORDER BY ID_PRESENTACION";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();

                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();

                // Configura el ComboBox para mostrar los formatos
                cbxFormatoPr.DataSource = dataTable;
                cbxFormatoPr.DisplayMember = "Formato";  // El campo que se muestra en el ComboBox
                cbxFormatoPr.ValueMember = "Formato";    // El valor del ComboBox
                cbxFormatoPr.Refresh();  // Refresca visualmente el ComboBox
            }
        }
        */
     

        //- - - - - - - - - - EVENTOS

        //GUARDAR
        private void btnGuardarPr_Click(object sender, EventArgs e)
        {
            if (validar()) // Si la validación es correcta
            {
                Guardar();
            }

        }

        private void FormProducto_Load(object sender, EventArgs e)
        {
            cargarPre();
            cbxFormatoPr.SelectedIndex = -1;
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

        private void cbxFormatoPr_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Verificar si hay un elemento seleccionado
            if (cbxFormatoPr.SelectedIndex == - 1)
            {
                // Obtener la fila seleccionada
                DataRowView filaSeleccionada = cbxFormatoPr.SelectedItem as DataRowView;

                if (filaSeleccionada != null)
                {

                    // Mostrar el valor de "uNIDAD" en el TextBox
                    txtUnidad.Text = filaSeleccionada["Unidad"].ToString();
                }
            }
            else
            {
                DataRowView filaSeleccionada = cbxFormatoPr.SelectedItem as DataRowView;

                if (filaSeleccionada != null)
                {

                    // Mostrar el valor de "uNIDAD" en el TextBox
                    txtUnidad.Text = filaSeleccionada["Unidad"].ToString();
                }
            }
        }

        private void btnAgregarPresentacion_Click(object sender, EventArgs e)
        {
            FormPresentacion presentacion = new FormPresentacion();
            this.Close();
            presentacion.ShowDialog();
        }

        private void FormProducto_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }



        //- - - - - - - - - - PENDIENTES

        //
        //Y QUE GUARDE
    }
}
