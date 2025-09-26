using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Onsdag_Ovning
{
    public class Burger
    {
        //Här attributar 
        public string Bread;
        public string Meat;
        public string Topping;
        public int Number;

        // Metod för att läsa burger information från användaren
        public void ReadInfo()
        {
            Console.WriteLine("Hamburger Builder");
            Console.WriteLine("-----------------");
            Console.WriteLine("-----------------");

            
            Console.Write($"Create burger Number:");
            Number = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("What kind of bread do you want (e.g. light/dark)?");
            Bread = Console.ReadLine();

            Console.WriteLine("What meat do you want (e.g. beef/chicken/vegan)?");
            Meat = Console.ReadLine();

            Console.WriteLine("What topping do you want (e.g. cheese/lettuce/bacon)?");
            Topping = Console.ReadLine();
            Console.WriteLine("--------------------------------------------------");
        }

        // Metod för att vissa burger information
        public void DescribeBurger()
        {
            Console.WriteLine($"Your burger has {Bread} bread, {Meat} and {Topping} as toppings.");
            Console.WriteLine("--------------------------------------------------");
        }

        // Metod för att presentera två burgare
        public void PresentationOfBurger(Burger burger1, Burger burger2)
        {
            Console.WriteLine("Presentation of Burger:");

            // Visar information om den första burgaren
            Console.WriteLine($"Burger number :{burger1.Number}");
            burger1.DescribeBurger();

            // Visar information om den andra burgaren
            Console.WriteLine($"Burger number :{burger2.Number}");
            burger2.DescribeBurger();
        }

        // Metod för att låta användaren välja vilken burgare som låter godast
        public void GetTasteScore(Burger burger1, Burger burger2)
        {
            Console.WriteLine("Now it's up to you!");
            // Frågar användaren vilken burgare som låter bäst
            Console.WriteLine($"Which burger sounds best – {burger1.Number} or {burger2.Number}?");

            Console.WriteLine("Enter your choice burger number: ");
            Number = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"You chose burger number {Number} as the best one!");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
