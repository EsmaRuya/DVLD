using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsLocalDrivingLicenseApplicationData
    {
        public static bool GetLocalDrivingLicenseApplicationInfoByID(int LocalDrivingLicenseApplicationId, ref int ApplicationId, ref int LicenseClassId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM LocalDrivingLicenseApplications
                             WHERE LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    ApplicationId = (int)reader["ApplicationId"];
                    LicenseClassId = (int)reader["LicenseClassId"];
                }
                else
                    isFound = false;

                connection.Close();
            }
            catch (Exception ex)
            {
                throw; // Handle it later
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetLocalDrivingLicenseApplicationInfoByApplicationID(int ApplicationId, ref int LocalDrivingLicenseApplicationId, ref int LicenseClassId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM LocalDrivingLicenseApplications
                             WHERE ApplicationId = @ApplicationId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    LocalDrivingLicenseApplicationId = (int)reader["LocalDrivingLicenseApplicationId"];
                    LicenseClassId = (int)reader["LicenseClassId"];
                }
                else
                    isFound = false;

                connection.Close();
            }
            catch (Exception ex)
            {
                throw; // Handle it later
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
    
        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dt = new DataTable(); 

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
           string query = @"SELECT * FROM LocalDrivingLicenseApplications";
           // string query = @"SELECT * FROM LocalDrivingLicenseApplications_View";

            SqlCommand cmd = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw; // Handle it later
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
      
        public static int AddNewLocalDrivingLicenseApplication(int ApplicationId, int LicenseClassId)
        {
            int LocalDrivingLicenseApplicationID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
           string query = @"INSERT INTO  LocalDrivingLicenseApplications
                            (ApplicationId, LicenseClassId)
                            VALUES (@ApplicationId, @LicenseClassId);
                            SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@LicenseClassId", LicenseClassId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LocalDrivingLicenseApplicationID = insertedID;
                } 
            }
            catch (Exception ex)
            {
                throw; // Handle it later
            }
            finally
            {
                connection.Close();
            }

            return LocalDrivingLicenseApplicationID;
        }
       
        public static bool UpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationId, int ApplicationId, int LicenseClassId)
        {
            int rowsEffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
           string query = @"UPDATE  LocalDrivingLicenseApplications
                            SET ApplicationId = @ApplicationId, 
                                LicenseClassId = @LicenseClassId
                            WHERE LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@LicenseClassId", LicenseClassId);

            try
            {
                connection.Open();
                rowsEffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw; // Handle it later
            }
            finally
            {
                connection.Close();
            }

            return (rowsEffected > 0);
        }
  
        public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationId)
        {
            int rowsEffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
           string query = @"DELETE LocalDrivingLicenseApplications
                            WHERE LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);

            try
            {
                connection.Open();
                rowsEffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw; // Handle it later
            }
            finally
            {
                connection.Close();
            }

            return (rowsEffected > 0);
        }

        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationId, int TestTypeId)
        {
            bool result = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT TOP 1 TestResult FROM LocalDrivingLicenseApplications
                            INNER JOIN TestAppointments 
                            ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationId = TestAppointments.LocalDrivingLicenseApplicationId
                            INNER JOIN Tests
                            ON TestAppointments.TestAppointmentId = Tests.TestAppointmentId
                            WHERE (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId)
                            AND (TestAppointments.TestTypeId = @TestTypeId)
                            ORDER BY TestAppointments.TestAppointmentId DESC";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);
            cmd.Parameters.AddWithValue("@TestTypeId", TestTypeId);

            try
            {
                connection.Open();
                object res = cmd.ExecuteScalar();
                if(res != null && bool.TryParse(res.ToString(), out bool resl))
                {
                    result = true;
                }
            }
            catch (Exception ex) 
            {
                throw; // hanlde it later
            }
            finally { connection.Close(); }

            return result;
        }

        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationId, int TestTypeId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT TOP 1 Found = 1 FROM LocalDrivingLicenseApplications
                            INNER JOIN TestAppointments 
                            ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationId = TestAppointments.LocalDrivingLicenseApplicationId
                            INNER JOIN Tests
                            ON TestAppointments.TestAppointmentId = Tests.TestAppointmentId
                            WHERE (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId)
                            AND (TestAppointments.TestTypeId = @TestTypeId)
                            ORDER BY TestAppointments.TestAppointmentId DESC";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);
            cmd.Parameters.AddWithValue("@TestTypeId", TestTypeId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null )
                {
                    isFound = true;
                }
            }
            catch (Exception ex)
            {
                throw; // hanlde it later
            }
            finally { connection.Close(); }

            return isFound;
        }

        public static byte TotalTrialPerTest(int LocalDrivingLicenseApplicationId, int TestTypeId)
        {
            byte TotalTrialsPerTest = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT TotalTrialsPerTest FROM LocalDrivingLicenseApplications
                            INNER JOIN TestAppointments 
                            ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationId = TestAppointments.LocalDrivingLicenseApplicationId
                            INNER JOIN Tests
                            ON TestAppointments.TestAppointmentId = Tests.TestAppointmentId
                            WHERE (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId)
                            AND (TestAppointments.TestTypeId = @TestTypeId)
                            ORDER BY TestAppointments.TestAppointmentId DESC";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);
            cmd.Parameters.AddWithValue("@TestTypeId", TestTypeId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
              
                if (result != null && byte.TryParse(result.ToString(), out byte Trials))
                {
                    TotalTrialsPerTest = Trials;
                }
            }
            catch (Exception ex)
            {
                throw; // hanlde it later
            }
            finally { connection.Close(); }

            return TotalTrialsPerTest;
        }

        public static bool isThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationId, int TestTypeId)
        {
            bool isThereActiveScheduledTest = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT TOP 1 Found = 1 FROM LocalDrivingLicenseApplications
                            INNER JOIN TestAppointments 
                            ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationId = TestAppointments.LocalDrivingLicenseApplicationId
                            INNER JOIN Tests
                            ON TestAppointments.TestAppointmentId = Tests.TestAppointmentId
                            WHERE (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId)
                            AND (TestAppointments.TestTypeId = @TestTypeId)
                            ORDER BY TestAppointments.TestAppointmentId DESC";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);
            cmd.Parameters.AddWithValue("@TestTypeId", TestTypeId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                
                if (result != null)
                {
                    isThereActiveScheduledTest = true;
                }
            }
            catch (Exception ex)
            {
                throw; // hanlde it later
            }
            finally { connection.Close(); }

            return isThereActiveScheduledTest;
        }

    }
}
