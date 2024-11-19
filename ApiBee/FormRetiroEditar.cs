using ApiBee.Clases;
using ApiBee.clasesT;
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


namespace ApiBee
{
    public partial class FormRetiroEditar : Form
    {
        clRetiro r = new clRetiro();
        FormRetiro retiro = new FormRetiro();
        string e;
        string sidRetiro;
        decimal fac;
        public FormRetiroEditar(string idRetiro)
        {

            InitializeComponent();
            cargarClientes();
            sidRetiro = idRetiro;
            cargarDatos(sidRetiro);
        }

        private void cargarClientes()
        {
            clCliente clientes = new clCliente();
            cbxClienteRt.DataSource = clientes.cargarCliente();
            cbxClienteRt.DisplayMember = "nombre";
            cbxClienteRt.ValueMember = "id_cliente";
        }
        private void cargarDatos(string idRetiro)
        {
            string query = "SELECT * FROM vtaRetiroCliente WHERE ID_RETIRO = '" + idRetiro + "'";
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader rdr;

            try
            {
                con.Open();
                rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    cbxClienteRt.Text = Convert.ToString(rdr.GetString(2)); 
                    txtLugarRt.Text = Convert.ToString(rdr.GetString(3)); 
                    dtpFechaRt.Value = Convert.ToDateTime(rdr.GetDateTime(4)); 
                    nudNumEnjambresRt.Value = Convert.ToDecimal(rdr.GetValue(5)); 
                    txtEstructuraRt.Text = Convert.ToString(rdr.GetValue(6));
                    txtAvanceRt.Text = Convert.ToString(rdr.GetString(7)); 
                    r.Estatus = Convert.ToChar(rdr.GetValue(8)); cbxEstadoRt.Text = estado().ToString(); 
                    chkCobradoRt.Checked = Convert.ToBoolean(rdr.GetBoolean(9)); 
                    nudMontoRt.Value = Convert.ToDecimal(rdr.GetDecimal(10)); 
                    nudMontoExtraRt.Value = Convert.ToDecimal(rdr.GetDecimal(11));
                    datosIgual();
                }
                rdr.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { con.Close(); }

            if (nudMontoExtraRt.Value > 0) { chkFacturaRt.Checked = true; }
        }

        private void datosIgual()
        {
            r.ClienteN = cbxClienteRt.Text;
            r.UbicacionRetiro = txtLugarRt.Text;
            r.FechaRetiro = dtpFechaRt.Value;
            r.NumeroEnjambres = Convert.ToInt32(nudNumEnjambresRt.Value);
            r.Estructura = txtEstructuraRt.Text;
            r.GradoAvance = txtAvanceRt.Text;
            e = cbxEstadoRt.Text;
            r.Cobrado = chkCobradoRt.Checked;
            r.MontoAdquirido = nudMontoRt.Value;
            r.MontoExtra = nudMontoExtraRt.Value;
        }

        private void iva()
        {
            if (chkFacturaRt.Checked == true)
            {
                decimal iva = nudMontoRt.Value / 100 * 16;
                nudMontoExtraRt.Value = iva;
                fac = iva;
            }
            else { nudMontoExtraRt.Value = 0; fac = 0; }

        }

