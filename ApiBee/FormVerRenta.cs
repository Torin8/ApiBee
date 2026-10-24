using ApiBee.Clases;
using ApiBee.FormReporte;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class FormVerRenta : Form
    {
        clApiario a = new clApiario();
        string dato;
        string idfac;
        int idRenta;
        decimal total;
        public FormVerRenta()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            cbxBuscarPorRe.Text = "ID";
            cbxVerRe.Text = "Habilitadas";
            cbxOrdenarPorRe.Text = "ID";
            cbxOrdenRe.Text = "Ascendente";
            cargarRenta(dato);
            idRenta = Convert.ToInt32((dgvRe.Rows[0].Cells[0].Value));
            idfac = Convert.ToString((dgvRe.Rows[0].Cells["ColumnFactura"].Value));
        }

        private void cargarRenta(string dato)
        {
            dgvRe.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = filtro();
            cmd.Parameters.Add("@dato", System.Data.SqlDbType.NVarChar, 200).Value = dato;
            SqlDataReader reader;
            try
            {
                con.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    a.IdApiario1 = Convert.ToInt32(reader.GetValue(0));
                    a.IdCliente1 = Convert.ToInt32(reader.GetValue(1));
                    a.NombreCliente = Convert.ToString(reader.GetValue(2));
                    a.Cobrado = Convert.ToBoolean(reader.GetValue(3));
                    a.MontoRenta1 = Convert.ToDecimal(reader.GetValue(4));
                    a.FechaEntrada1 = Convert.ToDateTime(reader.GetValue(5));
                    a.FechaSalida1 = Convert.ToDateTime(reader.GetValue(6));
                    a.Cultivo = Convert.ToString(reader.GetValue(8));
                    a.Factura = reader.IsDBNull(9) ? 0 : Convert.ToInt32(reader.GetValue(9));
                    dgvRe.Rows.Add(a.IdApiario1, a.NombreCliente, a.Cultivo, a.Cobrado, facturaEspacio(), a.MontoRenta1, obtenerTotal(), a.FechaEntrada1.ToString("dd/MM/yyyy"), a.FechaSalida1.ToString("dd/MM/yyyy"));
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }
        }

        private string facturaEspacio()
        {
            if (a.Factura == 0)
            {
                return "-";
                
                
            }
            else
            {
                return a.Factura.ToString();
            }
        }
        private decimal obtenerTotal()
        {
            if (facturaEspacio() == "-")
            {
                return a.MontoRenta1;
            }
            else
            {
                total = a.MontoRenta1 / 100 * 116;
                return total;
            }
        }

        private string filtro()
        {
            return a.selectRentas() + "where " + buscarPor() + " like '%' + @dato + '%' and " + verRentas() + " " + orden();
        }

        private string buscarPor()
        {
            switch (cbxBuscarPorRe.Text)
            {
                case "Cliente": return "c.NOMBRE";
                case "Cultivo": return "a.CULTIVO";
                case "Factura": return "a.ID_FACTURA";
                case "ID": return "a.ID_APIARIO";
                case "Monto adquirido": return "a.MONTO_RENTA";
            }
            return "";
        }

        private string verRentas()
        {
            switch (cbxVerRe.Text)
            {
                case "Cobrados": return "a.ACTIVO = 1 AND a.COBRADO = 1";
                case "Habilitadas": return "a.ACTIVO = 1";
                case "Inhabilitadas": return "a.ACTIVO = 0";
                case "No cobrados": return "a.ACTIVO = 1 AND a.COBRADO = 0";
            }
            return "";
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarPorRe.Text)
            {
                case "Cliente": return "c.CLIENTE";
                case "Cobrados": return "a.COBRADO";
                case "Fecha de entrada": return "a.FECHA_ENTRADA";
                case "Fecha de salida": return "a.FECHA_SALIDA";
                case "ID": return "a.ID_APIARIO";
            }
            return "";
        }
        private string orden()
        {
            switch (cbxOrdenRe.Text)
            {
                case "Ascendente": return "order by " + ordenarPor() + " asc";
                case "Descendente": return "order by " + ordenarPor() + " desc";
            }
            return "";
        }


        private void txtBuscarRe_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = txtBuscarRe.Text;
            cargarRenta(dato);
            dgvRe.ClearSelection();
            try
            {
                idRenta = Convert.ToInt32((dgvRe.Rows[0].Cells[0].Value));
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
            
        }

        private void cbxVerRe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarRe.Text;
            cargarRenta(dato);
            dgvRe.ClearSelection();
            try
            {
                idRenta = Convert.ToInt32((dgvRe.Rows[0].Cells[0].Value));
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
        }

        private void cbxOrdenarPorRe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarRe.Text;
            cargarRenta(dato);
            dgvRe.ClearSelection();
            try
            {
                idRenta = Convert.ToInt32((dgvRe.Rows[0].Cells[0].Value));
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
        }

        private void cbxOrdenRe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarRe.Text;
            cargarRenta(dato);
            dgvRe.ClearSelection();
            try
            {
                idRenta = Convert.ToInt32((dgvRe.Rows[0].Cells[0].Value));
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            if (idRenta != 0)
            {
                if (cbxVerRe.Text == "Inhabilitados")
                {
                    MessageBox.Show("Esta renta está inhabilitada.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }

            }

            else
            {
                MessageBox.Show("Seleccione un apiario.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvRe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                idRenta = Convert.ToInt32((dgvRe.Rows[e.RowIndex].Cells[0].Value));
                idfac = Convert.ToString((dgvRe.Rows[e.RowIndex].Cells["ColumnFactura"].Value));
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
        }

        private void btnReporteRenta_Click(object sender, EventArgs e)
        {
            formReporteRenta formReporteRenta = new formReporteRenta();
            formReporteRenta.dato = dato;
            formReporteRenta.query = filtro();
            formReporteRenta.ShowDialog();
        }

        private void btnFacturaRenta_Click(object sender, EventArgs e)
        {
            if (idRenta == 0)
            {
                MessageBox.Show("Selecciona un renta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (cbxVerRe.Text == "Inhabilitados")
            {
                MessageBox.Show("Esta renta está inhabilitada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (idfac == "-")
            {
                MessageBox.Show("Esta renta no tiene factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                formFacturaRenta formFacturaRenta = new formFacturaRenta();
                formFacturaRenta.query = a.consultaFactura(idRenta);
                formFacturaRenta.ShowDialog();
            }
        }

        private void FormVerRenta_Load(object sender, EventArgs e)
        {
            dgvRe.CurrentCell = null;
        }
    }
}
