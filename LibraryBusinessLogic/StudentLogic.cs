using LibraryData;

namespace LibraryBusinessLogic
{
    public class StudentLogic
    {
        StudentJsonDataService studentDS = new StudentJsonDataService();

        public Student? GetStudent(string studentNumber) => studentDS.GetStudent(studentNumber);

        public List<Student> GetAllStudents() => studentDS.RetrieveAllStudents();

        public OperationResult RegisterStudent(string studentNumber, string studentName)
        {
            if (string.IsNullOrWhiteSpace(studentNumber) || string.IsNullOrWhiteSpace(studentName))
                return new OperationResult(false, "Student number and name are required.");
            if (studentDS.IsStudentNumberExists(studentNumber))
                return new OperationResult(false, "That student number is already registered.");

            studentDS.AddStudent(new Student { StudentNumber = studentNumber, StudentName = studentName });
            return new OperationResult(true, "Student registered.");
        }
    }
}