        public bool validar()
        {

            //Validando que los campos se llenen
            if (cbxClienteRt.Text == "" | txtLugarRt.Text == "" | txtEstructuraRt.Text == "" | txtAvanceRt.Text == "" | cbxEstadoRt.Text == "")
            {
                MessageBox.Show("Rellena los datos obligatorios", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (nudNumEnjambresRt.Value == 0)
            {
                MessageBox.Show("Ingresa el número de ejambres retirados", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool evitarGuardar()
        {
            if (r.ClienteN == cbxClienteRt.Text & r.UbicacionRetiro == txtLugarRt.Text & r.FechaRetiro == dtpFechaRt.Value &
                r.NumeroEnjambres == Convert.ToInt32(nudNumEnjambresRt.Value) & r.Estructura == txtEstructuraRt.Text &
                r.GradoAvance == txtAvanceRt.Text & r.Cobrado == chkCobradoRt.Checked & r.MontoAdquirido == nudMontoRt.Value &
                r.MontoExtra == nudMontoExtraRt.Value & e == cbxEstadoRt.Text)
            {
                return true;
            }
            return false;
        }

        public bool Editar(string id_retiro)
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
                    string query = @"UPDATE RETIRO SET 
                             ID_CLIENTE = @IdCliente,
                             UBICACION = @Ubicacion,
                             FECHA_RETIRO = @FechaRetiro,
                             NUMERO_ENJAMBRES = @NumeroEnjambres,
                             ESTRUCTURA = @Estructura,
                             GRADO_AVANCE = @GradoAvance,
                             ESTATUS = @Estatus,
                             COBRADO = @Cobrado,
                             MONTO_ADQUIRIDO = @MontoA,
                             DINERO_EXTRA = @DineroE,
                             FACTURA = @Factura
                             WHERE ID_RETIRO = @IdRetiro";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        cmd.Parameters.AddWithValue("@IdRetiro", id_retiro);
                        cmd.Parameters.AddWithValue("@IdCliente", cbxClienteRt.SelectedValue);
                        cmd.Parameters.AddWithValue("@Ubicacion", txtLugarRt.Text);
                        cmd.Parameters.AddWithValue("@FechaRetiro", dtpFechaRt.Value);
                        cmd.Parameters.AddWithValue("@NumeroEnjambres", nudNumEnjambresRt.Value);
                        cmd.Parameters.AddWithValue("@Estructura", txtEstructuraRt.Text);
                        cmd.Parameters.AddWithValue("@GradoAvance", txtAvanceRt.Text);
                        cmd.Parameters.AddWithValue("@Estatus", Convert.ToChar(estadoGuardar()));
                        cmd.Parameters.AddWithValue("@Cobrado", chkCobradoRt.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@MontoA", nudMontoRt.Value);
                        cmd.Parameters.AddWithValue("@DineroE", nudMontoExtraRt.Value);
                        cmd.Parameters.AddWithValue("@Factura", nudMontoExtraRt.Value);

                        // Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Verificar si el registro fue editado
                        if (filasAfectadas > 0)
                        {
                            editado = true;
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
                        MessageBox.Show("Datos de cliente editados exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        editado = true;


                    }
                }
            }

            return editado;
        }

        private string estado()
        {
            switch (r.Estatus.ToString())
            {
                case "r": return "Retirado";
                case "n": return "No retirado";
                default: return "";
            }
        }

        private string estadoGuardar()
        {
            switch (cbxEstadoRt.Text)
            {
                case "Retirado": return "r";
                case "No retirado": return "n";
                default: return "";
            }
        }

        private void FormRetiroEditar_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardarRt_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                Editar(sidRetiro);
                datosIgual();
            }
        }

        private void nudMontoRt_ValueChanged(object sender, EventArgs e)
        {
            iva();
        }

        private void chkCobradoRt_CheckedChanged(object sender, EventArgs e)
        {
            //Si se marca que se cobró, los campos monto y monto extra se habilitarán. Si se desmarcán se inhabilitará de nuevo
            if (chkCobradoRt.Checked)
            {
                nudMontoExtraRt.Enabled = true;
                nudMontoRt.Enabled = true;
            }
            else
            {
                nudMontoExtraRt.Enabled = false;
                nudMontoRt.Enabled = false;
                nudMontoRt.Value = 0;
                nudMontoExtraRt.Value = 0;
            }
        }

        private void chkFacturaRt_CheckedChanged(object sender, EventArgs e)
        {
            iva();
        }

        private void FormRetiroEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (evitarGuardar() == false)
            {
                DialogResult CerrarForm = MessageBox.Show("Los datos se perderán. ¿Desea guardar el registro?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
                if (CerrarForm == DialogResult.Yes)
                {
                    if (validar()) // Llamamos a una función que hace todas las validaciones
                    {
                        Editar(sidRetiro);
                        this.Close();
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
        }
    }
}
