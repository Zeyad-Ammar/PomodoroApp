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
        public static async Task<StudyBlock> CreateNewStudyBlockAsync()
        {
            var studyBlock = new StudyBlock() { StartTime=DateTime.Now};
            studyBlock.ID= await DataLayer.StudyBlocks.AddNewStudyBlockAsync(studyBlock.StartTime);

            return studyBlock;
        }


        public void EndStudyBlock()
        {
            if(ID <1)
                throw new InvalidOperationException("Cannot end a study block that has not been saved.");

              DataLayer.StudyBlocks.UpdateStudyBlockEndTime(ID, DateTime.Now);
        }

     
        public static async Task<DataTable> GetAllStudyBlocksAsync(int pageNumber=1,int rowsInPage=15)
        {
            if (pageNumber < 1 || rowsInPage < 1)
            {
                throw new ArgumentException("Invalid page number or rows in page");
            }

            return await DataLayer.StudyBlocks.GetAllStudyBlocksAsync(pageNumber,rowsInPage);

        }

        public static async Task<int> CountTotalStudyBlocks()
        {
            return await DataLayer.StudyBlocks.CountRowsInStudyBlocksTable();
        }

    }
}
