using ConsoleAppLesson_6.AbstractModels;
using ConsoleAppLesson_6.Models;
using ConsoleAppLesson_6.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6
{
	internal class Program
	{
		static void Main(string[] args)
		{
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            //WorkWithClass();
            //WorkWithabstract();
            //WorkWithInterface();
            Practuchna();
        }
        #region WorkWithInterface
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
        #endregion
        #region Prints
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
        #endregion
        #region WorkWithabstract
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
        #endregion
        #region WorkWithClass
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
        #endregion
        #region Practuchna
        private static void Practuchna()
        {
            PersonService personService = new PersonService();
            personService.Add(new Person() { Name = "Олег", LastName = "Коваль", Age = 24, PhoneNumber = "+380790344916", Address = new Address() { City = "Тернопіль", Street = "Шевченка", HouseNumber = "12" } });
            personService.Add(new Person() { Name = "Ірина", LastName = "Мельник", Age = 19, PhoneNumber = "+380928833752", Address = new Address() { City = "Львів", Street = "Зелена", HouseNumber = "15" } });
            personService.Add(new Person() { Name = "Андрій", LastName = "Бондар", Age = 32, PhoneNumber = "+380790171944", Address = new Address() { City = "Київ", Street = "Лісова", HouseNumber = "8" } });
            personService.Add(new Person() { Name = "Марія", LastName = "Шевчук", Age = 27, PhoneNumber = "+380790763341", Address = new Address() { City = "Одеса", Street = "Морська", HouseNumber = "21" } });
            personService.Add(new Person() { Name = "Дмитро", LastName = "Ткаченко", Age = 41, PhoneNumber = "+380790046796", Address = new Address() { City = "Харків", Street = "Садова", HouseNumber = "4" } });
            personService.Add(new Person() { Name = "Софія", LastName = "Кравець", Age = 22, PhoneNumber = "+380790327604", Address = new Address() { City = "Тернопіль", Street = "Руська", HouseNumber = "7" } });
            personService.Add(new Person() { Name = "Назар", LastName = "Романюк", Age = 35, PhoneNumber = "+380790703767", Address = new Address() { City = "Луцьк", Street = "Центральна", HouseNumber = "18" } });
            personService.Add(new Person() { Name = "Олена", LastName = "Мороз", Age = 29, PhoneNumber = "+380790119799", Address = new Address() { City = "Рівне", Street = "Миру", HouseNumber = "11" } });
            personService.Add(new Person() { Name = "Богдан", LastName = "Савчук", Age = 18, PhoneNumber = "+380790395774844", Address = new Address() { City = "Чернівці", Street = "Головна", HouseNumber = "5" } });
            personService.Add(new Person() { Name = "Катерина", LastName = "Лисенко", Age = 45, PhoneNumber = "+380790768356", Address = new Address() { City = "Вінниця", Street = "Соборна", HouseNumber = "20" } });

            Console.WriteLine("----------Список людей----------");

            foreach (Person person in personService.GetAll())
            {
                Console.WriteLine(person);
            }
            Console.WriteLine("--------------------------------");

            while (true)
            {
                Console.WriteLine("Бажаєте додати людину? 1 - Так, 0 - Ні");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();
                if (choice == "0")
                {
                    break;
                }
                if (choice != "1")
                {
                    Console.WriteLine("Неправильний вибір!");
                    continue;
                }
                Person newPerson = new Person();
                Address address = new Address();

                Console.Write("Введіть ім'я: ");
                newPerson.Name = Console.ReadLine();

                Console.Write("Введіть прізвище: ");
                newPerson.LastName = Console.ReadLine();

                while (true)
                {
                    Console.Write("Введіть вік: ");

                    if (int.TryParse(Console.ReadLine(), out int age) && age >= 0 && age <= 120)
                    {
                        newPerson.Age = age;
                        break;
                    }
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка! Введіть коректний вік!");
                    Console.ResetColor();
                }

                Console.Write("Введіть номер телефону: ");
                newPerson.PhoneNumber = Console.ReadLine();
                Console.Write("Введіть місто: ");
                address.City = Console.ReadLine();
                Console.Write("Введіть вулицю: ");
                address.Street = Console.ReadLine();
                Console.Write("Введіть номер будинку: ");
                address.HouseNumber = Console.ReadLine();
                newPerson.Address = address;
                personService.Add(newPerson);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Людину успішно додано!");
                Console.ResetColor();
            }

            Person[] people = personService.GetAll();

            Person minAgePerson = people[0];
            Person maxAgePerson = people[0];
			double sumAge = 0;
			Console.WriteLine();
			Console.WriteLine("----------Всі люди----------");

            foreach (Person person in people)
            {
                Console.WriteLine(person);

                if (person.Age < minAgePerson.Age)
                {
                    minAgePerson = person;
                }

                if (person.Age > maxAgePerson.Age)
                {
                    maxAgePerson = person;
                }

                sumAge += person.Age;
            }

            double averageAge = sumAge / personService.Count;

            Console.WriteLine($"Кількість людей: {personService.Count}");
            Console.WriteLine($"Наймолодша людина: {minAgePerson.Name} {minAgePerson.LastName}, {minAgePerson.Age} років");
            Console.WriteLine($"Найстарша людина: {maxAgePerson.Name} {maxAgePerson.LastName}, {maxAgePerson.Age} років");
            Console.WriteLine($"Середній вік людей: {averageAge}");
			Console.ReadKey();
        #endregion
        }
    }
}
