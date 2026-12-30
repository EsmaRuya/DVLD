using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DVLD_DataAccess
{
    public class clsLicenseData
    {
        public static DataTable GetAllLicenses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM Licenses";
            SqlCommand cmd = new SqlCommand(query, connection);

            try
            {
                connection.Open();
               SqlDataReader reader = cmd.ExecuteReader();
                if(reader.HasRows)
                {
                    dt.Load(reader);
                }

                connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return dt;
        }

        public static bool GetLicenseInfoByID(int LicenseId, ref int ApplicationId, ref int DriverId, ref int LicenseClassId, ref DateTime IssueDate, ref DateTime ExpiredDate, ref string Notes, ref decimal PaidFees, ref bool isActive, ref byte IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM Licenses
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

                    ApplicationId = (int)reader["ApplicationId"];
                    DriverId = (int)reader["DriverId"];
                    LicenseClassId = (int)reader["LicenseClassId"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpiredDate = (DateTime)reader["ExpiredDate"];
                    PaidFees = Convert.ToDecimal(reader["PaidFees"]);
                    isActive = (bool)reader["isActive"];
                    IssueReason = (byte)reader["IssueReason"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    if (reader["Notes"] == DBNull.Value)
                        Notes = "";
                    else
                        Notes = (string)reader["Notes"];
                }
                else
                    isFound = false;
               
                connection.Close();
            }
            catch(Exception ex) { throw; }
            finally { connection.Close(); }

            return isFound;
        }

        public static int GetActiveLicenseIDByPersonID(int PersonId, int LicenseClassId)
        {
            int LicenseId = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT Licenses.LicenseId FROM Licenses
                             INNER JOIN Drivers ON Licenses.DriverId = Drivers.DriverId
                             WHERE Licenses.LicenseClassId = @LicenseClassId
                             AND Drivers.PersonId = @PersonId
                             AND isActive = 1";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PersonId", PersonId);
            cmd.Parameters.AddWithValue("@LicenseClassId", LicenseClassId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insretedID))
                    LicenseId = insretedID;

                connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return LicenseId;
        }
    
        public static DataTable GetDriverLicenses(int DriverId)
        {
            // All licenses that a driver has 

            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT Licenses.LicenseId,
                                    ApplicationId,
                                    LicenseClasses.ClassName
                                    Licenses.IssueDate,
                                    Licenses.ExpiredDate,
                                    Licenses.isActive
                             FROM Licenses
                             INNER JOIN LicenseClasses 
                             ON Licenses.LincenseClass = LincenseClasses.LicenseClassId
                             WHERE DriverId = @DriverId
                             ORDER BY isActive DESC, ExpiredDate DESC";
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

                connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return dt;
        }

        public static bool DeactivateLicense(int LicenseId)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"UPDATE Licenses
                             SET isActive = 0
                             WHERE LicenseId = @LicenseId";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LicenseId", LicenseId);

            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();

                connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }


            return (rowsAffected > 0);
        }

        public static int AddNewLicense(int ApplicationId, int DriverId, int LicenseClassId, DateTime IssueDate, DateTime ExpiredDate, string Notes, decimal PaidFees, bool isActive, byte IssueReason, int CreatedByUserID)
        {
            int LicenseID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"INSERT INTO Licenses
                            (ApplicationId, DriverId, LicenseClassId, IssueDate, ExpiredDate,
                             Notes, PaidFees, isActive, IssueReason, CreatedByUserID)
                            VALUES (@ApplicationId, @DriverId, @LicenseClassId, @IssueDate, @ExpiredDate,
                                    @Notes, @PaidFees, @isActive, @IssueReason, @CreatedByUserID);
                            SELECT SCOPE_IDENTITY();";
            
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@DriverId", DriverId);
            cmd.Parameters.AddWithValue("@LicenseClassId", LicenseClassId);
            cmd.Parameters.AddWithValue("@IssueDate", IssueDate);
            cmd.Parameters.AddWithValue("@ExpiredDate", ExpiredDate);
            cmd.Parameters.AddWithValue("@Notes", Notes);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@isActive", isActive);
            cmd.Parameters.AddWithValue("@IssueReason", IssueReason);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                object result = cmd.ExecuteScalar();
                if(result != null && int.TryParse(result.ToString(), out int insertedID))
                { LicenseID = insertedID; }

                connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return LicenseID; 
        }

        public static bool UpdateLicense(int LicenseID, int ApplicationId, int DriverId, int LicenseClassId, DateTime IssueDate, DateTime ExpiredDate, string Notes, decimal PaidFees, bool isActive, byte IssueReason, int CreatedByUserID)
        {
            int rowsEffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"UPDATE Licenses
                            SET ApplicationId = @ApplicationId,
                                DriverId= @DriverId, 
                                LicenseClassId = @LicenseClassId,
                                IssueDate = @IssueDate,
                                ExpiredDate = @ExpiredDate,
                                Notes = @Notes,
                                PaidFees = @PaidFees,
                                isActive = @isActive,
                                IssueReason = @IssueReason,
                                CreatedByUserID = @CreatedByUserID
                            WHERE LicenseID = @LicenseID";
            
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LicenseID", LicenseID);
            cmd.Parameters.AddWithValue("@ApplicationId", ApplicationId);
            cmd.Parameters.AddWithValue("@DriverId", DriverId);
            cmd.Parameters.AddWithValue("@LicenseClassId", LicenseClassId);
            cmd.Parameters.AddWithValue("@IssueDate", IssueDate);
            cmd.Parameters.AddWithValue("@ExpiredDate", ExpiredDate);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@isActive", isActive);
            cmd.Parameters.AddWithValue("@IssueReason", IssueReason);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            if(Notes == "")
                cmd.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Notes", Notes);

            try
            {
                connection.Open();
                rowsEffected = cmd.ExecuteNonQuery();
                // connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return (rowsEffected > 0); 
        }
    }
}
