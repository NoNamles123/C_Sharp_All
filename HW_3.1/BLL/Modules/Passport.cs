using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Modules
{
    public class Passport
    {
        public string pasportSerial { get; set; }
        public string surname { get; set; }
        public string name { get; set; }
        public string patronymic { get; set; }
        public DateTime giveDate { get; set; }
        public DateTime expiryDate { get; set; }

        public Passport(string serial, string sur, string firstName, string patronymic, DateTime giveDate, DateTime expiryDate)
        {
            this.pasportSerial = serial;
            this.surname = sur;
            this.name = firstName;
            this.patronymic = patronymic;
            this.giveDate = giveDate;
            this.expiryDate = expiryDate;

            if (string.IsNullOrWhiteSpace(pasportSerial) || string.IsNullOrWhiteSpace(surname) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(patronymic) || giveDate > DateTime.Today || expiryDate <= giveDate)
            {
                throw new ArgumentException("Invalid input values.");
            }
        }
}

}
