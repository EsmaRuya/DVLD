using DVLD_DataAccess;
using System;
using System.Data;
using static System.Net.Mime.MediaTypeNames;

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
        public decimal PaidFess { get; set; }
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
        public clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID, DateTime IssueDate, DateTime ExpiredDate, string Notes, decimal PaidFess, bool isActive, enIssueReason IssueReason, int CreatedByUserID)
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
        public static clsLicense Find(int LicenseID)
        {
            int ApplicationID = -1, DriverID = -1, LicenseClassID = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpiredDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = 0;
            bool isActive = true;
            byte IssueReason = 1;

            if(clsLicenseData.GetLicenseInfoByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClassID, ref IssueDate, ref ExpiredDate, ref Notes, ref PaidFees, ref isActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClassID, IssueDate, ExpiredDate, Notes, PaidFees, isActive, (enIssueReason)IssueReason, CreatedByUserID);
            }
            else
                return null;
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
       public int Detain (decimal FineFees, int CreatedByUserID)
        {
            clsDetainedLicense DetainedLicense = new clsDetainedLicense();

            DetainedLicense.LicenseID = this.LicenseID;
            DetainedLicense.DetainedDate = DateTime.Now;
            DetainedLicense.FineFees = Convert.ToDecimal(FineFees);
            DetainedLicense.CreatedByUserID = CreatedByUserID;

            if (DetainedLicense.Save())
                return DetainedLicense.DetainedID;
            else
                return -1;
        }
        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {
            clsApplication App = new clsApplication();

            App.ApplicantPersonID = this.DriverInfo.PersonID;
            App.ApplicationDate = DateTime.Now;
            App.ApplicationTypeID = (int)clsApplication.enApplicationTypes.ReleaseDetainedDrivingLicense;
            App.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            App.LastStatusDate = DateTime.Now;
            App.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationTypes.ReleaseDetainedDrivingLicense).ApplicationFees;
            App.CreatedByUserID = ReleasedByUserID;

            if(App.Save())
            {
                ApplicationID = App.ApplicationID;
                return this.DetainedInfo.ReleaseDetainedLicense(ReleasedByUserID, App.ApplicationID);
            }
            else
            {
                ApplicationID = -1;
                return false;
            }
        }
        public clsLicense RenewLicense(string Notes, int CreatedByUserID)
        {
            clsApplication App = new clsApplication();

            App.ApplicantPersonID = this.DriverInfo.PersonID;
            App.ApplicationDate = DateTime.Now;
            App.ApplicationTypeID = (int)clsApplication.enApplicationTypes.RenewDrivingLicense;
            App.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            App.LastStatusDate = DateTime.Now;
            App.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationTypes.RenewDrivingLicense).ApplicationFees;
            App.CreatedByUserID = CreatedByUserID;

            if(!App.Save())
                return null;

            clsLicense newLicense = new clsLicense();

            newLicense.ApplicationID = App.ApplicationID;
            newLicense.DriverID = this.DriverID;
            newLicense.LicenseClassID = this.LicenseClassID;
            newLicense.IssueDate = DateTime.Now;
            int DefaultValidityLength = this.LicenseClassInfo.DefaultValidityLength;
            newLicense.ExpiredDate = DateTime.Now.AddYears(DefaultValidityLength);
            newLicense.Notes = Notes;
            newLicense.PaidFess = this.LicenseClassInfo.ClassFees;
            newLicense.isActive = true;
            newLicense.IssueReason = clsLicense.enIssueReason.Renwe;
            newLicense.CreatedByUserID = CreatedByUserID;

            if (!newLicense.Save())
                return null;

            DeactivateCurrentLicense();
            return newLicense;
        }
        public clsLicense ReplaceLicense(enIssueReason IssueReason, int CreatedByUserID)
        {
            clsApplication App = new clsApplication();

            App.ApplicantPersonID = this.DriverInfo.PersonID;
            App.ApplicationDate = DateTime.Now;
            App.ApplicationTypeID = (IssueReason == enIssueReason.DamagedReplacement) ? (int)clsApplication.enApplicationTypes.ReplaceDamagedDrivingLicense : (int)clsApplication.enApplicationTypes.ReplaceLostDrivingLicense;
            App.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            App.LastStatusDate = DateTime.Now;
            App.PaidFees = clsApplicationType.Find(App.ApplicationTypeID).ApplicationFees;
            App.CreatedByUserID = CreatedByUserID;

            if(!App.Save())
                return null;

            clsLicense newLicense = new clsLicense();

            newLicense.ApplicationID = App.ApplicationID;
            newLicense.DriverID = this.DriverID;
            newLicense.LicenseClassID = this.LicenseClassID;
            newLicense.IssueDate = DateTime.Now;
            newLicense.ExpiredDate = this.ExpiredDate;
            newLicense.Notes = Notes;
            newLicense.PaidFess = 0;
            newLicense.isActive = true;
            newLicense.IssueReason = IssueReason;
            newLicense.CreatedByUserID = CreatedByUserID;

            if (!newLicense.Save())
                return null;

            DeactivateCurrentLicense();
            return newLicense;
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
