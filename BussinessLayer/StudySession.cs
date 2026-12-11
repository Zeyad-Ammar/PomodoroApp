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


        public static StudySession CreateNewSession(int StudyBlockID)
        {
            var session = new StudySession()
            {
                StartTime = DateTime.Now
            };
            session.ID = DataLayer.StudySessions.AddNewStudySession(StudyBlockID,session.StartTime);

            return session;
        }

        public void EndSession(int SessionTime)
        {
            EndTime = DateTime.Now;
            DataLayer.StudySessions.UpdateEndTimeStudySession(ID, EndTime.Value ,SessionTime);
        }

        public static DataTable GetAllStudySessions()
        {
            return DataLayer.StudySessions.GetAllStudySessions();
        }

    }
}
