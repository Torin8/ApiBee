using ApiBee.Clases;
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
using static ApiBee.Clases.clConexion;

namespace ApiBee
{
    public partial class FormVerColmenas : Form
    {
        string iIdcol = "";
        string idAP;
        public FormVerColmenas(string idapia)
        {
            InitializeComponent();
            CargarDatos(idapia);
            dgvCo.ClearSelection();
            idapia = idAP;
        }





        //- - - - - - - - - MÉTODOS


        private void CargarDatos(string idapia)
        {
            using (SqlConnection connection = new SqlConnection(Clases.clConexion.conexion.miconexion))
            {
                string query = @"
            SELECT COLMENA.ID_COLMENA, COLMENA.FECHA_CREACION, APIARIO.NOMBRE AS NombreApiario,
                   COLMENA.ORIGEN, COLMENA.BASTIDORES, COLMENA.REINA, COLMENA.ALZA, COLMENA.ESTADO
            FROM COLMENA
            INNER JOIN APIARIO ON COLMENA.ID_APIARIO = APIARIO.ID_APIARIO WHERE ID_APIARIO = '" + idapia + "'";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();

                try
                {
                    connection.Open();
                    adapter.Fill(dataTable);

                    // Crear columnas adicionales para mostrar "Sí" o "No"
                    dataTable.Columns.Add("ReinaText", typeof(string));
                    dataTable.Columns.Add("AlzaText", typeof(string));

                    // Mapeo de columnas del DataTable a las columnas del DataGridView
                    ColumnIdColmena.DataPropertyName = "ID_COLMENA";
                    ColumnFechaAgregado.DataPropertyName = "FECHA_CREACION";
                    ColumnLugarApiario.DataPropertyName = "NombreApiario";
                    ColumnOrigen.DataPropertyName = "ORIGEN";
                    ColumnBastidores.DataPropertyName = "BASTIDORES";
                    ColumnReina.DataPropertyName = "ReinaText"; // Usar columna de texto
                    ColumnAlza.DataPropertyName = "AlzaText";   // Usar columna de texto
                    ColumnEstado.DataPropertyName = "ESTADO";

                    // Asigna el DataTable como fuente de datos del DataGridView
                    dgvCo.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos: " + ex.Message);
                }
            }
        }

        //restabasti() el método que hará que al dividir se reste un bastidor de la colmena
        //original


        //- - - - - - - - - EVENTOS

        //Carga
        private void FormVerColmenas_Load(object sender, EventArgs e)
        {
            CargarDatos(idAP);
            dgvCo.ClearSelection();
        }

        //Botón editar
        private void buttonEditarColmena_Click(object sender, EventArgs e)
        {
            FormColmenaEditar formColmenaEditar = new FormColmenaEditar(iIdcol);
            formColmenaEditar.Show();
        }

        //celda de tabla
        private void dgvCo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                iIdcol = (dgvCo.Rows[e.RowIndex].Cells[0].Value).ToString();
            }
            catch
            {

            }
        }

        //Botón dividir
        private void buttonDivision_Click(object sender, EventArgs e)
        {
             //poner el método que hará que a bastidores se le reste uno, pero sólo hasta que el formcolmena se cierre
            
            string División = "División"; 
            FormColmena formColmena = new FormColmena(División);
            formColmena.Show();
        }



        //- - - - - - - - - PENDIENTES

        //al dividir tengo que hacer que la colmena de la que se dividió se le reste un bastidor
        //filtros de búsqueda
        //Inhabilitar
        //si una colmena está eliminada, al editarla debe deshabilitarse el estado y además prohibiri que se divida (???)
        //se ve raro cuando recarga la tabla
        //que sólo se abran las colmenas pertenecientes al apiario seleccionado aaagggggg
        //que al abrir una colmena se carguen todos los datos en el form editar, y no solo unos cuantos
        //debería poder editarse al dar doble click en la tabla??
    }
}
