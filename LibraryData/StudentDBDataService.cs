using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class StudentDBDataService
    {
        static List<Student> Query(string where, params SqlParameter[] parameters)
        {
            var students = new List<Student>();
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand($"SELECT StudentNumber, StudentName FROM Student {where} ORDER BY StudentNumber", conn);
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                students.Add(new Student
                {
                    StudentNumber = reader["StudentNumber"].ToString()!,
                    StudentName = reader["StudentName"].ToString()!
                });
            return students;
        }

        public List<Student> RetrieveAllStudents() => Query("");

        public Student? GetStudent(string studentNumber)
        {
            if (string.IsNullOrWhiteSpace(studentNumber))
                return null;
            return Query("WHERE StudentNumber = @No", new SqlParameter("@No", studentNumber.Trim())).FirstOrDefault();
        }

        public bool IsStudentNumberExists(string studentNumber) => GetStudent(studentNumber) != null;

        public bool AddStudent(Student student)
        {
            if (student == null || string.IsNullOrWhiteSpace(student.StudentNumber))
                return false;
            if (IsStudentNumberExists(student.StudentNumber))
                return false;

            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("INSERT INTO Student (StudentNumber, StudentName) VALUES (@No, @Name)", conn);
            cmd.Parameters.AddWithValue("@No", student.StudentNumber.Trim());
            cmd.Parameters.AddWithValue("@Name", student.StudentName?.Trim() ?? "");
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateStudent(Student student)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("UPDATE Student SET StudentName=@Name WHERE StudentNumber=@No", conn);
            cmd.Parameters.AddWithValue("@No", student.StudentNumber);
            cmd.Parameters.AddWithValue("@Name", student.StudentName);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool RemoveStudent(string studentNumber)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("DELETE FROM Student WHERE StudentNumber=@No", conn);
            cmd.Parameters.AddWithValue("@No", studentNumber);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
