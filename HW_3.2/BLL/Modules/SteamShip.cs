using System;
using BLL.Logic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Modules
{
    public class SteamShip : Device
    {
        public SteamShip(string name, string description) : base(name, description)
        {
        }
        public override void Sound()
        {
            Console.WriteLine("Пароход гудит!");
        }
    }
}
