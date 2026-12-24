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
using ApiBee.Clases;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace ApiBee
{
    public partial class FormRetiro : Form
    {
        DateTime facD;
        int sIretiro;
        int fac;
        decimal total;
        public event Action Registrado;
        private bool val = false;
        public FormRetiro()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            consecutivo();
            consecutivoFac();
            dtpFechaRt.MaxDate = DateTime.Today;
            dtpFechaRt.Value = DateTime.Today;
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
            con.Close();
        }

        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(Clases.clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT ISNULL(MAX(ID_RETIRO), 0) +1 as Consecutivo from retiro";
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIretiro = Convert.ToInt32(dr.GetValue(0));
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

        public bool validar()
        {

            //Validando que los campos se llenen
            if (txtLugarRt.Text == "" | txtEstructuraRt.Text == "" | txtAvanceRt.Text == "" | cbxEstadoRt.Text == "" | txtNombreCliente.Text == "")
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

        private string estadoGuardar()
        {
            switch (cbxEstadoRt.Text)
            {
                case "Retirado": return "r";
                case "No retirado": return "n";
            }
            return "";
        }

        private void guardar()
        {
            bool guardado;


            using (SqlConnection conn = new SqlConnection(Clases.clConexion.conexion.miconexion))
            {
                try
                {
                    conn.Open();

                    string grabar = "INSERT INTO RETIRO(ID_RETIRO, ID_CLIENTE, UBICACION, FECHA_RETIRO, NUMERO_ENJAMBRES, "
                    + "ESTRUCTURA, GRADO_AVANCE, ESTATUS, COBRADO, MONTO_ADQUIRIDO, DINERO_EXTRA, ID_FACTURA, ACTIVO) "
                    + "VALUES(@IdRetiro, @IdCliente, @Ubicacion, @FechaRetiro, @NumeroEnjambres, " +
                    "@Estructura, @GradoAvance, @Estatus, @Cobrado, @MontoAdquirido, @DineroExtra, @IdFactura, @Activo)";

                    SqlCommand cmd = new SqlCommand(grabar, conn);
                    cmd.Parameters.AddWithValue("@IdRetiro", sIretiro); // Genera un ID
                    cmd.Parameters.AddWithValue("@IdCliente", Convert.ToInt32(txtIdCliente.Text));
                    cmd.Parameters.AddWithValue("@Ubicacion", txtLugarRt.Text);
                    cmd.Parameters.AddWithValue("@FechaRetiro", dtpFechaRt.Value);
                    cmd.Parameters.AddWithValue("@NumeroEnjambres", (int)nudNumEnjambresRt.Value);
                    cmd.Parameters.AddWithValue("@Estructura", txtEstructuraRt.Text);
                    cmd.Parameters.AddWithValue("@GradoAvance", txtAvanceRt.Text);
                    cmd.Parameters.AddWithValue("@Estatus", estadoGuardar());
                    cmd.Parameters.AddWithValue("@Cobrado", chkCobradoRt.Checked ? 1 : 0);
                    cmd.Parameters.AddWithValue("@MontoAdquirido", (decimal)nudMontoRt.Value);
                    cmd.Parameters.AddWithValue("@DineroExtra", (decimal)nudMontoExtraRt.Value);
                    cmd.Parameters.AddWithValue("@IdFactura", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Activo", 1);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        guardado = true;

                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        conn.Close();
                        MessageBox.Show("Retiro registrado exitosamente.", "Retiro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
            }

        }

        private void guardarFactura()
        {
            total = nudMontoExtraRt.Value + nudMontoRt.Value;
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
                cmd.Parameters.AddWithValue("@IdRetiro", sIretiro);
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
                cmd.CommandText = "UPDATE RETIRO SET ID_FACTURA = @IdFactura WHERE ID_RETIRO = @IdRetiro";
                cmd.Parameters.AddWithValue("@IdFactura", fac);
                cmd.Parameters.AddWithValue("@IdRetiro", sIretiro);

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

        private bool evitarGuardar()
        {
            if (txtLugarRt.Text == "" & nudNumEnjambresRt.Value == 0 &
                txtEstructuraRt.Text == "" & txtAvanceRt.Text == "" & cbxEstadoRt.Text == "" & nudMontoRt.Value == 0 & nudMontoExtraRt.Value == 0 &
                chkCobradoRt.Checked == false & chkFacturaRt.Checked == false & txtIdCliente.Text == "")
            {
                return true;
            }
            return false;
        }
        private void limpiar()
        {
            txtNombreCliente.Clear();
            txtIdCliente.Clear();
            txtLugarRt.Clear();
            chkFacturaRt.Checked = false;
            chkCobradoRt.Checked = false;
            txtEstructuraRt.Clear();
            txtLugarRt.Clear();
            txtAvanceRt.Clear();
            nudNumEnjambresRt.Value = 0;
            nudMontoRt.Value = 0;
            nudMontoExtraRt.Value = 0;
            dtpFechaRt.MaxDate = DateTime.Now;
            cbxEstadoRt.SelectedIndex = -1;

        }
        private void btnGuardarRt_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                guardar();
                if (chkFacturaRt.Checked)
                {
                    guardarFactura();
                    ponerFactura();
                }
                consecutivo();
                FormVerRetiro.ActualizarTabla?.Invoke();
                limpiar();
            }

        }

        private void FormRetiro_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (evitarGuardar() == false)
            {
                DialogResult CerrarForm = MessageBox.Show("Los datos se perderán. ¿Desea guardar el registro?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
                if (CerrarForm == DialogResult.Yes)
                {
                    if (validar()) // Llamamos a una función que hace todas las validaciones
                    {
                        guardar();
                        if (chkFacturaRt.Checked == true)
                        {
                            guardarFactura();
                            ponerFactura();
                        }
                        limpiar();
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

        private void chkCobradoRt_CheckedChanged(object sender, EventArgs e)
        {
            //Si se marca que se cobró, los campos monto y monto extra se habilitarán. Si se desmarcán se inhabilitará de nuevo
            if (chkCobradoRt.Checked)
            {
                nudMontoExtraRt.Enabled = true;
                nudMontoRt.Enabled = true;
                chkFacturaRt.Enabled = true;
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
            facD = DateTime.Today;
        }

        private void nudMontoRt_ValueChanged(object sender, EventArgs e)
        {

        }

        private void FormRetiro_Load(object sender, EventArgs e)
        {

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

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            FormCliente formCliente = new FormCliente();
            formCliente.ShowDialog();
        }
    }
}
