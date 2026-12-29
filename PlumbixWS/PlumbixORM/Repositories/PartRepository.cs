using Plumbix_project.Models;

namespace PlumbixWS.PlumbixORM
{
    public class PartRepository : Repository<Part>, IRepository<Part>
    {
        public PartRepository(IDbContext dbContext, IModelCreator<Part> creator)
            : base(dbContext, creator)
        {
        }

        public List<Part> GetAll()
        {
            return ReadList("SELECT * FROM Parts ORDER BY Part_Id");
        }

        public Part? GetById(int id)
        {
            return ReadOne("SELECT * FROM Parts WHERE Part_Id = @Id", new DbParam("@Id", id));
        }

        public bool Insert(Part model)
        {
            string sql = @"INSERT INTO Parts
                  ([Name], [Part_Type], [Unit], [Supplier_Id])
                  VALUES
                  (@Name, @PartType, @Unit, @SupplierId)";
            model.PartId = this.dbContext.InsertAndGetId(sql,
                new DbParam("@Name", model.Name),
                new DbParam("@PartType", model.PartType),
                new DbParam("@Unit", model.Unit),
                new DbParam("@SupplierId", model.SupplierId));
            return model.PartId > 0;
        }

        public bool Update(Part model)
        {
            string sql = @"UPDATE Parts SET
                  [Name] = @Name, [Part_Type] = @PartType, [Unit] = @Unit, [Supplier_Id] =
                  @SupplierId
                  WHERE Part_Id = @PartId";
            return this.dbContext.Execute(sql,
                new DbParam("@Name", model.Name),
                new DbParam("@PartType", model.PartType),
                new DbParam("@Unit", model.Unit),
                new DbParam("@SupplierId", model.SupplierId),
                new DbParam("@PartId", model.PartId)) > 0;
        }

        public bool Delete(int id)
        {
            return this.dbContext.Execute("DELETE FROM Parts WHERE Part_Id = @Id", new DbParam("@Id", id)) > 0;
        }
    }
}
