using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4._2
{
    internal class Data
    {
        public static List<Student> students = new List<Student>();
        public static Dictionary<string,string> accounts = new Dictionary<string,string>();

        public static void UpdateBestStudentFile()
        {
            if (students.Count == 0)
            {
                File.WriteAllText("best_student.txt", string.Empty);
                return;
            }

            var student = students
                .OrderByDescending(s => s.GPA)
                .First();

            var line = $"Id: {student.Id}; First name: {student.FirstName}; Last name: {student.LastName}; Address: {student.Address}; GPA: {student.GPA}; Month of admission: {student.MonthOfAdmission}";
            File.WriteAllText("best_student.txt", line + Environment.NewLine);
        }
    }
}
