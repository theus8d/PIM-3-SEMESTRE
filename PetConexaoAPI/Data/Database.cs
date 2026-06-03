using MySql.Data.MySqlClient;

namespace PetConexaoAPI.Data
{
    public class Database
    {
        private readonly IConfiguration _configuration;

        public Database(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public MySqlConnection GetConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? "server=localhost;database=petconexao;user=root;password=;";
            
            return new MySqlConnection(connectionString);
        }
    }
}
