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
                dgvListLDLapp.Columns[4].Width = 170;

                dgvListLDLapp.Columns[5].HeaderText = "Passed Tests";
                dgvListLDLapp.Columns[5].Width = 140;

                dgvListLDLapp.Columns[6].HeaderText = "Status";
                dgvListLDLapp.Columns[6].Width = 80;
            }
        }

        private void frmListLocalDrivingLicenseApplications_Resize(object sender, EventArgs e)
        {
            this.Size = new Size(1202, 625);
        }

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _RefreshLocalDrivingLicensesList();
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
    }
}
