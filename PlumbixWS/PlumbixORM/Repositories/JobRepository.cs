using Plumbix_project.Models;

namespace PlumbixWS.PlumbixORM
{
    public class JobRepository : Repository<Job>, IRepository<Job>
    {
        public JobRepository(IDbContext dbContext, IModelCreator<Job> creator)
            : base(dbContext, creator)
        {
        }

        public List<Job> GetAll()
        {
            return ReadList("SELECT * FROM Jobs ORDER BY Job_Id");
        }

        public Job? GetById(int id)
        {
            return ReadOne("SELECT * FROM Jobs WHERE Job_Id = @Id", new DbParam("@Id", id));
        }

        public bool Insert(Job model)
        {
            string sql = @"INSERT INTO Jobs
                  ([Client_Id], [Handled_By_User_Id], [Service_Type_Id], [Description],
                  [Job_Address], [Urgency], [Price], [Request_Date], [Status])
                  VALUES
                  (@ClientId, @HandledByUserId, @ServiceTypeId, @Description, @JobAddress,
                  @Urgency, @Price, @RequestDate, @Status)";
            model.JobId = this.dbContext.InsertAndGetId(sql,
                new DbParam("@ClientId", model.ClientId),
                new DbParam("@HandledByUserId", model.HandledByUserId),
                new DbParam("@ServiceTypeId", model.ServiceTypeId),
                new DbParam("@Description", model.Description),
                new DbParam("@JobAddress", model.JobAddress),
                new DbParam("@Urgency", model.Urgency),
                new DbParam("@Price", model.Price.ToDbNumber()),
                new DbParam("@RequestDate", model.RequestDate.ToDbDate()),
                new DbParam("@Status", model.Status));
            return model.JobId > 0;
        }

        public bool Update(Job model)
        {
            string sql = @"UPDATE Jobs SET
                  [Client_Id] = @ClientId, [Handled_By_User_Id] = @HandledByUserId,
                  [Service_Type_Id] = @ServiceTypeId, [Description] = @Description,
                  [Job_Address] = @JobAddress, [Urgency] = @Urgency, [Price] = @Price,
                  [Request_Date] = @RequestDate, [Status] = @Status
                  WHERE Job_Id = @JobId";
            return this.dbContext.Execute(sql,
                new DbParam("@ClientId", model.ClientId),
                new DbParam("@HandledByUserId", model.HandledByUserId),
                new DbParam("@ServiceTypeId", model.ServiceTypeId),
                new DbParam("@Description", model.Description),
                new DbParam("@JobAddress", model.JobAddress),
                new DbParam("@Urgency", model.Urgency),
                new DbParam("@Price", model.Price.ToDbNumber()),
                new DbParam("@RequestDate", model.RequestDate.ToDbDate()),
                new DbParam("@Status", model.Status),
                new DbParam("@JobId", model.JobId)) > 0;
        }

        public bool Delete(int id)
        {
            return this.dbContext.Execute("DELETE FROM Jobs WHERE Job_Id = @Id", new DbParam("@Id", id)) > 0;
        }

        public bool ExistsForServiceType(int serviceTypeId)
        {
            return ReadList("SELECT * FROM Jobs WHERE Service_Type_Id = @ServiceTypeId",
                new DbParam("@ServiceTypeId", serviceTypeId)).Count > 0;
        }
    }
}
