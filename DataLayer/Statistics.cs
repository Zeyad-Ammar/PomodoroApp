using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{

    public class StatisticsDTO
    {

        public DateTime minDate { get; set; }
        public int totalTimeStudying { get; set; }
        public int totalSessions { get; set; }
        public int maxSessionsTime { get; set; }
        public int avgSessionsTime { get; set; }
        public int minSessionsTime { get; set; }
        public int totalShortBreaks { get; set; }
        public int maxShortBreaksTime { get; set; }
        public int avgShortBreaksTime { get; set; }
        public int minShortBreaksTime { get; set; }
        public int totalLongBreaks { get; set; }
        public int maxLongBreaksTime { get; set; }
        public int avgLongBreaksTime { get; set; }
        public int minLongBreaksTime { get; set; }
        public int totalStudyBlocks { get; set; }
        public int maxSessionsPerStudyBlock { get; set; }
        public int avgSessionsPerStudyBlock { get; set; }
        public int minSessionsPerStudyBlock { get; set; }

    }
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

        public static async Task<StatisticsDTO>  GetStatisticsDashboardAsync(DateTime? fromDate,DateTime? toDate)
        {

            var retObj = new StatisticsDTO();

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
                    command.Parameters.Add(CreateIntOuptutParameter("@totalLongBreaks"));
                    command.Parameters.Add(CreateIntOuptutParameter("@maxLongBreaksTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@avgLongBreaksTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@minLongBreaksTime"));
                    command.Parameters.Add(CreateIntOuptutParameter("@totalStudyBlocks"));
                    command.Parameters.Add(CreateIntOuptutParameter("@maxSessionsInStudyBlock"));
                    command.Parameters.Add(CreateIntOuptutParameter("@avgSessionsPerStudyBlock"));
                    command.Parameters.Add(CreateIntOuptutParameter("@minSessionsInStudyBlock"));



                    try
                    {
                        await sqlConnection.OpenAsync();

                        var exc =await command.ExecuteNonQueryAsync();


                       retObj.minDate = GetDateTimeOutput(command, "@minDate");
                       retObj.totalTimeStudying = GetIntOutput(command, "@totalTimeStudying");
                       retObj.totalSessions = GetIntOutput(command, "@totalSessions");
                       retObj.maxSessionsTime = GetIntOutput(command, "@maxSessionTime");
                       retObj.avgSessionsTime = GetIntOutput(command, "@avgSessionTime");
                       retObj.minSessionsTime = GetIntOutput(command, "@minSessionTime");
                       retObj.totalShortBreaks = GetIntOutput(command, "@totalShortBreaks");
                       retObj.maxShortBreaksTime = GetIntOutput(command, "@maxShortBreaksTime");
                       retObj.avgShortBreaksTime = GetIntOutput(command, "@avgShortBreaksTime");
                       retObj.minShortBreaksTime = GetIntOutput(command, "@minShortBreaksTime");
                       retObj.totalLongBreaks = GetIntOutput(command, "@totalLongBreaks");
                       retObj.maxLongBreaksTime = GetIntOutput(command, "@maxLongBreaksTime");
                       retObj.avgLongBreaksTime = GetIntOutput(command, "@avgLongBreaksTime");
                       retObj.minLongBreaksTime = GetIntOutput(command, "@minLongBreaksTime");
                       retObj.totalStudyBlocks = GetIntOutput(command, "@totalStudyBlocks");
                       retObj.maxSessionsPerStudyBlock = GetIntOutput(command, "@maxSessionsInStudyBlock");
                       retObj.avgSessionsPerStudyBlock = GetIntOutput(command, "@avgSessionsPerStudyBlock");
                       retObj.minSessionsPerStudyBlock = GetIntOutput(command, "@minSessionsInStudyBlock");


                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Can't get the statistics dashboard " , ex);
                    }


                }

            }

            return retObj;



        }
    }
}
