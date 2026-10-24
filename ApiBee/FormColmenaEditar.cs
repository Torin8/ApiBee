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
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace ApiBee
{
    public partial class FormColmenaEditar : Form
    {
        clColmena c = new clColmena();
        int idcol; //ID de la colmena seleccionada
        string estado; //Ve si la colmena ta muerta
        int IDA;
        int idApiario;
        bool editado = false;
        bool alza;
        bool reina;
        public event Action RegistroEditado;


        public FormColmenaEditar(int sIdcol)
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            idcol = sIdcol;
            cargarFolio1(idcol);
            if (estado == "Eliminada")
            {
                cbxEstadoCo.Enabled = false;
                rbNoAlza.Enabled = false;
                rbSiAlza.Enabled = false;
                rbNoReina.Enabled = false;
                rbSiReina.Enabled = false;
                nudBastidoresCo.Enabled = false;
                btnGuardarCo.Enabled = false;
            }
            else
            {
                cbxEstadoCo.Enabled = true;
            }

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
        }



        private bool validar()
        {
            if (txtNombreApiario.Text == "" || cbxOrigenCo.SelectedItem == "" || cbxEstadoCo.SelectedItem == "")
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



        public bool Editar1(int idColmena)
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
                    string nombreApiario = txtIdApiario.Text;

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
                        cmd.Parameters.AddWithValue("@Origen", cbxOrigenCo.SelectedItem.ToString()); // ORIGEN
                        cmd.Parameters.AddWithValue("@Reina", rbSiReina.Checked ? 1 : 0); // REINA
                        cmd.Parameters.AddWithValue("@Bastidores", (int)nudBastidoresCo.Value); // BASTIDORES
                        cmd.Parameters.AddWithValue("@Estado", cbxEstadoCo.SelectedItem.ToString()); // ESTADO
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
                        MessageBox.Show("Datos de colmena actualizados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        editado = true;
                    }
                }
            }

            return editado;
        }

        private void cargarFolio1(int idColmena)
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

                    // Establece el apiario correspondiente como seleccionado en el ComboBox
                    txtIdApiario.Text = dr["ID_APIARIO"].ToString();
                    txtNombreApiario.Text = dr["NOMBRE_APIARIO"].ToString();
                    dtpCreacionCo.Value = Convert.ToDateTime(dr["FECHA_CREACION"]);
                    cbxOrigenCo.SelectedItem = dr["ORIGEN"].ToString();
                    nudBastidoresCo.Value = Convert.ToInt32(dr["BASTIDORES"]);

                    // Configuración de REINA
                    reina = Convert.ToBoolean(dr["REINA"]);
                    rbSiReina.Checked = reina;
                    rbNoReina.Checked = !reina;

                    // Configuración de ALZA
                    alza = Convert.ToBoolean(dr["ALZA"]);
                    rbSiAlza.Checked = alza;
                    rbNoAlza.Checked = !alza;

                    cbxEstadoCo.SelectedItem = dr["ESTADO"].ToString();
                    estado = dr["ESTADO"].ToString();
                    datosIgual();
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

        private void datosIgual()
        {
            c.IdApiario1 = txtIdApiario.Text;
            reina = rbSiReina.Checked;
            alza = rbSiAlza.Checked;
            c.Bastidores1 = (int)nudBastidoresCo.Value;
            estado = cbxEstadoCo.Text;
        }
        private bool evitarGuardar()
        {
            if (reina == rbSiReina.Checked & alza == rbSiAlza.Checked & c.Bastidores1 == Convert.ToInt32(nudBastidoresCo.Value)
                & estado == cbxEstadoCo.Text & c.IdApiario1 == txtIdApiario.Text)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        //- - - - - - - - - - - - - - EVENTOS

        //cargarFolio
        private void FormColmenaEditar_Load(object sender, EventArgs e)
        {
            cargarFolio1(idcol);
        }

        //Botón editar
        private void btnGuardarCo_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                Editar1(idcol);
                RegistroEditado?.Invoke();
                this.Refresh();
                datosIgual();
            }
        }

        //CERRAR
        private void FormColmenaEditar_FormClosing(object sender, FormClosingEventArgs e)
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
                        Editar1(idcol);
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

        private void FormColmenaEditar_FormClosed(object sender, FormClosedEventArgs e)
        {
            RegistroEditado?.Invoke();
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
            FormColmena formColmena = new FormColmena();
            formColmena.ShowDialog();
        }
    }

}
