using System;
using System.ComponentModel;
using System.Windows.Forms;
using DVLD_Buisness;

namespace DVLD.Trips
{
    public partial class frmAddUpdateTrip : Form
    {
        public delegate void DataBackEventHandler(object sender, int TripID);

        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode;
        private int _TripID = -1;
        clsTrip _Trip;

        public frmAddUpdateTrip()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateTrip(int TripID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _TripID = TripID;
        }

        private void _ResetDefualtValues()
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Trip";
                _Trip = new clsTrip();
                ctrlVehicleCardWithFilter1.FilterEnabled = true;
                ctrlPersonCardWithFilter1.FilterEnabled = true;
            }
            else
            {
                lblTitle.Text = "Update Trip";
                ctrlVehicleCardWithFilter1.FilterEnabled = false;
                ctrlPersonCardWithFilter1.FilterEnabled = false;
            }

            lblTripID.Text = "N/A";

            txtStartLocation.Text = "";
            txtDestination.Text = "";
            txtNotes.Text = "";
            chkIsCompleted.Checked = false;

            dtpDepartureDate.Value = DateTime.Now;
            dtpExpectedArrivalDate.Value = DateTime.Now.AddHours(1);
        }

        private void _LoadData()
        {
            _Trip = clsTrip.Find(_TripID);

            if (_Trip == null)
            {
                MessageBox.Show("No Trip with ID = " + _TripID,
                    "Trip Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);

                this.Close();
                return;
            }

            lblTripID.Text = _Trip.TripID.ToString();

            ctrlVehicleCardWithFilter1.FilterEnabled = false;
            ctrlVehicleCardWithFilter1.LoadVehicleInfo(_Trip.VehicleID);

            ctrlPersonCardWithFilter1.FilterEnabled = false;
            ctrlPersonCardWithFilter1.LoadPersonInfo(_Trip.DriverID);

            txtStartLocation.Text = _Trip.StartLocation;
            txtDestination.Text = _Trip.Destination;
            dtpDepartureDate.Value = _Trip.DepartureDate;
            dtpExpectedArrivalDate.Value = _Trip.ExpectedArrivalDate;
            chkIsCompleted.Checked = _Trip.Status;
            txtNotes.Text = _Trip.Notes;
        }

        private void frmAddUpdateTrip_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (ctrlVehicleCardWithFilter1.VehicleID == -1)
            {
                MessageBox.Show("Please select a Vehicle.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (ctrlPersonCardWithFilter1.PersonID == -1)
            {
                MessageBox.Show("Please select a Driver.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (dtpExpectedArrivalDate.Value <= dtpDepartureDate.Value)
            {
                MessageBox.Show("Expected arrival date must be after departure date.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            _Trip.VehicleID = ctrlVehicleCardWithFilter1.VehicleID;
            _Trip.DriverID = ctrlPersonCardWithFilter1.PersonID;
            _Trip.StartLocation = txtStartLocation.Text.Trim();
            _Trip.Destination = txtDestination.Text.Trim();
            _Trip.DepartureDate = dtpDepartureDate.Value;
            _Trip.ExpectedArrivalDate = dtpExpectedArrivalDate.Value;
            _Trip.Status = chkIsCompleted.Checked;
            _Trip.Notes = txtNotes.Text.Trim();

            if (_Trip.Save())
            {
                lblTripID.Text = _Trip.TripID.ToString();

                _Mode = enMode.Update;

                lblTitle.Text = "Update Trip";
                ctrlVehicleCardWithFilter1.FilterEnabled = false;
                ctrlPersonCardWithFilter1.FilterEnabled = false;

                MessageBox.Show("Data Saved Successfully.",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DataBack?.Invoke(this, _Trip.TripID);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtStartLocation_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtStartLocation.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtStartLocation, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtStartLocation, null);
            }
        }

        private void txtDestination_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtDestination.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDestination, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtDestination, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNextToPeople_Click(object sender, EventArgs e)
        {
            tcTripInfo.SelectedTab = tpPeople;
        }

        private void btnNextToTripInfo_Click(object sender, EventArgs e)
        {
            tcTripInfo.SelectedTab = tpTripInfo;
        }
    }
}
