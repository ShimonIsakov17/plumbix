using Plumbix_project.Models;

namespace PlumbixWS.PlumbixORM
{
    /// <summary>
    /// JobParts connects jobs and parts, so its key is the PAIR (job, part).
    /// That is why it does not implement IRepository, which expects a single id.
    /// </summary>
    public class JobPartRepository : Repository<JobPart>
    {
        public JobPartRepository(IDbContext dbContext, IModelCreator<JobPart> creator)
            : base(dbContext, creator)
        {
        }

        public List<JobPart> GetAll()
        {
            return ReadList("SELECT * FROM JobParts ORDER BY Job_Id, Part_Id");
        }

        public JobPart? GetByKey(int jobId, int partId)
        {
            return ReadOne("SELECT * FROM JobParts WHERE Job_Id = @JobId AND Part_Id = @PartId",
                new DbParam("@JobId", jobId),
                new DbParam("@PartId", partId));
        }

        public bool Insert(JobPart model)
        {
            string sql = @"INSERT INTO JobParts (Job_Id, Part_Id, Quantity, Part_Status)
                           VALUES (@JobId, @PartId, @Quantity, @PartStatus)";
            return this.dbContext.Execute(sql,
                new DbParam("@JobId", model.JobId),
                new DbParam("@PartId", model.PartId),
                new DbParam("@Quantity", model.Quantity),
                new DbParam("@PartStatus", model.PartStatus)) > 0;
        }

        public bool Update(JobPart model)
        {
            string sql = @"UPDATE JobParts SET Quantity = @Quantity, Part_Status = @PartStatus
                           WHERE Job_Id = @JobId AND Part_Id = @PartId";
            return this.dbContext.Execute(sql,
                new DbParam("@Quantity", model.Quantity),
                new DbParam("@PartStatus", model.PartStatus),
                new DbParam("@JobId", model.JobId),
                new DbParam("@PartId", model.PartId)) > 0;
        }

        public bool Delete(int jobId, int partId)
        {
            return this.dbContext.Execute("DELETE FROM JobParts WHERE Job_Id = @JobId AND Part_Id = @PartId",
                new DbParam("@JobId", jobId),
                new DbParam("@PartId", partId)) > 0;
        }
    }
}
