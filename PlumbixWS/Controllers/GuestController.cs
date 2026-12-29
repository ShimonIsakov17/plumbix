using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plumbix_project.Models;
using Plumbix_project.ViewModels;
using plumbixDTO;
using PlumbixWS.PlumbixORM;
using PlumbixWS.Services;
using System.Security.Claims;

namespace PlumbixWS.Controllers
{
    /// <summary>What anyone can do without an account.</summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly UOWRepositories repositories;

        public GuestController(UOWRepositories repositories)
        {
            this.repositories = repositories;
        }

        [HttpGet]
        public List<ServiceTypeDTO> GetServices()
        {
            return this.repositories.ServiceTypes.GetAll().Select(service => service.ToDTO()).ToList();
        }

        /// <summary>Saves a request from the home page and returns the new job number.</summary>
        [HttpPost]
        public ActionResult<int> SendRequest(ServiceRequestViewModel form)
        {
            if (this.repositories.ServiceTypes.GetById(form.ServiceTypeId) == null)
                return BadRequest("סוג השירות לא קיים.");

            // The database requires someone to handle every job.
            // Until an employee is assigned, that is the manager.
            User? manager = this.repositories.Users.GetFirstManager();
            if (manager == null)
                return Conflict("לא הוגדר מנהל במערכת.");

            Job job = new Job
            {
                HandledByUserId = manager.UserId,
                ServiceTypeId = form.ServiceTypeId,
                Description = form.Description,
                JobAddress = form.Address,
                Urgency = form.Urgency,
                RequestDate = DateTime.Today,
                Status = "New"
            };

            this.repositories.InTransaction(() =>
            {
                Client? client = this.repositories.Clients.GetByPhone(form.Phone);
                if (client == null)
                {
                    client = new Client
                    {
                        FirstName = form.FirstName,
                        LastName = form.LastName,
                        Phone = form.Phone,
                        Address = form.Address
                    };
                    this.repositories.Clients.Insert(client);
                }

                job.ClientId = client.ClientId;
                this.repositories.Jobs.Insert(job);
            });

            return job.JobId;
        }

        [HttpPost]
        public async Task<ActionResult<UserDTO>> Login(LoginViewModel form)
        {
            User? user = this.repositories.Users.GetByEmail(form.Email);
            if (user == null || !PasswordHasher.Verify(form.Password, user.PasswordHash))
                return Unauthorized("אימייל או סיסמה שגויים.");

            Claim[] claims =
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Role, user.Role)
            };
            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

            return user.ToDTO();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return NoContent();
        }

        /// <summary>Lets every page know who is logged in. 401 means nobody is.</summary>
        [HttpGet]
        [Authorize]
        public ActionResult<UserDTO> GetCurrentUser()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            User? user = this.repositories.Users.GetById(userId);
            return user == null ? Unauthorized() : user.ToDTO();
        }
    }
}
