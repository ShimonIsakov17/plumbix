namespace PlumbixWS.PlumbixORM
{
    /// <summary>
    /// Gives the controllers every repository over ONE shared connection.
    /// Each repository is created only when it is first used.
    /// </summary>
    public class UOWRepositories
    {
        private readonly IDbContext dbContext;
        private readonly UOWCreators creators;

        private ClientRepository? clients;
        private UserRepository? users;
        private ServiceTypeRepository? serviceTypes;
        private SupplierRepository? suppliers;
        private PartRepository? parts;
        private JobRepository? jobs;
        private JobPartRepository? jobParts;
        private PaymentRepository? payments;

        public UOWRepositories(IDbContext dbContext, UOWCreators creators)
        {
            this.dbContext = dbContext;
            this.creators = creators;
        }

        public ClientRepository Clients =>
            this.clients ??= new ClientRepository(this.dbContext, this.creators.ClientCreator);

        public UserRepository Users =>
            this.users ??= new UserRepository(this.dbContext, this.creators.UserCreator);

        public ServiceTypeRepository ServiceTypes =>
            this.serviceTypes ??= new ServiceTypeRepository(this.dbContext, this.creators.ServiceTypeCreator);

        public SupplierRepository Suppliers =>
            this.suppliers ??= new SupplierRepository(this.dbContext, this.creators.SupplierCreator);

        public PartRepository Parts =>
            this.parts ??= new PartRepository(this.dbContext, this.creators.PartCreator);

        public JobRepository Jobs =>
            this.jobs ??= new JobRepository(this.dbContext, this.creators.JobCreator);

        public JobPartRepository JobParts =>
            this.jobParts ??= new JobPartRepository(this.dbContext, this.creators.JobPartCreator);

        public PaymentRepository Payments =>
            this.payments ??= new PaymentRepository(this.dbContext, this.creators.PaymentCreator);

        /// <summary>Runs several changes together: all of them are saved, or none of them.</summary>
        public void InTransaction(Action work)
        {
            this.dbContext.BeginTransaction();
            try
            {
                work();
                this.dbContext.Commit();
            }
            catch
            {
                this.dbContext.Rollback();
                throw;
            }
        }
    }
}
