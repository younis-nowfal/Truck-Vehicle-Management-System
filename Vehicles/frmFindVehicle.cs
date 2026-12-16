using System;
using System.Windows.Forms;

namespace DVLD.Vehicles
{
    public partial class frmFindVehicle : Form
    {
        public delegate void DataBackEventHandler(object sender, int VehicleID);

        public event DataBackEventHandler DataBack;

        public frmFindVehicle()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DataBack?.Invoke(this, ctrlVehiclesCardWithFilter1.VehicleID);
        }
    }
}