using DVLD_DataAccess;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int LocalDrivingLicenseApplicationID { set; get; }
        public int LicenseClassID { set; get; }
        public string PersonFullName
        {
            get { return base.PersonInfo.FullName; }
        }
   
        public clsLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.LicenseClassID = -1;

            Mode = enMode.AddNew;
        }
        private clsLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate, float PaidFees, int CreatedByUserID, int LicenseClassID)
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID; ;
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = (int)ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.LicenseClassID = LicenseClassID;

            Mode = enMode.Update;
        }


        private bool _AddNewLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationData.AddNewLocalDrivingLicenseApplication(this.ApplicationID, this.LicenseClassID);

            return (this.LocalDrivingLicenseApplicationID != -1);
        }
        private bool _UpdateLocalDrivingLicenseApplication()
        {
            return clsLocalDrivingLicenseApplicationData.UpdateLocalDrivingLicenseApplication(this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
        }
    

        public bool Save()
        {
            // Save in base class first
            base.Mode = (clsApplication.enModde)Mode;
            if(!base.Save())
                return false;

            // Then, save in sub class
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLocalDrivingLicenseApplication())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else return false;

                case enMode.Update:
                            return _UpdateLocalDrivingLicenseApplication();
            }

            return false;
        }
        public bool Delete()
        {
            // Delete in base & sub classes
            // Delete in sub, then base

            bool isLocalDrivingLicenseApplicationDeleted = false;
            bool isBaseApplicationDeleted = false;

            isLocalDrivingLicenseApplicationDeleted = clsLocalDrivingLicenseApplicationData.DeleteLocalDrivingLicenseApplication(this.LocalDrivingLicenseApplicationID);

            if (!isLocalDrivingLicenseApplicationDeleted)
                return false;

            isBaseApplicationDeleted = base.Delete();

            return isBaseApplicationDeleted;
        }
        
        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return clsLocalDrivingLicenseApplicationData.GetAllLocalDrivingLicenseApplications();
        }
        public static clsLocalDrivingLicenseApplication FindByLocalDrivingApplicationLicenseID(int LocalDrivingLicenseApplicationID)
        {
            // Search in sub, then base class

            int ApplicationID = -1, LicenseClassID = -1;
            bool isFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByID(LocalDrivingLicenseApplicationID, ref ApplicationID, ref LicenseClassID);

            if(isFound)
            {
                clsApplication App = clsApplication.FindBaseApplication(ApplicationID);

                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, App.ApplicationID, App.ApplicantPersonID, App.ApplicationDate, App.ApplicationTypeID, (enApplicationStatus)App.ApplicationStatus, App.LastStatusDate, App.PaidFees, App.CreatedByUserID, LicenseClassID );
            }
            
            return null;
        }
        public static clsLocalDrivingLicenseApplication FindByApplicationID(int ApplicationID)
        {
            // Search in sub, then base class

            int LocalDrivingLicenseApplicationID = -1, LicenseClassID = -1;
            bool isFound = clsLocalDrivingLicenseApplicationData.GetLocalDrivingLicenseApplicationInfoByApplicationID(ApplicationID, ref LocalDrivingLicenseApplicationID, ref LicenseClassID);

            if(isFound)
            {
                clsApplication App = clsApplication.FindBaseApplication(ApplicationID);

                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, App.ApplicationID, App.ApplicantPersonID, App.ApplicationDate, App.ApplicationTypeID, (enApplicationStatus)App.ApplicationStatus, App.LastStatusDate, App.PaidFees, App.CreatedByUserID, LicenseClassID );
            }
            
            return null;
        }
    }
}
