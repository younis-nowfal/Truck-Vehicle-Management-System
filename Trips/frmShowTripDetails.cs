using System;
using System.Windows.Forms;

namespace DVLD.Trips
{
    public partial class frmShowTripDetails : Form
    {
        public frmShowTripDetails(int TripID)
        {
            InitializeComponent();
            ctrlTripCard1.LoadTripInfo(TripID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
