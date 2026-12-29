using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plumbix_project.Models;
using Plumbix_project.ViewModels;
using PlumbixWS.PlumbixORM;
using PlumbixWS.Services;

namespace PlumbixWS.Controllers
{
    /// <summary>Pricing, payments, clients, users and services. For managers only.</summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "Manager")]
    public class AdminController : ControllerBase
    {
        private readonly UOWRepositories repositories;

        public AdminController(UOWRepositories repositories)
        {
            this.repositories = repositories;
        }

        [HttpGet]
        public DashboardViewModel GetDashboard()
        {
            DashboardViewModel dashboard = new DashboardViewModel();
            ScreenBuilder.FillWorkArea(dashboard, this.repositories);
            dashboard.Payments = this.repositories.Payments.GetAll().Select(payment => payment.ToDTO()).ToList();
            return dashboard;
        }

        [HttpPut]
        public IActionResult UpdateJob(JobUpdateViewModel form)
        {
            Job? job = this.repositories.Jobs.GetById(form.JobId);
            if (job == null)
                return NotFound("הקריאה לא נמצאה.");
            if (this.repositories.Users.GetById(form.HandledByUserId) == null)
                return BadRequest("העובד לא קיים.");

            job.HandledByUserId = form.HandledByUserId;
            job.Status = form.Status;
            job.Urgency = form.Urgency;
            job.Price = form.Price;
            this.repositories.Jobs.Update(job);
            return NoContent();
        }

        [HttpPost]
        public ActionResult<int> AddPayment(PaymentViewModel form)
        {
            if (this.repositories.Jobs.GetById(form.JobId) == null)
                return NotFound("הקריאה לא נמצאה.");

            Payment payment = form.ToModel();
            payment.PaymentDate = DateTime.Today;
            this.repositories.Payments.Insert(payment);
            return payment.PaymentId;
        }

        [HttpPost]
        public ActionResult<int> AddClient(ClientViewModel form)
        {
            Client client = form.ToModel();
            this.repositories.Clients.Insert(client);
            return client.ClientId;
        }

        [HttpPost]
        public ActionResult<int> AddUser(NewUserViewModel form)
        {
            if (this.repositories.Users.GetByEmail(form.Email) != null)
                return Conflict("אימייל זה כבר קיים במערכת.");

            User user = form.ToModel();
            user.Email = form.Email.Trim().ToLowerInvariant();
            user.PasswordHash = PasswordHasher.Hash(form.Password);
            this.repositories.Users.Insert(user);
            return user.UserId;
        }

        [HttpPost]
        public ActionResult<int> AddServiceType(ServiceTypeViewModel form)
        {
            ServiceType service = form.ToModel();
            this.repositories.ServiceTypes.Insert(service);
            return service.ServiceTypeId;
        }

        [HttpDelete]
        public IActionResult DeleteServiceType(int id)
        {
            if (this.repositories.Jobs.ExistsForServiceType(id))
                return Conflict("לא ניתן למחוק סוג שירות שמקושר לקריאות קיימות.");

            bool deleted = this.repositories.ServiceTypes.Delete(id);
            return deleted ? NoContent() : NotFound("סוג השירות לא נמצא.");
        }
    }
}
