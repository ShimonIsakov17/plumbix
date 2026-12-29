using Plumbix_project.Models;

namespace PlumbixWS.PlumbixORM
{
    public class SupplierRepository : Repository<Supplier>, IRepository<Supplier>
    {
        public SupplierRepository(IDbContext dbContext, IModelCreator<Supplier> creator)
            : base(dbContext, creator)
        {
        }

        public List<Supplier> GetAll()
        {
            return ReadList("SELECT * FROM Suppliers ORDER BY Supplier_Id");
        }

        public Supplier? GetById(int id)
        {
            return ReadOne("SELECT * FROM Suppliers WHERE Supplier_Id = @Id", new DbParam("@Id", id));
        }

        public bool Insert(Supplier model)
        {
            string sql = @"INSERT INTO Suppliers
                  ([Name], [Phone])
                  VALUES
                  (@Name, @Phone)";
            model.SupplierId = this.dbContext.InsertAndGetId(sql,
                new DbParam("@Name", model.Name),
                new DbParam("@Phone", model.Phone));
            return model.SupplierId > 0;
        }

        public bool Update(Supplier model)
        {
            string sql = @"UPDATE Suppliers SET
                  [Name] = @Name, [Phone] = @Phone
                  WHERE Supplier_Id = @SupplierId";
            return this.dbContext.Execute(sql,
                new DbParam("@Name", model.Name),
                new DbParam("@Phone", model.Phone),
                new DbParam("@SupplierId", model.SupplierId)) > 0;
        }

        public bool Delete(int id)
        {
            return this.dbContext.Execute("DELETE FROM Suppliers WHERE Supplier_Id = @Id", new DbParam("@Id", id)) > 0;
        }
    }
}
