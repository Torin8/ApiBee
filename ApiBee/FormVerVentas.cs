using ApiBee.Clases;
using ApiBee.FormReporte;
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

namespace ApiBee
{
    public partial class FormVerVentas : Form
    {
        int iIdv;
        string idfac;
        bool activo = true;
        public static Action ActualizarTabla; //para el caso crear
        string dato = ""; //para fitlro
        bool fac = false;
        decimal total = 0;
        decimal subtotal = 0;
        clVenta r = new clVenta();
        public FormVerVentas()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            clProducto.AsegurarHistorialVentasStock();
            ActualizarTabla = () =>
            {
                cargar(dato); // Llama al método cargar con el dato actual
            };


            //para filtro
            cbxBuscarPorVe.Text = "ID";
            cbxVerVe.Text = "Habilitadas";
            cbxOrdenarVe.Text = "ID";
            cbxOrdenVe.Text = "Ascendente";
            cargar(dato);

        }

        //- - - - - - - - - - METODOS

        private void Condenar(int idv) //cambia el estado del cliente
        {
            activo = false;
            idv = iIdv;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE venta SET ACTIVO = @Activo WHERE ID_venta = @Idv";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@Idv", idv);

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        private void Matar(int idv)
        {
            iIdv = idv;
            if (activo == false)
            {
                // Después de inhabilitarlo, actualiza la vista del DataGridView
                foreach (DataGridViewRow row in dgvVe.Rows)
                {
                    if (row.Cells["ColumnId"].Value != null && Convert.ToInt32(row.Cells["ColumnId"].Value) == idv)
                    {
                        // Oculta la fila inhabilitada
                        row.Visible = false;
                        break;
                    }
                }
            }
        }

        private void RefrescarTabla()
        {
            cargar(dato);
        }

        //filtros

