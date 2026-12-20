using System;
using System.Data;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsInternationalLicense : clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1}
        public enMode Mode;

        public clsDriver DriverInfo;
        public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool isActive { get; set; }

        public clsInternationalLicense()
        {
            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.isActive = true;
            this.ApplicationTypeID = (int)clsApplication.enApplicationTypes.NewInternationalDrivingLicense;

            Mode = enMode.AddNew;
        }
        public clsInternationalLicense(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate, enApplicationStatus ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID, int InternationalLicenseID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool isActive) 
        {
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = (int)clsApplication.enApplicationTypes.NewInternationalDrivingLicense;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;

            this.InternationalLicenseID = InternationalLicenseID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.isActive = isActive;

            this.DriverInfo = clsDriver.FindByDriverID(DriverID);

            Mode = enMode.Update;
        }

        private bool _AddNewInternationalLicense() 
        {  
            return false;
        }
        
        private bool _UpdateInternationalLicense() 
        {  
            return false; 
        }

        public bool Save() 
        { 
            return false; 
        }

        public static clsInternationalLicense Find(int InternationaLicenseID)
        {
            return null;
        }

        public static DataTable InternationalLicenses()
        {
            return null;
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return null; 
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return -1; 
        }

    }
}
