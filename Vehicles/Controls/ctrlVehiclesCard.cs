using DVLD.Properties;
using DVLD_Buisness;
using DVLD.People;
using System;
using System.IO;
using System.Windows.Forms;

namespace DVLD.Vehicles.Controls
{
    public partial class ctrlVehiclesCard : UserControl
    {
        private clsVehicle _Vehicle;

        private int _VehicleID = -1;

        public int VehicleID
        {
            get { return _VehicleID; }
        }

        public clsVehicle SelectedVehicleInfo
        {
            get { return _Vehicle; }
        }

        public ctrlVehiclesCard()
        {
            InitializeComponent();

            llEditVehicleInfo.Enabled = false;
        }

        public void LoadVehicleInfo(int VehicleID)
        {
            _Vehicle = clsVehicle.Find(VehicleID);

            if (_Vehicle == null)
            {
                ResetVehicleInfo();

                MessageBox.Show("No Vehicle with VehicleID = " + VehicleID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _FillVehicleInfo();
        }

        public void LoadVehicleInfo(string PlateNumber)
        {
            _Vehicle = clsVehicle.Find(PlateNumber);

            if (_Vehicle == null)
            {
                ResetVehicleInfo();

                MessageBox.Show("No Vehicle with Plate Number = " + PlateNumber,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            _FillVehicleInfo();
        }

        private void _LoadVehicleImage()
        {
            pbVehicleImage.Image = Resources.icons8_car_50;

            string ImagePath = _Vehicle.ImagePath;

            if (!string.IsNullOrEmpty(ImagePath))
            {
                if (File.Exists(ImagePath))
                    pbVehicleImage.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _FillVehicleInfo()
        {
            _VehicleID = _Vehicle.VehicleID;

            lblVehicleID.Text = _Vehicle.VehicleID.ToString();
            lblPlateNumber.Text = _Vehicle.PlateNumber;
            lblModel.Text = _Vehicle.Model;

            lblVehicleType.Text = _Vehicle.VehicleTypeInfo != null
                ? _Vehicle.VehicleTypeInfo.VehicleTypeName
                : "[????]";

            lblStatus.Text = _Vehicle.Status;

            _LoadVehicleImage();

            llEditVehicleInfo.Enabled = true;
        }

        public void ResetVehicleInfo()
        {
            _Vehicle = null;
            _VehicleID = -1;

            lblVehicleID.Text = "[????]";
            lblPlateNumber.Text = "[????]";
            lblModel.Text = "[????]";
            lblVehicleType.Text = "[????]";
            lblStatus.Text = "[????]";

            pbVehicleImage.Image = Resources.icons8_car_50;
            pbVehicleImage.ImageLocation = null;

            llEditVehicleInfo.Enabled = false;
        }

        private void llEditVehicleInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_VehicleID == -1)
                return;

            frmAddUpdateVehicle frm = new frmAddUpdateVehicle(_VehicleID);

            frm.ShowDialog();

            LoadVehicleInfo(_VehicleID);
        }
    }
}
