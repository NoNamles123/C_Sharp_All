using ConsoleAppLesson_6.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.Models
{
	internal class Teacher : IAutentefication
	{
		public string Login { get; set; }
		public string Password { get; set; }

		public bool IsLoggedIn(string log, string pas)
		{
			if (log == this.Login && pas == this.Password)
				return true;
			return false;
		}
	}
}
