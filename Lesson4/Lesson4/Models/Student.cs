using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace Lesson4.Models
{
    internal class Student
    {
        private int id;
        private string name;
        private string lastname;

        public string Name
        {
            get { return this.name; }
            set
            {
                if (!String.IsNullOrEmpty(value) && !String.IsNullOrWhiteSpace(value))
                {
                    this.name = value;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid name!!!!");
                    Console.ResetColor();
                }
            }
        }
        public string Lastname
        {
            get { return this.lastname; }
            set
            {
                if (!String.IsNullOrEmpty(value) && !String.IsNullOrWhiteSpace(value))
                {
                    this.lastname = value;
                }
                else
                {
                    throw new Exception("Invalid lastname!");
                }
            }
        }
        public DateTime Birthday
        {
            get;
            set;
        }
        private string facultet;
        public string Facultet
        {
            get => this.facultet;
        }
        public Student()
        {
            facultet = "Computer Science";
            id = count;
            count ++;

        }
        public Student(string name, string lastname, DateTime birthday)
        {
            this.name = name;
            this.lastname = lastname;
            this.Birthday = birthday;
        }
        //public string Print()
        //{
        //    return $"[ID: {this.id}] Name: {this.name}, Lastname: {this.lastname}, Birthday: {this.Birthday.ToShortDateString()}, Facultet: {this.facultet}";
        //}
        public override string ToString()
        {
            return $"[ID: {this.id}] Name: {this.name}, Lastname: {this.lastname}, Birthday: {this.Birthday.ToShortDateString()}, Facultet: {this.facultet}";
        }
        public static int count = 0;
        static Student()
        {
            count++;

        }

    }
}
