using Plumbix_project.Models;

namespace PlumbixWS.PlumbixORM
{
    public class ClientRepository : Repository<Client>, IRepository<Client>
    {
        public ClientRepository(IDbContext dbContext, IModelCreator<Client> creator)
            : base(dbContext, creator)
        {
        }

        public List<Client> GetAll()
        {
            return ReadList("SELECT * FROM clients ORDER BY Client_Id");
        }

        public Client? GetById(int id)
        {
            return ReadOne("SELECT * FROM clients WHERE Client_Id = @Id", new DbParam("@Id", id));
        }

        public bool Insert(Client model)
        {
            string sql = @"INSERT INTO clients
                  ([First_name], [Last_Name], [Phone], [Address])
                  VALUES
                  (@FirstName, @LastName, @Phone, @Address)";
            model.ClientId = this.dbContext.InsertAndGetId(sql,
                new DbParam("@FirstName", model.FirstName),
                new DbParam("@LastName", model.LastName),
                new DbParam("@Phone", model.Phone),
                new DbParam("@Address", model.Address));
            return model.ClientId > 0;
        }

        public bool Update(Client model)
        {
            string sql = @"UPDATE clients SET
                  [First_name] = @FirstName, [Last_Name] = @LastName, [Phone] = @Phone,
                  [Address] = @Address
                  WHERE Client_Id = @ClientId";
            return this.dbContext.Execute(sql,
                new DbParam("@FirstName", model.FirstName),
                new DbParam("@LastName", model.LastName),
                new DbParam("@Phone", model.Phone),
                new DbParam("@Address", model.Address),
                new DbParam("@ClientId", model.ClientId)) > 0;
        }

        public bool Delete(int id)
        {
            return this.dbContext.Execute("DELETE FROM clients WHERE Client_Id = @Id", new DbParam("@Id", id)) > 0;
        }

        /// <summary>Finds a client by phone, whether or not it was typed with a dash.</summary>
        public Client? GetByPhone(string phone)
        {
            string digits = OnlyDigits(phone);
            return GetAll().FirstOrDefault(client => OnlyDigits(client.Phone) == digits);
        }

        private static string OnlyDigits(string text)
        {
            return new string(text.Where(char.IsDigit).ToArray());
        }
    }
}
