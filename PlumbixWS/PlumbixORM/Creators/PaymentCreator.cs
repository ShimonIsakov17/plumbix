using Plumbix_project.Models;
using System.Data;

namespace PlumbixWS.PlumbixORM
{
    public class PaymentCreator : IModelCreator<Payment>
    {
        public Payment CreateModel(IDataReader reader)
        {
            return new Payment()
            {
                PaymentId = reader.GetNumber("Payment_Id"),
                JobId = reader.GetNumber("Job_Id"),
                Amount = reader.GetNumber("Amount"),
                PaymentDate = reader.GetDate("Payment_Date"),
                PaymentType = reader.GetText("Payment_Type")
            };
        }
    }
}
