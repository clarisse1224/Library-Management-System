using Microsoft.Data.SqlClient;

namespace LibraryData
{
    public class StudentDBDataService
    {
        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("SELECT StudentNumber, StudentName FROM Student", conn);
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

        public Student? GetStudent(string studentNumber) =>
            GetAllStudents().FirstOrDefault(s =>
                string.Equals(s.StudentNumber, studentNumber?.Trim(), StringComparison.OrdinalIgnoreCase));

        public bool CreateStudent(Student student)
        {
            using var conn = LibraryDBMSService.CreateConnection();
            using var cmd = new SqlCommand("INSERT INTO Student (StudentNumber, StudentName) VALUES (@No, @Name)", conn);
            cmd.Parameters.AddWithValue("@No", student.StudentNumber);
            cmd.Parameters.AddWithValue("@Name", student.StudentName);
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
