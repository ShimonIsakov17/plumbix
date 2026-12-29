using Plumbix_project.Models;

namespace PlumbixWS.PlumbixORM
{
    public class PaymentRepository : Repository<Payment>, IRepository<Payment>
    {
        public PaymentRepository(IDbContext dbContext, IModelCreator<Payment> creator)
            : base(dbContext, creator)
        {
        }

        public List<Payment> GetAll()
        {
            return ReadList("SELECT * FROM Payments ORDER BY Payment_Id");
        }

        public Payment? GetById(int id)
        {
            return ReadOne("SELECT * FROM Payments WHERE Payment_Id = @Id", new DbParam("@Id", id));
        }

        public bool Insert(Payment model)
        {
            string sql = @"INSERT INTO Payments
                  ([Job_Id], [Amount], [Payment_Date], [Payment_Type])
                  VALUES
                  (@JobId, @Amount, @PaymentDate, @PaymentType)";
            model.PaymentId = this.dbContext.InsertAndGetId(sql,
                new DbParam("@JobId", model.JobId),
                new DbParam("@Amount", model.Amount.ToDbNumber()),
                new DbParam("@PaymentDate", model.PaymentDate.ToDbDate()),
                new DbParam("@PaymentType", model.PaymentType));
            return model.PaymentId > 0;
        }

        public bool Update(Payment model)
        {
            string sql = @"UPDATE Payments SET
                  [Job_Id] = @JobId, [Amount] = @Amount, [Payment_Date] = @PaymentDate,
                  [Payment_Type] = @PaymentType
                  WHERE Payment_Id = @PaymentId";
            return this.dbContext.Execute(sql,
                new DbParam("@JobId", model.JobId),
                new DbParam("@Amount", model.Amount.ToDbNumber()),
                new DbParam("@PaymentDate", model.PaymentDate.ToDbDate()),
                new DbParam("@PaymentType", model.PaymentType),
                new DbParam("@PaymentId", model.PaymentId)) > 0;
        }

        public bool Delete(int id)
        {
            return this.dbContext.Execute("DELETE FROM Payments WHERE Payment_Id = @Id", new DbParam("@Id", id)) > 0;
        }
    }
}
