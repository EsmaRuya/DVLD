using System;
using System.Data;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_DataAccess
{
    public class clsApplicationData
    {
        public static bool IsApplicationExist(int ApplicationId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT Found=1 FROM Applications 
                             WHERE ApplicationId = @ApplicationId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
        
        public static DataTable GetAllApplications()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM Applications";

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

        public static bool GetApplicationInfoByID(int ApplicationId,ref int ApplicationPersonId, ref DateTime ApplicationDate, ref int ApplicationTypeId, ref byte ApplicationStatus, ref DateTime LastStatusDate, ref float PaidFees, ref int CreatedByUserId )
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM Applications
                             WHERE ApplicationId = @ApplicationId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@ApplicationPersonId", ApplicationPersonId);
            cmd.Parameters.AddWithValue("@ApplicationTypeId", ApplicationTypeId);
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    ApplicationPersonId = (int)reader["ApplicationPersonId"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    ApplicationTypeId = (int)reader["ApplicationTypeId"];
                    ApplicationStatus = (byte)reader["ApplicationStatus"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    PaidFees = (float)reader["PaidFees"];
                    CreatedByUserId = (int)reader["CreatedByUserId"];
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
      
        public static int AddNewApplication(int ApplicationId, int ApplicationPersonId, DateTime ApplicationDate, int ApplicationTypeId,  byte ApplicationStatus,  DateTime LastStatusDate, float PaidFees, int CreatedByUserId )
        {
            int AppID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"INSERT INTO Applications
                             (ApplicationPersonId, ApplicationDate,
                             ApplicationTypeId, ApplicationStatus,
                             LastStatusDate, PaidFees, CreatedByUserId)
                             VALUES (@ApplicationPersonId, @ApplicationDate,
                             @ApplicationTypeId, @ApplicationStatus,
                             @LastStatusDate, @PaidFees, @CreatedByUserId);
                            SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@ApplicationPersonId", ApplicationPersonId);
            cmd.Parameters.AddWithValue("@ApplicationTypeId", ApplicationTypeId);
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    AppID = insertedID;
                }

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

            return AppID;
        }
      
        public static bool UpdateApplication(int ApplicationId, int ApplicationPersonId, DateTime ApplicationDate, int ApplicationTypeId,  byte ApplicationStatus,  DateTime LastStatusDate, float PaidFees, int CreatedByUserId )
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"UPDATE Applications
                             SET ApplicationPersonId = @ApplicationPersonId, 
                                 ApplicationDate = @ApplicationDate,
                                 ApplicationTypeId = @ApplicationTypeId, 
                                 ApplicationStatus = @ApplicationStatus,
                                 LastStatusDate = @LastStatusDate,
                                 PaidFees = @PaidFees,
                                 CreatedByUserId = @CreatedByUserId
                             WHERE ApplicationId = @ApplicationId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@ApplicationPersonId", ApplicationPersonId);
            cmd.Parameters.AddWithValue("@ApplicationTypeId", ApplicationTypeId);
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);

            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();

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

            return (rowsAffected > 0);
        }
     
        public static bool DeleteApplication(int ApplicationId)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"DELETE Applications
                             WHERE ApplicationId = @ApplicationId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);

            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw; // Handle it later
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static int GetActiveApplicationID(int ApplicationPersonId, int ApplicationTypeId)
        {
            int ActiveApplicationID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT ActiveApplicationID=ApplicationID FROM Applications
                            WHERE ApplicationPersonId = @ApplicationPersonId 
                            AND ApplicationTypeId = @ApplicationTypeId
                            AND ApplicationStatus = 1";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationPersonId", ApplicationPersonId);
            cmd.Parameters.AddWithValue("@ApplicationTypeId", ApplicationTypeId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int AppID))
                {
                    ActiveApplicationID = AppID;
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

            return ActiveApplicationID;
        }

        public static bool DoesPersonHaveActiveApplication(int ApplicationPersonId, int ApplicationTypeId)
        {
            return (GetActiveApplicationID(ApplicationPersonId, ApplicationTypeId) != -1);
        }

        public static int GetActiveApplicationIDforLicenseClass(int ApplicationPersonId, int ApplicationTypeId, int LicenseClassId)
        {
            int ActiveApplicationID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT ActiveApplicationID = Applications.ApplicationId
                             FROM Applications
                            INNER JOIN LocalDrivingLicenseApplications
                            ON Applications.ApplicationId = LocalDrivingLicenseApplications.ApplicationId
                            WHERE ApplicationPersonId = @ApplicationPersonId
                            AND ApplicationTypeId = @ApplicationTypeId
                            AND LocalDrivingLicenseApplications.LicenseClassId = @LicenseClassId
                            AND ApplicationStatus = 1";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationPersonId", ApplicationPersonId);
            cmd.Parameters.AddWithValue("@ApplicationTypeId", ApplicationTypeId);
            cmd.Parameters.AddWithValue("@LicenseClassId", LicenseClassId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int AppID))
                {
                    ActiveApplicationID = AppID;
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

            return ActiveApplicationID;
        }

        public static bool UpdateStatus(int ApplicationId, short NewStatus)
        {

            int rowsAffected = 0;
           
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"UPDATE Applications  
                            SET ApplicationStatus = @NewStatus, 
                                LastStatusDate = @LastStatusDate
                            WHERE ApplicationId = @ApplicationId;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@NewStatus", NewStatus);
            cmd.Parameters.AddWithValue("LastStatusDate", DateTime.Now);

            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                throw; // Handle it later
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
    }
    
}
