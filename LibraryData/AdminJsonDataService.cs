namespace LibraryData
{
    public class AdminJsonDataService : JsonDataService<Admin>
    {
        public AdminJsonDataService() : base("Admin.json") { }

        public bool IsAdminIdExists(string adminId)
        {
            if (string.IsNullOrWhiteSpace(adminId))
                return false;

            return RetrieveDataFromJsonFile().Any(a =>
                string.Equals(a.AdminID, adminId.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public List<Admin> RetrieveAllAdmins() => RetrieveDataFromJsonFile();
    }
}
