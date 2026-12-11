using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public  class clsLicenseClassData
    {
        public static DataTable GetAllLicenseClasses()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM LicenseClasses
                             ORDER BY ClassName";
            SqlCommand cmd = new SqlCommand(query, connection);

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

        public static bool GetLicenseClassInfoByID(int LicenseClassId, ref string ClassName, ref string ClassDescription, ref byte MinimumAllowedAge, ref byte DefaultValiditingLength, ref decimal ClassFees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM LicenseClasses
                             WHERE LicenseClassId = @LicenseClassId";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LicenseClassId", LicenseClassId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
               
                if(reader.Read())
                {
                    isFound = true;
                    ClassName = (string)reader["ClassName"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValiditingLength = (byte)reader["DefaultValiditingLength"];
                    ClassFees = Convert.ToDecimal(reader["DefaultValiditingLength"]);
                }
                else
                    isFound = false;

                connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return isFound;
        }

        public static bool GetLicenseClassInfoByClassName(string ClassName, ref int LicenseClassId,  ref string ClassDescription, ref byte MinimumAllowedAge, ref byte DefaultValiditingLength, ref decimal ClassFees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = @"SELECT * FROM LicenseClasses
                             WHERE ClassName = @ClassName";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ClassName", ClassName);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    LicenseClassId = (int)reader["LicenseClassId"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValiditingLength = (byte)reader["DefaultValiditingLength"];
                    ClassFees = Convert.ToDecimal(reader["DefaultValiditingLength"]);
                }
                else
                    isFound = false;

                connection.Close();
            }
            catch (Exception ex) { throw; }
            finally { connection.Close(); }

            return isFound;
        }
    }
}
