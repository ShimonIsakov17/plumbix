using Plumbix_project.Models;
using System.Data;

namespace PlumbixWS.PlumbixORM
{
    public class PartCreator : IModelCreator<Part>
    {
        public Part CreateModel(IDataReader reader)
        {
            return new Part()
            {
                PartId = reader.GetNumber("Part_Id"),
                SupplierId = reader.GetNumber("Supplier_Id"),
                Name = reader.GetText("Name"),
                PartType = reader.GetText("Part_Type"),
                Unit = reader.GetText("Unit")
            };
        }
    }
}
