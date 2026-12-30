using System;

namespace DVLD.Licenses.Local_Licenses
{
    public partial class frmShowLicenseInfo : Form
    {
        private int _LicenseID;

        public frmShowLicenseInfo(int LicenseID)
        {
            InitializeComponent();

            _LicenseID = LicenseID;
        }

        private void frmShowLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfo.LoadInfo(_LicenseID);
        }

        private void frmShowLicenseInfo_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(905, 575);
        }
    }
}
