using LibraryData;

namespace LibraryForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            if (!LibraryDBMSService.TestConnection(out string dbError))
            {
                MessageBox.Show("Cannot connect to SQL Server:\n" + dbError +
                    "\n\nRun LibraryDB.sql in SSMS and check the server name in LibraryDBMSService.cs.",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new RoleSelectForm());
        }
    }
}
