using Plumbix_project.ViewModels;
using PlumbixWS.PlumbixORM;

namespace PlumbixWS.Services
{
    /// <summary>Loads the lists that the employee page and the manager page have in common.</summary>
    public static class ScreenBuilder
    {
        public static void FillWorkArea(WorkAreaViewModel screen, UOWRepositories repositories)
        {
            screen.Jobs = repositories.Jobs.GetAll().Select(job => job.ToDTO()).ToList();
            screen.Clients = repositories.Clients.GetAll().Select(client => client.ToDTO()).ToList();
            screen.Users = repositories.Users.GetAll().Select(user => user.ToDTO()).ToList();
            screen.ServiceTypes = repositories.ServiceTypes.GetAll().Select(service => service.ToDTO()).ToList();
            screen.Parts = repositories.Parts.GetAll().Select(part => part.ToDTO()).ToList();
            screen.Suppliers = repositories.Suppliers.GetAll().Select(supplier => supplier.ToDTO()).ToList();
            screen.JobParts = repositories.JobParts.GetAll().Select(jobPart => jobPart.ToDTO()).ToList();
        }
    }
}
