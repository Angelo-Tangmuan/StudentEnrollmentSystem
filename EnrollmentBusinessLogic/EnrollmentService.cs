using System.Data;
using System.Text.RegularExpressions;
using EnrollmentDataLayer;

namespace EnrollmentBusinessLogic
{
    // The rules of the system. An ArgumentException means a rule was broken.
    public class EnrollmentService
    {
        private readonly StudentData data = new StudentData();

        // The programs a student can be added to: the short code is what is saved,
        // the full name is what the screen shows.
        public static readonly (string Code, string Name)[] Programs =
        {
            ("BSIT", "Bachelor of Science in Information Technology"),
            ("DIT", "Diploma in Information Technology")
        };

        // The sections that exist in every year level.
        public static readonly string[] Sections = { "1", "2" };

        // Registers a student and creates their login. Returns the new student number
        // and a temporary password. The password can only be shown now, because
        // only a hash of it is stored.
        public (string StudentNumber, string TemporaryPassword) AddStudent(string firstName, string middleName,
            string lastName, string program, string yearLevel, string section)
        {
            firstName = CheckName(firstName, "First name", true);
            middleName = CheckName(middleName, "Middle name", false);
            lastName = CheckName(lastName, "Last name", true);

            if (program == "" || yearLevel == "" || section == "")
                throw new ArgumentException("Please select the program, year and section.");

            if (!Programs.Any(p => p.Code == program))
                throw new ArgumentException("Please select a valid program.");

            if (!int.TryParse(yearLevel, out int year) || year < 1 || year > 4)
                throw new ArgumentException("Year must be a number from 1 to 4.");

            if (!Sections.Contains(section))
                throw new ArgumentException("Section must be " + string.Join(" or ", Sections) + ".");

            int next = data.GetLastStudentSequence() + 1;
            string studentNumber = $"{DateTime.Now.Year}-{next:D5}-BN-0";

            string temporaryPassword = PasswordHasher.GenerateTemporaryPassword();
            data.InsertStudentWithAccount(studentNumber, firstName, middleName, lastName,
                program, year, section, PasswordHasher.Hash(temporaryPassword));

            return (studentNumber, temporaryPassword);
        }

        public List<Subject> GetSubjects()
        {
            return ToSubjects(data.GetSubjects());
        }

        // A student can take at most this many units.
        public const int MaxUnits = 24;

        public void EnrollSubjects(string studentNumber, List<string> subjectCodes)
        {
            studentNumber = CheckStudent(studentNumber);

            if (subjectCodes.Count == 0)
                throw new ArgumentException("Please check at least one subject.");

            DataTable enrolledTable = data.GetEnrolledSubjects(studentNumber);
            List<string> enrolled = enrolledTable.Rows
                .Cast<DataRow>()
                .Select(row => (string)row["SubjectCode"])
                .ToList();

            List<string> duplicates = subjectCodes.Where(code => enrolled.Contains(code)).ToList();
            if (duplicates.Count > 0)
                throw new ArgumentException("Already enrolled in: " + string.Join(", ", duplicates));

            // Unit limit: the units already enrolled plus the units being added.
            DataTable allSubjects = data.GetSubjects();
            int newUnits = 0;
            foreach (string code in subjectCodes)
            {
                DataRow? subject = allSubjects.Rows
                    .Cast<DataRow>()
                    .FirstOrDefault(row => (string)row["SubjectCode"] == code);

                if (subject == null)
                    throw new ArgumentException("Unknown subject: " + code);

                newUnits += (int)subject["Units"];
            }

            int total = SumUnits(enrolledTable) + newUnits;
            if (total > MaxUnits)
                throw new ArgumentException($"That would make {total} units. The maximum is {MaxUnits} units.");

            data.InsertEnrollments(studentNumber, subjectCodes);
        }

