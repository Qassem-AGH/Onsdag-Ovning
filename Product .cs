using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Onsdag_Ovning
{
    public class Product
    {
        //Attributar
        public string Name;
        public decimal Price;
        public int Quantity;

        // Metod för att läsa Produkter information från användaren
        public void ReadInfo()
        {
            Console.WriteLine("Produkter");
            Console.WriteLine("---------");
            Console.WriteLine("---------");

            Console.WriteLine("Enter product's information");
            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine("Enter the product's name:");
            Name = Console.ReadLine();

            Console.WriteLine("Enter the product's price");
            Price = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Enter the product's quantity ");
            Quantity = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("--------------------------------------------------");
        }
        // Metod för att vissa pruduct information 
        public void PrintInfo()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Product Details");
            Console.WriteLine("---------------");
            Console.ResetColor();

            Console.WriteLine($"Product name : {Name}");
            Console.WriteLine($"Product price : {Price}");
            Console.WriteLine($"Product quantity : {Quantity}");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("---------------");
            Console.ResetColor();
        }
        // Metod som beräknar det totala priset för produkten
        public decimal TotalPrice()
            {
                // Returnerar priset multiplicerat med antalet
                return Price * Quantity; 
            }
        // Metod som skriver ut det totala priset med röd färg
        public void GetTotalPrice()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Total price of {Name} product = {TotalPrice()}");
            Console.WriteLine("--------------------------------------------------");
            Console.ResetColor(); // Återställer färgen till standard
        }

        // Metod för att skriva ut ett kvitto för tre produkter
        public void PrintReceipt(Product product1, Product product2, Product product3)
        {
            // Beräkna den totala kostnaden för alla produkter
            decimal priceTotalReceipt = product1.TotalPrice() + product2.TotalPrice() + product3.TotalPrice();
            Console.WriteLine("---------------------------------------------------------------------");

            // Skriv ut kvittots rubrik
            Console.WriteLine($"Name\tPrice\tQuantity\tTotal");

            // Skriv ut varje produkt på en egen rad
            Console.WriteLine($"{product1.Name}\t{product1.Price}\t{product1.Quantity}\t{product1.TotalPrice()}");
            Console.WriteLine($"{product2.Name}\t{product2.Price}\t{product2.Quantity}\t{product2.TotalPrice()}");
            Console.WriteLine($"{product3.Name}\t{product3.Price}\t{product3.Quantity}\t{product3.TotalPrice()}");
            
            // Skriv ut totalbeloppet
            Console.WriteLine("---------------------------------------------------------------------");
            Console.WriteLine($"Total Price : {priceTotalReceipt}");
        }
    }
}
