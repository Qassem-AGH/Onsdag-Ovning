using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Onsdag_Ovning
{
    public class Car
    {
        //Här är attributar om bil
        public string Brand;
        public string Model;
        public string Color;

        // Metod för att läsa bilinformation från användaren
        public void ReadInfo()
        {
            Console.WriteLine("Bilshowen");
            Console.WriteLine("---------");
            Console.WriteLine("---------");
            
            Console.WriteLine("Enter details for Car");
            Console.WriteLine("---------------------");

            Console.WriteLine("Enter your brand car :");
            Brand = Console.ReadLine();

            Console.WriteLine("Enter your model car");
            Model = Console.ReadLine();

            Console.WriteLine("Enter your color car");
            Color = Console.ReadLine();

            Console.WriteLine("--------------------------------------------------");
        }
        //Här metod för att vissa valkommna bilshowen massege 
        public void TitelOFShowCar()
        {
            Console.WriteLine("Welcome to the Car Show!");
            Console.WriteLine("Car Show Begins!");
        }
        // Metod för att vissa bilshowen information 
        public void ShowCar()
        {
            Console.WriteLine($"Your car is a {Color} {Brand} {Model}");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
