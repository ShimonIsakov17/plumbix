namespace PlumbixWS.PlumbixORM
{
    /// <summary>The actions every table with a single key supports.</summary>
    public interface IRepository<T>
    {
        List<T> GetAll();
        T? GetById(int id);
        bool Insert(T model);
        bool Update(T model);
        bool Delete(int id);
    }
}
