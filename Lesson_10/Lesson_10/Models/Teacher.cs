using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_10.Models
{
    public class Teacher
    {
        public string Name { get; set; }

        public string Surname { get; set; }
        public string LastName { get; set; }
        public override string ToString()
        {
            return $"{this.Name} {this.Surname} {this.LastName}";
        }
        //////////////////////////////
        
    }
}
