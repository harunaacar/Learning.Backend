using LearningBackend.Models;
using LearningBackend.Service;
using Oracle.ManagedDataAccess.Client;

namespace LearningBackend.Services
{
    public class DBOTestService : IDBOTestService
    {
        private readonly IConfiguration _configuration;

        public DBOTestService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string TestConnection()
        {
            string connectionString = _configuration.GetConnectionString("OracleConnection") ?? "";

            using (var connection = new OracleConnection(connectionString))
            {
                connection.Open();
                return "Bağlantı başarılı";
            }
        }
        public class UserService : IUserService
        {
            private readonly IConfiguration _configuration;

            public UserService(IConfiguration configuration)
            {
                _configuration = configuration;
            }

            public string AddUser(User user)
            {
                var connectionString = _configuration.GetConnectionString("OracleConnection");

                using var connection = new OracleConnection(connectionString);
                connection.Open();

                string query = @"INSERT INTO XXHR.TABLE_USER
                             (ID, NAME, SURNAME, MAIL, PASSWORD, DOB) 
                             VALUES 
                             (:ID, :NAME, :SURNAME, :MAIL, :PASSWORD, :DOB)";

                using var command = new OracleCommand(query, connection);

                command.Parameters.Add("ID", OracleDbType.Int32).Value = user.Id;
                command.Parameters.Add("NAME", OracleDbType.Varchar2).Value = user.Name;
                command.Parameters.Add("SURNAME", OracleDbType.Varchar2).Value = user.Surname;
                command.Parameters.Add("MAIL", OracleDbType.Varchar2).Value = user.Mail;
                command.Parameters.Add("PASSWORD", OracleDbType.Varchar2).Value = user.Password;
                command.Parameters.Add("DOB", OracleDbType.Date).Value = user.DOB;

                command.ExecuteNonQuery();

                return "User eklendi";
            }
        }
    }
}
