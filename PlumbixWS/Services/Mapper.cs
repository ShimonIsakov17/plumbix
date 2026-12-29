using Plumbix_project.Models;
using Plumbix_project.ViewModels;
using plumbixDTO;

namespace PlumbixWS.Services
{
    /// <summary>
    /// Copies data between the three kinds of classes:
    /// ViewModel (a form that came in) -> Model (a database row) -> DTO (what is sent out).
    /// </summary>
    public static class Mapper
    {
        // ----- Model -> DTO. UserDTO has no password, so it can never leak out. -----

        public static ClientDTO ToDTO(this Client model)
        {
            return new ClientDTO
            {
                ClientId = model.ClientId,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Phone = model.Phone,
                Address = model.Address
            };
        }

        public static UserDTO ToDTO(this User model)
        {
            return new UserDTO
            {
                UserId = model.UserId,
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                Role = model.Role
            };
        }

        public static ServiceTypeDTO ToDTO(this ServiceType model)
        {
            return new ServiceTypeDTO
            {
                ServiceTypeId = model.ServiceTypeId,
                Name = model.Name,
                Description = model.Description
            };
        }

        public static SupplierDTO ToDTO(this Supplier model)
        {
            return new SupplierDTO
            {
                SupplierId = model.SupplierId,
                Name = model.Name,
                Phone = model.Phone
            };
        }

        public static PartDTO ToDTO(this Part model)
        {
            return new PartDTO
            {
                PartId = model.PartId,
                SupplierId = model.SupplierId,
                Name = model.Name,
                PartType = model.PartType,
                Unit = model.Unit
            };
        }

        public static JobDTO ToDTO(this Job model)
        {
            return new JobDTO
            {
                JobId = model.JobId,
                ClientId = model.ClientId,
                HandledByUserId = model.HandledByUserId,
                ServiceTypeId = model.ServiceTypeId,
                Description = model.Description,
                JobAddress = model.JobAddress,
                Urgency = model.Urgency,
                Price = model.Price,
                RequestDate = model.RequestDate,
                Status = model.Status
            };
        }

        public static JobPartDTO ToDTO(this JobPart model)
        {
            return new JobPartDTO
            {
                JobId = model.JobId,
                PartId = model.PartId,
                Quantity = model.Quantity,
                PartStatus = model.PartStatus
            };
        }

        public static PaymentDTO ToDTO(this Payment model)
        {
            return new PaymentDTO
            {
                PaymentId = model.PaymentId,
                JobId = model.JobId,
                Amount = model.Amount,
                PaymentDate = model.PaymentDate,
                PaymentType = model.PaymentType
            };
        }

        // ----- ViewModel -> Model. The id is not copied: the database chooses it. -----

        public static Client ToModel(this ClientViewModel form)
        {
            return new Client
            {
                FirstName = form.FirstName,
                LastName = form.LastName,
                Phone = form.Phone,
                Address = form.Address
            };
        }

        public static User ToModel(this UserViewModel form)
        {
            return new User
            {
                FullName = form.FullName,
                Phone = form.Phone,
                Email = form.Email,
                Role = form.Role
            };
        }

        public static ServiceType ToModel(this ServiceTypeViewModel form)
        {
            return new ServiceType
            {
                Name = form.Name,
                Description = form.Description
            };
        }

        public static Supplier ToModel(this SupplierViewModel form)
        {
            return new Supplier
            {
                Name = form.Name,
                Phone = form.Phone
            };
        }

        public static Part ToModel(this PartViewModel form)
        {
            return new Part
            {
                SupplierId = form.SupplierId,
                Name = form.Name,
                PartType = form.PartType,
                Unit = form.Unit
            };
        }

        public static JobPart ToModel(this JobPartViewModel form)
        {
            return new JobPart
            {
                JobId = form.JobId,
                PartId = form.PartId,
                Quantity = form.Quantity,
                PartStatus = form.PartStatus
            };
        }

        public static Payment ToModel(this PaymentViewModel form)
        {
            return new Payment
            {
                JobId = form.JobId,
                Amount = form.Amount,
                PaymentType = form.PaymentType
            };
        }
    }
}
