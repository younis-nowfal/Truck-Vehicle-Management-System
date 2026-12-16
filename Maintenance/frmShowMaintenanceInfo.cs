using System;
using System.Windows.Forms;

namespace DVLD.Maintenance
{
    public partial class frmShowMaintenanceInfo : Form
    {
        public frmShowMaintenanceInfo(int MaintenanceID)
        {
            InitializeComponent();
            ctrlMaintenanceCard1.LoadMaintenanceInfo(MaintenanceID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
