namespace LibraryData
{
    public class StudentJsonDataService : JsonDataService<Student>
    {
        public StudentJsonDataService() : base("Student.json") { }

        public bool IsStudentNumberExists(string studentNumber)
        {
            return GetStudent(studentNumber) != null;
        }

        public Student? GetStudent(string studentNumber)
        {
            if (string.IsNullOrWhiteSpace(studentNumber))
                return null;

            return RetrieveDataFromJsonFile().FirstOrDefault(s =>
                string.Equals(s.StudentNumber, studentNumber.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public bool AddStudent(Student student)
        {
            if (student == null || string.IsNullOrWhiteSpace(student.StudentNumber))
                return false;
            if (IsStudentNumberExists(student.StudentNumber))
                return false;

            var students = RetrieveDataFromJsonFile();
            students.Add(new Student
            {
                StudentNumber = student.StudentNumber.Trim(),
                StudentName = student.StudentName?.Trim() ?? string.Empty
            });
            SaveDataToJsonFile(students);
            return true;
        }

        public List<Student> RetrieveAllStudents() => RetrieveDataFromJsonFile();
    }
}
