using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_4._2
{
    public enum MonthOfAdmission
    {
        January,
        February,
        March,
        April,
        May,
        June,
        July,
        August,
        September,
        October,
        November,
        December
    }
    public class Student
    {
        private int id;
        private string firstName;
        private string lastName;
        private string address;
        private double gpa;

        public int Id { get { return id; } set { id = value; } }
        public string FirstName { get { return firstName; } set { firstName = value; } }
        public string LastName { get { return lastName; } set { lastName = value; } }
        public string Address { get { return address; } set { address = value; } }
        public double GPA { get { return gpa; } set { gpa = value; } }
        public MonthOfAdmission MonthOfAdmission { get; set; }

    }
}
