using System.Data;

namespace PlumbixWS.PlumbixORM
{
    /// <summary>Everything the repositories need from a database.</summary>
    public interface IDbContext
    {
        // Runs a SELECT and returns a reader over the rows.
        IDataReader Read(string sql, params DbParam[] parameters);

        // Runs an INSERT, UPDATE or DELETE and returns how many rows changed.
        int Execute(string sql, params DbParam[] parameters);

        // Runs an INSERT and returns the AutoNumber the database gave the new row.
        int InsertAndGetId(string sql, params DbParam[] parameters);

        void BeginTransaction();
        void Commit();
        void Rollback();
    }

    /// <summary>One value that is sent to the database separately from the SQL text.</summary>
    public record DbParam(string Name, object? Value);
}
