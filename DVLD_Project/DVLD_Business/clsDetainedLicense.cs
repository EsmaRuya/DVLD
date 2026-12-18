using System;
using System.Data;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public class clsDetainedLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode;

        public int DetainedID { get; set; }
        public int LicenseID { get; set; }
        public DateTime DetainedDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUserInfo { get; set; }
        public bool isReleased { get; set; }
        public DateTime ReleasedDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public clsUser ReleasedByUserInfo { get; set; }
        public int ReleaseApplicationID { get; set; }

        public clsDetainedLicense()
        {
            this.DetainedID = -1;
            this.LicenseID = -1;
            this.DetainedDate = DateTime.Now;
            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.isReleased = false;
            this.ReleasedDate = DateTime.MaxValue;
            this.ReleasedByUserID = -1;
            this.ReleaseApplicationID = -1;

            Mode = enMode.AddNew;
        }
        public clsDetainedLicense(int DetainedID, int LicenseID, DateTime DetainedDate, decimal FineFees, int CreatedByUserID, bool isReleased, DateTime ReleasedDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            this.DetainedID = DetainedID;
            this.LicenseID = LicenseID;
            this.DetainedDate = DetainedDate;
            this.FineFees = FineFees;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUserInfo = clsUser.Find(this.CreatedByUserID);
            this.isReleased = isReleased;
            this.ReleasedDate = ReleasedDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ReleaseApplicationID;
            this.ReleasedByUserInfo = clsUser.FindByPersonId(this.ReleasedByUserID);

            Mode = enMode.Update;
        }

        private bool _AddNewDetainedLicense()
        {
            this.DetainedID = clsDetainedLicenseData.AddNewDetainedLicense(this.LicenseID, this.DetainedDate, this.FineFees, this.CreatedByUserID);
            return (this.DetainedID != -1);
        }
        private bool _UpdateDetainedLicense()
        {
            return clsDetainedLicenseData.UpdateDetainedLicense(this.DetainedID ,this.LicenseID, this.DetainedDate, this.FineFees, this.CreatedByUserID);
        }
    
        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDetainedLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else return false;

                case enMode.Update:
                    return _UpdateDetainedLicense();       
            }
            return false;
        }

        public static clsDetainedLicense Find(int DetainedID)
        {
            int LicenseID = -1, CreatedByUserID = -1, ReleasedByUserID = -1, ReleaseApplicationID = -1;
            decimal FineFees = 0;
            bool isReleased = false;
            DateTime DetainedDate = DateTime.Now, ReleasedDate = DateTime.MaxValue;

            if (clsDetainedLicenseData.GetDetainedLicenseInfoByID(DetainedID, ref LicenseID, ref DetainedDate, ref FineFees, ref CreatedByUserID, ref isReleased, ref ReleasedDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicense(DetainedID, LicenseID, DetainedDate, FineFees, CreatedByUserID, isReleased, ReleasedDate, ReleasedByUserID, ReleaseApplicationID);
            }
            else 
                return null;
        }

        public static clsDetainedLicense FindByLicenseID(int LicenseID)
        {
            int DetainedID = -1, CreatedByUserID = -1, ReleasedByUserID = -1, ReleaseApplicationID = -1;
            decimal FineFees = 0;
            bool isReleased = false;
            DateTime DetainedDate = DateTime.Now, ReleasedDate = DateTime.MaxValue;

            if (clsDetainedLicenseData.GetDetainedLicenseInfoByLicenseID(LicenseID, ref DetainedID , ref DetainedDate, ref FineFees, ref CreatedByUserID, ref isReleased, ref ReleasedDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicense(DetainedID, LicenseID, DetainedDate, FineFees, CreatedByUserID, isReleased, ReleasedDate, ReleasedByUserID, ReleaseApplicationID);
            }
            else
                return null;
        }

        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicenseData.GetAllDetainedLicenses();
        }

        public static bool isLicenseDetained(int LicenseID)
        {
            return clsDetainedLicenseData.isLicenseDetained(LicenseID);
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, int ReleaseApplicationID)
        {
            return clsDetainedLicenseData.ReleaseDetainedLicense(this.DetainedID, ReleasedByUserID, ReleaseApplicationID);
        }

    }
}
