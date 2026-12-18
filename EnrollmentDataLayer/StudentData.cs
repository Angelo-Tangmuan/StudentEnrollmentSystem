using System.Data;
using Microsoft.Data.SqlClient;

namespace EnrollmentDataLayer
{
    // Only this class talks to the database.
    public class StudentData
    {
        private static SqlConnection Open()
        {
            return Database.Open();
        }

        public int GetLastStudentSequence()
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(StudentNumber, 6, 5) AS INT)), 0) FROM Students", connection);
            return (int)command.ExecuteScalar()!;
        }

        // Saves the student and their login together: both are saved, or neither.
        public void InsertStudentWithAccount(string studentNumber, string firstName, string middleName,
            string lastName, string program, int yearLevel, string section, string passwordHash)
        {
            using SqlConnection connection = Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            using (SqlCommand student = new SqlCommand(
                @"INSERT INTO Students (StudentNumber, FirstName, MiddleName, LastName, Program, YearLevel, Section)
                  VALUES (@StudentNumber, @FirstName, @MiddleName, @LastName, @Program, @YearLevel, @Section)",
                connection, transaction))
            {
                student.Parameters.AddWithValue("@StudentNumber", studentNumber);
                student.Parameters.AddWithValue("@FirstName", firstName);
                student.Parameters.AddWithValue("@MiddleName", middleName == "" ? DBNull.Value : middleName);
                student.Parameters.AddWithValue("@LastName", lastName);
                student.Parameters.AddWithValue("@Program", program);
                student.Parameters.AddWithValue("@YearLevel", yearLevel);
                student.Parameters.AddWithValue("@Section", section);
                student.ExecuteNonQuery();
            }

            // The student's username is their student number.
            using (SqlCommand account = new SqlCommand(
                "INSERT INTO Accounts (Username, PasswordHash, Role) VALUES (@Username, @PasswordHash, 'Student')",
                connection, transaction))
            {
                account.Parameters.AddWithValue("@Username", studentNumber);
                account.Parameters.AddWithValue("@PasswordHash", passwordHash);
                account.ExecuteNonQuery();
            }

            transaction.Commit();
        }

        public bool StudentExists(string studentNumber)
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                "SELECT COUNT(*) FROM Students WHERE StudentNumber = @StudentNumber", connection);
            command.Parameters.AddWithValue("@StudentNumber", studentNumber);
            return (int)command.ExecuteScalar()! > 0;
        }

        public DataTable GetStudent(string studentNumber)
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                @"SELECT FirstName, MiddleName, LastName, Program, YearLevel, Section
                  FROM Students WHERE StudentNumber = @StudentNumber", connection);
            command.Parameters.AddWithValue("@StudentNumber", studentNumber);
            return Load(command);
        }

        public DataTable GetSubjects()
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                "SELECT SubjectCode, SubjectTitle, Units FROM Subjects ORDER BY SubjectCode", connection);
            return Load(command);
        }

        public DataTable GetEnrolledSubjects(string studentNumber)
        {
            using SqlConnection connection = Open();
            using SqlCommand command = new SqlCommand(
                @"SELECT s.SubjectCode, s.SubjectTitle, s.Units
                  FROM Enrollments e
                  INNER JOIN Subjects s ON s.SubjectCode = e.SubjectCode
                  WHERE e.StudentNumber = @StudentNumber
                  ORDER BY s.SubjectCode", connection);
            command.Parameters.AddWithValue("@StudentNumber", studentNumber);
            return Load(command);
        }

        public void InsertEnrollments(string studentNumber, List<string> subjectCodes)
        {
            using SqlConnection connection = Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            foreach (string subjectCode in subjectCodes)
            {
                using SqlCommand command = new SqlCommand(
                    "INSERT INTO Enrollments (StudentNumber, SubjectCode) VALUES (@StudentNumber, @SubjectCode)",
                    connection, transaction);
                command.Parameters.AddWithValue("@StudentNumber", studentNumber);
                command.Parameters.AddWithValue("@SubjectCode", subjectCode);
                command.ExecuteNonQuery();
            }

            // Saves all subjects together, or none if one of them fails.
            transaction.Commit();
        }

        public void DeleteEnrollments(string studentNumber, List<string> subjectCodes)
        {
            using SqlConnection connection = Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            foreach (string subjectCode in subjectCodes)
            {
                using SqlCommand command = new SqlCommand(
                    "DELETE FROM Enrollments WHERE StudentNumber = @StudentNumber AND SubjectCode = @SubjectCode",
                    connection, transaction);
                command.Parameters.AddWithValue("@StudentNumber", studentNumber);
                command.Parameters.AddWithValue("@SubjectCode", subjectCode);
                command.ExecuteNonQuery();
            }

            // Drops all the checked subjects together, or none if one of them fails.
            transaction.Commit();
        }

        private static DataTable Load(SqlCommand command)
        {
            DataTable table = new DataTable();
            using SqlDataReader reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }
    }
}
