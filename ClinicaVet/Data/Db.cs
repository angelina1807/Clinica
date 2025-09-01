using Microsoft.Data.SqlClient;

namespace ClinicaVet.Data
{
    public static class Db
    {
        
        private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=ClinicaVet;Trusted_Connection=True;";

        
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
