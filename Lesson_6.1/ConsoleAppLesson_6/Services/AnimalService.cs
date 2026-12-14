using ConsoleAppLesson_6.Interfaces;
using ConsoleAppLesson_6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.Services
{
	internal class AnimalService : IService<Animal>
	{
		private Animal[] animals;
		private int count;
		public int Count { get => this.count; }
		public AnimalService()
		{
			count = 0;
			animals = new Animal[count + 1];
		}

		public void Add(Animal item)
		{
			Array.Resize(ref animals, count + 1);
			animals[count] = item;
			count++;
		}

		public void Remove(Animal item)
		{
			for (int i = 0; i < count; i++)
			{
				if (animals[i].Name== item.Name)
				{
					animals[i] = null;
				}
			}
		}

		public void Update(Animal oldItem, Animal newItem)
		{
			for (int i = 0; i < count; i++)
			{
				if (animals[i].Name == oldItem.Name)
				{
					animals[i] = newItem;
				}
			}
		}

		public Animal[] GetAll()
		{
			return animals;
		}
	}
}
