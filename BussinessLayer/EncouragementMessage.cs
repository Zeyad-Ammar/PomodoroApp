using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using DataLayer;
namespace BussinessLayer
{
    public class EncouragementMessage
    {
        public int ID { get; private set; }
        public string message { get; set; }

        public DateTime addedTime { get; private set; }

        public DateTime editTime { get; private set; }
        public static async Task<int> AddMessageAsync(string message)
        {
            return await EncouragementMessages.AddMessageAsync(message);
        }
       
        public static async Task<DataTable> GetAllMessagesAsync()
        {
            var ret= new List<EncouragementMessage>();
            return await EncouragementMessages.GetAllMessagesAsync();

        }
        public static async Task<bool> DeleteMessageAsync(int ID)
        {
            return await EncouragementMessages.DeleteMessageAsync(ID);
        }
        public async Task<bool> DeleteMessageAsync()
        {
            return await EncouragementMessages.DeleteMessageAsync(ID);
        }

        
        public static async Task<string> GetRandomMessageAsync(string lastDisplayedMessage)
        {
            return  await EncouragementMessages.GetRandomMessageAsync(lastDisplayedMessage);
        }
        public static async Task<bool> EditMessageAsync(int ID,string EditedMessage)
        {
            return await EncouragementMessages.EditMessageAsync(ID, EditedMessage);
        }
        public async Task<bool> EditMessageAsync(string EditedMessage)
        {
            return await EncouragementMessages.EditMessageAsync(ID,EditedMessage);
        }
        public static async Task<EncouragementMessage> GetMessageAsync(int ID)
        {

            

            var message = await EncouragementMessages.GetMessageAsync(ID);
            if (message.ID!=-1)
            {
                return new EncouragementMessage() { ID = ID, message = message.Message, addedTime = message.AddedTime, editTime = message.EditedTime };
            }
            else
            {
                return  new EncouragementMessage() { ID = -1 };
            }



        }

    }
}
