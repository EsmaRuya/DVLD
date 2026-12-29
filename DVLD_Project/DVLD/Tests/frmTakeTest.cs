using DVLD.Global_Classes;
using DVLD_Business;
using System;

namespace DVLD.Tests
{
    public partial class frmTakeTest : Form
    {
        private int _AppointmentID;
        private clsTestType.enTestType _TestType;
        private int _TestID = -1;
        private clsTest _Test;

        public frmTakeTest(int TestAppointmentID, clsTestType.enTestType TestType)
        {
            InitializeComponent();

            _AppointmentID = TestAppointmentID;
            _TestType = TestType;
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlScheduledTest.TestTypeID = _TestType;
            ctrlScheduledTest.LoadInfo(_AppointmentID);

            if (ctrlScheduledTest.TestAppointmentID == -1)
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;

            _TestID = ctrlScheduledTest.TestID;

            if(_TestID != -1)
            {
                _Test = clsTest.Find(_TestID);

                if (_Test.TestResult)
                    rdbtnPass.Checked = true;
                else
                    rdbtnFail.Checked = true;

                lblMessageToUser.Visible = true;
                rdbtnPass.Enabled = false;
                rdbtnFail.Enabled = false;
                txtNotes.Text = _Test.Notes;
            }
            else
                _Test = new clsTest();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if(MessageBox.Show("Are you sure you want to save?\nAfter that you cannot change the result!","Confirm",MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            _Test.TestAppointmentID = _AppointmentID;
            _Test.TestResult = rdbtnPass.Checked;
            _Test.Notes = txtNotes.Text.Trim();
            _Test.CreatedByUser = clsGlobal.CurrentUser.UserID;

            if(_Test.Save())
            {
                MessageBox.Show("Data saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
                this.Close();
            }
            else
            {

                MessageBox.Show("Data is not saved successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
