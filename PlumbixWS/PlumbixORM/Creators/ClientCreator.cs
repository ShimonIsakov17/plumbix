using Plumbix_project.Models;
using System.Data;

namespace PlumbixWS.PlumbixORM
{
    public class ClientCreator : IModelCreator<Client>
    {
        public Client CreateModel(IDataReader reader)
        {
            return new Client()
            {
                ClientId = reader.GetNumber("Client_Id"),
                FirstName = reader.GetText("First_name"),
                LastName = reader.GetText("Last_Name"),
                Phone = reader.GetText("Phone"),
                Address = reader.GetText("Address")
            };
        }
    }
}
