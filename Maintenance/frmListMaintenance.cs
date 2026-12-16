using System;
using System.Data;
using System.Windows.Forms;
using DVLD_Buisness;

namespace DVLD.Maintenance
{
    public partial class frmListMaintenance : Form
    {
        private DataTable _dtAllMaintenances;
        private DataTable _dtMaintenances;

        private void _RefreshMaintenancesList()
        {
            _dtAllMaintenances = clsMaintenance.GetAllMaintenances();

            _dtMaintenances = _dtAllMaintenances.DefaultView.ToTable(false,
                "MaintenanceID", "PlateNumber", "MaintenanceDate", "Description", "Cost", "Status");

            dgvMaintenances.DataSource = _dtMaintenances;

            lblRecordsCount.Text = dgvMaintenances.Rows.Count.ToString();
        }

        public frmListMaintenance()
        {
            InitializeComponent();
        }

        private void frmListMaintenance_Load(object sender, EventArgs e)
        {
            _dtAllMaintenances = clsMaintenance.GetAllMaintenances();

            _dtMaintenances = _dtAllMaintenances.DefaultView.ToTable(false,
                "MaintenanceID", "PlateNumber", "MaintenanceDate", "Description", "Cost", "Status");

            dgvMaintenances.AutoGenerateColumns = true;
            dgvMaintenances.DataSource = _dtMaintenances;

            cbFilterBy.SelectedIndex = 0;

            txtFilterValue.Visible = false;

            lblRecordsCount.Text = dgvMaintenances.Rows.Count.ToString();

            if (dgvMaintenances.Columns.Count > 0)
            {
                dgvMaintenances.Columns[0].HeaderText = "Maintenance ID";
                dgvMaintenances.Columns[0].Width = 110;

                dgvMaintenances.Columns[1].HeaderText = "Plate Number";
                dgvMaintenances.Columns[1].Width = 120;

                dgvMaintenances.Columns[2].HeaderText = "Maintenance Date";
                dgvMaintenances.Columns[2].Width = 140;

                dgvMaintenances.Columns[3].HeaderText = "Description";
                dgvMaintenances.Columns[3].Width = 250;

                dgvMaintenances.Columns[4].HeaderText = "Cost";
                dgvMaintenances.Columns[4].Width = 100;

                dgvMaintenances.Columns[5].HeaderText = "Status";
                dgvMaintenances.Columns[5].Width = 100;
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "Maintenance ID":
                    FilterColumn = "MaintenanceID";
                    break;

                case "Plate Number":
                    FilterColumn = "PlateNumber";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtMaintenances.DefaultView.RowFilter = "";

                lblRecordsCount.Text = dgvMaintenances.Rows.Count.ToString();

                return;
            }

            if (FilterColumn == "MaintenanceID")
            {
                _dtMaintenances.DefaultView.RowFilter =
                    string.Format(
                    "Convert(MaintenanceID, 'System.String') LIKE '{0}%'",
                    txtFilterValue.Text.Trim());
            }
            else
            {
                _dtMaintenances.DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'",
                    FilterColumn,
                    txtFilterValue.Text.Trim().Replace("'", "''"));
            }

            lblRecordsCount.Text = dgvMaintenances.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvMaintenances.CurrentRow == null)
                return;

            int MaintenanceID = (int)dgvMaintenances.CurrentRow.Cells[0].Value;

            Form frm = new frmShowMaintenanceInfo(MaintenanceID);

            frm.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvMaintenances.CurrentRow == null)
                return;

            Form frm = new frmAddUpdateMaintenance(
                (int)dgvMaintenances.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            _RefreshMaintenancesList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvMaintenances.CurrentRow == null)
                return;

            if (MessageBox.Show(
                "Are you sure you want to delete Maintenance [" +
                dgvMaintenances.CurrentRow.Cells[0].Value + "]",
                "Confirm Delete",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsMaintenance.DeleteMaintenance(
                    (int)dgvMaintenances.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show(
                        "Maintenance Deleted Successfully.",
                        "Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _RefreshMaintenancesList();
                }
                else
                {
                    MessageBox.Show(
                        "Maintenance was not deleted because it has data linked to it.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void addNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdateMaintenance();

            frm.ShowDialog();

            _RefreshMaintenancesList();
        }

        private void btnAddMaintenance_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdateMaintenance();

            frm.ShowDialog();

            _RefreshMaintenancesList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvMaintenances_DoubleClick(object sender, EventArgs e)
        {
            if (dgvMaintenances.CurrentRow == null)
                return;

            Form frm = new frmShowMaintenanceInfo(
                (int)dgvMaintenances.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Maintenance ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) &&
                            !char.IsControl(e.KeyChar);
            }
        }
    }
}
