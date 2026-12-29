using DVLD.Properties;
using DVLD_Business;
using System;

namespace DVLD.Tests.Controls
{
    public partial class ctrlScheduledTest : UserControl
    {
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestType.enTestType _TestTypeID;
        private clsTestAppointment _TestAppointment;
        private int _TestAppointmentID = -1;
        private int _TestID = -1;

        public clsTestType.enTestType TestTypeID
        {
            get { return _TestTypeID; }

            set
            {
                _TestTypeID = value;

                switch(_TestTypeID)
                {
                    case clsTestType.enTestType.VisionTest:
                    {
                            gbTestType.Text = "Vision Test";
                            pictureBox.Image = Resources.eye_chart;
                            break;
                    }

                    case clsTestType.enTestType.WrittenTest:
                    {
                            gbTestType.Text = "Written Test";
                            pictureBox.Image = Resources.exam;
                            break;
                    }

                    case clsTestType.enTestType.StreetTest:
                    {
                            gbTestType.Text = "Street Test";
                            pictureBox.Image = Resources.car;
                            break;
                    }
                }
            }
        }
        public int TestAppointmentID { get { return _TestAppointmentID; } }
        public int TestID { get { return _TestID; } }

        public ctrlScheduledTest()
        {
            InitializeComponent();
        }
    
        public void LoadInfo(int TestAppointmentID)
        {
            _TestAppointmentID = TestAppointmentID;
            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

            if( _TestAppointment == null )
            {
                MessageBox.Show($"Error: No Appointment with ID {_TestAppointmentID}","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _TestAppointmentID = -1;
                return;
            }

            _TestID = _TestAppointment.TestID;
            _LocalDrivingLicenseApplicationID = _TestAppointment.LocalDrivingLicenseAppliicationID;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingApplicationLicenseID(_LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicenseApplication == null )
            {
                MessageBox.Show($"Error: No Local Driving License Application with ID {_LocalDrivingLicenseApplicationID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDLAppID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblName.Text = _LocalDrivingLicenseApplication.PersonFullName;
            lblTrial.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(_TestTypeID).ToString();
            lblDate.Text = _TestAppointment.AppointmentDate.ToShortDateString();
            lblFees.Text = _TestAppointment.PaidFees.ToString();
            lblTestID.Text = (_TestAppointment.TestID == -1) ? "Not taken yet" : _TestAppointment.TestID.ToString();

        }
    }
}