        private void cargar(string dato)
        {
            fac = false;
            dgvVe.Rows.Clear();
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
                    r.IdVenta1 = Convert.ToInt32(reader.GetValue(0));
                    r.Factura = reader.IsDBNull(1) ? 0 : Convert.ToInt32(reader.GetValue(1));
                    r.Fecha1 = Convert.ToDateTime(reader.GetValue(2));
                    r.Total = reader.GetDecimal(3);
                    total = reader.GetDecimal(3);
                    r.Idc1 = Convert.ToInt32(reader.GetValue(4));
                    r.Nombrec = reader.GetString(5);
                    r.Activo = reader.GetBoolean(6);

                    // Recalcular subtotal, IVA y total basado en si tiene factura o no
                    decimal subtotal = obtenerSubtotal(r.Factura, r.Total);
                    decimal iva = r.Factura > 0 ? subtotal * 0.16m : 0;
                    decimal totalConIva = r.Factura > 0 ? subtotal + iva : r.Total;

                    dgvVe.Rows.Add(r.IdVenta1, r.Fecha1.ToString("dd/MM/yyyy"), r.Nombrec, subtotal, facturaEspacio(r.Factura), totalConIva);
                }
                reader.Close();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }

        }

        private decimal obtenerSubtotal(int factura, decimal total)
        {
            if (factura == 0)
            {
                return total; // Sin factura, el total es el subtotal
            }
            else
            {
                return total / 1.16m; // Con factura, el subtotal es el total / 1.16
            }
        }

        private string facturaEspacio(int factura)
        {
            return factura == 0 ? "-" : factura.ToString();
        }

        private void cambioBtn()
        {
            if (cbxVerVe.Text == "Inhabilitadas")
            {
                btnHabilitar.Location = new Point(199, 643);
                btnHabilitar.Visible = true;
                buttonInhabilitarVenta.Visible = false;
            }
            else
            {
                btnHabilitar.Visible = false;
                buttonInhabilitarVenta.Location = new Point(199, 643);
                buttonInhabilitarVenta.Visible = true;
            }
        }

        private string filtros()
        {
            return "SELECT v.ID_venta, v.id_factura, v.fecha, v.total, v.id_cliente, concat(c.nombre,' ',c.apellido) as Cliente, v.ACTIVO" +
                " FROM venta v join cliente c on v.id_cliente = c.id_cliente" +
                " where " + buscarPor() + " LIKE '%' + @dato + '%'" + " and " + verV() + " " + orden();

        }

        private string verV()
        {
            switch (cbxVerVe.Text)
            {
                case "Inhabilitadas": return "v.ACTIVO = 0";
                case "Habilitadas": return "v.ACTIVO = 1";
                case "Con Factura": return "v.ACTIVO = 1 AND V.ID_FACTURA > 0";
                case "Sin Factura": return "v.ACTIVO = 1 AND V.ID_FACTURA IS NULL";
                default: return "v.ACTIVO > 0"; // Valor por defecto (habilitados)
            }

        }

        private string orden()
        {
            switch (cbxOrdenVe.Text)
            {
                case "Ascendente": return "ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return "ORDER BY " + ordenarPor() + " DESC";
                default: return ""; // Si no hay un orden especificado
            }
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarVe.Text)
            {
                case "ID": return "v.ID_VENTA";
                case "FACTURA": return "v.ID_FACTURA";
                case "FECHA": return "v.FECHA";
                case "TOTAL": return "v.TOTAL";
                case "CLIENTE": return "c.Nombre";
            }
            return "";
        }

        private string buscarPor()
        {
            switch (cbxBuscarPorVe.Text)
            {
                case "ID": return "v.ID_VENTA";
                case "FACTURA": return "v.ID_FACTURA";
                case "FECHA": return "v.FECHA";
                case "TOTAL": return "v.TOTAL";
                case "CLIENTE": return "c.Nombre";
                default: return "";
            }
        }

        private string consultaReporte()
        {
            return "SELECT " +
                   "v.ID_venta, " +
                   "v.id_factura, " +
                   "v.fecha, " +
                   "v.total, " +
                   "v.id_cliente, " +
                   "CONCAT(c.nombre, ' ', c.apellido) AS Cliente, " +
                   "v.ACTIVO, " +
                   "c.EMPRESA, " +
                   "c.RFC, " +
                   "c.NUMERO_TELEFONICO, " +
                   "ve.ID_RENGLON, " +
                   "ve.UNIDADES_VENDIDAS, " +
                   "ve.PRECIO_PRODUCTO, " +
                   "ve.IMPORTE, " +
                   "p.NOMBRE AS Producto " +
                   "FROM " +
                   "ventadetalle ve " +
                   "JOIN venta v ON ve.id_venta = v.id_venta " +
                   "JOIN cliente c ON c.id_cliente = v.id_cliente " +
                   "JOIN producto p ON ve.id_producto = p.id_producto " +
                   "WHERE " + buscarPor() + " LIKE '%' + @dato + '%' " +
                   "AND " + verV() + " " +
                   orden();
        }


        private bool ValidarStockParaReactivar(int idv)
        {
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
SELECT p.NOMBRE,
       SUM(vd.UNIDADES_VENDIDAS) AS REQUERIDO,
       ISNULL((SELECT SUM(s.STOCK) FROM STOCK s WHERE s.ID_PRODUCTO = vd.ID_PRODUCTO), 0) AS DISPONIBLE
FROM VENTADETALLE vd
JOIN PRODUCTO p ON p.ID_PRODUCTO = vd.ID_PRODUCTO
WHERE vd.ID_VENTA = @Idv
GROUP BY vd.ID_PRODUCTO, p.NOMBRE";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Idv", idv);
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nombreProd = reader.GetString(0);
                            int requerido = Convert.ToInt32(reader.GetValue(1));
                            int disponible = Convert.ToInt32(reader.GetValue(2));
                            if (disponible < requerido)
                            {
                                MessageBox.Show(
                                    $"No se puede reactivar la venta porque no hay stock suficiente de \"{nombreProd}\" (Disponible: {disponible}, Requerido: {requerido}).",
                                    "Stock insuficiente",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                                return false;
                            }
                        }
                    }
                }
            }
            return true;
        }

        private void Revivir(int idv)
        {
            activo = true;
            idv = iIdv;
            if (!ValidarStockParaReactivar(idv))
                return;

            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE venta SET ACTIVO = @Activo WHERE ID_venta = @Idv";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@Idv", idv);

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            FormVerProducto.ActualizarDgvPr?.Invoke();
        }

        private bool filtroFactura()
        {
            if (iIdv != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string consultaFactura(int id)
        {
            return "select f.ID_FACTURA," +
                "f.FECHA," +
                "f.TOTAL," +
                "CONCAT(c.NOMBRE, ' ', c.APELLIDO) as Cliente," +
                "f.ID_VENTA," +
                "p.NOMBRE as Producto," +
                "fd.UNIDADES_VENDIDAS," +
                "fd.PRECIO_PRODUCTO," +
                "fd.IMPORTE " +
                "from FACTURADETALLE fd join FACTURA f on fd.ID_FACTURA = f.ID_FACTURA " +
                "join CLIENTE c on f.ID_CLIENTE = c.ID_CLIENTE " +
                "join PRODUCTO p on fd.ID_PRODUCTO = p.ID_PRODUCTO " +
                "where f.ID_VENTA = " + id;
        }

        //- - - - - - - - - - EVENTOS
        private void buttonEditarVenta_Click(object sender, EventArgs e)
        {

            if (iIdv != 0 & iIdv != null)
            {
                FormVentaDetalle formVD = new FormVentaDetalle(iIdv);
                formVD.Show();
            }
            else
            {
                MessageBox.Show("Seleccione una venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvVe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvVe.Rows[e.RowIndex].Cells["ColumnId"].Value != null)
            {
                iIdv = Convert.ToInt32(dgvVe.Rows[e.RowIndex].Cells["ColumnId"].Value);
                idfac = Convert.ToString(dgvVe.Rows[e.RowIndex].Cells["ColumnFacturaVenta"].Value);

            }
        }

        private void buttonInhabilitarVenta_Click(object sender, EventArgs e)
        {
            if (iIdv > 0)
            {
                DialogResult Inhabilitar = MessageBox.Show(
                           "¿Desea inhabilitar el registro?",
                           "Advertencia",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Exclamation
                            );

                if (Inhabilitar == DialogResult.Yes)
                {
                    Condenar(iIdv);
                    Matar(iIdv);
                    FormVerProducto.ActualizarDgvPr?.Invoke();
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("Selecciona una venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvVe_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvVe.Rows[e.RowIndex].Cells["ColumnId"].Value == null)
                return;

            iIdv = Convert.ToInt32(dgvVe.Rows[e.RowIndex].Cells["ColumnId"].Value);
            idfac = Convert.ToString(dgvVe.Rows[e.RowIndex].Cells["ColumnFacturaVenta"].Value);

            if (cbxVerVe.Text == "Inhabilitadas")
            {
                DialogResult Habilitar = MessageBox.Show(
           "¿Desea habilitar el registro?",
           "Advertencia",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Exclamation
            );

                if (Habilitar == DialogResult.Yes)
                {
                    Revivir(iIdv);
                    RefrescarTabla();
                }
            }
            else if (iIdv > 0)
            {
                FormVentaDetalle formVD = new FormVentaDetalle(iIdv);
                formVD.Show();
            }
        }


        private void txtBuscarVe_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = txtBuscarVe.Text;
            cargar(dato);
        }

        private void cbxVerVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            cambioBtn();
            dato = txtBuscarVe.Text;
            cargar(dato);
        }

        private void cbxOrdenarVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarVe.Text;
            cargar(dato);
        }

        private void cbxOrdenVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarVe.Text;
            cargar(dato);
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            formReporteVenta formReporteVenta = new formReporteVenta();
            formReporteVenta.dato = dato;
            formReporteVenta.query = consultaReporte();
            formReporteVenta.ShowDialog();
        }

        private void btnFactura_Click(object sender, EventArgs e)
        {
            if (filtroFactura() == true)
            {
                if (cbxVerVe.Text == "Inhabilitadas")
                {
                    MessageBox.Show("Esta venta está inhabilitada.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (idfac == "-")
                {
                    MessageBox.Show("Esta venta no tiene factura.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    formFacturaVenta formFacturaVenta = new formFacturaVenta();
                    formFacturaVenta.query = consultaFactura(iIdv);
                    formFacturaVenta.ShowDialog();
                }


            }
            else
            {
                MessageBox.Show("Selecciona una venta.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormVerVentas_Load(object sender, EventArgs e)
        {
            dgvVe.CurrentCell = null;
        }

        private void btnHabilitar_Click(object sender, EventArgs e)
        {
            if (iIdv > 0)
            {
                Revivir(iIdv);
                cargar(dato);
            }
            else
            {
                MessageBox.Show("Selecciona una venta.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
