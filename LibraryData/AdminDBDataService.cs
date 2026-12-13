using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class AdminDBDataService
    {
        public List<Admin> GetAllAdmins()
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

        public bool IsAdminIdExists(string adminId) =>
            GetAllAdmins().Any(a => string.Equals(a.AdminID, adminId?.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
