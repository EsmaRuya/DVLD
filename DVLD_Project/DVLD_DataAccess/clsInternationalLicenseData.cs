using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public class clsInternationalLicenseData
    {
        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT InternationalLicenseId,
                                    ApplicationId,
                                    DriverId,
                                    IssuedUsingLocalLicenseId,
                                    IssueDate,
                                    ExpirationDate,
                                    isActive,
                             FROM InternationalLicenses
                             ORDER BY isActive, ExpirationDate DESC;";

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
        
        public static DataTable GetDriverInternationalLicenses(int DriverId)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT InternationalLicenseId,
                                    ApplicationId,
                                    IssuedUsingLocalLicenseId,
                                    IssueDate,
                                    ExpirationDate,
                                    isActive,
                             FROM InternationalLicenses
                             WHERE DriverId = @DriverId
                             ORDER BY ExpirationDate DESC;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@DriverId", DriverId);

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
      
        public static int GetActiveInternationalLicenseIDByDriverID(int DriverId)
        {
            int internationalLicenseID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT TOP 1 InternationalLicenseId
                             FROM InternationalLicenses
                             WHERE DriverId = @DriverId
                             AND GetDate() BETWEEN IssueDate AND ExpirationDate
                             ORDER BY ExpirationDate DESC;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@DriverId", DriverId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if(result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    internationalLicenseID = insertedID;
                }
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return internationalLicenseID;
        }

        public static bool GetInternationalLicenseInfoByID(int InternationalLicenseId, ref int ApplicationId, ref int DriverId, ref int IssuedUsingLocalLicenseId, ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool isActive, ref int CreatedByUserId )
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM InternationalLicenses
                             WHERE InternationalLicenseId = @InternationalLicenseId";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@InternationalLicenseId", InternationalLicenseId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    ApplicationId = (int)reader["ApplicationId"];
                    DriverId = (int)reader["DriverId"];
                    IssuedUsingLocalLicenseId = (int)reader["IssuedUsingLocalLicenseId"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    isActive = (bool)reader["isActive"];
                    CreatedByUserId = (int)reader["CreatedByUserId"];
                }
                else { isFound = false; }

                reader.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return isFound;
        }
        
        public static int AddNewInternationalLicense(int ApplicationId, int DriverId, int IssuedUsingLocalLicenseId, DateTime IssueDate, DateTime ExpirationDate, bool isActive, int CreatedByUserId )
        {
            int InternationalLicenseId = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            // Deactivate previous international licenses, then add new.
            string query = @"UPDATE InternationalLicenses 
                             SET isActive = 0
                             WHERE DriverId = @DriverId;

                             INSERT INTO InternationalLicenses
                             (ApplicationId, DriverId, IssuedUsingLocalLicenseId, IssueDate, ExpirationDate, isActive, CreatedByUserId)
                             VALUES  (@ApplicationId, @DriverId, @IssuedUsingLocalLicenseId, @IssueDate, @ExpirationDate, @isActive, @CreatedByUserId)
                             SELECT SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@DriverId", DriverId);
            cmd.Parameters.AddWithValue("@IssuedUsingLocalLicenseId", IssuedUsingLocalLicenseId);
            cmd.Parameters.AddWithValue("@IssueDate", IssueDate);
            cmd.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            cmd.Parameters.AddWithValue("@isActive", isActive);
            cmd.Parameters.AddWithValue("@CreatedByUserId", CreatedByUserId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if(result == null && int.TryParse(result.ToString(), out int insertedID))
                {
                    InternationalLicenseId = insertedID;
                }
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return InternationalLicenseId;
        }
      
        public static bool UpdateInternationalLicense(int InternationalLicenseId, int ApplicationId, int DriverId, int IssuedUsingLocalLicenseId, DateTime IssueDate, DateTime ExpirationDate, bool isActive, int CreatedByUserId )
        {
            int rowsAffected = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"UPDATE InternationalLicenses
                             SET ApplicationId = @ApplicationId,
                                 DriverId = @DriverId,
                                 IssuedUsingLocalLicenseId = @IssuedUsingLocalLicenseId,
                                 IssueDate = @IssueDate,
                                 ExpirationDate = @ExpirationDate,
                                 isActive = @isActive,
                                 CreatedByUserId = @CreatedByUserId
                             WHERE InternationalLicenseId = @InternationalLicenseId;";

            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@InternationalLicenseId", InternationalLicenseId);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@DriverId", DriverId);
            cmd.Parameters.AddWithValue("@IssuedUsingLocalLicenseId", IssuedUsingLocalLicenseId);
            cmd.Parameters.AddWithValue("@IssueDate", IssueDate);
            cmd.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            cmd.Parameters.AddWithValue("@isActive", isActive);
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
    }
}
