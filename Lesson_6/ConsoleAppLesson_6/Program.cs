using ConsoleAppLesson_6.AbstractModels;
using ConsoleAppLesson_6.Models;
using ConsoleAppLesson_6.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6
{
	internal class Program
	{
		static void Main(string[] args)
		{
			//WorkWithClass();
			//WorkWithabstract();
			WorkWithInterface();
		}

		private static void WorkWithInterface()
		{
			//Teacher teacher = new Teacher() { Login = "neoSunny", Password = "1234" };
			//Console.WriteLine(teacher.IsLoggedIn("neoSunny", "1234"));
			CarService carService = new CarService();
			Car car1 = new Car() { Brand = "Buggaty", Model = "Chiron" };
			Car car2 = new Car() { Brand = "Volkswagen", Model = "Passat" };
			Car car3 = new Car() { Brand = "BMW", Model = "X5" };
			carService.Add(car1);
			carService.Add(car2);
			carService.Add(car3);

			PrintCar(carService);

			Car newCar = new Car() { Brand = "ZAZ", Model = "Slavuta" };
			carService.Update(car1, newCar);
			PrintCar(carService);
			carService.Remove(newCar);
			PrintCar(carService);

			AnimalService animalService = new AnimalService();
			Animal an1 = new Animal() { Name = "Tiger" };
			Animal an2 = new Animal() { Name = "Lion" };
			Animal an3 = new Animal() { Name = "Flamingo" };

			animalService.Add(an1);
			animalService.Add(an2);
			animalService.Add(an3);
			PrintAnimal(animalService);
			Animal newAn = new Animal() { Name = "Mouse" };
			animalService.Update(an1, newAn);
			PrintAnimal(animalService);
			animalService.Remove(newAn);
			PrintAnimal(animalService);
		}

		private static void PrintCar(CarService carService)
		{
			Console.WriteLine("----------------");
			foreach(var car in carService.GetAll())
			{
				Console.WriteLine(car);
			}
		}

		private static void PrintAnimal(AnimalService animalService)
		{
			Console.WriteLine("----------------");
			foreach (var an in animalService.GetAll())
			{
				Console.WriteLine(an);
			}
		}

		private static void WorkWithabstract()
		{
			Learner[] learners =
			{
				new Student("Homer", "Simpson", new DateTime(2010,01,01),"It Step", "P-51"),
				new SchoolChild("Liza", "Simpson", new DateTime(2012,10,10),"IT Step School", "10"),
				new Student("Harry", "Potter", new DateTime(2010,05,05),"ZUNU", "M-21"),
				new SchoolChild("Rick", "Grames", new DateTime(2016,02,12),"№17", "6")
			};
			foreach (Learner learner in learners)
			{
				Console.WriteLine(learner.Print());
				learner.Study();
				learner.Think();
			}
		}

		private static void WorkWithClass()
		{
			Employee[] employees =
			{
				new Developer("Neo", "Anderson", 7000, ".Net Developer", StackEnum.FullStack),
				new BA("Liza", "Simpson", 4000, "BA"),
				new Developer("Harry", "Potter", 4200, "Angular Developer", StackEnum.FrontEnd),
				new Tester("Homer", "Simpson", 2300, "QA", TestEnum.Automation),
				new Developer("Rick", "Grames", 5100, ".Net Developer", StackEnum.FullStack),
				new Tester("Daril", "Dixon", 1500, "QA", TestEnum.AITest)
			};
			foreach (Employee employee in employees)
			{
				Console.WriteLine(employee);
				#region test
				//((Developer)employee).Coding();
				//if (employee.GetType() == typeof(Developer))
				//{
				//	((Developer)employee).Coding();
				//}
				//else if (employee.GetType() == typeof(BA))
				//{
				//	((BA)employee).CreateTask();
				//}
				//else if (employee.GetType() == typeof(Tester))
				//{
				//	((Tester)employee).FindBug();
				//}
				////////////////////////////
				//Developer developer = employee as Developer;
				//if (developer != null)
				//{
				//	developer.Coding();
				//}
				//BA ba = employee as BA;
				//if (ba != null)
				//{
				//	ba.CreateTask();
				//}
				//Tester tester = employee as Tester;
				//if (tester != null)
				//{
				//	tester.FindBug();
				//}
				///////////////////////////////
				#endregion
				if (employee is Developer)
				{
					(employee as Developer).Coding();
				}
				else if (employee is BA)
				{
					(employee as BA).CreateTask();
				}
				else if(employee is Tester)
				{
					(employee as Tester).FindBug();
				}
			}
		}
	}
}
