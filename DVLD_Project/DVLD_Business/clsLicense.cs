using DVLD_DataAccess;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsLicense
    {
        public enum enIssueReason { FirstTime = 1,  Renwe = 2, DamagedReplacement = 3, LostReplacement = 4};
        public enum enMode { AddNew = 0, Update =1};
        public enMode Mode;
        
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public clsDriver DriverInfo;
        public int LicenseClassID { get; set; }
        public clsLicenseClass LicenseClassInfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpiredDate { get; set; }
        public string Notes { get; set; }
        public float PaidFess { get; set; }
        public bool isActive { get; set; }
        public enIssueReason IssueReason { get; set; }
        public string IssueReasonText
        {
            get { return GetIssueReasonText(this.IssueReason); }
        }
        public bool isDetained  
        {
            get { return clsDetainedLicense.isLicenseDetained(this.LicenseID); } 
        }
        public clsDetainedLicense DetainedInfo { get; set; }
        public int CreatedByUserID { get; set; }    

        public clsLicense()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClassID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpiredDate = DateTime.Now;
            this.Notes = "";
            this.PaidFess = 0;
            this.isActive = true;
            this.IssueReason = enIssueReason.FirstTime;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }
        public clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID, DateTime IssueDate, DateTime ExpiredDate, string Notes, float PaidFess, bool isActive, enIssueReason IssueReason, int CreatedByUserID)
        { 
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClassID = LicenseClassID;
            this.IssueDate = IssueDate;
            this.ExpiredDate = ExpiredDate;
            this.Notes = Notes;
            this.PaidFess = PaidFess;
            this.isActive = isActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;

            this.LicenseClassInfo = clsLicenseClass.Find(this.LicenseClassID);
            this.DriverInfo = clsDriver.FindByDriverID(this.DriverID);
            this.DetainedInfo=clsDetainedLicense.FindByLicenseID(this.LicenseID); 

            Mode = enMode.Update;
        }
   
        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicenseData.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClassID, this.IssueDate, this.ExpiredDate, this.Notes, this.PaidFess, this.isActive, (byte) this.IssueReason, this.CreatedByUserID);

            return (this.LicenseID != -1);
        }
        private bool _UpdateLicense()
        {
            return clsLicenseData.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClassID, this.IssueDate, this.ExpiredDate, this.Notes, this.PaidFess, this.isActive, (byte)this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _UpdateLicense();

                default:
                    return false;
            }
        }
        public static DataTable GetAllLicenses()
        {
            return clsLicenseData.GetAllLicenses();
        }
        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return clsLicenseData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }
        public static bool isLicenseExistByPersonID(int PersonID, int LicenseClassID)
        {
            return (GetActiveLicenseIDByPersonID(PersonID, LicenseClassID) != -1);
        }
        public static DataTable GetDriverLicenses(int DriverID)
        {
            return clsLicenseData.GetDriverLicenses(DriverID);
        }
        public bool isLicenseExpired()
        {
            return (this.ExpiredDate < DateTime.Now);
        }
        public bool DeactivateCurrentLicense()
        {
            return clsLicenseData.DeactivateLicense(this.LicenseID);
        }
        public static string GetIssueReasonText(enIssueReason IssueReason)
        {
            switch (IssueReason)
            {
                case enIssueReason.FirstTime:
                    return "First Time";
                case enIssueReason.Renwe:
                    return "Renwe";
                case enIssueReason.DamagedReplacement:
                    return "Replacement for damaged";
                case enIssueReason.LostReplacement:
                    return "Replacement for lost";
                default:
                    return "First Time";
            }
        }

    }
}
