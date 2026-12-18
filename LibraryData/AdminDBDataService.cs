using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class AdminDBDataService
    {
        public List<Admin> RetrieveAllAdmins()
        {
            var admins = new List<Admin>();
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("SELECT AdminID, AdminName FROM Admin", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                admins.Add(new Admin
                {
                    AdminID = reader["AdminID"].ToString()!,
                    AdminName = reader["AdminName"].ToString()!
                });
            return admins;
        }

        public bool IsAdminIdExists(string adminId)
        {
            if (string.IsNullOrWhiteSpace(adminId))
                return false;

            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Admin WHERE AdminID = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", adminId.Trim());
            conn.Open();
            return (int)cmd.ExecuteScalar()! > 0;
        }
    }
}
