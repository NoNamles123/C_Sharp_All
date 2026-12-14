using Lesson_10.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_10.Models
{
    public class Students
    {
        public string Name { get; set; }

        public string Surname { get; set; }
        public string LastName { get; set; }
        public override string ToString()
        {
            return $"{this.Name} {this.Surname} {this.LastName}";
        }
        /////////////////////////////
        public void StartExamEvent(object sender, ExamEventArgs args)
        {
            Console.WriteLine($"Student {this.Name} {this.Surname} {this.LastName} Starting exam from" +
                $"{args.Task} in {args.Time.ToShortTimeString()}.");
        }
        public void EndExamEvent(object sender, ExamEventArgs args)
        {
            Console.WriteLine($"Student {this.Name} {this.Surname} {this.LastName} has finished the exam from {args.Task} in {args.Time.ToShortTimeString()} .");
        }
    }
}
