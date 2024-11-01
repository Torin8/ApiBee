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
using ApiBee.clasesT;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace ApiBee
{
    public partial class FormRetiro : Form
    {
        string sIretiro;
        public FormRetiro()
        {
            InitializeComponent();

            dtpFechaRt.MaxDate = DateTime.Now;
        }
        private void consecutivo()
        {
            SqlConnection con = new SqlConnection(clasesT.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            SqlDataReader dr;
            cmd.CommandText = "SELECT  CAST((ISNULL(MAX(ID_REIRO),'0')+ 1) AS varchar) as consecutivo FROM RETIRO";
            try
            {
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    sIretiro = Convert.ToString(dr.GetString(0));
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

        private bool validar()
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

        private void guardar()
        {
            string grabar = "INSERT INTO RETIRO(ID_RETIRO, ID_CLIENTE, UBICACION, FECHA_RETIRO, NUMERO_ENJAMBRES, "
                + "ESTRUCTURA, GRADO_AVANCE, ESTATUS, COBRADO, MONTO_ADQUIRIDO, DINERO_EXTRA, FACTURA)"
                + "VALUES(@IdRetiro, @IdCliente, @Ubicacion, @FechaRetiro, @NumeroEnjambres, " +
                "@Estructura, @GradoAvance, @Estatus, @Cobrado, @MontoAdquirido, @DineroExtra, @Factura)";

            try
            {
                using (SqlConnection conn = new SqlConnection(clasesT.conexion.miconexion))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(grabar, conn);

                    cmd.Parameters.AddWithValue("@IdRetiro", Guid.NewGuid().ToString()); // Genera un ID
                    cmd.Parameters.AddWithValue("@IdCliente", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Ubicacion", txtLugarRt.Text);
                    cmd.Parameters.AddWithValue("@FechaRetiro", dtpFechaRt.Value);
                    cmd.Parameters.AddWithValue("@NumeroEnjambres", (int)nudNumEnjambresRt.Value);
                    cmd.Parameters.AddWithValue("@Estructura", txtEstructuraRt.Text);
                    cmd.Parameters.AddWithValue("@GradoAvance", txtAvanceRt.Text);
                    cmd.Parameters.AddWithValue("@Estatus", cbxEstadoRt.Text);
                    cmd.Parameters.AddWithValue("@Cobrado", chkCobradoRt.Checked ? 1 : 0);
                    cmd.Parameters.AddWithValue("@MontoAdquirido", (int)nudMontoRt.Value);
                    cmd.Parameters.AddWithValue("@DineroExtra", (int)nudMontoExtraRt.Value);
                    cmd.Parameters.AddWithValue("@Factura", DBNull.Value);

                    conn.Close();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Retiro registrada exitosamente", "Retiro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error", ex.Message); }
        }
        private void limpiar()
        {
            txtLugarRt.Clear();
            chkFacturaRt.Checked = false;
            chkCobradoRt.Checked = false;
            txtEstructuraRt.Clear();
            txtLugarRt.Clear();
            cbxClienteRt.Text = "";
            cbxClienteRt.SelectedIndex = -1;
            cbxClienteRt.SelectedIndex = -1;
            cbxEstadoRt.SelectedIndex = -1;
            txtAvanceRt.Clear();
            nudNumEnjambresRt.Value = 0;
            nudMontoRt.Value = 0;
            nudMontoExtraRt.Value = 0;
            dtpFechaRt.MaxDate = DateTime.Now;

        }
        private void btnGuardarRt_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                guardar();
                limpiar();
            }

        }

        private void FormRetiro_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult CerrarForm = MessageBox.Show("Los datos se perderán. ¿Desea guardar el registro?", "Advertencia", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
            if (CerrarForm == DialogResult.Yes)
            {
                if (validar()) // Llamamos a una función que hace todas las validaciones
                {
                    MessageBox.Show("Datos grabados existosamente");
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(clasesT.conexion.miconexion))
                        {

                        }


                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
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
    }
}
