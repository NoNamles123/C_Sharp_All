using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Modules
{
    public class Adress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int House { get; set; }
        public int? Flat { get; set; }
        public void ToString()
        {
            if (Flat == null)
            {
                Console.WriteLine($"City: {City}, Street: {Street}, House: {House}");
                return;
            }
            else
            {
                Console.WriteLine($"City: {City}, Street: {Street}, House: {House}/{Flat}");
            }
        }
    }
}
