using Plumbix_project.Models;

namespace PlumbixWS.PlumbixORM
{
    public class ServiceTypeRepository : Repository<ServiceType>, IRepository<ServiceType>
    {
        public ServiceTypeRepository(IDbContext dbContext, IModelCreator<ServiceType> creator)
            : base(dbContext, creator)
        {
        }

        public List<ServiceType> GetAll()
        {
            return ReadList("SELECT * FROM ServiceTypes ORDER BY Service_Type_Id");
        }

        public ServiceType? GetById(int id)
        {
            return ReadOne("SELECT * FROM ServiceTypes WHERE Service_Type_Id = @Id", new DbParam("@Id", id));
        }

        public bool Insert(ServiceType model)
        {
            string sql = @"INSERT INTO ServiceTypes
                  ([Name], [description])
                  VALUES
                  (@Name, @Description)";
            model.ServiceTypeId = this.dbContext.InsertAndGetId(sql,
                new DbParam("@Name", model.Name),
                new DbParam("@Description", model.Description));
            return model.ServiceTypeId > 0;
        }

        public bool Update(ServiceType model)
        {
            string sql = @"UPDATE ServiceTypes SET
                  [Name] = @Name, [description] = @Description
                  WHERE Service_Type_Id = @ServiceTypeId";
            return this.dbContext.Execute(sql,
                new DbParam("@Name", model.Name),
                new DbParam("@Description", model.Description),
                new DbParam("@ServiceTypeId", model.ServiceTypeId)) > 0;
        }

        public bool Delete(int id)
        {
            return this.dbContext.Execute("DELETE FROM ServiceTypes WHERE Service_Type_Id = @Id", new DbParam("@Id", id)) > 0;
        }
    }
}
