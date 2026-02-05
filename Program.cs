namespace Assignment_4._2
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Data.students.Add(new Student() {Id = 1, FirstName = "John", LastName = "Doe", Address = "New York", GPA = 1.0, MonthOfAdmission = ((MonthOfAdmission)3) });
            Data.accounts.Add("Teacher", "Admin");
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            using var login = new Login();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Form1());
            }

        }
    }
}