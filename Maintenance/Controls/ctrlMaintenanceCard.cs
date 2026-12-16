using DVLD_Buisness;
using System;
using System.Windows.Forms;

namespace DVLD.Maintenance.Controls
{
    public partial class ctrlMaintenanceCard : UserControl
    {
        private clsMaintenance _Maintenance;

        private int _MaintenanceID = -1;

        public int MaintenanceID
        {
            get { return _MaintenanceID; }
        }

        public clsMaintenance SelectedMaintenanceInfo
        {
            get { return _Maintenance; }
        }

        public ctrlMaintenanceCard()
        {
            InitializeComponent();

            llEditMaintenanceInfo.Enabled = false;
        }

        public void LoadMaintenanceInfo(int MaintenanceID)
        {
            _Maintenance = clsMaintenance.Find(MaintenanceID);

            if (_Maintenance == null)
            {
                ResetMaintenanceInfo();

                MessageBox.Show("No Maintenance with MaintenanceID = " + MaintenanceID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _FillMaintenanceInfo();
        }

        private void _FillMaintenanceInfo()
        {
            _MaintenanceID = _Maintenance.MaintenanceID;

            lblMaintenanceID.Text = _Maintenance.MaintenanceID.ToString();
            lblVehicleID.Text = _Maintenance.VehicleID.ToString();
            lblPlateNumber.Text = _Maintenance.VehicleInfo != null ? _Maintenance.VehicleInfo.PlateNumber : "[????]";
            lblMaintenanceDate.Text = _Maintenance.MaintenanceDate.ToShortDateString();
            lblDescription.Text = _Maintenance.Description;
            lblCost.Text = _Maintenance.Cost.ToString();
            lblStatus.Text = _Maintenance.Status;

            llEditMaintenanceInfo.Enabled = true;
        }

        public void ResetMaintenanceInfo()
        {
            _Maintenance = null;
            _MaintenanceID = -1;

            lblMaintenanceID.Text = "[????]";
            lblVehicleID.Text = "[????]";
            lblPlateNumber.Text = "[????]";
            lblMaintenanceDate.Text = "[????]";
            lblDescription.Text = "[????]";
            lblCost.Text = "[????]";
            lblStatus.Text = "[????]";

            llEditMaintenanceInfo.Enabled = false;
        }

        private void llEditMaintenanceInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_MaintenanceID == -1)
                return;

            frmAddUpdateMaintenance frm = new frmAddUpdateMaintenance(_MaintenanceID);

            frm.ShowDialog();

            LoadMaintenanceInfo(_MaintenanceID);
        }
    }
}
