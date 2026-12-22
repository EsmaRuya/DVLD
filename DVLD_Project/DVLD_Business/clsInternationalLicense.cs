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
            this.InternationalLicenseID = clsInternationalLicenseData.AddNewInternationalLicense(this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.isActive, this.CreatedByUserID);

            return (this.InternationalLicenseID != -1);
        }
        
        private bool _UpdateInternationalLicense() 
        {
            return clsInternationalLicenseData.UpdateInternationalLicense (this.InternationalLicenseID, this.ApplicationID, this.DriverID,  this.IssuedUsingLocalLicenseID,  this.IssueDate,  this.ExpirationDate,  this.isActive, this.CreatedByUserID) ; 
        }

        public bool Save() 
        {
            base.Mode = (clsApplication.enModde)Mode;
            if(!base.Save())
                return false;

            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInternationalLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else return false;

                case enMode.Update:
                    return _UpdateInternationalLicense();
            }

            return false; 
        }

        public static clsInternationalLicense Find(int InternationaLicenseID)
        {
            int ApplicationID = -1, 
                DriverID = -1, 
                IssuedUsingLocalLicenseID = -1, 
                CreatedByUserID = -1;

            DateTime IssueDate = DateTime.Now, 
                     ExpirationDate = DateTime.Now;

            bool isActive = true;

            if (clsInternationalLicenseData.GetInternationalLicenseInfoByID(InternationaLicenseID, ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID, ref IssueDate, ref ExpirationDate, ref isActive, ref CreatedByUserID))
            {
                clsApplication App = clsApplication.FindBaseApplication(ApplicationID);

                return new clsInternationalLicense(App.ApplicationID, App.ApplicantPersonID, App.ApplicationDate, (enApplicationStatus)App.ApplicationStatus, App.LastStatusDate, App.PaidFees, App.CreatedByUserID, InternationaLicenseID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, isActive);
            }

            else return null;
        }

        public static DataTable GetInternationalLicenses()
        {
            return clsInternationalLicenseData.GetAllInternationalLicenses();
        }

        public static DataTable GetDriverInternationalLicenses(int DriverID)
        {
            return clsInternationalLicenseData.GetDriverInternationalLicenses(DriverID) ; 
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(DriverID); 
        }

    }
}
