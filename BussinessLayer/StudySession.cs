using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLayer
{
    public class StudySession
    {
        public int ID { get; private set; }

        public DateTime StartTime { get; private set; }

        public DateTime? EndTime { get; private set; }
        public int StudySessionID { get; set; }


        public StudySession()
        {
            ID = -1;
            StudySessionID = -1;
            StartTime = DateTime.Now;
            EndTime = null;
        }


        public static async Task<StudySession> CreateNewSessionAsync(int StudyBlockID)
        {
            var session = new StudySession()
            {
                StartTime = DateTime.Now
            };
            session.ID =await DataLayer.StudySessions.AddNewStudySessionAsync(StudyBlockID,session.StartTime);

            return session;
        }

        public async void EndSessionAsync(int SessionTime)
        {
            EndTime = DateTime.Now;
            DataLayer.StudySessions.UpdateEndTimeStudySessionAsync(ID, EndTime.Value ,SessionTime);
        }

        public static async Task<DataTable> GetAllStudySessionsAsync(int pageNumber,int rowsInPage)
        {
            return await DataLayer.StudySessions.GetAllStudySessionsAsync( pageNumber,  rowsInPage);
        }

        public static async Task<int> CountTotalStudySessions()
        {
            return await DataLayer.StudySessions.CountRowsInStudySessionsTable();
        }
    }
}
