using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_12.Modules
{
    internal class People
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public GenderEnum Gender { get; set; }
        public override string ToString()
        {
            return $"{Name} {LastName} {BirthDate} {Gender}";
        }
    }
    enum GenderEnum
    {
        Male,
        Female
    }
}
