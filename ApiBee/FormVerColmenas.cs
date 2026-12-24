using ApiBee.Clases;
using ApiBee.FormReporte;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ApiBee.Clases.clConexion;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace ApiBee
{
    public partial class FormVerColmenas : Form
    {
        int iIdcol; //toma el id de la colmena
        int iIdcoldead; //id de colmena que ya está muerta
        bool activo = true;
        int Idapia; //id del apiario
        string numbasti;
        string estado;
        string dato = ""; //para fitlro
        public bool division;
        clColmena r = new clColmena();


        public FormVerColmenas(int ApSelec)
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            Idapia = ApSelec;//apiario seleciconado

            //para filtro
            cbxBuscarPorCo.Text = "ID";
            cbxVerCo.Text = "Habilitadas";
            cbxOrdenarCo.Text = "ID";
            cbxOrdenCo.Text = "Ascendente";
            try
            {
                iIdcol = Convert.ToInt32(dgvCo.Rows[0].Cells["ColumnIdColmena"].Value);
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }

            //cargar(dato);
        }


        //- - - - - - - - - MÉTODOS

        private void CargarDatos(string dato)
        {
            dgvCo.Rows.Clear();
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = filtros();
            cmd.Parameters.Add("@dato", System.Data.SqlDbType.NVarChar, 200).Value = dato;
            SqlDataReader reader;

            try
            {
                con.Open();
                //adapter.Fill(dataTable);
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    // Mapeo de columnas del DataReader a las columnas del DataGridView
                    int idColmena = reader.GetInt32(0);            // ID_COLMENA
                    int idApiario = reader.GetInt32(1);            // ID_APIARIO
                    DateTime fechaCreacion = reader.GetDateTime(2);    // FECHA_CREACION
                    bool reina = reader.GetBoolean(3);                 // REINA
                    int bastidores = reader.GetInt32(4);               // BASTIDORES
                    bool alza = reader.GetBoolean(5);                  // ALZA
                    string estado = reader.GetString(6);               // ESTADO
                    string origen = reader.GetString(7);               // ORIGEN
                    string nombreApiario = reader.GetString(8);        // NOMBRE_APIARIO


                    // Añadir los valores al DataGridView
                    dgvCo.Rows.Add(
                        idColmena,
                        idApiario,
                        nombreApiario,
                        fechaCreacion.ToString("dd/MM/yyyy"),
                        origen,
                        bastidores,
                        estado,
                        reina,
                        alza
                    );
                    lbColmenasDe.Text = "Colmenas del Apiario " + nombreApiario;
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

        public void refrescar()
        {
            CargarDatos(dato);
        }

        private void Condenar(int idC)
        {
            activo = false;
            idC = iIdcol;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE COLMENA SET ACTIVO = @Activo WHERE ID_COLMENA = @IdC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@IdC", idC); // Usar el parámetro idCliente

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            FormVerApiarios.ActualizarTabla?.Invoke();
        }

        private void Matar(int idC)
        {
            iIdcol = idC;
            if (activo == false)
            {
                // Después de inhabilitarlo, actualiza la vista del DataGridView
                foreach (DataGridViewRow row in dgvCo.Rows)
                {
                    if (row.Cells["ColumnIdColmena"].Value != null && Convert.ToInt32(row.Cells["ColumnIdColmena"].Value) == idC)
                    {
                        // Oculta la fila inhabilitada
                        row.Visible = false;
                        break;
                    }
                }
            }
        }

        private void Revivir(int idC)
        {
            activo = true;
            idC = iIdcol;
            // Cadena de conexión a la base de datos
            string connectionString = Clases.clConexion.conexion.miconexion;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Comando SQL para actualizar el campo ACTIVO
                string query = "UPDATE COLMENA SET ACTIVO = @Activo WHERE ID_COLMENA = @IdColmena";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parámetros de la consulta
                    command.Parameters.AddWithValue("@Activo", activo);
                    command.Parameters.AddWithValue("@IdColmena", idC);

                    // Abre la conexión, ejecuta la consulta y cierra
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            FormVerApiarios.ActualizarTabla?.Invoke();
        }

        private void cambioBtn()
        {
            if (cbxVerCo.Text == "Inhabilitadas")
            {
                btnHabilitar.Location = new Point(152, 643);
                btnHabilitar.Visible = true;
                buttonInhabilitarColmena.Visible = false;
            }
            else
            {
                btnHabilitar.Visible = false;
                buttonInhabilitarColmena.Location = new Point(152, 643);
                buttonInhabilitarColmena.Visible = true;
            }
        }

        //filtros

        public string filtros()
        {

            return "SELECT C.ID_COLMENA,C.ID_APIARIO, C.FECHA_CREACION, C.REINA, " +
            "C.BASTIDORES, C.ALZA, C.ESTADO, C.ORIGEN, " +
            "A.NOMBRE AS NOMBRE_APIARIO, C.ACTIVO FROM COLMENA C JOIN APIARIO " +
            "A ON C.ID_APIARIO = A.ID_APIARIO where A.ID_APIARIO = " + Idapia + " and " + buscarPor() + " LIKE '%' + @dato + '%'" + " and " + verProductos() + " " + orden();
        }

        private string verProductos()
        {
            switch (cbxVerCo.Text)
            {
                case "Inhabilitadas": return "C.ACTIVO = 0";
                case "Habilitadas": return "C.ACTIVO = 1";
                case "Con Reina": return "C.REINA = 1 AND C.ACTIVO = 1";
                case "Sin Reina": return "C.REINA = 0 AND C.ACTIVO = 1";
                case "Con Alza": return "C.ALZA = 1 aND C.ACTIVO = 1";
                case "Sin Alza": return "C.ALZA = 0 AND C.ACTIVO = 1";
                default: return "C.ACTIVO = 1"; // Valor por defecto (habilitados)
            }

        }

        private string orden()
        {
            switch (cbxOrdenCo.Text)
            {
                case "Ascendente": return "ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return "ORDER BY " + ordenarPor() + " DESC";
                default: return ""; // Si no hay un orden especificado
            }
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarCo.Text)
            {
                case "Alza": return "C.ALZA";
                case "Bastidores": return "C.BASTIDORES";
                case "Estado": return "C.ESTADO";
                case "Fecha de Creación": return "C.FECHA_CREACION";
                case "ID": return "ID_COLMENA";
                case "Origen": return "C.ORIGEN";
                case "Reina": return "C.REINA";
            }
            return "";
        }

        private string buscarPor()
        {
            switch (cbxBuscarPorCo.Text)
            {
                case "Bastidores": return "C.BASTIDORES";
                case "Estado": return "C.ESTADO";
                case "ID": return "C.ID_COLMENA";
                case "Origen": return "C.ORIGEN";
                default: return "";
            }
        }

        //- - - - - - - - - EVENTOS

        private void FormVerColmenas_Load(object sender, EventArgs e)
        {

        }

        private void buttonEditarColmena_Click(object sender, EventArgs e)
        {
            if (cbxVerCo.Text == "Habilitadas")
            {
                if (iIdcol > 0)
                {
                    dgvCo.ClearSelection();
                    if (estado == "Eliminada")
                    {
                        FormColmenaEditar formColmenaEditar = new FormColmenaEditar(iIdcoldead);
                        formColmenaEditar.RegistroEditado += refrescar;
                        formColmenaEditar.Show();
                    }
                    else
                    {
                        FormColmenaEditar formColmenaEditar = new FormColmenaEditar(iIdcol);
                        //formColmenaEditar.RegistroEditado += CargarDatos; //para el caso editar
                        formColmenaEditar.RegistroEditado += refrescar;
                        formColmenaEditar.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione una colmena.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            { MessageBox.Show("Imposible editar: colmena inhabilitada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop); }
        }

        private void dgvCo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCo.Rows[e.RowIndex].Cells["ColumnIdColmena"].Value != null)
            {
                iIdcol = Convert.ToInt32(dgvCo.Rows[e.RowIndex].Cells["ColumnIdColmena"].Value);
                iIdcoldead = Convert.ToInt32(dgvCo.Rows[e.RowIndex].Cells["ColumnIdColmena"].Value);
                numbasti = dgvCo.Rows[e.RowIndex].Cells["ColumnBastidores"].Value.ToString();
                estado = dgvCo.Rows[e.RowIndex].Cells["ColumnEstado"].Value.ToString();
            }
        }

        private void buttonDivision_Click(object sender, EventArgs e)
        {

            int coldivi = iIdcol; //TOMA EL ID de la colmena dividida
            string Division = "División";
            if (Convert.ToInt32(numbasti) < 2)
            {
                MessageBox.Show("Cantidad de bastidores insuficientes para dividir.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (estado == "Eliminada")
            {
                MessageBox.Show("Imposible dividir una colmena muerta o eliminada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                division = true;
                FormColmena formColmena = new FormColmena(coldivi);
                formColmena.SeleccionarApiario(Idapia);
                formColmena.Show();
            }


        } //Botón dividir

        private void buttonAgregarColmena_Click(object sender, EventArgs e)
        {
            FormColmena formColmena = new FormColmena();
            formColmena.SeleccionarApiario(Idapia);
            formColmena.Show();
        }

        private void buttonInhabilitarColmena_Click(object sender, EventArgs e)
        {
            if (activo == true)
            {
                DialogResult Inhabilitar = MessageBox.Show(
           "¿Desea inhabilitar el registro?",
           "Advertencia",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Exclamation
            );

                if (Inhabilitar == DialogResult.Yes)
                {
                    Condenar(iIdcol);
                    Matar(iIdcol);
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("Este registro ya está inhabilitado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            iIdcol = Convert.ToInt32(dgvCo.Rows[e.RowIndex].Cells["ColumnIdColmena"].Value);

            if (cbxVerCo.Text == "Inhabilitadas")
            {
                DialogResult Habilitar = MessageBox.Show(
           "¿Desea habilitar el registro?",
           "Advertencia",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Exclamation
            );

                if (Habilitar == DialogResult.Yes)
                {
                    Revivir(iIdcol);
                    refrescar();
                }
                else
                {

                }
            }
            else { }
        }


        //filtros
        private void txtBuscarCo_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = txtBuscarCo.Text;
            //cargar(dato);
            CargarDatos(dato);
            iIdcol = 0;
            dgvCo.ClearSelection();
            dgvCo.CurrentCell = null;
        }

        private void cbxVerCo_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarCo.Text;
            cambioBtn();
            //cargar(dato);
            CargarDatos(dato);
            iIdcol = 0;
            dgvCo.ClearSelection();
            dgvCo.CurrentCell = null;
        }

        private void cbxOrdenarCo_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarCo.Text;
            //cargar(dato);
            CargarDatos(dato);
            iIdcol = 0;
            dgvCo.ClearSelection();
            dgvCo.CurrentCell = null;
        }

        private void cbxOrdenCo_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarCo.Text;
            //cargar(dato);
            CargarDatos(dato);
            iIdcol = 0;
            dgvCo.ClearSelection();
            dgvCo.CurrentCell = null;
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            formReporteColmena formReporteColmena = new formReporteColmena();
            formReporteColmena.dato = dato;
            formReporteColmena.query = filtros();
            formReporteColmena.ShowDialog();
        }

        private void btnHabilitar_Click(object sender, EventArgs e)
        {
            Revivir(iIdcol);
            CargarDatos(dato);

        }






        //- - - - - - - - - PENDIENTES

        //NOdejareditarinhabilitado
        //No refresca la fakin tabla de los co cuando se crea una nueva colmena, aunque no es necesario


    }
}
