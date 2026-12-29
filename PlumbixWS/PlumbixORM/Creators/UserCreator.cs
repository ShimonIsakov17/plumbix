using Plumbix_project.Models;
using System.Data;

namespace PlumbixWS.PlumbixORM
{
    public class UserCreator : IModelCreator<User>
    {
        public User CreateModel(IDataReader reader)
        {
            return new User()
            {
                UserId = reader.GetNumber("User_Id"),
                FullName = reader.GetText("Full_Name"),
                Phone = reader.GetText("Phone"),
                Email = reader.GetText("Email"),
                PasswordHash = reader.GetText("Password_Hash"),
                Role = reader.GetText("Role")
            };
        }
    }
}
