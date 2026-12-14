using Lesson_12.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FindLinkQ();
        }

        private static void FindLinkQ()
        {
            string[] strArr = { "123", "235", "5464", "223", "86", "884", "634", "4667" };

            //IEnumerable<int> intsList = strArr.Select(s=>Convert.ToInt32(s));//відкладений
            //List<int> intsList = strArr.Select(s => Convert.ToInt32(s)).ToList();//невідкладений
            List<int> intsList = strArr.Select(s => Convert.ToInt32(s)).OrderBy(e => e).Reverse().ToList();
            int[] intsArr = strArr.Select(s => Convert.ToInt32(s)).OrderBy(e => e).Reverse().ToArray();
            Console.WriteLine();
            foreach (int i in intsList)
            {
                Console.WriteLine(i + " Type: " + i.GetType());
            }
            //////////////////////////////////
            Console.WriteLine("--------------------------------");
            List<string> strList = new List<string> { "One","Neo", "Neo", "Two", "Ternopil", "L'viv", "Dnipro", "blah-blah", "ha-ha", "Neo", "Valera" };
            Console.WriteLine("Enter what you want to search for:");
            string findStr = Console.ReadLine();
            List<string> stringFind = strList.Select(e => e).Where(e => e == findStr).ToList();
            foreach(string str in stringFind)
            {
                Console.WriteLine(str);
            }
            Console.WriteLine("--------------------");
            string findStrSingle = strList.First(e => e == findStr);
            Console.WriteLine(findStrSingle);
            Console.WriteLine("--------People-------");
            List<People> peoples = new List<People>
            {
                new People{Name="Neo", LastName="Anderson", BirthDate=new DateTime(1990, 5, 12), Gender = GenderEnum.Male},
                new People{Name="Neo", LastName="Anderson", BirthDate=new DateTime(1990, 5, 12), Gender = GenderEnum.Male},
                new People{Name="Oleg", LastName="Koval", BirthDate=new DateTime(1992, 3, 22), Gender = GenderEnum.Male},
                new People{Name="Oleg", LastName="Koval", BirthDate=new DateTime(1992, 3, 22), Gender = GenderEnum.Male},
                new People{Name="Hary", LastName="Shprotar", BirthDate=new DateTime(1951, 3, 22), Gender = GenderEnum.Male},
                new People{Name="Oksana", LastName="Koval", BirthDate=new DateTime(1995, 7, 15), Gender = GenderEnum.Female},
                new People{Name="Oksana", LastName="Koval", BirthDate=new DateTime(1995, 7, 15), Gender = GenderEnum.Female},
                new People{Name="Viktor", LastName="Koval", BirthDate=new DateTime(1988, 11, 30), Gender = GenderEnum.Male},
                new People{Name="Viktor", LastName="Koval", BirthDate=new DateTime(1988, 11, 30), Gender = GenderEnum.Male},
                new People{Name="Olena", LastName="Koval", BirthDate=new DateTime(1993, 1, 5), Gender = GenderEnum.Female}
            };
            List<People> findPeople = peoples.Select(p => p).Where(p => p.BirthDate.Year < 1990 && p.Gender == GenderEnum.Male).ToList();
            foreach (People people in findPeople)
            {
                Console.WriteLine(people);
            }
        }
    }
}