        // The subjects the student is not enrolled in yet.
        public List<Subject> GetAvailableSubjects(string studentNumber)
        {
            studentNumber = CheckStudent(studentNumber);

            List<string> enrolled = data.GetEnrolledSubjects(studentNumber).Rows
                .Cast<DataRow>()
                .Select(row => (string)row["SubjectCode"])
                .ToList();

            return ToSubjects(data.GetSubjects())
                .Where(subject => !enrolled.Contains(subject.Code))
                .ToList();
        }

        public int GetEnrolledUnits(string studentNumber)
        {
            studentNumber = CheckStudent(studentNumber);
            return SumUnits(data.GetEnrolledSubjects(studentNumber));
        }

        // The data layer gives back raw table rows. Everything above it gets Subject objects.
        private static List<Subject> ToSubjects(DataTable table)
        {
            return table.Rows
                .Cast<DataRow>()
                .Select(row => new Subject((string)row["SubjectCode"], (string)row["SubjectTitle"], (int)row["Units"]))
                .ToList();
        }

        private static int SumUnits(DataTable subjects)
        {
            return subjects.Rows.Cast<DataRow>().Sum(row => (int)row["Units"]);
        }

        // Drops subjects from a student's enrollment. Used by the faculty Drop Subject screen.
        public void DropSubjects(string studentNumber, List<string> subjectCodes)
        {
            studentNumber = CheckStudent(studentNumber);

            if (subjectCodes.Count == 0)
                throw new ArgumentException("Please check at least one subject to drop.");

            List<string> enrolled = data.GetEnrolledSubjects(studentNumber).Rows
                .Cast<DataRow>()
                .Select(row => (string)row["SubjectCode"])
                .ToList();

            List<string> notEnrolled = subjectCodes.Where(code => !enrolled.Contains(code)).ToList();
            if (notEnrolled.Count > 0)
                throw new ArgumentException("Not enrolled in: " + string.Join(", ", notEnrolled));

            data.DeleteEnrollments(studentNumber, subjectCodes);
        }

        public List<Subject> GetEnrolledSubjects(string studentNumber)
        {
            studentNumber = CheckStudent(studentNumber);
            return ToSubjects(data.GetEnrolledSubjects(studentNumber));
        }

        // Checks the student number and returns a line describing the student:
        // "Garcia, Juan C. - BSIT 2-1" (Surname, First Name Middle Initial. - Program Year-Section).
        // Throws an ArgumentException if the number is blank or not found.
        public string GetStudentDetails(string studentNumber)
        {
            studentNumber = CheckStudent(studentNumber);
            DataRow row = data.GetStudent(studentNumber).Rows[0];

            string middle = row["MiddleName"] == DBNull.Value ? "" : ((string)row["MiddleName"]).Trim();
            string initial = middle == "" ? "" : $" {char.ToUpper(middle[0])}.";

            string name = $"{row["LastName"]}, {row["FirstName"]}{initial}";
            return $"{name} - {row["Program"]} {row["YearLevel"]}-{row["Section"]}";
        }

        // Names must start with a letter and may contain letters, spaces, hyphens,
        // apostrophes and periods, up to 50 characters (the size of the database column).
        private static string CheckName(string name, string label, bool required)
        {
            name = name.Trim();

            if (name == "")
            {
                if (required)
                    throw new ArgumentException($"Please enter the {label.ToLower()}.");
                return name;
            }

            if (name.Length > 50)
                throw new ArgumentException($"{label} must be 50 characters or fewer.");

            if (!Regex.IsMatch(name, @"^\p{L}[\p{L} .'-]*$"))
                throw new ArgumentException($"{label} may only contain letters, spaces, hyphens, apostrophes and periods.");

            return name;
        }

        private string CheckStudent(string studentNumber)
        {
            studentNumber = studentNumber.Trim().ToUpper();

            if (studentNumber == "")
                throw new ArgumentException("Please enter a student number.");

            if (!data.StudentExists(studentNumber))
                throw new ArgumentException("Student number not found.");

            return studentNumber;
        }
    }
}
