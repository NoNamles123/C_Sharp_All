using BLL.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_3._2.Tasks
{
    public class Task1
    {
        public static void Run()
        {
            Kettle kettle = new Kettle("Philips", "Електричний чайник, 2200 Вт, 1.7 л");
            kettle.Show();
            kettle.Desc();
            kettle.Sound();
            Car car = new Car("Toyota", "Седан, 2020 рік випуску, 2.5 л");
            car.Show();
            car.Desc();
            car.Sound();
            Microwave microwave = new Microwave("Samsung", "Мікрохвильова піч, 800 Вт, 20 л");
            microwave.Show();
            microwave.Desc();
            microwave.Sound();
            SteamShip steamShip = new SteamShip("Titanic", "Пасажирський лайнер, 1912 рік випуску, 46 328 т");
            steamShip.Show();
            steamShip.Desc();
            steamShip.Sound();
        }
    }
}
