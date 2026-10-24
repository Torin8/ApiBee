using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApiBee
{
    public partial class formBusqueda : Form
    {
        public formBusqueda()
        {
            InitializeComponent();
            Clases.clPaleta.AplicarTema(this);
        }
        private string mReturnValue;
        internal string ReturnValue
        {
            get
            {
                return mReturnValue;
            }
        }
        internal int mColNumber;
        internal DataSet mDS;
        internal DataSet mDS2;

        private void AjustarColumnasBusqueda()
        {
            dgvBusqueda.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvBusqueda.Columns.Count > 0)
            {
                dgvBusqueda.Columns[dgvBusqueda.Columns.Count - 1].Visible = false;
                foreach (DataGridViewColumn col in dgvBusqueda.Columns)
                {
                    if (!col.Visible) continue;
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    col.FillWeight = col.Index == 0 ? 45F : 100F;
                    col.MinimumWidth = col.Index == 0 ? 38 : 55;
                }
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBuscar.Text))
                {
                    if (mDS2.Tables[0].Columns[cbxBuscarEn.SelectedIndex].DataType == typeof(string))
                    {
                        DataView dv = new DataView(mDS.Tables[0]);
                        switch (cbxFiltro.SelectedIndex)
                        {
                            case 0: // Cualquier parte del campo
                                dv.RowFilter = cbxBuscarEn.Text + " LIKE '%" + Clases.clSql.FiltroTexto(txtBuscar.Text, true) + "%' and activo = 1";
                                break;
                            case 1: // Total del campo
                                dv.RowFilter = cbxBuscarEn.Text + "='" + Clases.clSql.FiltroTexto(txtBuscar.Text, false) + "' and activo = 1";
                                break;
                            case 2: // Inicio del campo
                                dv.RowFilter = cbxBuscarEn.Text + " LIKE '" + Clases.clSql.FiltroTexto(txtBuscar.Text, true) + "%' and activo = 1";
                                break;
                        }
                        dgvBusqueda.DataSource = dv;
                        AjustarColumnasBusqueda();
                    }
                    else if (mDS2.Tables[0].Columns[cbxBuscarEn.SelectedIndex].DataType == typeof(DateTime))
                    {
                        DataView dv = new DataView(mDS.Tables[0]);
                        dv.RowFilter = cbxBuscarEn.Text + "=#" + Clases.clSql.FiltroFecha(txtBuscar.Text) + "# and activo = 1";
                        dgvBusqueda.DataSource = dv;
                        AjustarColumnasBusqueda();
                    }
                    else
                    {
                        DataView dv = new DataView(mDS.Tables[0]);
                        dv.RowFilter = cbxBuscarEn.Text + "=" + Clases.clSql.FiltroNumero(txtBuscar.Text) + " and activo = 1";
                        dgvBusqueda.DataSource = dv;
                        AjustarColumnasBusqueda();
                    }
                }
                else
                {
                    MessageBox.Show("Introduzca el valor a buscar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBusqueda.Rows.Count > 0)
                {
                    if (dgvBusqueda.SelectedCells.Count > 0)
                    {

                        DialogResult = DialogResult.OK;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void formBusqueda_Load(object sender, EventArgs e)
        {
            cbxFiltro.Items.Add("Cualquier parte del Campo");
            cbxFiltro.Items.Add("Total del Campo");
            cbxFiltro.Items.Add("Inicio del Campo");

            try
            {
                DataView dv = new DataView(mDS.Tables[0]);
                dv.RowFilter = "ACTIVO = 1";
                dgvBusqueda.DataSource = dv;
                AjustarColumnasBusqueda();

                cbxBuscarEn.Items.Clear();

                foreach (DataColumn column in mDS2.Tables[0].Columns)
                {
                    cbxBuscarEn.Items.Add(column.ColumnName);
                }

                cbxBuscarEn.SelectedIndex = 0;
                cbxFiltro.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            dgvBusqueda.CurrentCell = null;
        }

        internal class DataGridTableStyle
        {
            public string MappingName { get; internal set; }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DataView dv = new DataView(mDS.Tables[0]);
            dv.RowFilter = "ACTIVO = 1";
            dgvBusqueda.DataSource = dv;
            AjustarColumnasBusqueda();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvBusqueda_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvBusqueda.Rows.Count > 0)
                {
                    if (dgvBusqueda.SelectedCells.Count > 0)
                    {
                        mReturnValue = dgvBusqueda.Rows[e.RowIndex].Cells[0].Value.ToString();
                        DialogResult = DialogResult.OK;
                    }
                }
                
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
        }

        private void dgvBusqueda_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvBusqueda.Rows.Count > 0)
                {
                    if (dgvBusqueda.SelectedCells.Count > 0)
                    {
                        mReturnValue = dgvBusqueda.Rows[e.RowIndex].Cells[0].Value.ToString();

                    }
                }
            }
            catch (Exception exLog) { Clases.clLog.Error(exLog); }
        }
    }
}
