using System.Data;
using System.Data.OleDb;

namespace PlumbixWS.PlumbixORM
{
    /// <summary>
    /// The only class that talks to the Access file.
    /// The connection opens on first use, and closes when the request ends (Dispose).
    /// </summary>
    public class DbContext : IDbContext, IDisposable
    {
        private readonly OleDbConnection connection;
        private OleDbTransaction? transaction;

        public DbContext(IConfiguration configuration, IWebHostEnvironment environment)
        {
            string provider = configuration["Database:Provider"] ?? "Microsoft.ACE.OLEDB.12.0";
            string file = configuration["Database:File"] ?? "App_Data/plumbix.accdb";

            // The path is relative to the project folder, so it works on every computer.
            string fullPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, file));
            this.connection = new OleDbConnection($"Provider={provider};Data Source={fullPath}");
        }

        public IDataReader Read(string sql, params DbParam[] parameters)
        {
            // The reader still needs its command, so the command is not disposed here.
            return CreateCommand(sql, parameters).ExecuteReader();
        }

        public int Execute(string sql, params DbParam[] parameters)
        {
            using OleDbCommand command = CreateCommand(sql, parameters);
            return command.ExecuteNonQuery();
        }

        public int InsertAndGetId(string sql, params DbParam[] parameters)
        {
            Execute(sql, parameters);
            using OleDbCommand command = CreateCommand("SELECT @@IDENTITY");
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public void BeginTransaction()
        {
            OpenIfNeeded();
            this.transaction = this.connection.BeginTransaction();
        }

        public void Commit()
        {
            this.transaction?.Commit();
            this.transaction = null;
        }

        public void Rollback()
        {
            this.transaction?.Rollback();
            this.transaction = null;
        }

        public void Dispose()
        {
            this.transaction?.Dispose();
            this.connection.Dispose();
        }

        // Important: OleDb matches parameters by ORDER, not by name.
        // They must be passed in the same order in which they appear in the SQL.
        private OleDbCommand CreateCommand(string sql, params DbParam[] parameters)
        {
            OpenIfNeeded();
            OleDbCommand command = new OleDbCommand(sql, this.connection);
            command.Transaction = this.transaction;
            foreach (DbParam parameter in parameters)
                command.Parameters.Add(new OleDbParameter(parameter.Name, parameter.Value ?? DBNull.Value));
            return command;
        }

        private void OpenIfNeeded()
        {
            if (this.connection.State != ConnectionState.Open)
                this.connection.Open();
        }
    }
}
