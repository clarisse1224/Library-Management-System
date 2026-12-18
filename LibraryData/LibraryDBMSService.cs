using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class LibraryDBMSService
    {
        static string connectionString
            = "Data Source=localhost\\SQLEXPRESS; Initial Catalog=LibraryDB; Integrated Security=True; TrustServerCertificate=True;";

        public static SqlConnection CreateConnection() => new SqlConnection(connectionString);
    }
}
