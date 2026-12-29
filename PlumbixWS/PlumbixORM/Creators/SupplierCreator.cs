using Plumbix_project.Models;
using System.Data;

namespace PlumbixWS.PlumbixORM
{
    public class SupplierCreator : IModelCreator<Supplier>
    {
        public Supplier CreateModel(IDataReader reader)
        {
            return new Supplier()
            {
                SupplierId = reader.GetNumber("Supplier_Id"),
                Name = reader.GetText("Name"),
                Phone = reader.GetText("Phone")
            };
        }
    }
}
