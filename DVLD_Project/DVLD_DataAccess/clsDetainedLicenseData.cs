using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsDetainedLicenseData
    {
        public static bool GetDetainedLicenseInfoByID(int DetainedId, ref int LicenseId, ref DateTime DetainedDate, ref decimal FineFees, ref int CreatedByUserId, ref bool isReleased, ref DateTime ReleaseDate, ref int ReleasedByUserId, ref int ReleasedApplicationId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM DetainedLicenses
                             WHERE DetainedId = @DetainedId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@DetainedId", DetainedId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if(reader.Read())
                {
                    isFound = true;

                    LicenseId = (int)reader["LicenseId"];
                    DetainedDate = (DateTime)reader["DetainedDate"];
                    FineFees = Convert.ToDecimal(reader["FineFees"]);
                    CreatedByUserId = (int)reader["CreatedByUserId"];
                    isReleased = (bool)reader["isReleased"];
                    
                    if (reader["ReleaseDate"] == DBNull.Value)
                        ReleaseDate = DateTime.MaxValue;
                    else
                        ReleaseDate = (DateTime)reader["ReleaseDate"];
                   
                    if (reader["ReleasedByUserId"] == DBNull.Value)
                        ReleasedByUserId = -1;
                    else
                        ReleasedByUserId = (int)reader["ReleasedByUserId"];
                   
                    if (reader["ReleasedApplicationId"] == DBNull.Value)
                        ReleasedApplicationId = -1;
                    else
                        ReleasedApplicationId = (int)reader["ReleasedByUserId"];
                }
                else { isFound = false; }
                
                reader.Close();
            }
            catch(Exception ex) { throw; }
            finally { connection.Close(); }

            return isFound;
        }

        public static bool GetDetainedLicenseInfoByLicenseID(int LicenseId, ref int DetainedId, ref DateTime DetainedDate, ref decimal FineFees, ref int CreatedByUserId, ref bool isReleased, ref DateTime ReleaseDate, ref int ReleasedByUserId, ref int ReleasedApplicationId)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM DetainedLicenses
                             WHERE LicenseId = @LicenseId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LicenseId", LicenseId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    DetainedId = (int)reader["DetainedId"];
                    DetainedDate = (DateTime)reader["DetainedDate"];
                    FineFees = Convert.ToDecimal(reader["FineFees"]);
                    CreatedByUserId = (int)reader["CreatedByUserId"];
                    isReleased = (bool)reader["isReleased"];

                    if (reader["ReleaseDate"] == DBNull.Value)
                        ReleaseDate = DateTime.MaxValue;
                    else
                        ReleaseDate = (DateTime)reader["ReleaseDate"];

                    if (reader["ReleasedByUserId"] == DBNull.Value)
                        ReleasedByUserId = -1;
                    else
                        ReleasedByUserId = (int)reader["ReleasedByUserId"];

                    if (reader["ReleasedApplicationId"] == DBNull.Value)
                        ReleasedApplicationId = -1;
                    else
                        ReleasedApplicationId = (int)reader["ReleasedByUserId"];
                }
                else { isFound = false; }

                reader.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return isFound;
        }

        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM DetainedLicenses
                             ORDER BY isReleased";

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
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return dt;
        }
        public static int AddNewDetainedLicense(int LicenseId, DateTime DetainedDate, decimal FineFees, int CreatedByUserId)
        {
            int DetainedId = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"INSERT INTO DetainedLicenses
                             (LicenseId, DetainedDate, FineFees, CreatedByUserId, isReleased)
                             VALUES (@LicenseId, @DetainedDate, @FineFees, @CreatedByUserId, 0);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LicenseId", LicenseId);
            cmd.Parameters.AddWithValue("@DetainedDate", DetainedDate);
            cmd.Parameters.AddWithValue("@FineFees", FineFees);
            cmd.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    DetainedId = insertedID;
                }

                connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return DetainedId;
        }

        public static bool UpdateDetainedLicense(int DetainedId, int LicenseId, DateTime DetainedDate, decimal FineFees, int CreatedByUserId)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"UPDATE DetainedLicenses
                             SET LicenseId = @LicenseId,
                                 DetainedDate = @DetainedDate, 
                                 FineFees = @FineFees, 
                                 CreatedByUserId = @CreatedByUserId
                             WHERE DetainedId = @DetainedId;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@DetainedId", DetainedId);
            cmd.Parameters.AddWithValue("@LicenseId", LicenseId);
            cmd.Parameters.AddWithValue("@DetainedDate", DetainedDate);
            cmd.Parameters.AddWithValue("@FineFees", FineFees);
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

        public static bool ReleaseDetainedLicense(int DetainedId, int ReleasedByUserId, int ReleasedApplicationId)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"UPDATE DetainedLicenses
                             SET isReleased = 1,
                                 ReleaseDate = @ReleaseDate, 
                                 ReleasedApplicationId = @ReleasedApplicationId
                             WHERE DetainedId = @DetainedId;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@DetainedId", DetainedId);
            cmd.Parameters.AddWithValue("@ReleaseDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@ReleasedApplicationId", ReleasedApplicationId);

            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static bool isLicenseDetained(int LicenseId)
        {
            bool isDtained = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT isDetained = 1 FROM DetainedLicenses
                             WHERE LicenseId = @LicenseId
                             AND isReleased = 0";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LicenseId", LicenseId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    isDtained = Convert.ToBoolean(result);
                }
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return isDtained;
        }
    }
}
