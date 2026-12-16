using System;
using System.ComponentModel;
using System.Windows.Forms;
using DVLD_Buisness;

namespace DVLD.Maintenance
{
    public partial class frmAddUpdateMaintenance : Form
    {
        public delegate void DataBackEventHandler(object sender, int MaintenanceID);

        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode;
        private int _MaintenanceID = -1;
        clsMaintenance _Maintenance;

        public frmAddUpdateMaintenance()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateMaintenance(int MaintenanceID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _MaintenanceID = MaintenanceID;
        }

        private void _ResetDefualtValues()
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Maintenance";
                _Maintenance = new clsMaintenance();
                ctrlVehicleCardWithFilter1.FilterEnabled = true;
            }
            else
            {
                lblTitle.Text = "Update Maintenance";
                ctrlVehicleCardWithFilter1.FilterEnabled = false;
            }

            lblMaintenanceID.Text = "N/A";

            dtpMaintenanceDate.Value = DateTime.Now;
            txtDescription.Text = "";
            txtCost.Text = "";
            chkIsActive.Checked = true;
        }

        private void _LoadData()
        {
            _Maintenance = clsMaintenance.Find(_MaintenanceID);

            if (_Maintenance == null)
            {
                MessageBox.Show("No Maintenance with ID = " + _MaintenanceID,
                    "Maintenance Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);

                this.Close();
                return;
            }

            lblMaintenanceID.Text = _MaintenanceID.ToString();

            ctrlVehicleCardWithFilter1.FilterEnabled = false;
            ctrlVehicleCardWithFilter1.LoadVehicleInfo(_Maintenance.VehicleID);

            dtpMaintenanceDate.Value = _Maintenance.MaintenanceDate;
            txtDescription.Text = _Maintenance.Description;
            txtCost.Text = _Maintenance.Cost.ToString();
            chkIsActive.Checked = (_Maintenance.Status == "In Progress");
        }

        private void frmAddUpdateMaintenance_Load(object sender, EventArgs e)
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

            _Maintenance.VehicleID = ctrlVehicleCardWithFilter1.VehicleID;
            _Maintenance.MaintenanceDate = dtpMaintenanceDate.Value;
            _Maintenance.Description = txtDescription.Text.Trim();
            _Maintenance.Cost = Convert.ToDecimal(txtCost.Text.Trim());
            _Maintenance.Status = chkIsActive.Checked ? "In Progress" : "Completed";

            if (_Maintenance.Save())
            {
                lblMaintenanceID.Text = _Maintenance.MaintenanceID.ToString();

                _Mode = enMode.Update;

                lblTitle.Text = "Update Maintenance";
                ctrlVehicleCardWithFilter1.FilterEnabled = false;

                MessageBox.Show("Data Saved Successfully.",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DataBack?.Invoke(this, _Maintenance.MaintenanceID);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtDescription.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDescription, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtDescription, null);
            }
        }

        private void txtCost_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCost.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCost, "This field is required!");
                return;
            }

            if (!decimal.TryParse(txtCost.Text.Trim(), out decimal Cost) || Cost < 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCost, "Please enter a valid cost!");
            }
            else
            {
                errorProvider1.SetError(txtCost, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
