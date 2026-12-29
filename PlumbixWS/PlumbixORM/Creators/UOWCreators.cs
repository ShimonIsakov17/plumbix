namespace PlumbixWS.PlumbixORM
{
    /// <summary>All the creators in one place. They hold no data, so one copy serves everyone.</summary>
    public class UOWCreators
    {
        public ClientCreator ClientCreator { get; } = new ClientCreator();
        public UserCreator UserCreator { get; } = new UserCreator();
        public ServiceTypeCreator ServiceTypeCreator { get; } = new ServiceTypeCreator();
        public SupplierCreator SupplierCreator { get; } = new SupplierCreator();
        public PartCreator PartCreator { get; } = new PartCreator();
        public JobCreator JobCreator { get; } = new JobCreator();
        public JobPartCreator JobPartCreator { get; } = new JobPartCreator();
        public PaymentCreator PaymentCreator { get; } = new PaymentCreator();
    }
}
