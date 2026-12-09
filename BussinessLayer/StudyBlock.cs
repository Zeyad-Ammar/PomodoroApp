using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BussinessLayer
{
    public class StudyBlock
    {
        public int ID { get; private set; }

        public DateTime StartTime { get; private set; }

        public DateTime EndTime { get; set; }

        public StudyBlock()
        {
            ID = -1;
            StartTime = DateTime.Now;

        }
        public static StudyBlock CreateNewStudyBlock()
        {
            var studyBlock = new StudyBlock() { StartTime=DateTime.Now};
            studyBlock.ID= DataLayer.StudyBlocks.AddNewStudyBlock(studyBlock.StartTime);

            return studyBlock;
        }


        public void EndStudyBlock()
        {
            DataLayer.StudyBlocks.UpdateStudyBlockEndTime(ID, DateTime.Now);
        }

     
        public static DataTable GetAllStudyBlocks()
        {

            return  DataLayer.StudyBlocks.GetAllStudyBlocks();

        }

    }
}
