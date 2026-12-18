using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class LibraryDBMSService
    {
        static string connectionString
            = "Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=LibraryDB; Integrated Security=True; TrustServerCertificate=True;";

        public static SqlConnection CreateConnection() => new SqlConnection(connectionString);

        public static bool TestConnection(out string error)
        {
            try
            {
                using var conn = CreateConnection();
                conn.Open();
                error = "";
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
