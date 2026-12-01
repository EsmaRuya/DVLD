--USE DVLD;
--GO

--CREATE VIEW dbo.LocalDrivingLicenseApplications_View
--AS
--SELECT
--    LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
--    LicenseClasses.ClassName,
--    People.NationalNo,

--    People.FirstName + ' ' +
--    People.SecondName + ' ' +
--    ISNULL(People.ThirdName, '') + ' ' +
--    People.LastName AS FullName,

--    Applications.ApplicationDate,

--    (
--        SELECT COUNT(TestAppointments.TestTypeId)
--        FROM Tests
--        INNER JOIN TestAppointments
--            ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
--        WHERE
--            TestAppointments.LocalDrivingLicenseApplicationID =
--            LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
--            AND Tests.TestResult = 1
--    ) AS PassedTestCount,

--    CASE
--        WHEN Applications.ApplicationStatus = 1 THEN 'New'
--        WHEN Applications.ApplicationStatus = 2 THEN 'Cancelled'
--        WHEN Applications.ApplicationStatus = 3 THEN 'Completed'
--    END AS Status

--FROM LocalDrivingLicenseApplications

--INNER JOIN Applications
--    ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID

--INNER JOIN LicenseClasses
--    ON LocalDrivingLicenseApplications.LicenseClassID = LicenseClasses.LicenseClassID

--INNER JOIN People
--    ON Applications.ApplicantPersonID = People.PersonID;
--GO

SELECT * FROM LocalDrivingLicenseApplications_View;