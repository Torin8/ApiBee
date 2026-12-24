using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using static ApiBee.Clases.clConexion;
using ApiBee.Clases;
using System.Runtime.Intrinsics.Arm;

namespace ApiBee
{
    public partial class FormApiarioEditar : Form
    {
        clApiario a = new clApiario();
        int Idapi;
        bool editado = false;
        public event Action Registrado;
        private bool val = false;
        int fac;
        bool facturaBusca;
        DateTime facD;
        public FormApiarioEditar(int sIdapi)
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            apiarioInicial();
            Idapi = sIdapi;
            cargarfolio(Idapi);
            buscarFactura();
        }

        public void refrescar()
        {

        }

        private void apiarioInicial()
        {
            dtpCreacionAp.MaxDate = DateTime.Today;
            dtpCreacionAp.Value = DateTime.Today;
            this.Size = new Size(575, 578);
            btnGuardar.Location = new Point(400, 459);
            groupBoxRenta.Visible = false;
            groupBoxFechasRenta.Visible = false;
        }

        private void mostrarRenta()
        {
            this.Size = new Size(1159, 686);
            btnGuardar.Location = new Point(962, 576);
            groupBoxFechasRenta.Visible = true;
            groupBoxRenta.Visible = true;
        }

        public void cargarfolio(int id_apiario)
        {

            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = a.selectEditarApiario(id_apiario);

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    dtpCreacionAp.Value = Convert.ToDateTime(dr.GetValue(4));
                    txtNombreAp.Text = Convert.ToString(dr.GetString(3)); // Nombre
                    nudCapacidadAp.Value = Convert.ToInt32(dr.GetValue(6)); // Capacidad
                    txtUbicacionAp.Text = Convert.ToString(dr.GetValue(5)); // Ubicación
                    bool esRenta = dr.GetBoolean(7); // Renta
                    rbSiRenta.Checked = esRenta;
                    rbNoRenta.Checked = !esRenta;
                    if (esRenta == true)
                    {
                        txtIdCliente.Text = Convert.ToString(dr.GetValue(1));
                        txtNombreCliente.Text = Convert.ToString(dr.GetValue(2));
                        txtCultivoRe.Text = Convert.ToString(dr.GetValue(8));
                        nudMontoRe.Value = Convert.ToDecimal(dr.GetValue(9));
                        chkCobradoRe.Checked = Convert.ToBoolean(dr.GetValue(10));
                        dtpEntradaRe.Value = Convert.ToDateTime(dr.GetValue(12));
                        dtpSalidaRe.Value = Convert.ToDateTime(dr.GetValue(13));
                        chkFacturaRe.Checked = dr.IsDBNull(11) ? false : Convert.ToBoolean(dr.GetValue(11));
                    }
                    datosIguales();
                }
                dr.Close();
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
            finally
            {
                con.Close();

            }
        }

        //Funciones de facturas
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
                cmd.CommandText = "SELECT ID_FACTURA FROM FACTURA WHERE ID_APIARIO = @IdApiario";
                cmd.Parameters.AddWithValue("@IdApiario", Idapi);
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
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void facturaNueva()
        {
            if (chkFacturaRe.Checked == true & facturaBusca == false)
            {
                consecutivoFac();
                decimal total = nudMontoRe.Value;
                SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
                SqlCommand cmd = new SqlCommand("", con);
                try
                {
                    con.Open();
                    cmd.CommandText = "INSERT INTO FACTURA (ID_FACTURA, FECHA, TOTAL, ID_CLIENTE, ID_APIARIO, ACTIVO) " +
                    "VALUES (@IdFactura, @Fecha, @Total, @IdCliente, @IdApiario, @Activo)";
                    cmd.Parameters.AddWithValue("@IdFactura", fac);
                    cmd.Parameters.AddWithValue("@Fecha", facD);
                    cmd.Parameters.AddWithValue("@Total", total);
                    cmd.Parameters.AddWithValue("@IdCliente", Convert.ToInt32(txtIdCliente.Text));
                    cmd.Parameters.AddWithValue("@IdApiario", Idapi);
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
            if (chkFacturaRe.Checked == true & facturaBusca == false)
            {
                SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
                SqlCommand cmd = new SqlCommand("", con);
                try
                {
                    con.Open();
                    cmd.CommandText = "UPDATE RETIRO SET ID_FACTURA = @IdFactura WHERE ID_RETIRO = @IdRetiro";
                    cmd.Parameters.AddWithValue("@IdFactura", fac);
                    cmd.Parameters.AddWithValue("@IdRetiro", Idapi);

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

        private int guardarFactura()
        {
            if (chkFacturaRe.Checked == true & facturaBusca == true)
            {
                return fac;
            }
            else
            {
                return 0;
            }

        }

        //validar campos
        private bool validar()
        {
            if (rbSiRenta.Checked == true)
            {
                if (string.IsNullOrWhiteSpace(txtNombreAp.Text) || string.IsNullOrWhiteSpace(txtUbicacionAp.Text) | string.IsNullOrWhiteSpace(txtNombreCliente.Text))
                {
                    MessageBox.Show("Debe llenar los campos obligatorios.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                if (nudMontoRe.Value <= 0)
                {
                    MessageBox.Show("Ingresa un monto adquirido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validar que el campo "Capacidad" sea mayor a 0
                if (nudCapacidadAp.Value <= 0)
                {
                    MessageBox.Show("La capacidad debe ser mayor a 0.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                // Validar que se haya seleccionado si el apiario es rentado o no
                if (!rbSiRenta.Checked && !rbNoRenta.Checked)
                {
                    MessageBox.Show("Debe especificar si el apiario es rentado o no.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                if (dtpEntradaRe.Value == dtpSalidaRe.Value)
                {
                    MessageBox.Show("Las fechas de entrada y salida no pueden ser iguales.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (dtpEntradaRe.Value > dtpSalidaRe.Value)
                {
                    MessageBox.Show("Las fecha de entrada no puede ser mayor a la de salida.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtNombreAp.Text) || string.IsNullOrWhiteSpace(txtUbicacionAp.Text))
                {
                    MessageBox.Show("Debe llenar los campos obligatorios.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                // Validar que el campo "Capacidad" sea mayor a 0
                if (nudCapacidadAp.Value <= 0)
                {
                    MessageBox.Show("La capacidad debe ser mayor a 0.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                // Validar que se haya seleccionado si el apiario es rentado o no
                if (!rbSiRenta.Checked && !rbNoRenta.Checked)
                {
                    MessageBox.Show("Debe especificar si el apiario es rentado o no.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }

        private void datosIguales()
        {
            a.Nombre1 = txtNombreAp.Text;
            a.Ubicacion1 = txtUbicacionAp.Text;
            a.Capacidad1 = Convert.ToInt32(nudCapacidadAp.Value);
            a.Cultivo = txtCultivoRe.Text;
            a.MontoRenta1 = nudMontoRe.Value;
            a.Cobrado = chkCobradoRe.Checked;
            a.FacturaCheck = chkFacturaRe.Checked;
            a.FechaEntrada1 = dtpEntradaRe.Value;
            a.FechaSalida1 = dtpSalidaRe.Value;
        }

        private bool evitarGuardar()
        {
            if (a.Nombre1 == txtNombreAp.Text & a.Capacidad1 == Convert.ToInt32(nudCapacidadAp.Value) & a.Cultivo == txtCultivoRe.Text &
                a.MontoRenta1 == nudMontoRe.Value & a.Cobrado == chkCobradoRe.Checked & a.FacturaCheck == chkFacturaRe.Checked &
                a.FechaEntrada1 == dtpEntradaRe.Value & a.FechaSalida1 == dtpSalidaRe.Value & a.Ubicacion1 == txtUbicacionAp.Text)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        //Botones renta
        private void rbSiRenta_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSiRenta.Checked)
            {
                mostrarRenta();
                rbNoRenta.Checked = false;
            }
        }
        private void rbNoRenta_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNoRenta.Checked)
            {
                apiarioInicial();
                rbSiRenta.Checked = false;
            }
        }



        private bool datosGuardados = false;

        public bool Editar(int id_apiario)
        {
            bool editado = false;
            string cadenaConexion = conexion.miconexion;

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Consulta SQL para actualizar la tabla APIARIO
                    string query = "UPDATE APIARIO SET " +
                        "NOMBRE = @Nombre, UBICACION = @Ubicacion, CAPACIDAD = @Capacidad, CULTIVO = @Cultivo," +
                        "MONTO_RENTA = @Monto, COBRADO = @Cobrado, ID_FACTURA = @IdFactura, FECHA_ENTRADA = @FechaE, FECHA_SALIDA = @FechaS " +
                        "WHERE ID_APIARIO = @IdApiario";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Parámetros para la consulta SQL
                        cmd.Parameters.AddWithValue("@IdApiario", id_apiario); //tualiza eel ID existente 
                        cmd.Parameters.AddWithValue("@Nombre", txtNombreAp.Text);
                        cmd.Parameters.AddWithValue("@Capacidad", (int)nudCapacidadAp.Value);
                        cmd.Parameters.AddWithValue("@Ubicacion", txtUbicacionAp.Text);
                        cmd.Parameters.AddWithValue("@FechaE", dtpEntradaRe.Value);
                        cmd.Parameters.AddWithValue("@FechaS", dtpSalidaRe.Value);
                        cmd.Parameters.AddWithValue("@Cultivo", txtCultivoRe.Text);
                        cmd.Parameters.AddWithValue("@Monto", nudMontoRe.Value);
                        cmd.Parameters.AddWithValue("@Cobrado", chkCobradoRe.Checked ? 1 : 0);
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
                    Console.WriteLine("Error al editar el apiario: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Datos de apiario editados exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtNombreAp.Focus();
                        editado = true;
                        //argarfolio();
                    }
                }
            }

            return editado;
        }

        //EDITAR
        private void btnApiario_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                Editar(Idapi);
                facturaNueva();
                ponerFactura();
                buscarFactura();
                datosIguales();
                FormVerApiarios.ActualizarTabla?.Invoke();
            }
        }

        //CARGAR FOLIO
        private void FormApiarioEditar_Load(object sender, EventArgs e)
        {
            

        }

        //CERRAR
        private void FormApiarioEditar_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (evitarGuardar() == false)
            {
                DialogResult CerrarForm = MessageBox.Show("Los datos se perderán. ¿Desea guardar el registro?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
                if (CerrarForm == DialogResult.Yes)
                {
                    if (validar()) // Llamamos a una función que hace todas las validaciones
                    {
                        Editar(Idapi);
                        facturaNueva();
                        ponerFactura();
                        FormVerApiarios.ActualizarTabla?.Invoke();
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

        private void chkFacturaRe_CheckedChanged(object sender, EventArgs e)
        {
            if (facturaBusca == false)
            {
                facD = DateTime.Today;
            }
        }
    }
}
