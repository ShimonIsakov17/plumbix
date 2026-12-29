using Plumbix_project.Models;

namespace PlumbixWS.PlumbixORM
{
    public class UserRepository : Repository<User>, IRepository<User>
    {
        public UserRepository(IDbContext dbContext, IModelCreator<User> creator)
            : base(dbContext, creator)
        {
        }

        public List<User> GetAll()
        {
            return ReadList("SELECT * FROM Users ORDER BY User_Id");
        }

        public User? GetById(int id)
        {
            return ReadOne("SELECT * FROM Users WHERE User_Id = @Id", new DbParam("@Id", id));
        }

        public bool Insert(User model)
        {
            string sql = @"INSERT INTO Users
                  ([Full_Name], [Phone], [Email], [Password_Hash], [Role])
                  VALUES
                  (@FullName, @Phone, @Email, @PasswordHash, @Role)";
            model.UserId = this.dbContext.InsertAndGetId(sql,
                new DbParam("@FullName", model.FullName),
                new DbParam("@Phone", model.Phone),
                new DbParam("@Email", model.Email),
                new DbParam("@PasswordHash", model.PasswordHash),
                new DbParam("@Role", model.Role));
            return model.UserId > 0;
        }

        public bool Update(User model)
        {
            string sql = @"UPDATE Users SET
                  [Full_Name] = @FullName, [Phone] = @Phone, [Email] = @Email, [Password_Hash] =
                  @PasswordHash, [Role] = @Role
                  WHERE User_Id = @UserId";
            return this.dbContext.Execute(sql,
                new DbParam("@FullName", model.FullName),
                new DbParam("@Phone", model.Phone),
                new DbParam("@Email", model.Email),
                new DbParam("@PasswordHash", model.PasswordHash),
                new DbParam("@Role", model.Role),
                new DbParam("@UserId", model.UserId)) > 0;
        }

        public bool Delete(int id)
        {
            return this.dbContext.Execute("DELETE FROM Users WHERE User_Id = @Id", new DbParam("@Id", id)) > 0;
        }

        public User? GetByEmail(string email)
        {
            return ReadOne("SELECT * FROM Users WHERE [Email] = @Email", new DbParam("@Email", email.Trim().ToLowerInvariant()));
        }

        /// <summary>New requests wait with this manager until an employee is assigned.</summary>
        public User? GetFirstManager()
        {
            return ReadOne("SELECT * FROM Users WHERE [Role] = @Role ORDER BY User_Id", new DbParam("@Role", "Manager"));
        }
    }
}
