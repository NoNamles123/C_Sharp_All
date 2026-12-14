using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Logic
{
    public class Device
    {
        public string name { get; set; }
        public string description { get; set; }
        public Device(string name, string description)
        {
            this.name = name;
            this.description = description;
        }
        public virtual void Sound()
        {
            Console.WriteLine("Device sound");
        }
        public virtual void Show()
        {
            Console.WriteLine($"Name: {name}");
        }
        public virtual void Desc()
        {
            Console.WriteLine($"Description: {description}");
        }

    }
}

