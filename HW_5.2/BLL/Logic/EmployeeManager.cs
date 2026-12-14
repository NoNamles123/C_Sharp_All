using System;
using System.Collections.Generic;
using BLL.Modules;

namespace BLL.Logic
{
    public class EmployeeManager
    {
        private Dictionary<string, User> users = new Dictionary<string, User>();
        private Dictionary<int, Employee> employees = new Dictionary<int, Employee>();
        private int nextId = 1;
        public void AddUser(string login, string password)
        {
            if (users.ContainsKey(login))
                throw new ArgumentException("Такий логін вже існує!");

            users.Add(login, new User(login, password));
        }
        public void RemoveUser(string login)
        {
            if (!users.Remove(login))
                throw new ArgumentException("Користувача не знайдено!");
        }
        public void ChangeUser(string oldLogin, string newLogin, string newPassword)
        {
            if (!users.ContainsKey(oldLogin))
                throw new ArgumentException("Користувача не знайдено!");

            if (oldLogin != newLogin && users.ContainsKey(newLogin))
                throw new ArgumentException("Такий логін вже існує!");

            users.Remove(oldLogin);
            users.Add(newLogin, new User(newLogin, newPassword));
        }
        public string GetPassword(string login)
        {
            if (!users.ContainsKey(login))
                throw new ArgumentException("Користувача не знайдено!");

            return users[login].Password;
        }
        public int AddEmployee(Employee employee)
        {
            int id = nextId++;
            employees.Add(id, employee);
            return id;
        }
        public void RemoveEmployee(int id)
        {
            if (!employees.Remove(id))
                throw new ArgumentException("Співробітника не знайдено!");
        }
    }
}