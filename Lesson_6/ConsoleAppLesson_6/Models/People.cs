using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.Models
{
	public class People
	{
		private string name;
		private string lastName;
		protected string middleName;
		public People(string name, string lastName)
		{
			this.name = name;
			this.lastName = lastName;
		}
		public override string ToString()
		{
			return $"{this.name} {this.lastName}";
		}
		protected void SomeMethod() { }
	}
}
