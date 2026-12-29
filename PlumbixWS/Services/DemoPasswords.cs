using Plumbix_project.Models;
using PlumbixWS.PlumbixORM;

namespace PlumbixWS.Services
{
    /// <summary>
    /// The sample users in the database have placeholder text ("hash1") instead of a password hash,
    /// so nobody could log in. In Development only, they get a real hash of the demo password.
    /// Users who already have a real hash are not touched.
    /// </summary>
    public static class DemoPasswords
    {
        public const string Password = "123456";

        public static void Apply(UOWRepositories repositories)
        {
            foreach (User user in repositories.Users.GetAll())
            {
                if (PasswordHasher.IsHashed(user.PasswordHash))
                    continue;

                user.PasswordHash = PasswordHasher.Hash(Password);
                repositories.Users.Update(user);
            }
        }
    }
}
