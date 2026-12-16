using DVLD_Buisness;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD.Vehicles.Controls
{
    public partial class ctrlVehiclesCardWithFilter : UserControl
    {
        public event Action<int> OnVehicleSelected;

        protected virtual void VehicleSelected(int VehicleID)
        {
            Action<int> handler = OnVehicleSelected;

            if (handler != null)
            {
                handler(VehicleID);
            }
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }
        }

        public ctrlVehiclesCardWithFilter()
        {
            InitializeComponent();
        }

        public int VehicleID
        {
            get { return ctrlVehiclesCard1.VehicleID; }
        }

        public clsVehicle SelectedVehicleInfo
        {
            get { return ctrlVehiclesCard1.SelectedVehicleInfo; }
        }

        public void LoadVehicleInfo(int VehicleID)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Text = VehicleID.ToString();

            FindNow();
        }

        private void FindNow()
        {
            switch (cbFilterBy.Text)
            {
                case "Vehicle ID":

                    if (int.TryParse(txtFilterValue.Text, out int ID))
                    {
                        ctrlVehiclesCard1.LoadVehicleInfo(ID);
                    }

                    break;

                case "Plate Number":

                    ctrlVehiclesCard1.LoadVehicleInfo(txtFilterValue.Text);

                    break;
            }

            if (OnVehicleSelected != null && FilterEnabled)
            {
                VehicleSelected(ctrlVehiclesCard1.VehicleID);
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            FindNow();
        }

        private void ctrlVehiclesCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

        private void txtFilterValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilterValue, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtFilterValue, null);
            }
        }

        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                btnFind.PerformClick();
            }

            if (cbFilterBy.Text == "Vehicle ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
    }
}