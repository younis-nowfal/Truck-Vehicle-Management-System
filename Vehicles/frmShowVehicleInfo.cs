using System;
using System.Windows.Forms;

namespace DVLD.Vehicles
{
    public partial class frmShowVehicleInfo : Form
    {
        public frmShowVehicleInfo(int VehicleID)
        {
            InitializeComponent();
            ctrlVehiclesCard1.LoadVehicleInfo(VehicleID);
        }

        public frmShowVehicleInfo(string PlateNumber)
        {
            InitializeComponent();
            ctrlVehiclesCard1.LoadVehicleInfo(PlateNumber);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}