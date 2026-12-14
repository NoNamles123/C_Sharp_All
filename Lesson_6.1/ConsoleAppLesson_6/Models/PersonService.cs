using System;
using System.Collections.Generic;
using ConsoleAppLesson_6.Interfaces;
using ConsoleAppLesson_6.Models;

namespace ConsoleAppLesson_6.Services
{
    internal class PersonService : IService<Person>
    {
        private List<Person> people;
        public int Count { get => people.Count; }
        public PersonService()
        {
            people = new List<Person>();
        }
        public void Add(Person person)
        {
            people.Add(person);
        }
        public void Remove(Person person)
        {
            people.Remove(person);
        }
        public void Update(Person oldPerson, Person newPerson)
        {
            for (int i = 0; i < people.Count; i++)
            {
                if (people[i] == oldPerson)
                {
                    people[i] = newPerson;
                    break;
                }
            }
        }
        public Person[] GetAll()
        {
            return people.ToArray();
        }
    }
}