using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLayer
{
    public class Break
    {
        public enum enBreakType{ SHORT=0, LONG =1};

        public enBreakType BreakType = enBreakType.SHORT;
        public int ID { get;private set; }
        public DateTime StartTime { get; private set; }

        public DateTime? EndTime { get; private set; }

        public int SessionID { get; set; }


        public Break()
        {
            ID = -1;
            StartTime = DateTime.Now;
            EndTime = null;
            SessionID = -1;
        }


        public static async Task<Break> CreateNewBreakAsync(int ItsSessionID,enBreakType type)
        {
            var Break = new Break()
            {
                StartTime = DateTime.Now,
                SessionID = ItsSessionID,
                BreakType = type
            };

            Break.ID =await DataLayer.Breaks.AddNewBreakAsync(Break.SessionID, Break.StartTime,type==enBreakType.LONG);

            return Break;
        }


        public async void EndBreak(int BreakTime)
        {
            EndTime = DateTime.Now;
            DataLayer.Breaks.UpdateBreakEndTimeAsync(ID, EndTime.Value,BreakTime);
        }


        public static async Task<DataTable> GetBreaksHistoryAsync(int pageNumber=1, int rowsInPage=15)
        {
            return await DataLayer.Breaks.GetAllBreaksAsync(pageNumber,rowsInPage);
        }

        public static async Task<int> CountTotalBreaks()
        {
            return await DataLayer.Breaks.CountRowsInBreaksTable();
        }
    }
}
