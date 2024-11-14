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
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace ApiBee
{
    public partial class FormColmenaEditar : Form
    {
        string idcol = ""; //ID de la colmena seleccionada
        string IDA;
        string idApiario = "";
        bool editado = false;
        public FormColmenaEditar(string sIdcol)
        {
            InitializeComponent();
            idcol = sIdcol;
            CargarApiario1();//para que cargue el apiario
            cargarFolio1(idcol);
            
        }


        //- - - - - - - - - - - - - - CONDICIONES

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


        //- - - - - - - - - - - - - - METODOS

        private bool validar()
        {
            if (cbxApiarioCo.SelectedItem == "" || cbxOrigenCo.SelectedItem == "" || cbxEstadoCo.SelectedItem == "")
            {
                MessageBox.Show("Llene los campos obligatorios", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
       

        private void CargarApiario1()
        {
            clColmena re = new clColmena();
            cbxApiarioCo.DataSource = re.cargarApiario1(); // Eliminar parámetro vacío
            cbxApiarioCo.DisplayMember = "NOMBRE";
            cbxApiarioCo.ValueMember = "ID_APIARIO";
        }

        //public bool Editar0(string idColmena)
        //{
        //    bool editado = false;
        //    string cadenaConexion = conexion.miconexion;

        //    using (SqlConnection con = new SqlConnection(cadenaConexion))
        //    {
        //        try
        //        {
        //            // Abrir la conexión
        //            con.Open();

        //            // Consulta SQL para actualizar la tabla COLMENA
        //            string query = @"UPDATE COLMENA SET 
        //        ID_APIARIO = @IdApiario,
        //        FECHA_CREACION = @FechaCreacion,
        //        ORIGEN = @Origen,
        //        REINA = @Reina,
        //        BASTIDORES = @Bastidores,
        //        ESTADO = @Estado,
        //        ALZA = @Alza
        //    WHERE ID_COLMENA = @IdColmena";

        //            using (SqlCommand cmd = new SqlCommand(query, con))
        //            {
        //                // Parámetros para la consulta SQL
        //                cmd.Parameters.AddWithValue("@IdColmena", idColmena); //ID_COLMENA, se pasa como argumento
        //                cmd.Parameters.AddWithValue("@IdApiario", cbxApiarioCo.SelectedItem.ToString().Substring(0, 1)); //ID_APIARIO
        //                cmd.Parameters.AddWithValue("@FechaCreacion", dtpCreacionCo.Value); //FECHA_CREACION
        //                cmd.Parameters.AddWithValue("@Origen", cbxOrigenCo.SelectedItem.ToString().Substring(0, 1)); //ORIGEN
        //                cmd.Parameters.AddWithValue("@Reina", rbSiReina.Checked ? 1 : 0); //REINA
        //                cmd.Parameters.AddWithValue("@Bastidores", (int)nudBastidoresCo.Value); //BASTIDORES
        //                cmd.Parameters.AddWithValue("@Estado", cbxEstadoCo.SelectedItem.ToString().Substring(0, 1)); //ESTADO
        //                cmd.Parameters.AddWithValue("@Alza", rbSiAlza.Checked ? 1 : 0); //ALZA tipo bit
        //                                                                                //cmd.Parameters.AddWithValue("@Division", rbSiAlza.Checked ? 1 : 0); //DIVISION tipo bit (esto puede depender de otra lógica)

        //                // Ejecutar la consulta SQL
        //                int filasAfectadas = cmd.ExecuteNonQuery();

        //                // Verificar si el registro fue actualizado
        //                if (filasAfectadas > 0)
        //                {
        //                    editado = true;
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            // Manejar excepciones en caso de error
        //            Console.WriteLine("Error al actualizar la colmena: " + ex.Message);
        //        }
        //        finally
        //        {
        //            // Cerrar la conexión
        //            if (con.State == System.Data.ConnectionState.Open)
        //            {
        //                con.Close();
        //                MessageBox.Show("Datos de colmena actualizados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //                editado = true;
        //            }
        //        }
        //    }

        //    return editado;
        //}

        public bool Editar1(string idColmena)
        {
            bool editado = false;
            string cadenaConexion = conexion.miconexion;

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Primero, obtener el ID_APIARIO usando el nombre seleccionado en el ComboBox
                    string nombreApiario = cbxApiarioCo.SelectedValue.ToString();
                    //string queryIdApiario = "SELECT ID_APIARIO FROM APIARIO WHERE Nombre = @NombreApiario";
                    
                    //SqlCommand cmdApiario = new SqlCommand ("", con);
                    //SqlDataReader l;
                    //cmdApiario.CommandText = "SELECT ID_APIARIO FROM APIARIO WHERE ID_APIARIO = '" + nombreApiario+"'";
                    //    //cmdApiario.Parameters.AddWithValue("@NombreApiario", nombreApiario);
                    //    l = cmdApiario.ExecuteReader();
                    //    if(l.Read())
                    //    {
                    //        idApiario = l.GetString(0);
                    //        l.Close();
                    //    }
                    //    cmdApiario.Dispose();
                    

                    // Consulta SQL para actualizar la tabla COLMENA
                    string query = @"UPDATE COLMENA SET 
                ID_APIARIO = @IdApiario,
                FECHA_CREACION = @FechaCreacion,
                ORIGEN = @Origen,
                REINA = @Reina,
                BASTIDORES = @Bastidores,
                ESTADO = @Estado,
                ALZA = @Alza
            WHERE ID_COLMENA = '" + idColmena + "'";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        cmd.Parameters.AddWithValue("@IdColmena", idColmena); // ID_COLMENA
                        cmd.Parameters.AddWithValue("@IdApiario", nombreApiario); // ID_APIARIO obtenido con la consulta anterior
                        cmd.Parameters.AddWithValue("@FechaCreacion", dtpCreacionCo.Value); // FECHA_CREACION
                        cmd.Parameters.AddWithValue("@Origen", cbxOrigenCo.SelectedItem.ToString().Substring(0, 1)); // ORIGEN
                        cmd.Parameters.AddWithValue("@Reina", rbSiReina.Checked ? 1 : 0); // REINA
                        cmd.Parameters.AddWithValue("@Bastidores", (int)nudBastidoresCo.Value); // BASTIDORES
                        cmd.Parameters.AddWithValue("@Estado", cbxEstadoCo.SelectedItem.ToString().Substring(0, 1)); // ESTADO
                        cmd.Parameters.AddWithValue("@Alza", rbSiAlza.Checked ? 1 : 0); // ALZA tipo bit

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
                    Console.WriteLine("Error al actualizar la colmena: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Datos de colmena actualizados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        editado = true;
                    }
                }
            }

            return editado;
        }

        private void cargarFolio1(string idColmena)
        {
            SqlConnection con = new SqlConnection(conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;

            cmd.CommandText = "SELECT C.ID_APIARIO, A.NOMBRE AS NOMBRE_APIARIO, C.FECHA_CREACION, C.ORIGEN, C.REINA, C.BASTIDORES, C.ALZA, C.ESTADO " +
                              "FROM COLMENA C " +
                              "INNER JOIN APIARIO A ON C.ID_APIARIO = A.ID_APIARIO " +
                              "WHERE C.ID_COLMENA = @idColmena";
            cmd.Parameters.AddWithValue("@idColmena", idColmena);

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    // Cargar todos los apiarios antes de establecer el valor seleccionado
                    CargarApiario1();

                    // Establece el apiario correspondiente como seleccionado en el ComboBox
                    cbxApiarioCo.SelectedValue = dr["ID_APIARIO"];
                    dtpCreacionCo.Value = Convert.ToDateTime(dr["FECHA_CREACION"]);
                    cbxOrigenCo.SelectedItem = dr["ORIGEN"].ToString();
                    nudBastidoresCo.Value = Convert.ToInt32(dr["BASTIDORES"]);

                    // Configuración de REINA
                    bool reina = Convert.ToBoolean(dr["REINA"]);
                    rbSiReina.Checked = reina;
                    rbNoReina.Checked = !reina;

                    // Configuración de ALZA
                    bool alza = Convert.ToBoolean(dr["ALZA"]);
                    rbSiAlza.Checked = alza;
                    rbNoAlza.Checked = !alza;

                    cbxEstadoCo.SelectedItem = dr["ESTADO"].ToString();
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
        }


        //- - - - - - - - - - - - - - EVENTOS

        //cargarFolio
        private void FormColmenaEditar_Load(object sender, EventArgs e)
        {
            CargarApiario1();
            cargarFolio1(idcol);
            

        }

        //Botón editar
        private void btnGuardarCo_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                Editar1(idcol);

                this.Refresh();
                

            }
        }

        //CERRAR
        private void FormColmenaEditar_FormClosing(object sender, FormClosingEventArgs e)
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
                        Editar1(idcol);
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


        //- - - - - - - - - - - - - - Pendientes


        //No edita y yaA

    }

}
