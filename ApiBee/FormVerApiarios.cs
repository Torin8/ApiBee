using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Serialization;
using ApiBee.Clases;
using ApiBee.FormReporte;

namespace ApiBee
{
    public partial class FormVerApiarios : Form
    {
        clApiario a = new clApiario();
        public static Action ActualizarTabla; //para el caso crear
        string dato;
        int Idapi;
        int Idapia;
        public FormVerApiarios()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
            ActualizarTabla = () =>
            {
                cargar(dato); // Llama al método cargar con el dato actual
            };
            cbxVerAp.Text = "Habilitados";
            cbxBuscarPorAp.Text = "ID";
            cbxOrdenarAp.Text = "ID";
            cbxOrdenAp.Text = "Ascendente";
        }



        private void cargar(string dato)
        {
            dgvAp.Rows.Clear();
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

                    a.IdApiario1 = Convert.ToInt32(reader.GetValue(0));
                    a.Nombre1 = Convert.ToString(reader.GetValue(2));
                    a.fechaIngreso = Convert.ToDateTime(reader.GetValue(3));
                    a.Ubicacion1 = Convert.ToString(reader.GetValue(4));
                    a.Capacidad1 = Convert.ToInt32(reader.GetValue(5));
                    a.NumColmenas = Convert.ToInt32(reader.GetValue(6));
                    a.ColmenasVivas = Convert.ToInt32(reader.GetValue(7));
                    a.ColmenasMuertas = Convert.ToInt32(reader.GetValue(8));
                    a.EspaciosLibres = a.Capacidad1 - a.NumColmenas;

                    if (reader.GetValue(9) == DBNull.Value) { a.FechaRevi = DateTime.MinValue; }
                    else { a.FechaRevi = Convert.ToDateTime(reader.GetValue(9)); }

                    if (reader.GetValue(10) == DBNull.Value) { a.FechaAli = DateTime.MinValue; }
                    else { a.FechaAli = Convert.ToDateTime(reader.GetValue(10)); }

                    a.Renta1 = Convert.ToBoolean(reader.GetValue(11));
                    dgvAp.Rows.Add(a.IdApiario1, a.Nombre1, a.fechaIngreso.ToString("dd/MM/yyyy"), a.Ubicacion1, a.Capacidad1, a.NumColmenas, a.ColmenasVivas, a.ColmenasMuertas,
                        a.EspaciosLibres, fechaVacio(a.FechaAli), fechaVacio(a.FechaRevi), a.Renta1);
                }
                reader.Close();
            }
            catch (SqlException ex) { Clases.clLog.Error(ex); }
            finally
            {
                con.Close();
            }
        }

        private string fechaVacio(DateTime fecha)
        {
            if (fecha == DateTime.MinValue)
            {
                return "";
            }
            return fecha.ToString("dd/MM/yyyy");
        }

        private string filtros()
        {
            return a.select() + buscarPor() + " like '%' + @dato + '%' and " + verApiarios() + a.grupoApiario() + orden();
        }

        private string orden()
        {
            switch (cbxOrdenAp.Text)
            {
                case "Ascendente": return " ORDER BY " + ordenarPor() + " ASC";
                case "Descendente": return " ORDER BY " + ordenarPor() + " DESC";
            }
            return " ORDER BY " + ordenarPor() + " ASC";
        }

        private string ordenarPor()
        {
            switch (cbxOrdenarAp.Text)
            {
                case "ID": return "a.ID_APIARIO";
                case "Nombre": return "a.NOMBRE";
                case "Fecha de creación": return "a.FECHA_INGRESO";
                case "Capacidad de colmenas": return "a.CAPACIDAD";
                case "Número de colmenas": return "NumeroColmenas";
                case "Ubicación": return "a.UBICACION";
                case "Rentado": return "a.RENTA";
            }
            return "a.ID_APIARIO";
        }

        private string verApiarios()
        {
            switch (cbxVerAp.Text)
            {
                case "Rentados": return "a.ACTIVO = 1 AND a.RENTA = 1";
                case "No rentados": return "a.ACTIVO = 1 AND a.RENTA = 0";
                case "Habilitados": return "a.ACTIVO = 1";
                case "Inhabilitados": return "a.ACTIVO = 0";
                default: return "a.ACTIVO = 1";
            }

        }

        private string buscarPor()
        {
            switch (cbxBuscarPorAp.Text)
            {
                case "Nombre": return "a.NOMBRE";
                case "Capacidad de colmenas": return "a.CAPACIDAD";
                case "Ubicación": return "a.UBICACION";
                case "ID": return "a.ID_APIARIO";
                default: return "a.ID_APIARIO";

            }
        }

        private void inhabilitar(int id)
        {
            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "UPDATE APIARIO SET ACTIVO = 0 WHERE ID_APIARIO = " + id;
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                    MessageBox.Show("Apiario inhabilitado.", "Apiario", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
        }
        private void habilitar(int id)
        {

            SqlConnection con = new SqlConnection(clConexion.conexion.miconexion);
            SqlCommand cmd = new SqlCommand("", con);
            cmd.CommandText = "UPDATE APIARIO SET ACTIVO = 1 WHERE ID_APIARIO = " + id;
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                    MessageBox.Show("Apiario habilitado.", "Apiario", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
        }

        private void cambioBtn()
        {
            if (cbxVerAp.Text == "Inhabilitados")
            {
                btnHabilitar.Location = new Point(199, 6);
                btnHabilitar.Visible = true;
                buttonInhabilitarApiario.Visible = false;
            }
            else
            {
                btnHabilitar.Visible = false;
                buttonInhabilitarApiario.Location = new Point(199, 6);
                buttonInhabilitarApiario.Visible = true;
            }
        }

        private void buttonEditarApiario_Click(object sender, EventArgs e)
        {
            if (Idapi != 0)
            {
                if (cbxVerAp.Text == "Inhabilitados")
                {
                    MessageBox.Show("Este apiario está inhabilitado.", "Apiario", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }

                FormApiarioEditar formApiarioEditar = new FormApiarioEditar(Idapi);
                formApiarioEditar.Show();
            }

            else
            {
                MessageBox.Show("Seleccione un apiario.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void buttonAgregarColmena_Click(object sender, EventArgs e)
        {
            if (Idapi != 0)
            {
                if (cbxVerAp.Text == "Inhabilitados")
                {
                    MessageBox.Show("Este apiario está inhabilitado.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                FormColmena formColmena = new FormColmena();
                formColmena.SeleccionarApiario(Idapi);
                formColmena.Show();
            }
            else
            {
                MessageBox.Show("Seleccione un apiario.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewApiario_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                Idapia = Convert.ToInt32((dgvAp.Rows[e.RowIndex].Cells[0].Value));
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
            if (cbxVerAp.Text != "Inhabilitados" & Idapia != 0 & Idapia != null)
            {
                FormVerColmenas formColmenas = new FormVerColmenas(Idapia);
                formColmenas.Show();
            }
            else if (cbxVerAp.Text == "Inhabilitados")
            {
                DialogResult ina = MessageBox.Show("Este apiario está inhabilitado, ¿Quieres habilitarlo?", "Apiario", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (ina == DialogResult.Yes)
                {
                    habilitar(Idapia);
                }
            }



        }



        private void buttonHistorialFechas_Click(object sender, EventArgs e)
        {
            if (Idapi != 0)
            {
                if (cbxVerAp.Text == "Inhabilitados")
                {
                    MessageBox.Show("Este apiario está inhabilitado.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }
                FormApiarioFecha formApiarioFecha = new FormApiarioFecha(Idapi);
                formApiarioFecha.Show();
            }

            else
            {
                MessageBox.Show("Seleccione un apiario.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void buttonVerRenta_Click(object sender, EventArgs e)
        {
            FormVerRenta formVerRenta = new FormVerRenta();
            formVerRenta.Show();
        }

        private void dgvAp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                Idapi = Convert.ToInt32(dgvAp.Rows[e.RowIndex].Cells["idapiario"].Value);
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
        }

        private void txtBuscarAp_KeyPress(object sender, KeyPressEventArgs e)
        {
            dato = txtBuscarAp.Text;
            cargar(dato);
        }

        private void cbxVerAp_SelectedIndexChanged(object sender, EventArgs e)
        {
            cambioBtn();
            dato = txtBuscarAp.Text;
            cargar(dato);
        }

        private void cbxOrdenarAp_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarAp.Text;
            cargar(dato);
        }

        private void cbxOrdenAp_SelectedIndexChanged(object sender, EventArgs e)
        {
            dato = txtBuscarAp.Text;
            cargar(dato);
        }

        private void buttonInhabilitarApiario_Click(object sender, EventArgs e)
        {
            if (Idapi != 0 & cbxVerAp.Text != "Inhabilitados")
            {
                DialogResult ina = MessageBox.Show("¿Estás seguro de inhabilitar este apiario?", "Apiario", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (ina == DialogResult.Yes)
                {
                    inhabilitar(Idapi);
                    cargar(dato);
                }
            }
            else if (cbxVerAp.Text == "Inhabilitados")
            {
                DialogResult ina = MessageBox.Show("Este apiario ya está inhabilitado, ¿Quieres habilitarlo?", "Apiario", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (ina == DialogResult.Yes)
                {
                    habilitar(Idapi);
                    cargar(dato);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un apiario.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            formReporteApiario formReporteApiario = new formReporteApiario();
            formReporteApiario.dato = dato;
            formReporteApiario.query = filtros();
            formReporteApiario.ShowDialog();
        }

        private void FormVerApiarios_Load(object sender, EventArgs e)
        {
            dgvAp.CurrentCell = null;
        }

        private void btnHabilitar_Click(object sender, EventArgs e)
        {
            habilitar(Idapi);
            cargar(dato);
        }
    }
}
