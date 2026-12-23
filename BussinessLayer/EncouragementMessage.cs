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
            if(string.IsNullOrEmpty(message))
            {
                throw new ArgumentException("Invalid message the message cannot be empty");
            }

            return await EncouragementMessages.AddMessageAsync(message);
        }
       
        public static async Task<DataTable> GetAllMessagesAsync()
        {
           
            return await EncouragementMessages.GetAllMessagesAsync();

        }
        public static async Task<bool> DeleteMessageAsync(int ID)
        {
            if(ID < 1)
            {
                throw new ArgumentException("Invalid message ID");
            }
            return await EncouragementMessages.DeleteMessageAsync(ID);
        }
        public async Task<bool> DeleteMessageAsync()
        {
            if(ID < 1)
            {
                throw new ArgumentException("Invalid message ID");
            }
            return await EncouragementMessages.DeleteMessageAsync(ID);
        }

        
        public static async Task<(int,string)> GetRandomMessageAsync(int lastDisplayedMessageID=-1)
        {
            return  await EncouragementMessages.GetRandomMessageAsync(lastDisplayedMessageID);
        }
        public static async Task<bool> EditMessageAsync(int ID,string EditedMessage)
        {
            if(ID<1)
            {
                throw new ArgumentException("Invalid message ID");
            }
            else if(string.IsNullOrEmpty(EditedMessage))
            {
                throw new ArgumentException("Invalid edited message");
            }

            return await EncouragementMessages.EditMessageAsync(ID, EditedMessage);
        }
        public async Task<bool> EditMessageAsync(string EditedMessage)
        {
            if(ID < 1)
            {
                throw new ArgumentException("Invalid message ID");
            }
            else if(string.IsNullOrEmpty(EditedMessage))
            {
                throw new ArgumentException("Invalid edited message");
            }

            return await EncouragementMessages.EditMessageAsync(ID,EditedMessage);
        }
        public static async Task<EncouragementMessage> GetMessageAsync(int ID)
        {

            if(ID < 1)
            {
                throw new ArgumentException("Invalid message ID");
            }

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
