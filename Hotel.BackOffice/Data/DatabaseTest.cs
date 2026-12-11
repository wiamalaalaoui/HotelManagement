using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace Hotel.BackOffice.Data
{
    public static class DatabaseTest
    {
        public static async Task TesterConnexionAsync()
        {
            using var connexion = new SqlConnection(
                DatabaseConfig.ConnectionString);

            await connexion.OpenAsync();
        }
    }
}