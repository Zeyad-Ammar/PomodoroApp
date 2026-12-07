using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class StudyBlocks
    {
        public static int AddNewStudyBlock(DateTime StartTime)
        {
            int newID = -1;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var query = @"insert into StudyBlocks (StartTime) values (@StartTime);
                select Scope_Identity();";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("StartTime", StartTime);

                    try
                    {
                        sqlConnection.Open();

                        var ID=cmd.ExecuteScalar();
                        int.TryParse(ID.ToString(),out newID);
                    }
                    catch (Exception ex) {
                        throw new Exception("Can't add new study block cuz " + ex.Message);
                    }


                }

            }


            return newID;
        }

        public static bool UpdateStudyBlockEndTime(int ID,DateTime EndTime)
        {
            bool isUpdated = false;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var query = @"Update StudyBlocks
                        set EndTime=@EndTime
                        where ID=@ID";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("ID", ID);
                    cmd.Parameters.AddWithValue("EndTime", EndTime);

                    try
                    {
                        sqlConnection.Open();

                         isUpdated = cmd.ExecuteNonQuery() > 0 ;

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't Update the study block cuz " + ex.Message);
                    }


                }

            }


            return isUpdated;
        }


        public static DataTable GetAllStudyBlocks()
        {
            DataTable dt = new DataTable();
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var storedProcedure = @"SP_GetAllStudyBlocks";

                using (SqlCommand cmd = new SqlCommand(storedProcedure, sqlConnection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                   

                    try
                    {
                        sqlConnection.Open();

                        var reader = cmd.ExecuteReader();

                        if (reader != null) { 
                            dt.Load(reader);
                        }

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't get the study blocks cuz " + ex.Message);
                    }


                }

            }


            return dt;
        }
    }
}
