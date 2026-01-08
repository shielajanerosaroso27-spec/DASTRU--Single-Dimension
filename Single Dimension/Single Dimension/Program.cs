using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Dimension
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an Array to store City Objects

            City[] cities = new City[5];

            cities[0] = new City("Mandaue City,", "Hon. Thadeo Ouano, Jr", "6014");
            cities[1] = new City("Lapu - Lapu City", "Hon.Ma. Cynthia K. Chan", "6015");
            cities[2] = new City("Danao City", "Hon. Ramon \"Nito\" Duterte Durano III", "6004");
            cities[3] = new City("Bogo City", "Hon.Maria Cielo A. \"Mayel\" Martinez.", "6010");
            cities[4] = new City("Carcar City", "Hon. Mario Patricio P. Barcenas", "6019");

            foreach (City city in cities)
            {
                city.DisplayInfo();
            }

            Console.ReadKey();
        }
    }
}
