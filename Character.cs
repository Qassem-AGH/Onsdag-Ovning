using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Onsdag_Ovning
{
    public class Character
    {
        //Attributar 
        public string Name;
        public int Level;
        public int Power;

        // Metod för att läsa Charactar information från användaren
        public void ReadInfo()
        {
            Console.WriteLine("Spelkaraktär");
            Console.WriteLine("------------");
            Console.WriteLine("------------");

            Console.WriteLine("Enter Character details");
            Console.WriteLine("------------------------");

            Console.WriteLine("Enter your Character Name :");
            Name = Console.ReadLine();

            Console.WriteLine("Enter your Character level");
            Level = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter your Character power");
            Power = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("--------------------------------------------------");
        }
        // Metod för att vissa Charactar information 
        public void ShowStats(Character character)
        {
            Console.WriteLine($"Information about your {Name} Character");
            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine($"Character Name : {Name}");
            Console.WriteLine($"Character Level : {Level}");
            Console.WriteLine($"Character Power : {Power}");
            Console.WriteLine("--------------------------------------------------");
        }

        // Metod för att vissa information
        public void InfoStyrka()
        {
            Console.WriteLine($"Information about styrka Character");
            Console.WriteLine("--------------------------------------------------");
        }
        // Metod för att vissa Charactar styrka information
        public void CalculateStrength()
        {
            int strength = Level * Power;
            Console.WriteLine($"Styrka of {Name} Character are : {strength}");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
