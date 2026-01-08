using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Dimension
{
    class City
    {
        public string Name { get; set; }
        public string MayorName { get; set; }
        public string ZipCode { get; set; }

        public City(string name, string mayorName, string zipCode)
        {
            Name = name;
            MayorName = mayorName;
            ZipCode = zipCode;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"City:{Name}");
            Console.WriteLine($"Mayor's Name:{MayorName}");
            Console.WriteLine($"Zip Code:{ZipCode}");
            Console.WriteLine("\n***********************");
        }
    }
}
