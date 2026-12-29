using System.Data;

namespace PlumbixWS.PlumbixORM
{
    /// <summary>
    /// The base of all repositories. The reading loop is written once here,
    /// so each repository contains only its own SQL.
    /// </summary>
    public abstract class Repository<T> where T : class
    {
        protected readonly IDbContext dbContext;
        private readonly IModelCreator<T> creator;

        protected Repository(IDbContext dbContext, IModelCreator<T> creator)
        {
            this.dbContext = dbContext;
            this.creator = creator;
        }

        protected List<T> ReadList(string sql, params DbParam[] parameters)
        {
            List<T> list = new List<T>();
            using IDataReader reader = this.dbContext.Read(sql, parameters);
            while (reader.Read())
                list.Add(this.creator.CreateModel(reader));
            return list;
        }

        protected T? ReadOne(string sql, params DbParam[] parameters)
        {
            using IDataReader reader = this.dbContext.Read(sql, parameters);
            return reader.Read() ? this.creator.CreateModel(reader) : null;
        }
    }
}
