using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class StudySessions
    {
       
        public static int AddNewStudySession(int StudyBlockID,DateTime StartTime)
        {
            int newID = -1;

            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var query = @"insert into StudySessions (StartTime, StudyBlockID) values(@StartTime,@StudyBlockID);
                Select Scope_Identity();";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("StartTime", StartTime);
                    cmd.Parameters.AddWithValue("StudyBlockID", StudyBlockID);



                    try
                    {
                        sqlConnection.Open();

                        var ID = cmd.ExecuteScalar();

                        int.TryParse(ID.ToString(), out newID);

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't Add the study session cuz " + ex.Message);
                    }


                }

            }

            return newID;
        }


        public static bool UpdateEndTimeStudySession(int sessionID,DateTime EndTime,int SessionTime)
        {

            bool isUpdated = false;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var query = @"Update StudySessions
            set EndTime=@EndTime,
                SessionTime=@SessionTime
            where ID=@sessionID";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("sessionID", sessionID);
                    cmd.Parameters.AddWithValue("EndTime", EndTime);
                    cmd.Parameters.AddWithValue("SessionTime", SessionTime);

                    try
                    {
                        sqlConnection.Open();

                        isUpdated = cmd.ExecuteNonQuery() > 0;

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't Update the study Session cuz " + ex.Message);
                    }


                }

            }

            return isUpdated;
        }


        public static DataTable GetAllStudySessions()
        {
            DataTable dt = new DataTable();
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var storedProcedure = @"SP_SessionsHistory";

                using (SqlCommand cmd = new SqlCommand(storedProcedure, sqlConnection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;


                    try
                    {
                        sqlConnection.Open();

                        var reader = cmd.ExecuteReader();

                        if (reader != null)
                        {
                            dt.Load(reader);
                        }

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't get the study Sessions cuz " , ex);
                    }


                }

            }


            return dt;
        }

    }
}
