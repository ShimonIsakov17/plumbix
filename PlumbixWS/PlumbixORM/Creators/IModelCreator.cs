using System.Data;

namespace PlumbixWS.PlumbixORM
{
    /// <summary>Turns the current database row into an object.</summary>
    public interface IModelCreator<T>
    {
        T CreateModel(IDataReader reader);
    }
}
