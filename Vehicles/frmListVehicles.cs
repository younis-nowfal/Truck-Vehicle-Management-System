using System;
using System.Data;
using System.Windows.Forms;
using DVLD_Buisness;
using DVLD.Vehicles;
using DVLD.People;

namespace DVLD.Vehicles
{
    public partial class frmListVehicles : Form
    {
        private DataTable _dtAllVehicles;
        private DataTable _dtVehicles;

        private void _RefreshVehiclesList()
        {
            _dtAllVehicles = clsVehicle.GetAllVehicles();

            _dtVehicles = _dtAllVehicles.DefaultView.ToTable(false,
                "VehicleID", "PlateNumber", "Model", "VehicleTypeName", "Status");

            dgvVehicles.DataSource = _dtVehicles;

            lblRecordsCount.Text = dgvVehicles.Rows.Count.ToString();
        }

        public frmListVehicles()
        {
            InitializeComponent();
        }

        private void frmListVehicles_Load(object sender, EventArgs e)
        {
            _dtAllVehicles = clsVehicle.GetAllVehicles();

            _dtVehicles = _dtAllVehicles.DefaultView.ToTable(false,
                "VehicleID", "PlateNumber", "Model", "VehicleTypeName", "Status");

            dgvVehicles.AutoGenerateColumns = true;
            dgvVehicles.DataSource = _dtVehicles;

            cbFilterBy.SelectedIndex = 0;

            txtFilterValue.Visible = false;

            lblRecordsCount.Text = dgvVehicles.Rows.Count.ToString();

            if (dgvVehicles.Columns.Count > 0)
            {
                dgvVehicles.Columns[0].HeaderText = "Vehicle ID";
                dgvVehicles.Columns[0].Width = 110;

                dgvVehicles.Columns[1].HeaderText = "Plate Number";
                dgvVehicles.Columns[1].Width = 150;

                dgvVehicles.Columns[2].HeaderText = "Model";
                dgvVehicles.Columns[2].Width = 150;

                dgvVehicles.Columns[3].HeaderText = "Vehicle Type";
                dgvVehicles.Columns[3].Width = 150;

                dgvVehicles.Columns[4].HeaderText = "Is Active";
                dgvVehicles.Columns[4].Width = 120;
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "Vehicle ID":
                    FilterColumn = "VehicleID";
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
                _dtVehicles.DefaultView.RowFilter = "";

                lblRecordsCount.Text = dgvVehicles.Rows.Count.ToString();

                return;
            }

            if (FilterColumn == "VehicleID")
            {
                _dtVehicles.DefaultView.RowFilter =
                    string.Format(
                    "Convert(VehicleID, 'System.String') LIKE '{0}%'",
                    txtFilterValue.Text.Trim());
            }
            else
            {
                _dtVehicles.DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'",
                    FilterColumn,
                    txtFilterValue.Text.Trim().Replace("'", "''"));
            }

            lblRecordsCount.Text = dgvVehicles.Rows.Count.ToString();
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
            if (dgvVehicles.CurrentRow == null)
                return;

            int VehicleID = (int)dgvVehicles.CurrentRow.Cells[0].Value;

            Form frm = new frmShowVehicleInfo(VehicleID);

            frm.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.CurrentRow == null)
                return;

            Form frm = new frmAddUpdateVehicle(
                (int)dgvVehicles.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            _RefreshVehiclesList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.CurrentRow == null)
                return;

            if (MessageBox.Show(
                "Are you sure you want to delete Vehicle [" +
                dgvVehicles.CurrentRow.Cells[0].Value + "]",
                "Confirm Delete",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsVehicle.DeleteVehicle(
                    (int)dgvVehicles.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show(
                        "Vehicle Deleted Successfully.",
                        "Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _RefreshVehiclesList();
                }
                else
                {
                    MessageBox.Show(
                        "Vehicle was not deleted because it has data linked to it.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void addNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdateVehicle();

            frm.ShowDialog();

            _RefreshVehiclesList();
        }

        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdateVehicle();

            frm.ShowDialog();

            _RefreshVehiclesList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvVehicles_DoubleClick(object sender, EventArgs e)
        {
            if (dgvVehicles.CurrentRow == null)
                return;

            Form frm = new frmShowVehicleInfo(
                (int)dgvVehicles.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Vehicle ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) &&
                            !char.IsControl(e.KeyChar);
            }
        }
    }
}