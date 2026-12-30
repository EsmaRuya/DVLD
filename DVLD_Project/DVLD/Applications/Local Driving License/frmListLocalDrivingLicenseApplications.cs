using DVLD.Licenses;
using DVLD.Licenses.Local_Licenses;
using DVLD.Tests;
using DVLD_Business;
using System;
using System.Data;

namespace DVLD.Applications.Local_Driving_License
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        private DataTable _dtLocalDrivingLicenses;

        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void _ScheduleTest(clsTestType.enTestType TestType)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvListLDLapp.CurrentRow.Cells[0].Value;

            frmListTestAppointment frm = new frmListTestAppointment(LocalDrivingLicenseApplicationID, TestType);
            frm.ShowDialog();
            _RefreshLocalDrivingLicensesList();
        }
        private void _RefreshLocalDrivingLicensesList()
        {
            _dtLocalDrivingLicenses = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvListLDLapp.DataSource = _dtLocalDrivingLicenses;
            lblRecordsCount.Text = dgvListLDLapp.Rows.Count.ToString();

            if (dgvListLDLapp.Rows.Count > 0)
            {
                dgvListLDLapp.Columns[0].HeaderText = "AppID";
                dgvListLDLapp.Columns[0].Width = 80;

                dgvListLDLapp.Columns[1].HeaderText = "Driving Class";
                dgvListLDLapp.Columns[1].Width = 280;

                dgvListLDLapp.Columns[2].HeaderText = "National No.";
                dgvListLDLapp.Columns[2].Width = 130;

                dgvListLDLapp.Columns[3].HeaderText = "Full Name";
                dgvListLDLapp.Columns[3].Width = 320;

                dgvListLDLapp.Columns[4].HeaderText = "App Date";
                dgvListLDLapp.Columns[4].Width = 120;

                dgvListLDLapp.Columns[5].HeaderText = "Passed Tests";
                dgvListLDLapp.Columns[5].Width = 140;

                dgvListLDLapp.Columns[6].HeaderText = "Status";
                dgvListLDLapp.Columns[6].Width = 120;
            }

            cbxFilerBy.SelectedIndex = 0;
        }

        private void frmListLocalDrivingLicenseApplications_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1202, 625);
        }

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _RefreshLocalDrivingLicensesList();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbxFilerBy.Text)
            {
                case "L.D.L App ID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;
                case "National No.":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Status":
                    FilterColumn = "Status";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilter.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtLocalDrivingLicenses.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvListLDLapp.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "LocalDrivingLicenseApplicationID")
                _dtLocalDrivingLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text.Trim());

            else
                _dtLocalDrivingLicenses.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilter.Text.Trim());

            lblRecordsCount.Text = dgvListLDLapp.Rows.Count.ToString();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbxFilerBy.Text == "L.D.L App ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cbxFilerBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbxFilerBy.Text != "None");

            if (txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }

            _dtLocalDrivingLicenses.DefaultView.RowFilter = "";
            lblRecordsCount.Text = dgvListLDLapp.Rows.Count.ToString();
        }

        private void btnAddNewApp_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplications frm = new frmAddUpdateLocalDrivingLicenseApplications();
            frm.ShowDialog();
            _RefreshLocalDrivingLicensesList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationInfo frm = new frmLocalDrivingLicenseApplicationInfo((int)dgvListLDLapp.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshLocalDrivingLicensesList();
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplications frm = new frmAddUpdateLocalDrivingLicenseApplications((int)dgvListLDLapp.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshLocalDrivingLicensesList();
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this application?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvListLDLapp.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingApplicationLicenseID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application is deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshLocalDrivingLicensesList();
                }
                else
                {
                    MessageBox.Show("Couldn't delete application, other data depends on it!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel this application?", "Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvListLDLapp.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingApplicationLicenseID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Cancel())
                {
                    MessageBox.Show("Application is cancelled successfully!", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshLocalDrivingLicensesList();
                }
                else
                {
                    MessageBox.Show("Couldn't cancel application!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void schuduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.VisionTest);
        }

        private void sechduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.WrittenTest);
        }

        private void sechduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestType.enTestType.StreetTest);
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvListLDLapp.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingApplicationLicenseID(LocalDrivingLicenseApplicationID);

            int TotalPassedTests = (int)dgvListLDLapp.CurrentRow.Cells[5].Value;

            bool LicenseExists = LocalDrivingLicenseApplication.isLicenseIssued();

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (TotalPassedTests == 3) && !LicenseExists;

            showLicenseToolStripMenuItem.Enabled = LicenseExists;

            editApplicationToolStripMenuItem.Enabled = !LicenseExists && (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            SechduleTestsMenu.Enabled = !LicenseExists;

            cancelApplicationToolStripMenuItem.Enabled = (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            deleteApplicationToolStripMenuItem.Enabled = (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            bool PassedVisionTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.VisionTest);
            bool PassedWrittenTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest);
            bool PassedStreetTest = LocalDrivingLicenseApplication.DoesPassTestType(clsTestType.enTestType.StreetTest);

            SechduleTestsMenu.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && (LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            if (SechduleTestsMenu.Enabled)
            {
                schuduleVisionTestToolStripMenuItem.Enabled = !PassedVisionTest;

                sechduleWrittenTestToolStripMenuItem.Enabled = PassedVisionTest && !PassedWrittenTest;

                sechduleStreetTestToolStripMenuItem.Enabled = PassedVisionTest && PassedWrittenTest && !PassedStreetTest;
            }
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvListLDLapp.CurrentRow.Cells[0].Value;

            frmIssueDriverLicenseForTheFirstTime frm = new frmIssueDriverLicenseForTheFirstTime(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();

            _RefreshLocalDrivingLicensesList();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvListLDLapp.CurrentRow.Cells[0].Value;

            int LicenseID = clsLocalDrivingLicenseApplication.FindByLocalDrivingApplicationLicenseID(LocalDrivingLicenseApplicationID).GetActiveLicenseID();

            if(LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Not Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // later
        }
    }
}
