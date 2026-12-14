using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.AbstractModels
{
	internal abstract class Human
	{
		string _name;
		string _lastName;
		DateTime _birthday;
		public Human(string name, string lastName, DateTime birthday)
		{
			_name = name;
			_lastName = lastName;
			_birthday = birthday;
		}
		public abstract void Think();
		public virtual string Print()
		{
			return $"{this._lastName} {this._name} - {this._birthday.ToShortDateString()}";
		}
	}
	internal abstract class Learner : Human
	{
		string _institution;
		protected Learner(string name, string lastName, DateTime birthday, string institution) : base(name, lastName, birthday)
		{
			this._institution = institution;
		}
		public abstract void Study();
		public override string Print()
		{
			return $"{base.Print()} ({this._institution})";
		}
	}

	internal class Student : Learner
	{
		string _groupName;
		public Student(string name, string lastName, DateTime birthday, string institution, string groupName) : base(name, lastName, birthday, institution)
		{
			_groupName = groupName;
		}

		public override void Study()
		{
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("Роблю вигляд, що вчусь");
			Console.ResetColor();
		}

		public override void Think()
		{
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("Я думаю, що думаю");
			Console.ResetColor();
		}
		public override string Print()
		{
			return $"{base.Print()} {this._groupName}";
		}
	}
	internal class SchoolChild : Learner
	{
		string _classN;
		public SchoolChild(string name, string lastName, DateTime birthday, string institution, string classN) : base(name, lastName, birthday, institution)
		{
			_classN = classN;
		}

		public override void Study()
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.WriteLine("Я навчаюсь, як можу");
			Console.ResetColor();
		}

		public override void Think()
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.WriteLine("Я думаю про усе на світі");
			Console.ResetColor();
		}
		public override string Print()
		{
			return $"{base.Print()} {this._classN}";
		}
	}
}
