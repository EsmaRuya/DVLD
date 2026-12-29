using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsTestData
    {
        public static bool GetTestInfoByID(int TestId, ref int TestAppointmentId, ref bool TestResult, ref string Notes, ref int CreatedByUserId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT * FROM Tests
                             WHERE TestId = @TestId;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TestId", TestId);

            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    TestAppointmentId = (int)reader["TestAppointmentId"];
                    TestResult = (bool)reader["TestResult"];
                    CreatedByUserId = (int)reader["CreatedByUserId"];
                    if (reader["Notes"] == DBNull.Value)
                        Notes = "";
                    else Notes = (string)reader["Notes"];

                }
                else isFound = false;

                reader.Close();
            }

            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return isFound;
        }

        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass(int PersonId, int LicenseClassId, int TestTypeId, ref int TestId, ref int TestAppointmentId, ref bool TestResult, ref string Notes, ref int CreatedByUserId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT TOP 1 Tests.TestId,
                                          Tests.TestAppointmentId,
                                          Tests.TestResult,
                                          Tests.Notes,
                                          Tests.CreatedByUserId,
                                          Applications.ApplicantPersonID
                             FROM LocalDrivingLicenseApplications

                             INNER JOIN TestAppointments
                             ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationId = TestAppointments.LocalDrivingLicenseApplicationId

                             INNER JOIN Tests
                             ON Tests.TestAppointmentId = TestAppointments.TestAppointmentId
                                         
                             INNER JOIN Applications
                             ON LocalDrivingLicenseApplications.ApplicationId = Applications.ApplicationId
                             WHERE (Applications.ApplicantPersonID = @PersonId)
                             AND (LocalDrivingLicenseApplications.LicenseClassId = @LicenseClassId)
                             AND (TestAppointments.TestTypeId = @TestTypeId)
                             
                             ORDER BY Tests.TestAppointmentId DESC;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PersonId", PersonId);
            cmd.Parameters.AddWithValue("@LicenseClassId", LicenseClassId);
            cmd.Parameters.AddWithValue("@TestTypeId", TestTypeId);


            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    TestId = (int)reader["TestId"];
                    TestAppointmentId = (int)reader["TestAppointmentId"];
                    TestResult = (bool)reader["TestResult"];
                    CreatedByUserId = (int)reader["CreatedByUserId"];
                    if (reader["Notes"] == DBNull.Value)
                        Notes = "";
                    else Notes = (string)reader["Notes"];

                }
                else isFound = false;

                reader.Close();
            }

            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return isFound;
        }

        public static DataTable GetAllTests()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM Tests
                             ORDER BY TestId";
            SqlCommand cmd = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                    dt.Load(reader);

                reader.Close();
            }

            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return dt;
        }

        public static int AddNewTest(int TestAppointmentId, bool TestResult, string Notes, int CreatedByUserId)
        {
            int TestID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"INSERT INTO Tests
                                   (TestAppointmentId, TestResult, Notes, CreatedByUserId) 
                             VALUES (@TestAppointmentId, @TestResult, @Notes, @CreatedByUserId);
                                
                             UPDATE TestAppointments  
                             SET isLocked = 1
                             WHERE TestAppointmentId = @TestAppointmentId;
                             
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TestAppointmentId", TestAppointmentId);
            cmd.Parameters.AddWithValue("@TestResult", TestResult);
            cmd.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);

            if (Notes != "" && Notes != null)
                cmd.Parameters.AddWithValue("@Notes", Notes);
            else
                cmd.Parameters.AddWithValue("@Notes", DBNull.Value);

            try
            {
                connection.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    TestID = insertedID;
            }

            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return TestID;
        }

        public static bool UpdateTest(int TestId, int TestAppointmentId, bool TestResult, string Notes, int CreatedByUserId)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"UPDATE Tests
                             SET  TestAppointmentId = @TestAppointmentId,
                                  TestResult = @TestResult,
                                  Notes = @Notes,
                                  CreatedByUserId = @CreatedByUserId
                             WHERE TestId = @TestId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TestId", TestId);
            cmd.Parameters.AddWithValue("@TestAppointmentId", TestAppointmentId);
            cmd.Parameters.AddWithValue("@TestResult", TestResult);
            if(Notes == null)
                cmd.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Notes", Notes);
            cmd.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);

            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }

            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static int GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            int PassedTestCount = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT PassedTestCount = COUNT(TestTypeId)
                             FROM Tests
                             INNER JOIN TestAppointments ON Tests.TestAppointmentId = TestAppointments.TestAppointmentId
                             WHERE LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationID
                            AND TestResult = 1";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                object result = cmd.ExecuteScalar();
                if(result != null && int.TryParse(result.ToString(), out int TestCount))
                {
                    PassedTestCount = TestCount;
                }
            }

            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return PassedTestCount;
        }
    }
}
