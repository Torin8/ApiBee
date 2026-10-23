using ApiBee.Clases;
using ApiBee.clasesT;
using ApiBee.FormReporte;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormVerRetiro : Form
    {
        clRetiro r = new clRetiro();
        public static Action ActualizarTabla;
        int idRetiro;
        string idfac;
        decimal subtotal;
        string dato = "%%";
        public FormVerRetiro()
        {
            InitializeComponent();
            ActualizarTabla = () =>
            {
                cargar(dato); // Llama al método cargar con el dato actual
            };
            cbxBuscarPorRt.Text = "ID";
            cbxVerRt.Text = "Todos";
            cbxOrdenarRt.Text = "ID";
            cbxOrdenRt.Text = "Ascendente";
            cargar(dato);

        }
        private void cargar(string dato)
        {

            dgvRt.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = filtros();
            cmd.Parameters.Add("@dato", System.Data.SqlDbType.NVarChar, 200).Value = dato;
            SqlDataReader reader;
            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    r.RetiroID = reader.GetValue(0).ToString();
                    r.ClienteID = reader.GetValue(1).ToString();
                    r.ClienteN = reader.GetValue(2).ToString();
                    r.UbicacionRetiro = reader.GetValue(3).ToString();
                    r.FechaRetiro = Convert.ToDateTime(reader.GetValue(4));
                    r.NumeroEnjambres = reader.GetInt32(5);
                    r.Estructura = reader.GetValue(6).ToString();
                    r.GradoAvance = reader.GetString(7).ToString();
                    r.Estatus = Convert.ToChar(reader.GetValue(8));
                    r.Cobrado = Convert.ToBoolean(reader.GetValue(9));
                    r.MontoAdquirido = reader.GetDecimal(10);
                    r.MontoExtra = reader.GetDecimal(11);
                    r.Factura = reader.IsDBNull(13) ? 0 : Convert.ToInt32(reader.GetValue(13));
                    dgvRt.Rows.Add(r.RetiroID, r.ClienteN, r.FechaRetiro.ToString("dd/MM/yyyy"), r.NumeroEnjambres, r.UbicacionRetiro, r.Estructura, r.GradoAvance, estadoTabla(), r.Cobrado, facturaEspacio(), r.MontoAdquirido, r.MontoExtra, obtenerSubtotal(), obtenerTotal());
                }
                reader.Close();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }
        }

        private string facturaEspacio()
        {
            if (r.Factura == 0)
            {
                return "-";
            }
            else
            {
                return r.Factura.ToString();
            }
        }

        private decimal obtenerTotal()
        {
            if (facturaEspacio() == "-")
            {
                return obtenerSubtotal();
            }
            else
            {
                subtotal += subtotal / 100 * 16;
                return subtotal;
            }

        }

        private decimal obtenerSubtotal()
        {
            subtotal = r.MontoAdquirido + r.MontoExtra;
            return subtotal;
        }
        private string estadoTabla()
        {
            switch (r.Estatus.ToString())
            {
                case "r": return "Retirado";
                case "n": return "No retirado";
                default: return "";
            }
        }

        private void cambioBtn()
        {
            if (cbxVerRt.Text == "Inhabilitados")
            {
                btnHabilitar.Location = new Point(1285, 899);
                btnHabilitar.Visible = true;
                buttonInhabilitarRetiro.Visible = false;
                buttonInhabilitarRetiro.Location = new Point(861, 899);
            }
            else
            {
                btnHabilitar.Location = new Point(861, 899);
                btnHabilitar.Visible = false;
                buttonInhabilitarRetiro.Visible = true;
                buttonInhabilitarRetiro.Location = new Point(1285, 899);
            }
        }
        public string filtros()
        {
            if (cbxVerRt.Text == "Todos")
            {
                return "SELECT * FROM vtaRetiroCliente WHERE ACTIVO = 1 AND " + buscarPor() + " LIKE @dato " + orden();
            }
            else
            {
                return "SELECT * FROM vtaRetiroCliente WHERE " + buscarPor() + " LIKE @dato" + " and " + verRetiros() + " " + orden();
            }

        }

        public string orden()
        {
            switch (cbxOrdenRt.Text)
            {
                case "Ascendente": return "ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return "ORDER BY " + ordenarPor() + " DESC";
            }
            return "";
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarRt.Text)
            {
                case "Cliente": return "ID_CLIENTE";
                case "Estatus": return "ESTATUS";
                case "Estructura": return "ESTRUCTURA";
                case "Grado de avance": return "GRADO_AVANCE";
                case "ID": return "ID_RETIRO";
                case "Monto adquirido": return "MONTO_ADQUIRIDO";
                case "Número de enjambres retirados": return "NUMERO_ENJAMBRES";
                case "Ubicación": return "UBICACION";
            }
            return "";
        }

        private string verRetiros()
        {
            switch (cbxVerRt.Text)
            {
                case "Cobrados": return "COBRADO = 1 AND ACTIVO = 1";
                case "No cobrados": return "COBRADO = 0 AND ACTIVO = 1";
                case "Con factura": return "ID_FACTURA > 0 AND ACTIVO = 1";
                case "Sin factura": return "ID_FACTURA IS NULL AND ACTIVO = 1";
                case "Inhabilitados": return "ACTIVO = 0";
                default: return "";
            }

        }

        private string buscarPor()
        {
            switch (cbxBuscarPorRt.Text)
            {
                case "Cliente": return "NOMBRE";
                case "Estatus": return "ESTATUS";
                case "Estructura": return "ESTRUCTURA";
                case "Grado de avance": return "GRADO_AVANCE";
                case "ID": return "ID_RETIRO";
                case "Monto adquirido": return "MONTO_ADQUIRIDO";
                case "Número de enjambres retirados": return "NUMERO_ENJAMBRES";
                case "Ubicación": return "UBICACION";
                default: return "";

            }
        }

        private void inhabilitar()
        {
            string query = "UPDATE RETIRO SET ACTIVO = 0 where ID_RETIRO = " + idRetiro;
            SqlConnection conn = new SqlConnection(clConexion.conexion.miconexion);
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                    MessageBox.Show("Retiro inhabilitado.", "Retiro", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
        }
        private void habilitar()
        {
            string query = "UPDATE RETIRO SET ACTIVO = 1 where ID_RETIRO = " + idRetiro;
            SqlConnection conn = new SqlConnection(clConexion.conexion.miconexion);
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                    MessageBox.Show("Retiro habilitado.", "Retiro", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
        }


        private void FormVerRetiro_Load(object sender, EventArgs e)
        {
            dgvRt.CurrentCell = null;
        }


        private void buttonEditarRetiro_Click(object sender, EventArgs e)
        {
            if (idRetiro == 0)
            {
                MessageBox.Show("Selecciona un retiro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (cbxVerRt.Text == "Inhabilitados")
            {
                MessageBox.Show("Este retiro está inhabilitado.", "Retiro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                FormRetiroEditar formRetiroEditar = new FormRetiroEditar(idRetiro);
                formRetiroEditar.Show();
            }





        }

        private void dgvRt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                idRetiro = Convert.ToInt32((dgvRt.Rows[e.RowIndex].Cells[0].Value));
                idfac = Convert.ToString((dgvRt.Rows[e.RowIndex].Cells["ColumnFactura"].Value));
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }

        }

        private void txtBuscarRt_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = "%" + txtBuscarRt.Text + "%";
            cargar(dato);
        }

        private void cbxVerRt_SelectedIndexChanged(object sender, EventArgs e)
        {
            cambioBtn();
            dato = "%" + txtBuscarRt.Text + "%";
            cargar(dato);
        }

        private void cbxOrdenarRt_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = "%" + txtBuscarRt.Text + "%";
            cargar(dato);
        }

        private void cbxOrdenRt_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = "%" + txtBuscarRt.Text + "%";
            cargar(dato);
        }

        private void buttonInhabilitarRetiro_Click(object sender, EventArgs e)
        {
            if (idRetiro == 0)
            {
                MessageBox.Show("Selecciona un retiro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (cbxVerRt.Text == "Inhabilitados")
            {
                DialogResult ina = MessageBox.Show("Este retiro ya está inhabilitado, ¿Quieres habilitarlo?", "Retiro", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (ina == DialogResult.Yes)
                {
                    habilitar();
                    cargar(dato);
                }
            }
            else
            {
                DialogResult ina = MessageBox.Show("¿Estás seguro de inhabilitar este retiro?", "Retiro", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (ina == DialogResult.Yes)
                {
                    inhabilitar();
                    cargar(dato);
                }
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            formReporteRetiro formReporteRetiro = new formReporteRetiro();
            formReporteRetiro.dato = dato;
            formReporteRetiro.query = filtros();
            formReporteRetiro.ShowDialog();
        }

        private void btnFacturaRetiro_Click(object sender, EventArgs e)
        {
            if (idRetiro == 0)
            {
                MessageBox.Show("Selecciona un retiro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (cbxVerRt.Text == "Inhabilitados")
            {
                MessageBox.Show("Este retiro está inhabilitado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (idfac == "-")
            {
                MessageBox.Show("Este retiro no tiene factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                formFacturaRetiro formFacturaRetiro = new formFacturaRetiro();
                formFacturaRetiro.query = r.consultaFactura(idRetiro);
                formFacturaRetiro.ShowDialog();
            }
        }

        private void btnHabilitar_Click(object sender, EventArgs e)
        {
            if(idRetiro > 0)
            {
                habilitar();
                cargar(dato);
            }
            else
            {
                MessageBox.Show("Selecciona un retiro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
    }
}

