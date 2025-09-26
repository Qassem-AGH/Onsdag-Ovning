using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onsdag_Ovning
{
    public class Person
    {
        //Här är attributar
        public string Name;
        public int Age;
        public string FavoriteColor;


        // Metod för att vissa person information 
        public void Introduce()
        {
            Console.WriteLine($"This is {Name} and he/she is {Age} years old and favorite color is {FavoriteColor}");
            Console.WriteLine("-----------------------------------------------------------------------------------");
        }
        // Metod för att läsa person information från användaren 
        public void AskUserForInformation()
        {
            Console.WriteLine("Personklass");
            Console.WriteLine("-----------");
            Console.WriteLine("-----------");

            Console.WriteLine($"What is your name?");
            Name = Console.ReadLine();

            Console.WriteLine($"How old are you?");
            Age = Convert.ToInt32( Console.ReadLine() );

            Console.WriteLine($"What is your favorite color?");
            FavoriteColor = Console.ReadLine();

            Console.WriteLine("-----------------------------");

        }
    }
}
