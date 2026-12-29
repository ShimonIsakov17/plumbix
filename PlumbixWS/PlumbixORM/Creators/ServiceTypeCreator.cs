using Plumbix_project.Models;
using System.Data;

namespace PlumbixWS.PlumbixORM
{
    public class ServiceTypeCreator : IModelCreator<ServiceType>
    {
        public ServiceType CreateModel(IDataReader reader)
        {
            return new ServiceType()
            {
                ServiceTypeId = reader.GetNumber("Service_Type_Id"),
                Name = reader.GetText("Name"),
                Description = reader.GetText("description")
            };
        }
    }
}
