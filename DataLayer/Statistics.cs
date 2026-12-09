using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class Statistics
    {
        private  static DateTime GetDateTimeOutput(SqlCommand cmd, string name) =>
            cmd.Parameters[name].Value is DBNull ? DateTime.MinValue : Convert.ToDateTime(cmd.Parameters[name].Value);

        private  static int GetIntOutput(SqlCommand cmd, string name) =>
            cmd.Parameters[name].Value is DBNull ? 0 : Convert.ToInt32(cmd.Parameters[name].Value);

        private static SqlParameter CreateIntOuptutParameter(string name)=>
            new SqlParameter(name, SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

        public static void GetStatisticsDashboard(DateTime? fromDate,DateTime? toDate ,
            ref DateTime minDate, ref int totalTimeStudying,
            ref int totalSessions, ref int maxSessionsTime, ref int avgSessionsTime, ref int minSessionsTime,
            ref int totalShortBreaks, ref int maxShortBreaksTime, ref int avgShortBreaksTime, ref int minShortBreaksTime,
            ref int totalLongBreaks, ref int maxLongBreaksTime, ref int avgLongBreaksTime, ref int minLongBreaksTime,
            ref int totalStudyBlocks, ref int maxSessionsPerStudyBlock, ref int avgSessionsPerStudyBlock, ref int minSessionsPerStudyBlock)
        {



            using (SqlConnection sqlConnection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                var storedProcedure = @"SP_StatisticsDashboard";

                using (SqlCommand command = new SqlCommand(storedProcedure, sqlConnection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if(fromDate!= null)
                        command.Parameters.AddWithValue("@fromDate",fromDate);
                    else
                        command.Parameters.AddWithValue("@fromDate", DBNull.Value);

                    if(toDate!= null)
                        command.Parameters.AddWithValue("@toDate", toDate);
                    else
                        command.Parameters.AddWithValue("@toDate", DBNull.Value);


                    SqlParameter outputIdParam = new SqlParameter("@minDate", SqlDbType.DateTime)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputIdParam);

                    
                    command.Parameters.Add(CreateIntOuptutParameter("@totalTimeStudying"));
                    command.Parameters.Add(CreateIntOuptutParameter("@totalSessions"));
                    command.Parameters.Add(CreateIntOuptutParameter("@maxSessionTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@avgSessionTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@minSessionTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@totalShortBreaks"));
                    command.Parameters.Add(CreateIntOuptutParameter("@maxShortBreaksTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@avgShortBreaksTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@minShortBreaksTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@totoalLongBreaks"));
                    command.Parameters.Add(CreateIntOuptutParameter("@maxLongBreaksTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@avgLongBreaksTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@minLongBreaksTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@totalStudyBlocks"));
                    command.Parameters.Add(CreateIntOuptutParameter("@maxSessionsInStudyBlock"));
                    command.Parameters.Add(CreateIntOuptutParameter("@avgSessionsPerStudyBlock"));
                    command.Parameters.Add(CreateIntOuptutParameter("@minSessionsInStudyBlock"));



                    try
                    {
                        sqlConnection.Open();

                        var exc = command.ExecuteNonQuery();


                        // Execute after opening connection (and close any SqlDataReader first if used)
                        command.ExecuteNonQuery();

                       

                        // Usage after command.ExecuteNonQuery();
                        minDate = GetDateTimeOutput(command, "@minDate");
                        totalTimeStudying = GetIntOutput(command, "@totalTimeStudying");
                        totalSessions = GetIntOutput(command, "@totalSessions");
                        maxSessionsTime = GetIntOutput(command, "@maxSessionTime");
                        avgSessionsTime = GetIntOutput(command, "@avgSessionTime");
                        minSessionsTime = GetIntOutput(command, "@minSessionTime");
                        totalShortBreaks = GetIntOutput(command, "@totalShortBreaks");
                        maxShortBreaksTime = GetIntOutput(command, "@maxShortBreaksTime");
                        avgShortBreaksTime = GetIntOutput(command, "@avgShortBreaksTime");
                        minShortBreaksTime = GetIntOutput(command, "@minShortBreaksTime");
                        totalLongBreaks = GetIntOutput(command, "@totoalLongBreaks");
                        maxLongBreaksTime = GetIntOutput(command, "@maxLongBreaksTime");
                        avgLongBreaksTime = GetIntOutput(command, "@avgLongBreaksTime");
                        minLongBreaksTime = GetIntOutput(command, "@minLongBreaksTime");
                        totalStudyBlocks = GetIntOutput(command, "@totalStudyBlocks");
                        maxSessionsPerStudyBlock = GetIntOutput(command, "@maxSessionsInStudyBlock");
                        avgSessionsPerStudyBlock = GetIntOutput(command, "@avgSessionsPerStudyBlock");
                        minSessionsPerStudyBlock = GetIntOutput(command, "@minSessionsInStudyBlock");


                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't get the statistics dashboard cuz " + ex.Message);
                    }


                }

            }





        }
    }
}
