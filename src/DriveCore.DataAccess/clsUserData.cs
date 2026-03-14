using System;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Diagnostics;
namespace DriveCore.DataAccess
{
    public class ClsUserData
    {

        public static DataTable GetAllUsers()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);

            string query = @"SELECT  Users.UserID, Users.PersonID,
                            FullName = People.FirstName + ' ' + People.SecondName + ' ' + ISNULL( People.ThirdName,'') +' ' + People.LastName,
                             Users.UserName, Users.IsActive
                             FROM  Users INNER JOIN
                                    People ON Users.PersonID = People.PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
                }

                reader.Close();


            }

            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static int AddNewUser(int PersonID, string UserName,
              string Password, bool IsActive)
        {
            //this function will return the new person id if succeeded and -1 if not.
            int UserID = -1;

            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);

            string query = @"INSERT INTO Users (PersonID,UserName,Password,IsActive)
                             VALUES (@PersonID, @UserName,@Password,@IsActive);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    UserID = insertedID;
                }
            }

            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);
            }

            finally
            {
                connection.Close();
            }

            return UserID;
        }

        public static bool UpdateUser(int UserID, int PersonID, string UserName,
          string Password, bool IsActive)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);

            string query = @"Update  Users  
                            set PersonID = @PersonID,
                                UserName = @UserName,
                                Password = @Password,
                                IsActive = @IsActive
                                where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
        public static bool GetUserInfoByUsernameAndPassword(string UserName, string Password,
          ref int UserID, ref int PersonID, ref bool IsActive)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);

            string query = "SELECT * FROM Users WHERE UserName = @Username and Password=@Password;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Username", UserName);
            command.Parameters.AddWithValue("@Password", Password);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];


                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);

                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool IsUsersExisted(int UserID)
        {
            bool Isexisted = false;
            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);
            string query = @"Select x=1 from Users Where UserID = @UserID";

            SqlCommand command = new SqlCommand(@query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                Isexisted = reader.HasRows;

            }
            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);
                Isexisted = false;
            }
            finally
            {
                connection.Close();
            }

            return Isexisted;
        }
        public static bool IsUserExist(string UserName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);

            string query = "SELECT Found=1 FROM Users WHERE UserName = @UserName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {

                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);

            string query = "SELECT Found=1 FROM Users WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
        public static bool GetUserInfoByUserID(int UserID, ref int PersonID, ref string UserName,
           ref string Password, ref bool IsActive)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);

            string query = "SELECT * FROM Users WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];


                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);

                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static bool GetUserInfoByPersonID(ref int UserID, int PersonID, ref string UserName,
           ref string Password, ref bool IsActive)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);

            string query = "SELECT * FROM Users WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];


                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);

                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static bool DeleteUser(int UserID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);

            string query = @"Delete Users 
                                where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);
            }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public static bool ChangePassword(int UserID, string NewPassword)
        {
            int NumEfectedRow = 0;
            SqlConnection connection = new SqlConnection(ClsDataAccessSetings.ConnectionString);
            string query = "Update users set Password = NewPassword Where UserID = @UserID;  ";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@UserID", UserID);
            cmd.Parameters.AddWithValue("@NewPassword", NewPassword);


            try
            {
                connection.Open();

                NumEfectedRow = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                string erorr = ex.ToString();
                string sourceNam = "DVLD system";

                if (!EventLog.SourceExists(sourceNam))
                {
                    EventLog.CreateEventSource(sourceNam, "Application");
                }


                EventLog.WriteEntry(sourceNam, erorr, EventLogEntryType.Error);
            }
            finally
            {

                connection.Close();

            }

            return (NumEfectedRow > 0);

        }




    }

}

