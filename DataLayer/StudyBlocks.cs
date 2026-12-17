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
        public static async Task<int> AddNewStudyBlockAsync(DateTime StartTime)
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
                        await sqlConnection.OpenAsync();

                        var ID= await cmd.ExecuteScalarAsync();
                        int.TryParse(ID.ToString(),out newID);
                    }
                    catch (Exception ex) {
                        throw new Exception("Can't add new study block cuz " + ex.Message);
                    }


                }

            }


            return newID;
        }

        public static async Task<bool> UpdateStudyBlockEndTimeAsync(int ID,DateTime EndTime)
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
                        await sqlConnection.OpenAsync();

                         isUpdated =await cmd.ExecuteNonQueryAsync() > 0 ;

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't Update the study block cuz " + ex.Message);
                    }


                }

            }


            return isUpdated;
        }


        public static async Task<DataTable> GetAllStudyBlocksAsync(int pageNumber,int rowsInPage)
        {
            DataTable dt = new DataTable();
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var storedProcedure = @"SP_GetAllStudyBlocks";

                using (SqlCommand cmd = new SqlCommand(storedProcedure, sqlConnection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@NumberOfRows", rowsInPage);

                    try
                    {
                        await sqlConnection.OpenAsync();

                        var reader =await cmd.ExecuteReaderAsync();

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


        public static async Task<int> CountRowsInStudyBlocksTable()
        {
            int count = -1;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var query = @"select count(*) from StudyBlocks";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    

                    try
                    {
                        await sqlConnection.OpenAsync();

                        var ret = await cmd.ExecuteScalarAsync();
                        int.TryParse(ret.ToString(), out count);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't count rows of study block table cuz " + ex.Message);
                    }


                }

            }


            return count;
        }

    }
}
