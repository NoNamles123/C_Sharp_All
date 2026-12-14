using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.Models
{
	interface A
	{

	}
	interface B
	{

	}

	internal class Employee : People, A, B
	{
		private double salary;
		readonly string position;
		public Employee(string name, string lastName, double salary, string position) : base(name, lastName)
		{
			this.salary = salary;
			this.middleName = "Some";
			this.SomeMethod();
			this.position = position;
		}
		public override string ToString()
		{
			return $"{base.ToString()} ({this.salary}$) - {this.position}";
		}
	}

	sealed internal class Developer : Employee
	{
		private StackEnum stack;
		public Developer(string name, string lastName, double salary, string position, StackEnum stack) : base(name, lastName, salary, position)
		{
			this.stack = stack;
		}
		public override string ToString()
		{
			return $"{base.ToString()} {stack.ToString()}";
		}
		public void Coding()
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.WriteLine("I am coding");
			Console.ResetColor();
		}
	}
	sealed internal class BA : Employee
	{

		public BA(string name, string lastName, double salary,string position) : base(name, lastName, salary, position)
		{

		}
		public override string ToString()
		{
			return $"{base.ToString()}";
		}
		public void CreateTask()
		{
			Console.ForegroundColor = ConsoleColor.Blue;
			Console.WriteLine("I am creating task");
			Console.ResetColor();
		}
	}
	sealed internal class Tester : Employee
	{
		private TestEnum testSkill;
		public Tester(string name, string lastName, double salary, string position, TestEnum testSkill) : base(name, lastName, salary, position)
		{
			this.testSkill = testSkill;
		}
		public override string ToString()
		{
			return $"{base.ToString()} {testSkill.ToString()}";
		}
		public void FindBug()
		{
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("I am finding bug");
			Console.ResetColor();
		}
	}
}
