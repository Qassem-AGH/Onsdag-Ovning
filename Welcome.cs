using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onsdag_Ovning
{
    public class Welcome
    {
        //Här är metod för att valkomna till progarm 
        public void ShowTrainingWelcomeMessage()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("Welcome to the training session!");
            Console.WriteLine("----------------------------------");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Lektion Onsdag (Distans) - Kopplingen till Classes & Methods + Clean Code Introduktion");
            Console.WriteLine("--------------------------------------------------------------------------------------");
            Console.WriteLine("--------------------------------------------------------------------------------------");
            Console.ResetColor();
        }
    }
}
