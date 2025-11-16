using System.Data;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using ETSolar.Model;


namespace ETSolar.Data
{
    public class OracleDapperRepository
    {
        private readonly string _connString;
        public OracleDapperRepository(string connString)
        {
            _connString = connString;
        }


        private IDbConnection CreateConnection()
        {
            return new OracleConnection(_connString);
        }


        // Users
        public async Task<IEnumerable<App_user>> GetAllUsersAsync()
        {
            using var db = CreateConnection();
            var sql = "SELECT USer_id, User_name, User_email, User_password, IsActive, CreatedOn FROM App_uers";
            return await db.QueryAsync<App_user>(sql);
        }


        public async Task<App_user?> GetUserByIdAsync(decimal id)
        {
            using var db = CreateConnection();
            var sql = "SELECT USer_id, User_name, User_email, User_password, IsActive, CreatedOn FROM App_uers WHERE USer_id = :Id";
            return await db.QueryFirstOrDefaultAsync<App_user>(sql, new { Id = id });
        }


        public async Task<int> CreateUserAsync(App_user user)
        {
            OracleConnection.ClearAllPools();
            using var db = CreateConnection();
            var sql = @"INSERT INTO App_uers(USer_id, User_name, User_email, User_password, IsActive, CreatedOn)
                        VALUES(:USer_id, :User_name, :User_email, :User_password, :IsActive, :CreatedOn)";
            var parameters = new
            {
                USer_id = user.USer_id,
                User_name = user.User_name,
                User_email = user.User_email,
                User_password = user.User_password,
                IsActive = user.IsActive,
                CreatedOn = ""
            };
            return await db.ExecuteAsync(sql, parameters);
        }


        // User rights
        public async Task<IEnumerable<App_User_rights>> GetRightsByUserIdAsync(decimal userId)
        {
            using var db = CreateConnection();
            var sql = "SELECT User_id, Module_id, CanInsert, CanUpdate, CanDelete FROM APP_User_rights WHERE User_id = :UserId";
            return await db.QueryAsync<App_User_rights>(sql, new { UserId = userId });
        }


    
    }
}