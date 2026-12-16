using DVLD_Buisness;
using System;
using System.Windows.Forms;

namespace DVLD.Trips.Controls
{
    public partial class ctrlTripCard : UserControl
    {
        private clsTrip _Trip;

        private int _TripID = -1;

        public int TripID
        {
            get { return _TripID; }
        }

        public clsTrip SelectedTripInfo
        {
            get { return _Trip; }
        }

        public ctrlTripCard()
        {
            InitializeComponent();

            llEditTripInfo.Enabled = false;
        }

        public void LoadTripInfo(int TripID)
        {
            _Trip = clsTrip.Find(TripID);

            if (_Trip == null)
            {
                ResetTripInfo();

                MessageBox.Show("No Trip with TripID = " + TripID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _FillTripInfo();
        }

        private void _FillTripInfo()
        {
            _TripID = _Trip.TripID;

            lblTripID.Text = _Trip.TripID.ToString();
            lblPlateNumber.Text = _Trip.VehicleInfo != null ? _Trip.VehicleInfo.PlateNumber : "[????]";
            lblDriverName.Text = _Trip.DriverInfo != null ? _Trip.DriverInfo.FullName : "[????]";
            lblStartLocation.Text = _Trip.StartLocation;
            lblDestination.Text = _Trip.Destination;
            lblDepartureDate.Text = _Trip.DepartureDate.ToString("dd/MM/yyyy HH:mm");
            lblExpectedArrivalDate.Text = _Trip.ExpectedArrivalDate.ToString("dd/MM/yyyy HH:mm");
            lblStatus.Text = _Trip.Status ? "Completed" : "Not Completed";
            lblNotes.Text = _Trip.Notes;

            llEditTripInfo.Enabled = true;
        }

        public void ResetTripInfo()
        {
            _Trip = null;
            _TripID = -1;

            lblTripID.Text = "[????]";
            lblPlateNumber.Text = "[????]";
            lblDriverName.Text = "[????]";
            lblStartLocation.Text = "[????]";
            lblDestination.Text = "[????]";
            lblDepartureDate.Text = "[????]";
            lblExpectedArrivalDate.Text = "[????]";
            lblStatus.Text = "[????]";
            lblNotes.Text = "[????]";

            llEditTripInfo.Enabled = false;
        }

        private void llEditTripInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_TripID == -1)
                return;

            frmAddUpdateTrip frm = new frmAddUpdateTrip(_TripID);

            frm.ShowDialog();

            LoadTripInfo(_TripID);
        }
    }
}
