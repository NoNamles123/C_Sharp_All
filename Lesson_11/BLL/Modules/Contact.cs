using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Modules
{
    public class Contact
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Adress PeaopleAdress { get; set; }
        public override string ToString()
        {
            return $"ID: {ID}\n Name: {Name}, LastName: {LastName}, BirthDate: {BirthDate}\n Email: {Email}, Phone: {Phone}";
        }
    }
}
