using Lesson_10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Lesson_10.Services
{
    public delegate void ExamDelegate(object sender, ExamEventArgs args);
    public class ExamEventArgs : EventArgs
    {
        public string Task { get; set; }
        public DateTime Time { get; set; }
        public Teacher GetTeacher { get; set; }
    }
    internal class Session
    {
        public string Season { get; set; }
        public event ExamDelegate examEvent;
        //public event Action examActionEvent;
        public void Exam(ExamEventArgs args)
        {
            Console.WriteLine($"Session {this.Season} has started the exam.");

            examEvent?.Invoke(this, args);
        }
    }
}
