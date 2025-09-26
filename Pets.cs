using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onsdag_Ovning
{
    public class Pets
    {
        //Atrributar
        public string Name;
        public string AnimalType;
        public string FavoriteFood;

        // Metod för att läsa husdjur information från användaren 
        public void ReadInfo()
        {
            Console.WriteLine("Husdjur");
            Console.WriteLine("-------");
            Console.WriteLine("-------");

            Console.WriteLine($"Enter Pet's name:");
            Name = Console.ReadLine();

            Console.WriteLine($"Enter your Pet's type (e.g., dog/cat/brid...):");
            AnimalType = Console.ReadLine();

            Console.WriteLine($"Enter favorite Pet's food:");
            FavoriteFood = Console.ReadLine();
            Console.WriteLine("-----------------------------");
        }

        // Metod för att vissa husgjur information
        public void Introduce()
        {
            Console.WriteLine($"My name is {Name}, I am a {AnimalType}, and I love {FavoriteFood}");
            Console.WriteLine("------------------------------------------------------------------");
        }

        // Statisk metod som skapar ett husdjurs objekt och introducerar det
        public static void CreateAndIntroducePets()
        {
            Pets myPet = new Pets();
            myPet.ReadInfo();
            myPet.Introduce();
        }

    }
}
