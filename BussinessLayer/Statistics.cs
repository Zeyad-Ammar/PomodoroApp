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



        public static async Task<Statistics> GetStatisticsDashboardDataAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {

            
            {
               var StatisticsDTO= await DataLayer.Statistics.GetStatisticsDashboardAsync(fromDate, toDate);


                return new Statistics()
                {
                    fromDate = fromDate,
                    toDate = toDate,
                    minDate = StatisticsDTO.minDate,
                    totalTimeStudying = StatisticsDTO.totalTimeStudying,
                    totalSessions = StatisticsDTO.totalSessions,
                    maxSessionTime = StatisticsDTO.maxSessionsTime,
                    avgSessionTime = StatisticsDTO.avgSessionsTime,
                    minSessionTime = StatisticsDTO.minSessionsTime,
                    totalShortBreaks = StatisticsDTO.totalShortBreaks,
                    maxShortBreaksTime = StatisticsDTO.maxShortBreaksTime,
                    avgShortBreaksTime = StatisticsDTO.avgShortBreaksTime,
                    minShortBreaksTime = StatisticsDTO.minShortBreaksTime,
                    totalLongBreaks = StatisticsDTO.totalLongBreaks,
                    maxLongBreaksTime = StatisticsDTO.maxLongBreaksTime,
                    avgLongBreaksTime = StatisticsDTO.avgLongBreaksTime,
                    minLongBreaksTime = StatisticsDTO.minLongBreaksTime,
                    totalStudyBlocks = StatisticsDTO.totalStudyBlocks,
                    maxSessionsInStudyBlock = StatisticsDTO.maxSessionsPerStudyBlock,
                    avgSessionsPerStudyBlock = StatisticsDTO.avgSessionsPerStudyBlock,
                    minSessionsInStudyBlock = StatisticsDTO.minSessionsPerStudyBlock

                };

            }




        }
    }
}
