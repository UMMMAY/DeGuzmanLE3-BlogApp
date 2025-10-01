using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace BlogDataLibrary.Database
{
    public class SqlDataAccess : ISqlDataAccess
    {
        private readonly IConfiguration _config;
        private readonly string _connectionStringName = "Default";

        public SqlDataAccess(IConfiguration config)
        {
            _config = config;
        }

        public List<T> LoadData<T, U>(string storedProcedure, U parameters, string connectionStringName = "Default")
        {
            using IDbConnection connection = new SqlConnection(_config.GetConnectionString(connectionStringName));
            return connection.Query<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public void SaveData<T>(string storedProcedure, T parameters, string connectionStringName = "Default")
        {
            using IDbConnection connection = new SqlConnection(_config.GetConnectionString(connectionStringName));
            connection.Execute(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
        }
    }
}
