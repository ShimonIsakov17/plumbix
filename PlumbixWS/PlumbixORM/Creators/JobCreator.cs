using Plumbix_project.Models;
using System.Data;

namespace PlumbixWS.PlumbixORM
{
    public class JobCreator : IModelCreator<Job>
    {
        public Job CreateModel(IDataReader reader)
        {
            return new Job()
            {
                JobId = reader.GetNumber("Job_Id"),
                ClientId = reader.GetNumber("Client_Id"),
                HandledByUserId = reader.GetNumberOrNull("Handled_By_User_Id"),
                ServiceTypeId = reader.GetNumber("Service_Type_Id"),
                Description = reader.GetText("Description"),
                JobAddress = reader.GetText("Job_Address"),
                Urgency = reader.GetText("Urgency"),
                Price = reader.GetNumberOrNull("Price"),
                RequestDate = reader.GetDate("Request_Date"),
                Status = reader.GetText("Status")
            };
        }
    }
}
