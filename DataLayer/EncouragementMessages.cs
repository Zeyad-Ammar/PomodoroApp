using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class MessageDTO
    {
        public int ID { get; set; } = -1;

        public string Message { get; set; }

        public DateTime AddedTime { get; set; }

        public DateTime EditedTime { get; set; }

    }
    public static class EncouragementMessages
    {
        
        public static async Task<int> AddMessageAsync(string message)
        {
            int ID=-1;

            using(SqlConnection connection=new SqlConnection(DatabaseAccess.ConnectionString))
            {
                string query = @"insert into EncouragementMessages (message,addedTime,editTime)
                values (@message,@addedTime,@editTime);
                select SCOPE_IDENTITY();
                ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("message", message);
                    command.Parameters.AddWithValue("addedTime", DateTime.Now);
                    command.Parameters.AddWithValue("editTime", DateTime.Now);


                    try
                    {
                        await connection.OpenAsync();
                        var newID = await command.ExecuteScalarAsync();

                        int.TryParse(newID.ToString(),out ID);
                       
                    }
                    catch (Exception ex) {
                        throw new Exception("An error happens "+ ex.Message);
                    }

                }
            }

            return ID;
        }

        public static async Task<bool> DeleteMessageAsync(int ID)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                string query = @"Delete from EncouragementMessages
                where ID=@ID
                ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("ID", ID);
                   

                    try
                    {
                        await connection.OpenAsync();
                        isDeleted =await command.ExecuteNonQueryAsync() > 0;

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("An error happens " + ex.Message);
                    }

                }
            }

            return isDeleted;
        }


        public static async Task<bool> EditMessageAsync(int ID, string message)
        {
            bool isEdited = false;

            using (SqlConnection connection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                string query = @"Update EncouragementMessages
                set
                    message=@message,
                    editTime=@editTime
                where ID=@ID
                ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("ID", ID);
                    command.Parameters.AddWithValue("message", message);
                    command.Parameters.AddWithValue("editTime", DateTime.Now);


                    try
                    {
                        await connection.OpenAsync();
                        isEdited =await command.ExecuteNonQueryAsync() > 0;

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("An error happens " + ex.Message);
                    }

                }
            }

            return isEdited;
        }

        public static async Task<(int,string)> GetRandomMessageAsync(int lastDisplayedMessageID)
        {
            string message="";
            int ID = -1;
            using (SqlConnection connection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                string query = @"select top(1) EM.ID, EM.message from EncouragementMessages as EM where EM.ID<>@lastDisplayedMessageID
                order by NEWID();
                ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@lastDisplayedMessageID", lastDisplayedMessageID);

                    try
                    {
                         await connection.OpenAsync();
                         var randomMessage=await command.ExecuteReaderAsync();

                        if (randomMessage.Read())
                        {
                            ID = int.Parse(randomMessage["ID"].ToString());
                            message = randomMessage["message"].ToString();
                        }

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("An error happens when try get random message" , ex);
                    }

                }

            }

                return (ID,message);
           
        }

        public static async Task<MessageDTO> GetMessageAsync(int ID)
        {
           
            var DTOobj=new MessageDTO();

            using (SqlConnection connection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                string query = @"select * from EncouragementMessages
                where ID=@ID;
                ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("ID", ID);

                    try
                    {
                        await connection.OpenAsync();
                        var retMessage =await command.ExecuteReaderAsync();

                        if (retMessage.Read())
                        {
                            DTOobj.ID = ID;
                            DTOobj.Message = retMessage.GetValue(1).ToString();
                            DTOobj.AddedTime = (DateTime)retMessage.GetValue(2);
                            DTOobj.EditedTime = (DateTime)retMessage.GetValue(3);


                        }


                    }
                    catch (Exception ex)
                    {
                        throw new Exception("An error happens " + ex.Message);
                    }

                }

            }

                return DTOobj;
            

        }
        public static async Task<DataTable> GetAllMessagesAsync()
        {
            
            DataTable dt=new DataTable();

            using (SqlConnection connection = new SqlConnection(DatabaseAccess.ConnectionString))
            {
                string query = @"select * from EncouragementMessages";
               

                using (SqlCommand command = new SqlCommand(query, connection))
                {



                    try
                    {
                        await connection.OpenAsync();
                        var result = await command.ExecuteReaderAsync();

                        if (result.HasRows)
                        {
                            dt.Load(result);
                        }

                    }
                    catch (Exception ex)
                    {
                        throw new Exception("An error happens " + ex.Message);
                    }

                }

            }

            return dt;

        }
    }
}
