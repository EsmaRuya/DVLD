using DVLD.Applications.Local_Driving_License;
using DVLD.Login;
using DVLD.People;
using DVLD.Users;

namespace DVLD
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
         //  Application.Run(new frmAddUpdateLocalDrivingLicenseApplications());
             Application.Run(new frmLogin());
        }
    }
}