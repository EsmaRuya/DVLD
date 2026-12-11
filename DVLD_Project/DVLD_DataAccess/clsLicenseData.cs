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

        public static bool GetLicenseInfoByID(int LicenseId, ref int ApplicationId, ref int DriverId, ref int LicenseClassId, ref DateTime IssueDate, ref DateTime ExpiredDate, ref string Notes, ref float PaidFees, ref bool isActive, ref byte IssueReason, ref int CreatedByUserID)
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
                    PaidFees = Convert.ToSingle(reader["PaidFees"]);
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

                if (result != null)
                    LicenseId = 0;

                connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return LicenseId;
        }

        // All licenses that a driver has
        public static DataTable GetDriverLicenses(int DriverId)
        {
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

    }
}
