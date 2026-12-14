using ConsoleAppLesson_6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.Interfaces
{
	internal interface IService<T> //where T : class
	{
		int Count {  get; }
		void Add(T item);
		void Remove(T item);
		void Update(T oldItem, T newItem);
		T[] GetAll();
	}
}
