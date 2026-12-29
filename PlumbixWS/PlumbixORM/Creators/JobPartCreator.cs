using Plumbix_project.Models;
using System.Data;

namespace PlumbixWS.PlumbixORM
{
    public class JobPartCreator : IModelCreator<JobPart>
    {
        public JobPart CreateModel(IDataReader reader)
        {
            return new JobPart()
            {
                JobId = reader.GetNumber("Job_Id"),
                PartId = reader.GetNumber("Part_Id"),
                Quantity = reader.GetNumber("Quantity"),
                PartStatus = reader.GetText("Part_Status")
            };
        }
    }
}
