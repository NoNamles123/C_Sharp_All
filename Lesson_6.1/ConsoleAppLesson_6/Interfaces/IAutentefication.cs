using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.Interfaces
{
	internal interface IAutentefication
	{
		string Login {  get; set; }
		string Password {  get; set; }
		bool IsLoggedIn(string log, string pas);
	}
}
