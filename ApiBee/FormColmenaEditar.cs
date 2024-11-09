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

namespace ApiBee
{
    public partial class FormColmenaEditar : Form
    {
        string idcol = "";
        bool editado = false;
        public FormColmenaEditar(string sIdcol)
        {
            InitializeComponent();
            idcol = sIdcol;
            cargarFolio(idcol);
            cargarApiario(idcol);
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




        //- - - - - - - - - - - - - - METODOS

        private bool validar()
        {
            if (cbxApiarioCo.SelectedItem == "" || cbxOrigenCo.SelectedItem == "" || cbxEstadoCo.SelectedItem == "")
            {
                MessageBox.Show("Datos grabados exitosamente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        private void cargarApiario(string idColmena) //para que ponga el apiario
        {
            clColmena re = new clColmena();
            cbxApiarioCo.DataSource = re.cargarApiario();
            cbxApiarioCo.DisplayMember = "nombre";
            cbxApiarioCo.ValueMember = "id_apiario";
        }
        public bool Editar(string idColmena)
        {
            bool editado = false;
            string cadenaConexion = conexion.miconexion;

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Consulta SQL para actualizar la tabla COLMENA
                    string query = @"UPDATE COLMENA SET 
                ID_APIARIO = @IdApiario,
                FECHA_CREACION = @FechaCreacion,
                ORIGEN = @Origen,
                REINA = @Reina,
                BASTIDORES = @Bastidores,
                ESTADO = @Estado,
                ALZA = @Alza,
                DIVISION = @Division
            WHERE ID_COLMENA = @IdColmena";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        cmd.Parameters.AddWithValue("@IdColmena", idColmena); //ID_COLMENA, se pasa como argumento
                        cmd.Parameters.AddWithValue("@IdApiario", cbxApiarioCo.SelectedItem.ToString()); //ID_APIARIO
                        cmd.Parameters.AddWithValue("@FechaCreacion", dtpCreacionCo.Value); //FECHA_CREACION
                        cmd.Parameters.AddWithValue("@Origen", cbxOrigenCo.SelectedItem.ToString()); //ORIGEN
                        cmd.Parameters.AddWithValue("@Reina", rbSiReina.Checked ? 1 : 0); //REINA
                        cmd.Parameters.AddWithValue("@Bastidores", (int)nudBastidoresCo.Value); //BASTIDORES
                        cmd.Parameters.AddWithValue("@Estado", cbxEstadoCo.SelectedItem.ToString().Substring(0, 1)); //ESTADO
                        cmd.Parameters.AddWithValue("@Alza", rbSiAlza.Checked ? 1 : 0); //ALZA tipo bit
                                                                                        //cmd.Parameters.AddWithValue("@Division", rbSiAlza.Checked ? 1 : 0); //DIVISION tipo bit (esto puede depender de otra lógica)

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
        private void cargarFolio(string idColmena)
        {

            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            // Consulta SQL para obtener los datos de una colmena específica
            cmd.CommandText = "SELECT ID_APIARIO, FECHA_CREACION, ORIGEN, REINA, BASTIDORES, ESTADO, ALZA, DIVISION FROM Colmena WHERE ID_COLMENA ='" + idColmena + "'";

                try
                {
                    con.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                    // Asignar los valores de la base de datos a los controles del formulario
                    cbxApiarioCo.SelectedValue = Convert.ToString(dr.GetString(0));
                    dtpCreacionCo.Value = Convert.ToDateTime(dr["FECHA_CREACION"]);
                    cbxOrigenCo.SelectedItem = Convert.ToString(dr.GetString(2));
                    nudBastidoresCo.Value = Convert.ToInt32(dr["BASTIDORES"]);
                    cbxEstadoCo.SelectedItem = dr["ESTADO"].ToString();

                    // Para el valor de REINA
                    bool reina = Convert.ToBoolean(dr["REINA"]);
                    rbSiReina.Checked = reina;
                    rbNoReina.Checked = !reina;

                    // Para el valor de ALZA
                    bool alza = Convert.ToBoolean(dr["ALZA"]);
                    rbSiAlza.Checked = alza;
                    rbNoAlza.Checked = !alza;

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
            cargarFolio(idcol);
            cargarApiario(idcol);
           
        }

        //Botón editar
        private void btnGuardarCo_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                Editar(idcol);

                this.Refresh();
                Form nuevoForm = new FormVerColmenas("");
                nuevoForm.Show();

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
                        Editar(idcol);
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

            
            //Que edite, el problema está dentro del if (el problema está en origen)
            //al abrirse no sale el origen en el form aaaa

    }

}
