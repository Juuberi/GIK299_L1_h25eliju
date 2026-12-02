// Deklarerar programmets variabler
double temperatur;
double vindhastighet;
double wct;
string enhet;
bool running = true;

// Håller programmet igång tills användaren väljer att avsluta
while (running)
{
    // Visar huvudmenyn
    Console.WriteLine("\n=== Wind Chill Calculator ===");
    Console.WriteLine("1. Beräkna Wind chill-faktor");
    Console.WriteLine("2. Avsluta");
    Console.Write("Ange ditt val: ");

    string menyval = Console.ReadLine();

    // Hanterar användarens menyval
    switch (menyval)
    {
        case "1":

            // Läser in temperaturen och kontrollerar att den är giltig
            Console.Write("Ange temperatur i Celsius: ");

            while (!double.TryParse(Console.ReadLine(), out temperatur)
                || !double.IsFinite(temperatur))
            {
                Console.Write("Ogiltig temperatur. Försök igen: ");
            }

            // Låter användaren välja enhet för vindhastigheten
            Console.WriteLine("Välj enhet för vindhastigheten:");
            Console.WriteLine("1. km/h");
            Console.WriteLine("2. m/s");
            Console.Write("Ange ditt val: ");

            enhet = Console.ReadLine();

            // Kontrollerar att användaren valt en giltig enhet
            while (enhet != "1" && enhet != "2")
            {
                Console.Write("Ogiltig enhet. Försök igen: ");
                enhet = Console.ReadLine();
            }

            // Läser in vindhastigheten och kontrollerar att den är giltig
            Console.Write("Ange vindhastigheten: ");

            while (!double.TryParse(Console.ReadLine(), out vindhastighet)
                || !double.IsFinite(vindhastighet)
                || vindhastighet < 0)
            {
                Console.Write("Ogiltig vindhastighet. Försök igen: ");
            }

            // Omvandlar m/s till km/h om användaren valt alternativ 2
            if (enhet == "2")
            {
                vindhastighet = vindhastighet * 3.6;
            }

            // Beräknar Wind chill-faktorn enligt formeln
            wct = 13.12 + 0.6215 * temperatur
                - 11.37 * Math.Pow(vindhastighet, 0.16)
                + 0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);

            // Skriver ut resultatet med en decimal
            Console.WriteLine("\nWind chill-faktorn är "
                + wct.ToString("F1") + " grader.");

            // Klassificerar resultatet beroende på WCT-värdet
            if (wct > -25)
            {
                Console.WriteLine("Kallt");
            }
            else if (wct >= -35)
            {
                Console.WriteLine("Mycket kallt");
            }
            else if (wct >= -60)
            {
                Console.WriteLine("Risk för frostskada");
            }
            else
            {
                Console.WriteLine("Stor risk för frostskada");
            }

            break;

        case "2":

            // Avslutar programmet genom att stoppa while-loopen
            running = false;
            Console.WriteLine("Programmet avslutas.");
            break;

        default:

            // Visar ett felmeddelande vid ogiltigt menyval
            Console.WriteLine("Ogiltigt menyval. Försök igen.");
            break;
    }
}