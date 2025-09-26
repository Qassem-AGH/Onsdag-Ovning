using System;
using System.Reflection.Metadata;

namespace Onsdag_Ovning
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Skapar ny valkomna messege 
            Welcome welcome = new Welcome();
            welcome.ShowTrainingWelcomeMessage();

            //------------------------------------------------
            //------------------------------------------------

            //Personklass - Person1 
            Person person1 = new Person();
            person1.AskUserForInformation();
            person1.Introduce();

            //Personklass - Person2 
            Person person2 = new Person();
            person2.AskUserForInformation();
            person2.Introduce();

            //------------------------------------------------
            //------------------------------------------------

            //Husdjur Pet
            Pets.CreateAndIntroducePets();

            //------------------------------------------------
            //------------------------------------------------

            //Hamburger Builder -Burgar number 1
            Burger burger1 = new Burger();
            burger1.ReadInfo();
            burger1.DescribeBurger();

            //Hamburger Builder - Burgar number 2 
            Burger burger2 = new Burger();
            burger2.ReadInfo();
            burger2.DescribeBurger();
            //Här skapar ny object som heter burger för att vissa presentation om burger nummer 1 och 2 
            Burger burger = new Burger();
            burger.PresentationOfBurger(burger1, burger2);
            burger.GetTasteScore(burger1, burger2);

            //------------------------------------------------
            //------------------------------------------------

            //Bilshowen bil 1
            Car car1 = new Car();
            car1.ReadInfo();

            //Bilshowen bil 2
            Car car2 = new Car();
            car2.ReadInfo();

            //Bara för att vissa title för bilshowen
            car1.TitelOFShowCar();

            car1.ShowCar();
            car2.ShowCar();

            //------------------------------------------------
            //------------------------------------------------

            //Spelkaraktär Character 1 
            Character character1 = new Character();
            character1.ReadInfo();
            character1.ShowStats(character1);

            //Spelkaraktär Character 2 
            Character character2 = new Character();
            character2.ReadInfo();
            character2.ShowStats(character1);

            //Styrka Charactar
            character1.InfoStyrka();
            character1.CalculateStrength();
            character2.CalculateStrength();

            //------------------------------------------------
            //------------------------------------------------

            //Konsertbiljett Ticket 1 
            Ticket ticket1 = new Ticket();
            ticket1.ReadInfo();
            ticket1.PrintTicket();

            //Konsertbiljett Ticket 2 
            Ticket ticket2 = new Ticket();
            ticket2.ReadInfo();
            ticket2.PrintTicket();

            //------------------------------------------------
            //------------------------------------------------

            //Produkter produkt 1 
            Product product1 = new Product();
            product1.ReadInfo();
            product1.PrintInfo();

            //Produkter produkt 2 
            Product product2 = new Product();
            product2.ReadInfo();
            product2.PrintInfo();

            //Produkter produkt 3 
            Product product3 = new Product();
            product3.ReadInfo();
            product3.PrintInfo();

            // Skriver ut det totala priset för varje produkt
            product1.GetTotalPrice();
            product2.GetTotalPrice();
            product3.GetTotalPrice();

            // Skapar ett tillfälligt objekt för att kunna använda PrintReceipt-metoden
            Product product = new Product();
            // Skriver ut ett kvitto som innehåller alla tre produkter
            product.PrintReceipt(product1,product2,product3);


            //------------------------------------------------
            //------------------------------------------------



















        }
    }
}
