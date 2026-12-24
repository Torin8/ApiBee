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
using static ApiBee.Clases.clConexion;
using System.Runtime.InteropServices;
using ApiBee.Clases;

namespace ApiBee
{
    public partial class FormApiario : Form
    {
        int sIdapiario;
        int fac;
        string idfac;
        decimal total;
        DateTime facD;
        public event Action Registrado;
        private bool val = false;
        public FormApiario()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            consecutivo();
            consecutivoFac();
            apiarioInicial();

        }
        private void apiarioInicial()
        {
            dtpCreacionAp.MaxDate = DateTime.Today;
            dtpCreacionAp.Value = DateTime.Today;
            this.Size = new Size(575, 578);
            btnGuardarAp.Location = new Point(400, 459);
            groupBoxRenta.Visible = false;
            groupBoxFechasRenta.Visible = false;
            btnBuscarCliente.Visible = false;
            btnAgregarCliente.Visible = false;
        }

        private void mostrarRenta()
        {
            this.Size = new Size(1236, 686);
            btnGuardarAp.Location = new Point(1046, 576);
            groupBoxFechasRenta.Visible = true;
            groupBoxRenta.Visible = true;
            btnBuscarCliente.Visible = true;
            btnAgregarCliente.Visible = true;
        }

        private void cargarCliente()
        {
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("SELECT CONCAT(NOMBRE, ' ', APELLIDO) AS NombreCompleto FROM CLIENTE WHERE ID_CLIENTE = @IdCliente", con);
            SqlDataReader dr;
            cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text);
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNombreCliente.Text = dr["NombreCompleto"].ToString();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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

        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_APIARIO), 0) + 1 as Consecutivo from apiario";

            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIdapiario = Convert.ToInt32(dr.GetValue(0));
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

        //guardar
        public bool Guardar()
        {
            bool guardado = false;
            string cadenaConexion = Clases.clConexion.conexion.miconexion;

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                try
                {
                    // Abrir la conexión
                    con.Open();

                    // Consulta SQL para insertar en la tabla APIARIO
                    string query = @"INSERT INTO APIARIO 
                (ID_APIARIO, NOMBRE, CAPACIDAD, UBICACION, FECHA_INGRESO, RENTA, ID_CLIENTE, CULTIVO, MONTO_RENTA, FECHA_ENTRADA, FECHA_SALIDA, COBRADO, ACTIVO, ID_FACTURA) 
                VALUES 
                (@IdApiario, @Nombre, @Capacidad, @Ubicacion, @FechaIngreso, @Renta, @IdCliente, @Cultivo, @MontoRenta, @FechaEntrada, @FechaSalida, @Cobrado, @Activo, @IdFactura)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        //Parámetros para la consulta SQL
                        //cmd.Parameters.AddWithValue("@IdApiario", Guid.NewGuid().ToString()); // Genera un ID
                        cmd.Parameters.AddWithValue("@IdApiario", sIdapiario);
                        cmd.Parameters.AddWithValue("@Nombre", txtNombreAp.Text);
                        cmd.Parameters.AddWithValue("@Capacidad", (int)nudCapacidadAp.Value);
                        cmd.Parameters.AddWithValue("@Ubicacion", txtUbicacionAp.Text);
                        cmd.Parameters.AddWithValue("@FechaIngreso", dtpCreacionAp.Value);
                        cmd.Parameters.AddWithValue("@Renta", rbSiRenta.Checked ? 1 : 0); // RENTA es tipo bit
                        cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text == "" ? DBNull.Value : Convert.ToInt32(txtIdCliente.Text));
                        cmd.Parameters.AddWithValue("@Cultivo", txtCultivoRe.Text == "" ? DBNull.Value : txtCultivoRe.Text);
                        cmd.Parameters.AddWithValue("@MontoRenta", nudMontoRe.Value == 0 ? DBNull.Value : nudMontoRe.Value);
                        cmd.Parameters.AddWithValue("@FechaEntrada", rbNoRenta.Checked ? DBNull.Value : dtpEntradaRe.Value);
                        cmd.Parameters.AddWithValue("@FechaSalida", rbNoRenta.Checked ? DBNull.Value : dtpSalidaRe.Value);
                        cmd.Parameters.AddWithValue("@Cobrado", chkCobradoRe.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@Activo", 1);
                        cmd.Parameters.AddWithValue("@IdFactura", DBNull.Value);


                        //Ejecutar la consulta SQL
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        //Verificar si el registro fue insertado
                        if (filasAfectadas > 0)
                        {
                            guardado = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Manejar excepciones en caso de error
                    Console.WriteLine("Error al guardar el apiario: " + ex.Message);
                }
                finally
                {
                    // Cerrar la conexión
                    if (con.State == System.Data.ConnectionState.Open)
                    {
                        con.Close();
                        MessageBox.Show("Apiario guardado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtNombreAp.Focus();
                        FormVerApiarios.ActualizarTabla?.Invoke();
                        val = true;
                    }
                }
            }

            return guardado;
        }

        private void guardarFactura()
        {
            total = nudMontoRe.Value;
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
                cmd.Parameters.AddWithValue("@IdApiario", sIdapiario);
                cmd.Parameters.AddWithValue("@Activo", 1);

                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {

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

        private void ponerFactura()
        {
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            try
            {
                con.Open();
                cmd.CommandText = "UPDATE APIARIO SET ID_FACTURA = @IdFactura WHERE ID_APIARIO = @IdApiario";
                cmd.Parameters.AddWithValue("@IdFactura", fac);
                cmd.Parameters.AddWithValue("@IdApiario", sIdapiario);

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

        //Validar
        private bool validarApiario()
        {
            if (rbSiRenta.Checked == true)
            {
                if (string.IsNullOrWhiteSpace(txtNombreAp.Text) || string.IsNullOrWhiteSpace(txtUbicacionAp.Text) | txtNombreCliente.Text == "")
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
                if (chkCobradoRe.Checked == true & chkCobradoRe.Checked == false)
                {
                    MessageBox.Show("No puede agregar factura si no está cobrado.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }


        //verifica que este vacío
        private bool limpio()
        {
            if (string.IsNullOrWhiteSpace(txtUbicacionAp.Text) &&
                    !rbSiRenta.Checked && !rbNoRenta.Checked && // Ningún RadioButton seleccionado
                    string.IsNullOrWhiteSpace(txtNombreAp.Text) &&
                    nudCapacidadAp.Value == nudCapacidadAp.Minimum)
            {
                // Todos los campos están vacíos, cerrar
                return true;
            }
            else
            {
                return false;
            }
        }

        //limpiar campos
        private void LimpiarCampos()
        {
            txtUbicacionAp.Clear();
            txtNombreAp.Clear();
            txtNombreCliente.Clear();
            txtIdCliente.Clear();
            rbNoRenta.Checked = false;
            rbSiRenta.Checked = false;
            nudCapacidadAp.Value = nudCapacidadAp.Minimum;
            dtpCreacionAp.Value = DateTime.Today;
            txtCultivoRe.Clear();
            nudMontoRe.Value = 0;
            chkCobradoRe.Checked = false;
            chkFacturaRe.Checked = false;
            dtpEntradaRe.Value = DateTime.Today;
            dtpSalidaRe.Value = DateTime.Today;
        }

        //Para ir a renta
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            mostrarRenta();
        }

        //GUARDAR
        private void buttonGuardarApiario_Click(object sender, EventArgs e)
        {
            if (validarApiario()) // Si la validación es correcta
            {
                Guardar();
                if (chkFacturaRe.Checked)
                {
                    guardarFactura();
                    ponerFactura();
                }
                apiarioInicial();
                FormVerApiarios.ActualizarTabla?.Invoke();
                LimpiarCampos();
            }


        }

        private void FormApiario_Load(object sender, EventArgs e)
        {
            consecutivo();
        }

        //Botones renta
        private void rbSiRenta_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void rbNoRenta_CheckedChanged(object sender, EventArgs e)
        {
            apiarioInicial();
        }

        //CERRAR
        private void FormApiario_FormClosing(object sender, FormClosingEventArgs e)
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
                    if (validarApiario()) // Si la validación pasa
                    {
                        Guardar();
                        if (chkFacturaRe.Checked)
                        {
                            guardarFactura();
                            ponerFactura();
                        }
                        apiarioInicial();
                        LimpiarCampos();
                        FormVerApiarios.ActualizarTabla?.Invoke();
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

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            Clases.clCliente obe = new Clases.clCliente();
            clConexion conexion = new clConexion();
            if (conexion.Execute(obe.buscarCliente(), 0, obe.buscarClienteCombo()) == true)
            {
                if (conexion.FieldValue != "")
                {
                    txtIdCliente.Text = conexion.FieldValue;
                    cargarCliente();
                }
            }
        }

        private void chkFacturaRe_CheckedChanged(object sender, EventArgs e)
        {
            facD = DateTime.Today;
        }

        private void chkCobradoRe_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCobradoRe.Checked == true)
            {
                chkFacturaRe.Enabled = true;
            }
            else
            {
                chkFacturaRe.Enabled = false;
                chkFacturaRe.Checked = false;
            }
        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            FormCliente formCliente = new FormCliente();
            formCliente.ShowDialog();
        }
    }
}
