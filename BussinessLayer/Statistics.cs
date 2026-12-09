using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLayer
{
    public class Statistics
    {
        public DateTime? fromDate { get; private set; }
        public DateTime? toDate { get; private set; }

        public DateTime minDate { get; private set; }
        public int totalTimeStudying { get; private set; }

        public int totalSessions { get; private set; }
        public int maxSessionTime { get; private set; }
        public int avgSessionTime { get; private set; }
        public int minSessionTime { get; private set; }

        public int totalShortBreaks { get; private set; }
        public int maxShortBreaksTime { get; private set; }
        public int avgShortBreaksTime { get; private set; }
        public int minShortBreaksTime { get; private set; }

        public int totalLongBreaks { get; private set; }
        public int maxLongBreaksTime { get; private set; }
        public int avgLongBreaksTime { get; private set; }
        public int minLongBreaksTime { get; private set; }

        public int totalStudyBlocks { get; private set; }
        public int maxSessionsInStudyBlock { get; private set; }
        public int avgSessionsPerStudyBlock { get; private set; }
        public int minSessionsInStudyBlock { get; private set; }



        public static Statistics GetStatisticsDashboardData(DateTime? fromDate = null, DateTime? toDate = null)
        {

            DateTime minDate = DateTime.Now;
            int totalTimeStudying = 0,
             totalSessions = 0, maxSessionsTime = 0, avgSessionsTime = 0, minSessionsTime = 0,
             totalShortBreaks = 0, maxShortBreaksTime = 0, avgShortBreaksTime = 0, minShortBreaksTime = 0,
             totalLongBreaks = 0, maxLongBreaksTime = 0, avgLongBreaksTime = 0, minLongBreaksTime = 0,
             totalStudyBlocks = 0, maxSessionsPerStudyBlock = 0, avgSessionsPerStudyBlock = 0, minSessionsPerStudyBlock = 0;
            {
                DataLayer.Statistics.GetStatisticsDashboard(fromDate, toDate, ref minDate, ref totalTimeStudying,
            ref totalSessions, ref maxSessionsTime, ref avgSessionsTime, ref minSessionsTime,
            ref totalShortBreaks, ref maxShortBreaksTime, ref avgShortBreaksTime, ref minShortBreaksTime,
            ref totalLongBreaks, ref maxLongBreaksTime, ref avgLongBreaksTime, ref minLongBreaksTime,
            ref totalStudyBlocks, ref maxSessionsPerStudyBlock, ref avgSessionsPerStudyBlock, ref minSessionsPerStudyBlock);


                return new Statistics()
                {
                    fromDate = fromDate,
                    toDate = toDate,
                    minDate = minDate,
                    totalTimeStudying = totalTimeStudying,
                    totalSessions = totalSessions,
                    maxSessionTime = maxSessionsTime,
                    avgSessionTime = avgSessionsTime,
                    minSessionTime = minSessionsTime,
                    totalShortBreaks = totalShortBreaks,
                    maxShortBreaksTime = maxShortBreaksTime,
                    avgShortBreaksTime = avgShortBreaksTime,
                    minShortBreaksTime = minShortBreaksTime,
                    totalLongBreaks = totalLongBreaks,
                    maxLongBreaksTime = maxLongBreaksTime,
                    avgLongBreaksTime = avgLongBreaksTime,
                    minLongBreaksTime = minLongBreaksTime,
                    totalStudyBlocks = totalStudyBlocks,
                    maxSessionsInStudyBlock = maxSessionsPerStudyBlock,
                    avgSessionsPerStudyBlock = avgSessionsPerStudyBlock,
                    minSessionsInStudyBlock = minSessionsPerStudyBlock

                };

            }




        }
    }
}
