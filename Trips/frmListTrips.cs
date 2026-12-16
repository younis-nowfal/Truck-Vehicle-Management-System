using DVLD_Buisness;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD.Trips
{
    public partial class frmListTrips : Form
    {
        private DataTable _dtAllTrips;
        private DataTable _dtTrips;

        private void _RefreshTripsList()
        {
            _dtAllTrips = clsTrip.GetAllTrips();

            _dtTrips = _dtAllTrips.DefaultView.ToTable(false,
                "TripID", "PlateNumber", "DriverName", "StartLocation", "Destination", "DepartureDate", "ExpectedArrivalDate", "Status");

            dgvTrips.DataSource = _dtTrips;

            lblRecordsCount.Text = dgvTrips.Rows.Count.ToString();
        }

        public frmListTrips()
        {
            InitializeComponent();
        }

        private void frmListTrips_Load(object sender, EventArgs e)
        {
            _dtAllTrips = clsTrip.GetAllTrips();

            _dtTrips = _dtAllTrips.DefaultView.ToTable(false,
                "TripID", "PlateNumber", "DriverName", "StartLocation", "Destination", "DepartureDate", "ExpectedArrivalDate", "Status");

            dgvTrips.AutoGenerateColumns = true;
            dgvTrips.DataSource = _dtTrips;

            cbFilterBy.SelectedIndex = 0;
            cbStatus.SelectedIndex = 0;

            txtFilterValue.Visible = false;

            lblRecordsCount.Text = dgvTrips.Rows.Count.ToString();

            if (dgvTrips.Columns.Count > 0)
            {
                dgvTrips.Columns[0].HeaderText = "Trip ID";
                dgvTrips.Columns[0].Width = 80;
                dgvTrips.Columns[0].ReadOnly = true;

                dgvTrips.Columns[1].HeaderText = "Plate Number";
                dgvTrips.Columns[1].Width = 120;
                dgvTrips.Columns[1].ReadOnly = true;

                dgvTrips.Columns[2].HeaderText = "Driver Name";
                dgvTrips.Columns[2].Width = 180;
                dgvTrips.Columns[2].ReadOnly = true;

                dgvTrips.Columns[3].HeaderText = "Start Location";
                dgvTrips.Columns[3].Width = 130;
                dgvTrips.Columns[3].ReadOnly = true;

                dgvTrips.Columns[4].HeaderText = "Destination";
                dgvTrips.Columns[4].Width = 130;
                dgvTrips.Columns[4].ReadOnly = true;

                dgvTrips.Columns[5].HeaderText = "Departure Date";
                dgvTrips.Columns[5].Width = 140;
                dgvTrips.Columns[5].ReadOnly = true;

                dgvTrips.Columns[6].HeaderText = "Expected Arrival";
                dgvTrips.Columns[6].Width = 140;
                dgvTrips.Columns[6].ReadOnly = true;

                dgvTrips.Columns[7].HeaderText = "Is Active";
                dgvTrips.Columns[7].Width = 100;
                dgvTrips.Columns[7].ReadOnly = false;
            }
        }

        private void _ApplyFilters()
        {
            string FilterColumn = "";
            string TextFilter = "";
            string StatusFilter = "";

            switch (cbFilterBy.Text)
            {
                case "Trip ID":
                    FilterColumn = "TripID";
                    break;

                case "Plate Number":
                    FilterColumn = "PlateNumber";
                    break;

                case "Driver Name":
                    FilterColumn = "DriverName";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() != "" && FilterColumn != "None")
            {
                if (FilterColumn == "TripID")
                {
                    TextFilter = string.Format(
                        "Convert(TripID, 'System.String') LIKE '{0}%'",
                        txtFilterValue.Text.Trim());
                }
                else
                {
                    TextFilter = string.Format("[{0}] LIKE '{1}%'",
                        FilterColumn,
                        txtFilterValue.Text.Trim().Replace("'", "''"));
                }
            }

            if (cbStatus.Text == "Active")
                StatusFilter = "[Status] = true";
            else if (cbStatus.Text == "Not Active")
                StatusFilter = "[Status] = false";

            string FinalFilter = "";

            if (TextFilter != "" && StatusFilter != "")
                FinalFilter = TextFilter + " AND " + StatusFilter;
            else if (TextFilter != "")
                FinalFilter = TextFilter;
            else
                FinalFilter = StatusFilter;

            _dtTrips.DefaultView.RowFilter = FinalFilter;
            lblRecordsCount.Text = dgvTrips.Rows.Count.ToString();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _ApplyFilters();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

            _ApplyFilters();
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ApplyFilters();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvTrips.CurrentRow == null)
                return;

            int TripID = (int)dgvTrips.CurrentRow.Cells[0].Value;

            Form frm = new frmShowTripDetails(TripID);

            frm.ShowDialog();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvTrips.CurrentRow == null)
                return;

            Form frm = new frmAddUpdateTrip(
                (int)dgvTrips.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            _RefreshTripsList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvTrips.CurrentRow == null)
                return;

            if (MessageBox.Show(
                "Are you sure you want to delete Trip [" +
                dgvTrips.CurrentRow.Cells[0].Value + "]",
                "Confirm Delete",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsTrip.DeleteTrip(
                    (int)dgvTrips.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show(
                        "Trip Deleted Successfully.",
                        "Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _RefreshTripsList();
                }
                else
                {
                    MessageBox.Show(
                        "Trip was not deleted because it has data linked to it.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void addNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdateTrip();

            frm.ShowDialog();

            _RefreshTripsList();
        }

        private void btnAddTrip_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddUpdateTrip();

            frm.ShowDialog();

            _RefreshTripsList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTrips_DoubleClick(object sender, EventArgs e)
        {
            if (dgvTrips.CurrentRow == null)
                return;

            Form frm = new frmShowTripDetails(
                (int)dgvTrips.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Trip ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) &&
                            !char.IsControl(e.KeyChar);
            }
        }

        private void dgvTrips_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvTrips.IsCurrentCellDirty && dgvTrips.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvTrips.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvTrips_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTrips.Columns[e.ColumnIndex].Name != "Status")
                return;

            int TripID = (int)dgvTrips.Rows[e.RowIndex].Cells["TripID"].Value;
            bool IsActive = Convert.ToBoolean(dgvTrips.Rows[e.RowIndex].Cells["Status"].EditedFormattedValue);

            clsTrip Trip = clsTrip.Find(TripID);

            if (Trip == null)
            {
                MessageBox.Show("Trip not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _RefreshTripsList();
                _ApplyFilters();
                return;
            }

            Trip.Status = IsActive;

            if (Trip.Save())
            {
                _RefreshTripsList();
                _ApplyFilters();
            }
            else
            {
                MessageBox.Show("Failed to update trip status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _RefreshTripsList();
                _ApplyFilters();
            }
        }
    }
}
