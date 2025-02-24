using ApiBee.Clases;
using ApiBee.clasesT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
        public FormVerRenta()
        {
            InitializeComponent();
            cbxBuscarPorRe.Text = "ID";
            cbxVerRe.Text = "Habilitadas";
            cbxOrdenarPorRe.Text = "ID";
            cbxOrdenRe.Text = "Ascendente";
            cargarRenta(dato);
        }

        private void cargarRenta(string dato)
        {
            dgvRe.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = filtro();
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
                    dgvRe.Rows.Add(a.IdApiario1, a.NombreCliente, a.Cultivo, a.Cobrado, facturaEspacio(), a.MontoRenta1, a.FechaEntrada1.ToString("dd/MM/yyyy"), a.FechaSalida1.ToString("dd/MM/yyyy"));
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

        private string filtro()
        {
            return a.selectRentas() + "where " + buscarPor() + " like '%" + dato + "%' and " + verRentas() + " " + orden();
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
        }

        private void cbxVerRe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarRe.Text;
            cargarRenta(dato);
        }

        private void cbxOrdenarPorRe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarRe.Text;
            cargarRenta(dato);
        }

        private void cbxOrdenRe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarRe.Text;
            cargarRenta(dato);
        }
    }
}
