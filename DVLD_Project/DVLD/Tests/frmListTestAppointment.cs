using DVLD.Properties;
using DVLD_Business;
using System;
using System.Data;

namespace DVLD.Tests
{
    public partial class frmListTestAppointment : Form
    {
        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseApplicationID;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;

        public frmListTestAppointment(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestType)
        {
            InitializeComponent();

            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestTypeID = TestType;
        }

        private void _LoadTestTypeImageAndTtitle()
        {
            switch (_TestTypeID)
            {
                case clsTestType.enTestType.VisionTest:
                    {
                        lblTitle.Text = "Vision Test Appointments";
                        this.Text = lblTitle.Text;
                        pictureBox.Image = Resources.eye_chart;
                        break;
                    }

                case clsTestType.enTestType.WrittenTest:
                    {
                        lblTitle.Text = "Written Test Appointments";
                        this.Text = lblTitle.Text;
                        pictureBox.Image = Resources.exam;
                        break;
                    }

                case clsTestType.enTestType.StreetTest:
                    {
                        lblTitle.Text = "Street Test Appointments";
                        this.Text = lblTitle.Text;
                        pictureBox.Image = Resources.car;
                        break;
                    }
            }

        }

        private void _RefreshListTestAppointments()
        {
            _LoadTestTypeImageAndTtitle();

            ctrlDrivingLicenseApplicationInfo.LoadApplicationInfoByLocalDrivingLicenseAppID(_LocalDrivingLicenseApplicationID);

            _dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID, _TestTypeID);

            dgvTestAppointments.DataSource = _dtLicenseTestAppointments;

            lblRecords.Text = dgvTestAppointments.Rows.Count.ToString();

            if (dgvTestAppointments.Rows.Count > 0)
            {
                dgvTestAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvTestAppointments.Columns[0].Width = 200;

                dgvTestAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvTestAppointments.Columns[1].Width = 300;

                dgvTestAppointments.Columns[2].HeaderText = "Appointment Fees";
                dgvTestAppointments.Columns[2].Width = 350;

                dgvTestAppointments.Columns[3].HeaderText = "is Locked";
                dgvTestAppointments.Columns[3].Width = 100;
            }

        }

        private void frmListTestAppointment_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1084, 860);
        }

        private void frmListTestAppointment_Load(object sender, EventArgs e)
        {
            _RefreshListTestAppointments();
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingApplicationLicenseID(_LocalDrivingLicenseApplicationID);


            if(LocalDrivingLicenseApplication.isThereAnActiveScheduledTest(_TestTypeID))
            {
                MessageBox.Show("This person already has an active appointment for this test, you can't add new one.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTest LastTest = LocalDrivingLicenseApplication.GetLastTestPerTestType(_TestTypeID);
            if(LastTest == null)
            {
                frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestTypeID);
                frm.ShowDialog();
                _RefreshListTestAppointments();
                return;
            }

            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed this test before.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmScheduleTest frm2 = new frmScheduleTest(LastTest.TestAppointmentInfo.LocalDrivingLicenseAppliicationID, _TestTypeID);
            frm2.ShowDialog();
            _RefreshListTestAppointments();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvTestAppointments.CurrentRow.Cells[0].Value;

            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestTypeID, TestAppointmentID);
            frm.ShowDialog();

            _RefreshListTestAppointments();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvTestAppointments.CurrentRow.Cells[0].Value;

            frmTakeTest frm = new frmTakeTest(TestAppointmentID, _TestTypeID);
            frm.ShowDialog();

            _RefreshListTestAppointments();
        }
    }
}
