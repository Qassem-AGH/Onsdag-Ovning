using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Onsdag_Ovning
{
    public class Ticket
    {
        //Attributar
        public string EventName;
        public string Place;
        public string SeatNumber;


        // Metod för att läsa Charactar information från användaren
        public void ReadInfo()
        {
            Console.WriteLine("Konsertbiljett");
            Console.WriteLine("--------------");
            Console.WriteLine("--------------");

            Console.WriteLine("Enter Ticket information");
            Console.WriteLine("------------------------");

            Console.WriteLine("Enter Event name:");
            EventName = Console.ReadLine();

            Console.WriteLine("Enter the place of Event");
            Place = Console.ReadLine();

            Console.WriteLine("Enter your Seat number ");
            SeatNumber = Console.ReadLine();

            Console.WriteLine("--------------------------------------------------");
        }
        // Metod för att vissa ticket information med färg
        public void PrintTicket()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("-------------------");
            Console.WriteLine("***@ TICKET @***");
            Console.WriteLine("-------------------");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Event: {EventName}");
            Console.WriteLine("-------------------");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Place: {Place}");
            Console.WriteLine("-------------------");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Seat: {SeatNumber}");
            Console.WriteLine("-------------------");
            Console.ResetColor(); // Återställ till standardfärg

        }
    }
}
