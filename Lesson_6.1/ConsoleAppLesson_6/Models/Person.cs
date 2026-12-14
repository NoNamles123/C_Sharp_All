using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.Models
{
    internal class Person
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string PhoneNumber { get; set; }
        public Address Address { get; set; }
        public override string ToString()
        {
            return $"{Name} {LastName}, Вік: {Age}, Телефон: {PhoneNumber}, Адреса: {Address.City}, {Address.Street}, {Address.HouseNumber}";
        }
    }
}
