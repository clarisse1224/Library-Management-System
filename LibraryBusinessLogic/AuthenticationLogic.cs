using LibraryData;

namespace LibraryBusinessLogic
{
    public class AuthenticationLogic
    {
        AdminJsonDataService adminDS = new AdminJsonDataService();
        StudentJsonDataService studentDS = new StudentJsonDataService();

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
