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


        public static async Task<Break> CreateNewBreakAsync(int ItsSessionID)
        {
            var Break = new Break()
            {
                StartTime = DateTime.Now,
                SessionID = ItsSessionID
            };

            Break.ID =await DataLayer.Breaks.AddNewBreakAsync(Break.SessionID, Break.StartTime);

            return Break;
        }


        public async Task EndBreak(int BreakTime)
        {
            EndTime = DateTime.Now;
            await DataLayer.Breaks.UpdateBreakEndTimeAsync(ID, EndTime.Value,BreakTime);
        }


        public static async Task<DataTable> GetBreaksHistoryAsync()
        {
            return await DataLayer.Breaks.GetAllBreaksAsync();
        }
    }
}
