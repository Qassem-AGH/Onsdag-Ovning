##⭐ Övning 1 – Personklass
Skapa en klass Person med Name, Age, FavoriteColor.
Lägg till en metod Introduce() som skriver ut en presentation.
Skapa två personer och låt dem presentera sig - Fråga om deras info via Consolen - Console.ReadLine().

--------------------------------------------------------------------------------------------

##🐶 Övning 2 – Husdjur
Mål: Träna på klasser + Console.ReadLine + metoder.
Skapa en klass Pet med Name, AnimalType (t.ex. hund/katt/kanin), och FavoriteFood.
Metod ReadInfo() frågar användaren om dessa värden.
Metod Introduce() skriver ut:
“Jag heter Fido, jag är en hund och jag älskar köttbullar!”

👉 I Main: kör bara CreateAndIntroducePets(); som sköter allt.

--------------------------------------------------------------------------------------------


##🍔 Övning 3 – Hamburger Builder
Mål: Lekfull input och presentation.
Skapa en klass Burger med Bread, Meat, Topping.
ReadInfo() låter användaren bygga en egen burgare via Console.
DescribeBurger() skriver ut:
“Din burgare har Ljust bröd, Nötkött och Ost som topping.”

👉 Extra roligt: kör två burgare och låt dem “tävla” om vem som låter godast.
--------------------------------------------------------------------------------------------


##🚗 Övning 4 – Bilshowen
Mål: Visa OOP i vardagsobjekt.
Klass Car med Brand, Model, Color.
ReadInfo() frågar användaren om bilen.
ShowCar() skriver ut:
“Din bil är en röd Volvo V70.”

👉 Extra twist: Låt användaren mata in två bilar och kör en “bilshow”:

--------------------------------------------------------------------------------------------


##🎮 Övning 5 – Spelkaraktär
Mål: Kombinera input med lite matte.
Klass Character med Name, Level, Power.
ReadInfo() tar in namn, level (int), power (int).
ShowStats() skriver ut karaktären snyggt.
Lägg till en metod CalculateStrength() som returnerar Level * Power.
👉 Låt två karaktärer skapas och jämför deras styrka (utan if än — bara skriv ut båda styrkorna).
--------------------------------------------------------------------------------------------


##🎵 Övning 6 – Konsertbiljett
Mål: Få eleverna att känna att koden kan vara “på riktigt”.
Klass Ticket med EventName, Place, SeatNumber.
ReadInfo() frågar användaren efter värden.
PrintTicket() skriver ut en liten biljett i konsolen:

👉 Bonus: använd Console.ForegroundColor för att göra biljetten mer “glamorös”.

--------------------------------------------------------------------------------------------

##🏪 Lite mer Avancerad Övning: Enkel Produktkatalog

🎯 Mål
Träna på klasser, properties och metoder.
Öva på Console.ReadLine() och enkel matematik.
Börja tänka på återanvändning och strukturering.

📋 Instruktioner
Skapa en klass Product med följande properties:
Name (string)
Price (double)
Quantity (int)

Lägg till metoder i klassen:
ReadInfo() → frågar användaren om produktens namn, pris och antal.
PrintInfo() → skriver ut produktens information.
GetTotalPrice() → returnerar Price * Quantity.

I Main ska du:
Skapa två produkter.
Låta användaren mata in deras info.
Skriva ut varje produkt med namn, pris, antal.
Skriva ut totalpriset för varje produkt.
Skriva ut den sammanlagda kostnaden för båda produkterna.


💡 Extra utmaningar (för de som vill mer)
Lägg till en metod PrintReceipt() som skriver ut alla produkter i ett “kvittoformat”.
Låt användaren skapa tre produkter istället för två.
Fixa så att priser kan anges med komma (t.ex. 5,5).