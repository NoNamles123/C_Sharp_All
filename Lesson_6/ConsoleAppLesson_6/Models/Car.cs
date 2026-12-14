using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.Models
{
	internal class Car
	{
		public string Brand { get; set; }
		public string Model { get; set; }
		public override string ToString()
		{
			return $"{this.Brand} {this.Model}";
		}
	}

	internal class Animal
	{
		public string Name { get; set; }
		public override string ToString()
		{
			return $"{this.Name}";
		}
	}
}
