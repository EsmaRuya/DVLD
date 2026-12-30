using DVLD.Properties;
using DVLD_Business;
using System;

namespace DVLD.Licenses.Local_Licenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private int _LicenseID;
        private clsLicense _License;

        public int LicenseID { get { return _LicenseID; } }
        public clsLicense SelectedLicenseInfo { get { return _License; } }

        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gender == 0)
                picPersonImage.Image = Resources.person_man_72;
            else
                picPersonImage.Image = Resources.person_woman_72;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if(ImagePath != "")
            {
                if (File.Exists(ImagePath))
                    picPersonImage.Load(ImagePath);
                else
                    MessageBox.Show($"Could not find this image:\n{ImagePath}","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.Find(_LicenseID);

            if( _License == null )
            {
                MessageBox.Show($"Error...\nCouldn't find license with ID : {_LicenseID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            lblDrivingClass.Text = _License.LicenseClassInfo.ClassName;
            lblName.Text = _License.DriverInfo.PersonInfo.FullName;
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGender.Text = _License.DriverInfo.PersonInfo.Gender == 0 ? "Male" : "Female";
            lblIssueDate.Text = _License.IssueDate.ToShortDateString();
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = _License.Notes == "" ? "No Notes" : _License.Notes;
            lblisActive.Text = _License.isActive ? "Yes" : "No";
            lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToShortDateString();
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpiredDate.ToShortDateString();
            lblisDetained.Text = _License.isDetained ? "Yes" : "No";

            _LoadPersonImage();
        }
    }
}
