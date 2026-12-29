using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plumbix_project.Models;
using Plumbix_project.ViewModels;
using PlumbixWS.PlumbixORM;
using PlumbixWS.Services;

namespace PlumbixWS.Controllers
{
    /// <summary>The technical work: jobs, parts and suppliers. For employees and managers.</summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "Employee,Manager")]
    public class UserController : ControllerBase
    {
        private readonly UOWRepositories repositories;

        public UserController(UOWRepositories repositories)
        {
            this.repositories = repositories;
        }

        [HttpGet]
        public WorkAreaViewModel GetWorkArea()
        {
            WorkAreaViewModel workArea = new WorkAreaViewModel();
            ScreenBuilder.FillWorkArea(workArea, this.repositories);

            // Employees do not see money, so the prices do not leave the server.
            foreach (var job in workArea.Jobs)
                job.Price = null;

            return workArea;
        }

        [HttpPut]
        public IActionResult UpdateJobStatus(JobStatusViewModel form)
        {
            Job? job = this.repositories.Jobs.GetById(form.JobId);
            if (job == null)
                return NotFound("הקריאה לא נמצאה.");

            job.Status = form.Status;
            this.repositories.Jobs.Update(job);
            return NoContent();
        }

        [HttpPost]
        public ActionResult<int> AddPart(PartViewModel form)
        {
            if (this.repositories.Suppliers.GetById(form.SupplierId) == null)
                return BadRequest("הספק לא קיים.");

            Part part = form.ToModel();
            this.repositories.Parts.Insert(part);
            return part.PartId;
        }

        [HttpPost]
        public ActionResult<int> AddSupplier(SupplierViewModel form)
        {
            Supplier supplier = form.ToModel();
            this.repositories.Suppliers.Insert(supplier);
            return supplier.SupplierId;
        }

        /// <summary>Adds a part to a job. If the part is already there, only its quantity grows.</summary>
        [HttpPost]
        public IActionResult AddJobPart(JobPartViewModel form)
        {
            if (this.repositories.Jobs.GetById(form.JobId) == null)
                return NotFound("הקריאה לא נמצאה.");
            if (this.repositories.Parts.GetById(form.PartId) == null)
                return NotFound("החלק לא נמצא.");

            JobPart? existing = this.repositories.JobParts.GetByKey(form.JobId, form.PartId);
            if (existing == null)
            {
                this.repositories.JobParts.Insert(form.ToModel());
            }
            else
            {
                existing.Quantity += form.Quantity;
                this.repositories.JobParts.Update(existing);
            }
            return NoContent();
        }

        [HttpPut]
        public IActionResult UpdateJobPart(JobPartViewModel form)
        {
            bool updated = this.repositories.JobParts.Update(form.ToModel());
            return updated ? NoContent() : NotFound("החלק לא משויך לקריאה.");
        }

        [HttpDelete]
        public IActionResult RemoveJobPart(int jobId, int partId)
        {
            bool deleted = this.repositories.JobParts.Delete(jobId, partId);
            return deleted ? NoContent() : NotFound("החלק לא משויך לקריאה.");
        }
    }
}
