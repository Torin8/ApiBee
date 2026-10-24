using ApiBee.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ApiBee
{
    public partial class FormRetiroEditar : Form
    {
        clRetiro r = new clRetiro();
        FormRetiro retiro = new FormRetiro();
        public event Action Registrado;
        private bool val = false;
        DateTime facD;
        string e;
        bool facturaCheck;
        bool facturaBusca;
        int sidRetiro;
        int fac;
        public FormRetiroEditar(int idRetiro)
        {

            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            sidRetiro = idRetiro;
            cargarDatos(sidRetiro);
            buscarFactura();
        }

        private void consecutivoFac()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_FACTURA), 0) + 1 as Consecutivo from factura";
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    fac = Convert.ToInt32(dr.GetValue(0));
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

        private void buscarFactura()
        {
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader r;
            try
            {
                con.Open();
                cmd.CommandText = "SELECT ID_FACTURA FROM FACTURA WHERE ID_RETIRO = @IdRetiro";
                cmd.Parameters.AddWithValue("@IdRetiro", sidRetiro);
                r = cmd.ExecuteReader();
                if (r.Read())
                {
                    fac = r.GetInt32(0);
                    facturaBusca = true;
                }
                else
                {
                    facturaBusca = false;
                }
                
            }
            catch (Exception ex) { Clases.clLog.Error(ex); }
            finally
            {
                if(con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void facturaNueva()
        {
            if (chkFacturaRt.Checked == true & facturaBusca == false)
            {
                consecutivoFac();
                decimal total = nudMontoExtraRt.Value + nudMontoRt.Value;
                SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
                SqlCommand cmd = new SqlCommand("", con);
                try
                {
                    con.Open();
                    cmd.CommandText = "INSERT INTO FACTURA (ID_FACTURA, FECHA, TOTAL, ID_CLIENTE, ID_RETIRO, ACTIVO) " +
                    "VALUES (@IdFactura, @Fecha, @Total, @IdCliente, @IdRetiro, @Activo)";
                    cmd.Parameters.AddWithValue("@IdFactura", fac);
                    cmd.Parameters.AddWithValue("@Fecha", facD);
                    cmd.Parameters.AddWithValue("@Total", total);
                    cmd.Parameters.AddWithValue("@IdCliente", Convert.ToInt32(txtIdCliente.Text));
                    cmd.Parameters.AddWithValue("@IdRetiro", sidRetiro);
                    cmd.Parameters.AddWithValue("@Activo", 1);

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex) { Clases.clLog.Error(ex); }
                finally
                {
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                    }

                }
            }
        }

        private void ponerFactura()
        {
            if(chkFacturaRt.Checked == true & facturaBusca == false)
            {
                SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
                SqlCommand cmd = new SqlCommand("", con);
                try
                {
                    con.Open();
                    cmd.CommandText = "UPDATE RETIRO SET ID_FACTURA = @IdFactura WHERE ID_RETIRO = @IdRetiro";
                    cmd.Parameters.AddWithValue("@IdFactura", fac);
                    cmd.Parameters.AddWithValue("@IdRetiro", sidRetiro);

                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex) { Clases.clLog.Error(ex); }
                finally
                {
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }
        }

        private void cargarDatos(int idRetiro)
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
                    txtIdCliente.Text = Convert.ToString(rdr.GetValue(1));
                    txtNombreCliente.Text = Convert.ToString(rdr.GetValue(2));
                    txtLugarRt.Text = Convert.ToString(rdr.GetString(3));
                    dtpFechaRt.Value = Convert.ToDateTime(rdr.GetDateTime(4));
                    nudNumEnjambresRt.Value = Convert.ToDecimal(rdr.GetValue(5));
                    txtEstructuraRt.Text = Convert.ToString(rdr.GetValue(6));
                    txtAvanceRt.Text = Convert.ToString(rdr.GetString(7));
                    r.Estatus = Convert.ToChar(rdr.GetValue(8)); cbxEstadoRt.Text = estado().ToString();
                    chkCobradoRt.Checked = Convert.ToBoolean(rdr.GetBoolean(9));
                    nudMontoRt.Value = Convert.ToDecimal(rdr.GetDecimal(10));
                    nudMontoExtraRt.Value = Convert.ToDecimal(rdr.GetDecimal(11));
                    chkFacturaRt.Checked = rdr.IsDBNull(13) ? false : Convert.ToBoolean(rdr.GetValue(13));
                    datosIgual();
                }
                rdr.Close();
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
            finally { con.Close(); }
        }

        private void datosIgual()
        {
            r.UbicacionRetiro = txtLugarRt.Text;
            r.FechaRetiro = dtpFechaRt.Value;
            r.NumeroEnjambres = Convert.ToInt32(nudNumEnjambresRt.Value);
            r.Estructura = txtEstructuraRt.Text;
            r.GradoAvance = txtAvanceRt.Text;
            e = cbxEstadoRt.Text;
            r.Cobrado = chkCobradoRt.Checked;
            r.MontoAdquirido = nudMontoRt.Value;
            r.MontoExtra = nudMontoExtraRt.Value;
            facturaCheck = chkFacturaRt.Checked;
        }

        

        public bool validar()
        {

            //Validando que los campos se llenen
            if (txtLugarRt.Text == "" | txtEstructuraRt.Text == "" | txtAvanceRt.Text == "" | cbxEstadoRt.Text == "")
            {
                MessageBox.Show("Rellena los datos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (nudNumEnjambresRt.Value == 0)
            {
                MessageBox.Show("Ingresa el número de ejambres retirados.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (chkFacturaRt.Checked == true & chkCobradoRt.Checked == false)
            {
                MessageBox.Show("No puede agregar factura si no está cobrado.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool evitarGuardar()
        {
            if (r.UbicacionRetiro == txtLugarRt.Text & r.FechaRetiro == dtpFechaRt.Value &
                r.NumeroEnjambres == Convert.ToInt32(nudNumEnjambresRt.Value) & r.Estructura == txtEstructuraRt.Text &
                r.GradoAvance == txtAvanceRt.Text & r.Cobrado == chkCobradoRt.Checked & r.MontoAdquirido == nudMontoRt.Value &
                r.MontoExtra == nudMontoExtraRt.Value & e == cbxEstadoRt.Text & facturaCheck == chkFacturaRt.Checked)
            {
                return true;
            }
            return false;
        }

        private int guardarFactura()
        {
            if(chkFacturaRt.Checked == true & facturaBusca == true)
            {
                return fac;
            }
            else
            {
                return 0;
            }
            
        }

        public bool Editar(int id_retiro)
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
                             ID_FACTURA = @IdFactura
                             WHERE ID_RETIRO = @IdRetiro";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        cmd.Parameters.AddWithValue("@IdRetiro", id_retiro);
                        cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text);
                        cmd.Parameters.AddWithValue("@Ubicacion", txtLugarRt.Text);
                        cmd.Parameters.AddWithValue("@FechaRetiro", dtpFechaRt.Value);
                        cmd.Parameters.AddWithValue("@NumeroEnjambres", nudNumEnjambresRt.Value);
                        cmd.Parameters.AddWithValue("@Estructura", txtEstructuraRt.Text);
                        cmd.Parameters.AddWithValue("@GradoAvance", txtAvanceRt.Text);
                        cmd.Parameters.AddWithValue("@Estatus", Convert.ToChar(estadoGuardar()));
                        cmd.Parameters.AddWithValue("@Cobrado", chkCobradoRt.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@MontoA", nudMontoRt.Value);
                        cmd.Parameters.AddWithValue("@DineroE", nudMontoExtraRt.Value);
                        cmd.Parameters.AddWithValue("@IdFactura", guardarFactura() == 0 ? DBNull.Value : guardarFactura());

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
                        MessageBox.Show("Datos de retiro editados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                facturaNueva();
                ponerFactura();
                buscarFactura();
                datosIgual();
                FormVerRetiro.ActualizarTabla?.Invoke();
            }
        }

        private void nudMontoRt_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void chkCobradoRt_CheckedChanged(object sender, EventArgs e)
        {
            //Si se marca que se cobró, los campos monto y monto extra se habilitarán. Si se desmarcán se inhabilitará de nuevo
            if (chkCobradoRt.Checked)
            {
                chkFacturaRt.Enabled = true;
                nudMontoExtraRt.Enabled = true;
                nudMontoRt.Enabled = true;
            }
            else
            {
                chkFacturaRt.Enabled = false;
                chkFacturaRt.Checked = false;
                nudMontoExtraRt.Enabled = false;
                nudMontoRt.Enabled = false;
                nudMontoRt.Value = 0;
                nudMontoExtraRt.Value = 0;
            }
        }

        private void chkFacturaRt_CheckedChanged(object sender, EventArgs e)
        {
            if (facturaBusca == false)
            {
                facD = DateTime.Today;
            }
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
                        facturaNueva();
                        ponerFactura();
                        FormVerRetiro.ActualizarTabla?.Invoke();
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
