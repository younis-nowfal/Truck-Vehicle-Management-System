using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using DVLD.Classes;
using DVLD.Properties;
using DVLD_Buisness;
using System.IO;

namespace DVLD.People
{
    public partial class frmAddUpdateVehicle : Form
    {
        public delegate void DataBackEventHandler(object sender, int VehicleID);

        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode;
        private int _VehicleID = -1;
        clsVehicle _Vehicle;
        DataTable _dtVehicleTypes;

        public frmAddUpdateVehicle()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateVehicle(int VehicleID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _VehicleID = VehicleID;
        }

        private void _ResetDefualtValues()
        {
            _FillVehicleTypesInComoboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Vehicle";
                _Vehicle = new clsVehicle();
            }
            else
            {
                lblTitle.Text = "Update Vehicle";
            }

            lblVehicleID.Text = "N/A";

            txtPlateNumber.Text = "";
            txtModel.Text = "";

            chkIsActive.Checked = true;

            pbVehicleImage.Image = Resources.icons8_car_50;

            llRemoveImage.Visible = (pbVehicleImage.ImageLocation != null);
        }

        private void _FillVehicleTypesInComoboBox()
        {
            _dtVehicleTypes = clsVehicleType.GetAllVehicleTypes();

            cbVehicleType.Items.Clear();

            foreach (DataRow row in _dtVehicleTypes.Rows)
            {
                cbVehicleType.Items.Add(row["VehicleTypeName"]);
            }

            if (cbVehicleType.Items.Count > 0)
                cbVehicleType.SelectedIndex = 0;
        }

        private void _LoadData()
        {
            _Vehicle = clsVehicle.Find(_VehicleID);

            if (_Vehicle == null)
            {
                MessageBox.Show("No Vehicle with ID = " + _VehicleID,
                    "Vehicle Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);

                this.Close();
                return;
            }

            lblVehicleID.Text = _VehicleID.ToString();

            txtPlateNumber.Text = _Vehicle.PlateNumber;
            txtModel.Text = _Vehicle.Model;

            chkIsActive.Checked = (_Vehicle.Status == "1");

            if (_Vehicle.VehicleTypeInfo != null)
            {
                cbVehicleType.SelectedIndex =
                    cbVehicleType.FindString(_Vehicle.VehicleTypeInfo.VehicleTypeName);
            }

            if (_Vehicle.ImagePath != "")
            {
                pbVehicleImage.ImageLocation = _Vehicle.ImagePath;
            }

            llRemoveImage.Visible = (_Vehicle.ImagePath != "");
        }

        private void frmAddUpdateVehicle_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
            txtPlateNumber.Focus();
        }

        private bool _HandleVehicleImage()
        {
            if (_Vehicle.ImagePath != pbVehicleImage.ImageLocation)
            {
                if (_Vehicle.ImagePath != "")
                {
                    try
                    {
                        File.Delete(_Vehicle.ImagePath);
                    }
                    catch (IOException)
                    {
                    }
                }

                if (pbVehicleImage.ImageLocation != null)
                {
                    string SourceImageFile = pbVehicleImage.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbVehicleImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return false;
                    }
                }
            }

            return true;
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

            if (cbVehicleType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Vehicle Type.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!_HandleVehicleImage())
                return;

            _Vehicle.PlateNumber = txtPlateNumber.Text.Trim();
            _Vehicle.Model = txtModel.Text.Trim();

            _Vehicle.Status = chkIsActive.Checked ? "1" : "0";

            _Vehicle.VehicleTypeID =
                Convert.ToInt32(_dtVehicleTypes.Rows[cbVehicleType.SelectedIndex]["VehicleTypeID"]);

            if (pbVehicleImage.ImageLocation != null)
                _Vehicle.ImagePath = pbVehicleImage.ImageLocation;
            else
                _Vehicle.ImagePath = "";

            if (_Vehicle.Save())
            {
                lblVehicleID.Text = _Vehicle.VehicleID.ToString();

                _Mode = enMode.Update;

                lblTitle.Text = "Update Vehicle";

                MessageBox.Show("Data Saved Successfully.",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DataBack?.Invoke(this, _Vehicle.VehicleID);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string SelectedFilePath = openFileDialog1.FileName;

                pbVehicleImage.Load(SelectedFilePath);

                llRemoveImage.Visible = true;
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbVehicleImage.ImageLocation = null;

            pbVehicleImage.Image = Resources.icons8_car_50;

            llRemoveImage.Visible = false;
        }

        private void txtPlateNumber_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPlateNumber.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPlateNumber, "This field is required!");
                return;
            }

            if (txtPlateNumber.Text.Trim() != _Vehicle.PlateNumber &&
                clsVehicle.isVehicleExist(txtPlateNumber.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPlateNumber, "Plate Number is already used!");
            }
            else
            {
                errorProvider1.SetError(txtPlateNumber, null);
            }
        }

        private void txtModel_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtModel.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtModel, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtModel, null);
            }
        }

        private void cbVehicleType_Validating(object sender, CancelEventArgs e)
        {
            if (cbVehicleType.SelectedIndex == -1)
            {
                e.Cancel = true;
                errorProvider1.SetError(cbVehicleType, "Vehicle Type is required!");
            }
            else
            {
                errorProvider1.SetError(cbVehicleType, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPlateNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void llRemoveImage_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void llRemoveImage_LinkClicked(object sender, EventArgs e)
        {

        }

    }
}