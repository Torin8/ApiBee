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

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBuscar.Text))
                {
                    if (mDS.Tables[0].Columns[cbxBuscarEn.SelectedIndex].DataType.ToString() == "System.String")
                    {
                        DataView dv = new DataView(mDS.Tables[0]);
                        switch (cbxFiltro.SelectedIndex)
                        {
                            case 0: // Cualquier parte del campo
                                dv.RowFilter = cbxBuscarEn.Text + " LIKE '%" + txtBuscar.Text + "%'";
                                break;
                            case 1: // Total del campo
                                dv.RowFilter = cbxBuscarEn.Text + "='" + txtBuscar.Text + "'";
                                break;
                            case 2: // Inicio del campo
                                dv.RowFilter = cbxBuscarEn.Text + " LIKE '" + txtBuscar.Text + "%'";
                                break;
                        }
                        dgvBusqueda.DataSource = dv;
                    }
                    else if (mDS.Tables[0].Columns[cbxBuscarEn.SelectedIndex].DataType == typeof(DateTime))
                    {
                        DataView dv = new DataView(mDS.Tables[0]);
                        dv.RowFilter = cbxBuscarEn.Text + "=#" + txtBuscar.Text + "#";
                        dgvBusqueda.DataSource = dv;
                    }
                    else
                    {
                        DataView dv = new DataView(mDS.Tables[0]);
                        dv.RowFilter = cbxBuscarEn.Text + "=" + txtBuscar.Text;
                        dgvBusqueda.DataSource = dv;
                    }
                }
                else
                {
                    MessageBox.Show("Introduzca el valor a buscar");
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
                    if (dgvBusqueda.SelectedRows.Count > 0)
                    {
                        var selectedRow = dgvBusqueda.SelectedRows[0];
                        mReturnValue = selectedRow.Cells[0].Value.ToString();
                        DialogResult = DialogResult.OK;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dgvBusqueda_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (dgvBusqueda.Rows.Count > 0)
                {
                    if (dgvBusqueda.SelectedRows.Count > 0)
                    {
                        var selectedRow = dgvBusqueda.SelectedRows[0];
                        mReturnValue = selectedRow.Cells[0].Value.ToString();
                        DialogResult = DialogResult.OK;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void formBusqueda_Load(object sender, EventArgs e)
        {
            cbxFiltro.Items.Add("Cualquier parte del Campo");
            cbxFiltro.Items.Add("Total del Campo");
            cbxFiltro.Items.Add("Inicio del Campo");

            try
            {
                dgvBusqueda.DataSource = mDS.Tables["Table"].DefaultView;
                dgvBusqueda.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                dgvBusqueda.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                foreach (DataColumn column in mDS.Tables[0].Columns)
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
        }

        internal class DataGridTableStyle
        {
            public string MappingName { get; internal set; }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvBusqueda.DataSource = mDS.Tables["Table"].DefaultView;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
