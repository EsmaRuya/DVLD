using System;

namespace DVLD.Applications.Local_Driving_License
{
    public partial class frmLocalDrivingLicenseApplicationInfo : Form
    {
        private int _ApplicationID = -1;

        public frmLocalDrivingLicenseApplicationInfo(int ApplicationID)
        {
            InitializeComponent();
            _ApplicationID = ApplicationID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlDrivingLicenseApplicationInfo1_Load(object sender, EventArgs e)
        {
            ctrlDrivingLicenseApplicationInfo.LoadApplicationInfoByLocalDrivingLicenseAppID(_ApplicationID);
        }

        private void frmLocalDrivingLicenseApplicationInfo_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1070, 593);
        }
    }
}
