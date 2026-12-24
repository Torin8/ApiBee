using ApiBee.Clases;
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
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace ApiBee
{
    public partial class FormVerProducto : Form
    {
        int iIdp = 0;
        bool activo = true;
        public static Action ActualizarDgvPr;
        string dato; //para fitlro

        clProducto r = new clProducto();
        public FormVerProducto()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            clProducto.AsegurarHistorialVentasStock();
            ActualizarDgvPr = RefrescarTabla;
            dgvPr.ClearSelection();
            iIdp = iIdp;

            //para filtro
            cbxBuscarPorPr.Text = "Nombre";
            cbxVerPr.Text = "Habilitados";
            cbxOrdenarPorPr.Text = "Nombre";
            cbxOrdenPr.Text = "Ascendente";
            cargar(dato);
        }


        //- - - - - - - - - MÉTODOS

        private void CargarPro()
        {

            dgvPr.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "SELECT ID_PRODUCTO, NOMBRE, FORMATOP, UNIDADP, CANTIDAD,  PRECIO_UNITARIO, ACTIVO FROM PRODUCTO WHERE ACTIVO = 1";
            SqlDataReader reader;

            try
            {
                con.Open();
                //adapter.Fill(dataTable);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    // Mapeo de columnas del DataReader a las columnas del DataGridView
                    int idProducto = Convert.ToInt32(reader.GetValue(0));                     // ID_PRODUCTO (varchar)
                    string nombre = reader.GetString(1);                       // NOMBRE (varchar)
                    string formatoP = reader.GetString(2);                     // FORMATOP (varchar)
                    string unidadP = reader.GetString(3);                      // UNIDADP (varchar)
                    decimal cantidad = Convert.ToDecimal(reader.GetValue(4));  // CANTIDAD (numeric)
                    decimal precioUnitario = Convert.ToDecimal(reader.GetValue(5));  // PRECIO_UNITARIO (numeric)

                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvPr.Rows.Add(
                idProducto,
                nombre,
                formatoP,
                unidadP,
                cantidad,
                precioUnitario

            );
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        private void RefrescarTabla()
        {
            cargar(dato);
        }

        private void Condenar(int idP) //cambia el estado del cliente
        {
            activo = false;
            idP = iIdp;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE PRODUCTO SET ACTIVO = @Activo WHERE ID_PRODUCTO = @IdPR";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@IdPR", idP);

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        private void Matar(int idP)
        {
            iIdp = idP;
            if (activo == false)
            {
                // Después de inhabilitarlo, actualiza la vista del DataGridView
                foreach (DataGridViewRow row in dgvPr.Rows)
                {
                    if (row.Cells["idpr"].Value != null && Convert.ToInt32(row.Cells["idpr"].Value) == idP)
                    {

                        // Oculta la fila inhabilitada
                        row.Visible = false;
                        break;
                    }
                }
            }
        }

        private void Revivir(int idP)
        {
            activo = true;
            idP = iIdp;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE PRODUCTO SET ACTIVO = @Activo WHERE ID_PRODUCTO = @IdP";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@IdP", idP); // Usar el parámetro idCliente

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        //filtros

        private void cargar(string dato)
        {

            dgvPr.Rows.Clear();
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
                    r.IdProduto = Convert.ToInt32(reader.GetValue(0));                   // ID_PRODUCTO (varchar)
                    r.Nombre1 = reader.GetString(1);                       // NOMBRE (varchar)
                    r.Cantidad1 = Convert.ToDecimal(reader.GetValue(2));  // CANTIDAD (numeric) que es CONTENIDO
                    r.PrecioUnitario1 = Convert.ToDecimal(reader.GetValue(3));  // PRECIO_UNITARIO (numeric)
                    r.UnidadP1 = reader.GetString(4);                      // UNIDADP (varchar)
                    r.FormatoP1 = reader.GetString(5);                     // FORMATOP (varchar)
                    r.stock = !reader.IsDBNull(6) ? reader.GetInt32(6) : 0;

                    dgvPr.Rows.Add(r.IdProduto, r.Nombre1, r.FormatoP1, r.Cantidad1, r.UnidadP1, r.PrecioUnitario1, r.stock.ToString());
                }
                reader.Close();
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
            finally
            {
                con.Close();
            }

        }

        private void cambioBtn()
        {
            if (cbxVerPr.Text == "Inhabilitados")
            {
                btnHabilitar.Location = new Point(199, 6);
                btnHabilitar.Visible = true;
                buttonInhabilitarProducto.Visible = false;
            }
            else
            {
                btnHabilitar.Visible = false;
                buttonInhabilitarProducto.Location = new Point(199, 6);
                buttonInhabilitarProducto.Visible = true;
            }
        }

        private string filtros()
        {
            return r.selectProducto() + buscarPor() + " LIKE '%' + @dato + '%'" + " and " + verProductos() + " "
                + orden();

        }

        private string verProductos()
        {
            switch (cbxVerPr.Text)
            {
                case "Inhabilitados": return "ACTIVO = 0";
                case "Habilitados": return "ACTIVO > 0";
                default: return "ACTIVO > 0"; // Valor por defecto (habilitados)
            }

        }

        private string orden()
        {
            switch (cbxOrdenPr.Text)
            {
                case "Ascendente": return "ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return "ORDER BY " + ordenarPor() + " DESC";
                default: return ""; // Si no hay un orden especificado
            }
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarPorPr.Text)
            {
                case "Nombre": return "NOMBRE";
                case "Contenido": return "CANTIDAD";
                case "Precio Unitario": return "PRECIO_UNITARIO";
                case "Unidad": return "UNIDADP";
                case "Formato": return "FORMATOP";
                case "Stock": return "STOCK";
            }
            return "";
        }

        private string buscarPor()
        {
            switch (cbxBuscarPorPr.Text)
            {
                case "Nombre": return "NOMBRE";
                case "Cantidad": return "CANTIDAD";
                case "Precio Unitario": return "PRECIO_UNITARIO";
                case "Unidad": return "UNIDADP";
                case "Formato": return "FORMATOP";
                default: return "";
            }
        }





        //- - - - - - - - - EVENTOS
        private void FormVerProducto_Load(object sender, EventArgs e)
        {

            dgvPr.ClearSelection();
        }

        private void buttonStockProducto_Click(object sender, EventArgs e)
        {
            if (iIdp > 0)
            {
                FormProductoStock formProductoStock = new FormProductoStock(iIdp);
                formProductoStock.Show();
            }
            else
            {
                MessageBox.Show("Selecciona un producto.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvPr_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPr.Rows[e.RowIndex].Cells["idpr"].Value != null)
            {
                iIdp = Convert.ToInt32(dgvPr.Rows[e.RowIndex].Cells["idpr"].Value);
            }
        }

        private void buttonInhabilitarProducto_Click(object sender, EventArgs e)
        {
            if (iIdp > 0)
            {
                DialogResult Inhabilitar = MessageBox.Show(
           "¿Desea inhabilitar el registro?",
           "Advertencia",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Exclamation
             );

                if (Inhabilitar == DialogResult.Yes)
                {
                    Condenar(iIdp);
                    Matar(iIdp);
                    cargar(dato);
                }
                else
                {
                    
                }
            }
            else
            {
                MessageBox.Show("Selecciona un producto.", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void dgvPr_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPr.Rows[e.RowIndex].Cells["idpr"].Value == null)
                return;

            iIdp = Convert.ToInt32(dgvPr.Rows[e.RowIndex].Cells["idpr"].Value);

            if (cbxVerPr.Text == "Inhabilitados")
            {
                DialogResult Habilitar = MessageBox.Show(
           "¿Desea habilitar el registro?",
           "Advertencia",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Exclamation
            );

                if (Habilitar == DialogResult.Yes)
                {
                    Revivir(iIdp);
                    RefrescarTabla();
                }
            }
            else if (iIdp > 0)
            {
                FormProductoStock formProductoStock = new FormProductoStock(iIdp);
                formProductoStock.Show();
            }
        }

        //filtro

        private void txtBuscarPr_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = txtBuscarPr.Text;
            cargar(dato);
        }

        private void cbxVerPr_SelectedIndexChanged(object sender, EventArgs e)
        {
            cambioBtn();
            dato = txtBuscarPr.Text;
            cargar(dato);
        }

        private void cbxOrdenarPorPr_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarPr.Text;
            cargar(dato);
        }

        private void cbxOrdenPr_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarPr.Text;
            cargar(dato);
        }

        private void btnHabilitar_Click(object sender, EventArgs e)
        {
            if(iIdp > 0)
            {
                Revivir(iIdp);
                cargar(dato);
            }
            else
            {
                MessageBox.Show("Selecciona un producto.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
                
        }







        //- - - - - - - - - PENDIENTES

        //stock


    }
}
