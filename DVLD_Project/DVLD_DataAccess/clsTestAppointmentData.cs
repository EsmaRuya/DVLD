using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsTestAppointmentData
    {
        public static bool GetTestAppointmentInfoByID(int TestAppointmentId,ref int TestTypeId, ref int LocalDrivingLicenseApplicationId, ref DateTime AppointmentDate, ref decimal PaidFees, ref int CreatedByUserId, ref bool isLocked, ref int RetakeTestApplicationId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT * FROM TestAppointments  
                             WHERE TestAppointmentId = @TestAppointmentId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TestAppointmentId", TestAppointmentId);

            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    TestTypeId = (int)reader["TestTypeId"];
                    LocalDrivingLicenseApplicationId = (int)reader["LocalDrivingLicenseApplicationId"];
                    AppointmentDate = (DateTime)reader["AppointmentDate"];
                    PaidFees = Convert.ToDecimal(reader["PaidFees"]);
                    CreatedByUserId = (int)reader["CreatedByUserId"];
                    isLocked = (bool)reader["isLocked"];
                    if (reader["RetakeTestApplicationId"] == DBNull.Value)
                        RetakeTestApplicationId = -1;
                    else
                        RetakeTestApplicationId = (int)reader["RetakeTestApplicationId"];
                }
                else isFound = false;

                reader.Close();
            }

            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return isFound;
        }

        public static bool GetLastTestAppointment (int LocalDrivingLicenseApplicationId, int TestTypeId,ref int TestAppointmentId,ref DateTime AppointmentDate,ref decimal PaidFees,ref int CreatedByUserId,ref bool isLocked,ref int RetakeTestApplicationId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT TOP 1 * FROM TestAppointments  
                             WHERE (TestTypeId = @TestTypeId)
                             AND (LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId)  
                             ORDER BY TestAppointmentId DESC";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);
            cmd.Parameters.AddWithValue("@TestTypeId", TestTypeId);

            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    TestAppointmentId = (int)reader["TestAppointmentId"];
                    AppointmentDate = (DateTime)reader["AppointmentDate"];
                    PaidFees = Convert.ToDecimal(reader["PaidFees"]);
                    CreatedByUserId = (int)reader["CreatedByUserId"];
                    isLocked = (bool)reader["isLocked"];
                    if (reader["RetakeTestApplicationId"] == DBNull.Value)
                        RetakeTestApplicationId = -1;
                    else
                        RetakeTestApplicationId = (int)reader["RetakeTestApplicationId"];
                }
                else isFound = false;

                reader.Close();
            }

            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return isFound;
        }

        public static DataTable GetAllTestAppointments()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT * FROM TestAppointments
                             ORDER BY AppointmentDate DESC";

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

        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationId, int TestTypeId)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT TestAppointmentId,
                                    AppointmentDate,
                                    PaidFees,
                                    isLocked
                             FROM TestAppointments
                             WHERE TestTypeId = @TestTypeId
                             AND LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId
                             ORDER BY TestAppointmentId DESC";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TestTypeId", TestTypeId);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);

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

        public static int AddNewTestAppointment(int TestTypeId, int LocalDrivingLicenseApplicationId, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserId, int RetakeTestApplicationId)
        {
            int TestAppointmentID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"INSERT INTO TestAppointments
                                 (TestTypeId,
                                  LocalDrivingLicenseApplicationId,
                                  AppointmentDate,
                                  PaidFees,
                                  CreatedByUserId,
                                  isLocked,
                                  RetakeTestApplicationId)
                            VALUES (@TestTypeId,
                                    @LocalDrivingLicenseApplicationId,
                                    @AppointmentDate,
                                    @PaidFees,
                                    @CreatedByUserId,
                                    0,
                                    @RetakeTestApplicationId)

                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TestTypeId", TestTypeId);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);
            cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);
            if(RetakeTestApplicationId == -1)
                cmd.Parameters.AddWithValue("@RetakeTestApplicationId", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@RetakeTestApplicationId", RetakeTestApplicationId);
            try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        TestAppointmentID = insertedID;
                    }
                }

                catch (Exception ex) { throw; }

                finally { connection.Close(); }

            return TestAppointmentID;
        }

        public static bool UpdateTestAppointment(int TestAppointmentId, int TestTypeId, int LocalDrivingLicenseApplicationId, DateTime AppointmentDate, decimal PaidFees, int CreatedByUserId, bool isLocked, int RetakeTestApplicationId)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"UPDATE TestAppointments
                             SET TestTypeId = @TestTypeId,
                                  LocalDrivingLicenseApplicationId = @LocalDrivingLicenseApplicationId,
                                  AppointmentDate = @AppointmentDate,
                                  PaidFees = @PaidFees,
                                  CreatedByUserId = @CreatedByUserId,
                                  isLocked = @isLocked,
                                  RetakeTestApplicationId = @RetakeTestApplicationId
                             WHERE TestAppointmentId = @TestAppointmentId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TestAppointmentId", TestAppointmentId);
            cmd.Parameters.AddWithValue("@TestTypeId", TestTypeId);
            cmd.Parameters.AddWithValue("@LocalDrivingLicenseApplicationId", LocalDrivingLicenseApplicationId);
            cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);
            cmd.Parameters.AddWithValue("@isLocked", isLocked);
            if(RetakeTestApplicationId == -1)
                cmd.Parameters.AddWithValue("@RetakeTestApplicationId", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@RetakeTestApplicationId", RetakeTestApplicationId);

            try
                {
                    connection.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }

                catch (Exception ex) { throw; }

                finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static int GetTestID(int TestAppointmentId)
        {
            int TestID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = @"SELECT TestId FROM Tests
                            WHERE TestAppointmentId = @TestAppointmentId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TestAppointmentId", TestAppointmentId);

            try
            {
                connection.Open();

                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int TestCount))
                {
                    TestID = TestCount;
                }
            }

            catch (Exception ex) { throw; }

            finally { connection.Close(); }

            return TestID;
        }
    }
}
