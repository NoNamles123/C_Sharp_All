using ConsoleAppLesson_6.Interfaces;
using ConsoleAppLesson_6.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLesson_6.Services
{
	internal class CarService: IService<Car>
	{
		private Car[] cars;
		private int count;
		public int Count { get => this.count; }
		public CarService()
		{
			count = 0;
			cars = new Car[count + 1];
		}
		public void Add(Car car)
		{
			Array.Resize(ref cars, count + 1);
			cars[count] = car;
			count++;
		}

		public void Remove(Car car)
		{
			for(int i = 0; i < count; i++)
			{
				if (cars[i].Brand == car.Brand && cars[i].Model == car.Model)
				{
					cars[i]= null;
				}
			}
		}

		public void Update(Car oldCar, Car newCar)
		{
			for (int i = 0; i < count; i++)
			{
				if (cars[i].Brand == oldCar.Brand && cars[i].Model == oldCar.Model)
				{
					cars[i] = newCar;
				}
			}
		}

		public Car[] GetAll()
		{
			return cars;
		}
        public IEnumerator GetEnumerator()
        {
            return cars.GetEnumerator();
        }
        public void Dispose()
        {
        }
    }
}
