using System;

namespace BLL.Modules
{
    public class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }
        public decimal Salary { get; set; }
        public string Position { get; set; }
        public DateTime HireDate { get; set; }

        public Employee(string name, string surname,
            DateTime birthDate, decimal salary,
            string position, DateTime hireDate)
        {
            Name = name;
            Surname = surname;
            BirthDate = birthDate;
            Salary = salary;
            Position = position;
            HireDate = hireDate;
        }
    }
}