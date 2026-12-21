using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class Breaks
    {
        public static async Task<int> AddNewBreakAsync(int SessionID,DateTime StartTime,bool isLongBreak)
        {
            int newID = -1;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var query = @"insert into Breaks (StartTime,SessionID,IsLongBreak) values (@StartTime,@SessionID,@IsLongBreak);
                select Scope_Identity();";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("StartTime", StartTime);
                    cmd.Parameters.AddWithValue("SessionID", SessionID);
                    cmd.Parameters.AddWithValue("IsLongBreak", isLongBreak);



                    try
                    {
                        await sqlConnection.OpenAsync();

                        var ID =await  cmd.ExecuteScalarAsync();
                        int.TryParse(ID.ToString(), out newID);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't add new Break cuz " + ex.Message);
                    }


                }

            }


            return newID;
        }

        public static async Task<bool> UpdateBreakEndTimeAsync(int ID, DateTime EndTime,int BreakTime)
        {
            bool isUpdated = false;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var query = @"Update Breaks
                        set EndTime=@EndTime,
                            BreakTime=@BreakTime
                        where ID=@ID";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("ID", ID);
                    cmd.Parameters.AddWithValue("EndTime", EndTime);
                    cmd.Parameters.AddWithValue("BreakTime", BreakTime);


                    try
                    {
                        await sqlConnection.OpenAsync();

                        isUpdated = await cmd.ExecuteNonQueryAsync() > 0;
                        
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't Update the Break cuz " + ex.Message);
                    }


                }

            }


            return isUpdated;
        }

        public static async Task<DataTable> GetAllBreaksAsync(int pageNumber, int rowsInPage)
        {
            DataTable dt = new DataTable();
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var storedProcedure = @"SP_BreaksHistory";

                using (SqlCommand cmd = new SqlCommand(storedProcedure, sqlConnection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@NumberOfRows", rowsInPage);


                    try
                    {
                        await sqlConnection.OpenAsync();

                        var reader =await cmd.ExecuteReaderAsync();

                        if (reader != null)
                        {
                            dt.Load(reader);
                        }

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't get the Breaks cuz ", ex);
                    }


                }

            }


            return dt;
        }

        public static async Task<int> CountRowsInBreaksTable()
        {
            int count = -1;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var query = @"select count(*) from Breaks";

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
                        throw new Exception("Can't count rows of Breaks table cuz " + ex.Message);
                    }


                }

            }


            return count;
        }

    }
}
