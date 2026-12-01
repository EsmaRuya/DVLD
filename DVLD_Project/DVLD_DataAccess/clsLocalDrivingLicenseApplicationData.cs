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


    }
}
