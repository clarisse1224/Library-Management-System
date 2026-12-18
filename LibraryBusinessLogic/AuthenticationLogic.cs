using LibraryData;

namespace LibraryBusinessLogic
{
    public class AuthenticationLogic
    {
        AdminDBDataService adminDS = new AdminDBDataService();
        StudentDBDataService studentDS = new StudentDBDataService();

        public bool IsAdminIdCorrect(string userinput)
        {
            return adminDS.IsAdminIdExists(userinput);
        }

        public bool IsStudentNumberCorrect(string userinput)
        {
            return studentDS.IsStudentNumberExists(userinput);
        }
    }
}
