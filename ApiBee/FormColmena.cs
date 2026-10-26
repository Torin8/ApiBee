using ApiBee.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ApiBee.Clases.clConexion;

namespace ApiBee
{
    public partial class FormColmena : Form
    {

        int sIdcolmena;
        int colbasti = 0; //toma el id de la colmena dividida
        int traspaso = 0; //toma el número de bastidores de la colmena a crear o dividir.
        int bastis = 0; //toma los bastidores de la colmena original (caso division)
        int bastidoresrestados = 0; //bastidores que quedarán en la colmena original tras la divisón
        bool division = false; //checa si hay una división presente
        public event Action RegistroHecho; //checa si el registro se creó

        public FormColmena()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            consecutivo();
            dtpCreacionCo.MaxDate = DateTime.Today;
            dtpCreacionCo.Value = DateTime.Today;
            nudBastidoresCo.KeyPress += nudBastidoresCo_KeyPress;
        }

        public FormColmena(int coldivi) //Para cuado sea division
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            colbasti = coldivi;
            division = true;
            configuraciondivision();
        }


        //- - - - - - - - - - MÉTODOS

        public void SeleccionarApiario(int idApiario)
        {
            if (idApiario > 0)
            {
                txtIdApiario.Text = idApiario.ToString();
                cargarApiario();
            }
        }

        private void cargarApiario()
        {
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("SELECT * FROM APIARIO WHERE ID_APIARIO = @IdApiario", con);
            SqlDataReader dr;
            cmd.Parameters.AddWithValue("@IdApiario", txtIdApiario.Text);
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNombreApiario.Text = dr["NOMBRE"].ToString();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void configuraciondivision()
        {
            cbxOrigenCo.SelectedItem = "División"; // Asignar el valor fijo al combo box
            cbxOrigenCo.Enabled = false;
            cbxEstadoCo.SelectedItem = "Viva";
            cbxEstadoCo.Enabled = false;
            dtpCreacionCo.MaxDate = DateTime.Today;
            dtpCreacionCo.Value = DateTime.Today;
            nudBastidoresCo.KeyPress += nudBastidoresCo_KeyPress;
            tomarBasti(colbasti); //toma cantidad de bastidores de la colmena original
            nudBastidoresCo.Maximum = bastis - 1;
            MessageBox.Show("Se restarán bastidores a la colmena original.", "División", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_COLMENA), 0)+ 1 as consecutivo FROM COLMENA";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIdcolmena = dr.GetInt32(0);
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

                    // Consulta SQL para insertar en la tabla COLMENA
                    string query = @"INSERT INTO COLMENA 
                (ID_COLMENA, ID_APIARIO, FECHA_CREACION, ORIGEN, REINA, BASTIDORES, ESTADO, ALZA, DIVISION, ACTIVO) 
                VALUES 
                (@IdColmena, @IdApiario, @FechaCreacion, @Origen, @Reina, @Bastidores, @Estado, @Alza, @Division, @ACT)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        //cmd.Parameters.AddWithValue("@IdColmena", Guid.NewGuid().ToString()); //Genera un ID para la colmena
                        cmd.Parameters.AddWithValue("@IdColmena", sIdcolmena);
                        cmd.Parameters.AddWithValue("@IdApiario", txtIdApiario.Text); //ES LLAVE FORANEA
                        cmd.Parameters.AddWithValue("@FechaCreacion", dtpCreacionCo.Value); //FECHA_CREACION
                        cmd.Parameters.AddWithValue("@Origen", cbxOrigenCo.SelectedItem.ToString()); //ORIGEN
                        cmd.Parameters.AddWithValue("@Reina", rbSiReina.Checked ? 1 : 0); //REINA
                        cmd.Parameters.AddWithValue("@Bastidores", (int)nudBastidoresCo.Value); //BASTIDORES
                        cmd.Parameters.AddWithValue("@Estado", cbxEstadoCo.SelectedItem.ToString()); //ESTADO
                        cmd.Parameters.AddWithValue("@Alza", rbSiAlza.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@Division", 0);
                        cmd.Parameters.AddWithValue("@ACT", 1);

                        traspaso = (int)nudBastidoresCo.Value;

                        //cmd.Parameters.AddWithValue("@Division", rbSiAlza.Checked ? 1 : 0); //DIVISION tipo bit (esto puede depender de otra lógica)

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
                    Console.WriteLine("Error al guardar la colmena: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Datos de colmena guardados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarCampos();
                        FormVerApiarios.ActualizarTabla?.Invoke();
                        if (division)
                        {
                            bastidoresrestados = bastis - traspaso; //bastidores que quedarán en la colmena orignal
                        }
                        else
                        {
                            bastidoresrestados = 0;
                        }

                        guardado = true;
                    }
                }
            }

            return guardado;
        }

        public bool restabasti(int idColBas)
        {
            division = true;
            bool editado = false;
            string cadenaConexion = conexion.miconexion;
            bastidoresrestados = bastis - traspaso;

            if (traspaso >= bastis)
            {
                MessageBox.Show("La colmena original debe tener al menos un bastidor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                editado = false;
            }
            else
            {
                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    try
                    {
                        // Abrir la conexión
                        con.Open();

                        string query = @"UPDATE COLMENA SET 
                BASTIDORES = @Bastidores WHERE ID_COLMENA = '" + idColBas + "'";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            // Parámetros para la consulta SQL
                            cmd.Parameters.AddWithValue("@IdColmena", idColBas); // ID_COLMENA
                            cmd.Parameters.AddWithValue("@Bastidores", bastidoresrestados); // BASTIDORES

                            // Ejecutar la consulta SQL
                            int filasAfectadas = cmd.ExecuteNonQuery();

                            // Verificar si el registro fue actualizado
                            if (filasAfectadas > 0)
                            {
                                editado = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Manejar excepciones en caso de error
                        Console.WriteLine("Error al restar bastidor: " + ex.Message);
                    }
                    finally
                    {
                        // Cerrar la conexión
                        if (con.State == System.Data.ConnectionState.Open)
                        {
                            con.Close();
                            MessageBox.Show("División realizada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            editado = true;
                        }
                    }
                }
            }
            return editado;

        } //resta bastidores a la colmena orignal

        private void tomarBasti(int idColBas) //toma los bastidores de la colmena orignal
        {
            SqlConnection con = new SqlConnection(conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT BASTIDORES, ID_APIARIO FROM COLMENA WHERE ID_COLMENA = @idColmena";
            cmd.Parameters.AddWithValue("@idColmena", idColBas);
            int idApiarioDiv = 0;
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    bastis = Convert.ToInt32(dr["BASTIDORES"]);
                    if (dr["ID_APIARIO"] != DBNull.Value)
                    {
                        idApiarioDiv = Convert.ToInt32(dr["ID_APIARIO"]);
                    }
                    dr.Close();
                }
                else
                {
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

            if (idApiarioDiv > 0)
            {
                SeleccionarApiario(idApiarioDiv);
            }
        }

        private void LimpiarCampos()
        {
            rbSiReina.Checked = false;
            rbNoReina.Checked = false;
            rbSiAlza.Checked = false;
            rbNoAlza.Checked = false;
            cbxOrigenCo.SelectedIndex = -1;
            cbxEstadoCo.SelectedIndex = -1;
            //dtpCreacionCo.Value = DateTime.Today;
            nudBastidoresCo.Value = nudBastidoresCo.Minimum;
            txtIdApiario.Clear();
            txtNombreApiario.Clear();
        }

        private bool limpio() //verifica que esté vacío 
        {
            if (nudBastidoresCo.Value == 0 &&
                !rbSiReina.Checked && !rbNoReina.Checked && // Ningún RadioButton seleccionado
                !rbSiAlza.Checked && !rbNoAlza.Checked &&
                nudBastidoresCo.Value == nudBastidoresCo.Minimum &&
                cbxEstadoCo.SelectedIndex == -1)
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
            if (txtNombreApiario.Text == "" | cbxOrigenCo.SelectedItem == null || cbxEstadoCo.SelectedItem == null)
            {
                MessageBox.Show("Llene los campos obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            //verificar bastidores
            if (nudBastidoresCo.Value <= 0)
            {
                MessageBox.Show("La capacidad debe ser mayor a 0.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Verificar que se haya seleccionado una opción de abeja reina
            if (!rbSiReina.Checked && !rbNoReina.Checked)
            {
                MessageBox.Show("Seleccione si la colmena tiene o no una abeja reina.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            // Verificar que se haya seleccionado una opción de alza
            if (!rbSiAlza.Checked && !rbNoAlza.Checked)
            {
                MessageBox.Show("Seleccione si la colmena tiene o no una alza.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }


        //- - - - - - - - - - CONDICIONES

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

        //num bastidores
        private void nudBastidoresCo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return; // Permite la tecla de control sin aplicar más restricciones
            }

            // Si el valor supera 10, lo limita a 10
            if (nudBastidoresCo.Value > 10)
            {
                nudBastidoresCo.Value = 10;

                // Coloca el cursor al final del texto después de que se haya actualizado el valor
                BeginInvoke((MethodInvoker)delegate
                {
                    nudBastidoresCo.Select(nudBastidoresCo.Text.Length, 0);
                });
            }

            // Limitar a dos dígitos
            if (nudBastidoresCo.Text.Length >= 2 && char.IsDigit(e.KeyChar))
            {
                nudBastidoresCo.Value = 10;
                e.Handled = true; // Evita que el tercer dígito se agregue
            }
        }




        //- - - - - - - - - - EVENTOS

        //Cargar
        private void FormColmena_Load(object sender, EventArgs e)
        {
            if (division == true)
            {
                labelRegistrarP.Text = "AGREGAR DIVISIÓN";
            }
            else
            {
                labelRegistrarP.Text = "AGREGAR COLMENA";
            }
            consecutivo();
        }

        //Botón Guardar
        private void btnGuardarCo_Click(object sender, EventArgs e)
        {

            if (division)
            {
                if (validar())
                {
                    Guardar();

                    restabasti(colbasti);



                    //llamar evento que se encuentra en otro form
                    foreach (Form form in Application.OpenForms)
                    {
                        if (form is FormVerColmenas)
                        {
                            ((FormVerColmenas)form).refrescar();
                            break;
                        }
                    }
                    //Evento


                    this.Close();
                }
                else
                {
                    MessageBox.Show("División de colmena imposible.");
                }
            }
            else
            {
                if (validar())
                {
                    Guardar();



                    //lamar evento que s encuentra en otro form
                    foreach (Form form in Application.OpenForms)
                    {
                        if (form is FormVerColmenas)
                        {
                            ((FormVerColmenas)form).refrescar();
                            break;
                        }
                    }
                    //evento


                    this.Close();
                }
            }

        }

        //CERRAR
        private void FormColmena_FormClosing(object sender, FormClosingEventArgs e)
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
                        if (division)
                        {
                            if (validar())
                            {
                                restabasti(colbasti);
                                Guardar();



                                //llamar evento que se encuentra en otro form
                                foreach (Form form in Application.OpenForms)
                                {
                                    if (form is FormVerColmenas)
                                    {
                                        ((FormVerColmenas)form).refrescar();
                                        break;
                                    }
                                }
                                //Evento


                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("División de colmena imposible.");
                                e.Cancel = true;
                            }
                        }
                        else
                        {
                            if (validar())
                            {
                                Guardar();



                                //llamar evento que se encuentra en otro form
                                foreach (Form form in Application.OpenForms)
                                {
                                    if (form is FormVerColmenas)
                                    {
                                        ((FormVerColmenas)form).refrescar();
                                        break;
                                    }
                                }
                                //Evento


                                this.Close();
                            }
                            else
                            {
                                e.Cancel = true;
                            }
                        }
                    }
                    else if (CerrarForm == DialogResult.No)
                    {
                        //Permitir el cierre sin guardar.
                        //e.Cancel queda en false
                    }
                    else
                    {
                        e.Cancel = true; // Elige Cancel y evitamos el cierre.
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejar excepciones que puedan ocurrir durante el cierre
                MessageBox.Show("Error al cerrar el formulario: " + ex.Message);
                e.Cancel = true; // Cancelamos el cierre si hay un error inesperado
            }

        }

        private void btnBuscarApiario_Click(object sender, EventArgs e)
        {
            Clases.clApiario obe = new Clases.clApiario();
            clConexion conexion = new clConexion();
            if (conexion.Execute(obe.buscarApiario(), 0, obe.buscarApiarioCombo()) == true)
            {
                if (conexion.FieldValue != "")
                {
                    txtIdApiario.Text = conexion.FieldValue;
                    cargarApiario();
                }
            }
        }

        private void btnAgregarColmena_Click(object sender, EventArgs e)
        {
            FormApiario formApiario = new FormApiario();
            formApiario.ShowDialog();
        }
    }
}
