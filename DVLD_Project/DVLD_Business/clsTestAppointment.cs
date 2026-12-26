using System;
using System.Data;
using System.Runtime.CompilerServices;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsTestAppointment
    {
        public enum enMode { AddNew = 0, Update = 1};
        public enMode Mode;

        public int TestAppointmentID { get; set; }
        public clsTestType.enTestType TestTypetID { get; set; }
        public int LocalDrivingLicenseAppliicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool isLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }
        public clsApplication RetakeTestApplicationInfo { get; set; }
        public int TestID { get { return _GetTestID(); }  }


        public clsTestAppointment()
        {
            this.TestAppointmentID = -1;
            this.TestTypetID = clsTestType.enTestType.VisionTest;
            this.AppointmentDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.RetakeTestApplicationID = -1;

            Mode = enMode.AddNew;
        }
        public clsTestAppointment(int TestAppointmentID, clsTestType.enTestType TestTypeID, int LocalDrivingLicenseAppliicationID, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserID, bool isLocked, int RetakeTestApplicationID)
        {
            this.TestAppointmentID = TestAppointmentID;
            this.TestTypetID = TestTypeID;
            this.LocalDrivingLicenseAppliicationID = LocalDrivingLicenseAppliicationID;
            this.AppointmentDate = AppointmentDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.isLocked = isLocked;
            this.RetakeTestApplicationID = RetakeTestApplicationID;
            this.RetakeTestApplicationInfo = clsApplication.FindBaseApplication(RetakeTestApplicationID);

            Mode = enMode.Update;
        }
        

        private int _GetTestID()
        {
            return clsTestAppointmentData.GetTestID(this.TestAppointmentID);
        }

        private bool _AddNewTestAppointment()
        {
            this.TestAppointmentID = clsTestAppointmentData.AddNewTestAppointment((int)this.TestTypetID, this.LocalDrivingLicenseAppliicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.RetakeTestApplicationID);

            return (TestAppointmentID != -1);
        }

        private bool _UpdateTestAppointment()
        {
            return clsTestAppointmentData.UpdateTestAppointment(this.TestAppointmentID, (int)this.TestTypetID, this.LocalDrivingLicenseAppliicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.isLocked, this.RetakeTestApplicationID);
        }      

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTestAppointment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else return false;

                case enMode.Update:
                    return _UpdateTestAppointment();

                default:
                    return false;
            }
        }

        public static clsTestAppointment Find(int TestAppointmentID)
        {
            int TestTypeID = -1,
                LocalDrivingLicenseAppliicationID = -1,
               CreatedByUserID = -1,
               RetakeTestApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            bool isLocked = false;

            if (clsTestAppointmentData.GetTestAppointmentInfoByID(TestAppointmentID, ref TestTypeID, ref LocalDrivingLicenseAppliicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref isLocked, ref RetakeTestApplicationID))
            {
                return new clsTestAppointment(TestAppointmentID,(clsTestType.enTestType) TestTypeID, LocalDrivingLicenseAppliicationID, AppointmentDate, PaidFees, CreatedByUserID, isLocked, RetakeTestApplicationID);
            }

            return null;
        }

        public static clsTestAppointment GetLastTestAppointment(int LocalDrivingLicenseAppliicationID, clsTestType.enTestType TestTypeID)
        {
            int TestAppointmentID = -1,
                CreatedByUserID = -1,
                RetakeTestApplicationID = -1;
            DateTime AppointmentDate = DateTime.Now;
            decimal PaidFees = 0;
            bool isLocked = false;

            if(clsTestAppointmentData.GetLastTestAppointment(LocalDrivingLicenseAppliicationID, (int)TestTypeID, ref TestAppointmentID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref isLocked, ref RetakeTestApplicationID))
            {
                return new clsTestAppointment(TestAppointmentID, TestTypeID, LocalDrivingLicenseAppliicationID, AppointmentDate, PaidFees, CreatedByUserID,isLocked, RetakeTestApplicationID);
            }

            return null;
        }

        public static DataTable GetAllTestAppointments()
        {
            return clsTestAppointmentData.GetAllTestAppointments() ;
        }

        public DataTable GetApplicationTestAppointmentsPerTestType(clsTestType.enTestType TestTypeID)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType(this.LocalDrivingLicenseAppliicationID, (int)TestTypeID);
        }

        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseAppliicationID, clsTestType.enTestType TestTypeID)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentsPerTestType(LocalDrivingLicenseAppliicationID, (int)TestTypeID);
        }
    }
}
