using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        List<string> produkter = new List<string>();
        string input = "";

        Console.WriteLine("Skriv in produkter. Avsluta med att skriva 'exit'\n");

        while (true)
        {
            Console.Write("Ange produkt: ");
            input = Console.ReadLine().Trim();

            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (string.IsNullOrEmpty(input))
            {
                Error("Du får inte ange tomt värde");
                continue;
            }

            string[] delar = input.Split('-');

            if (delar.Length != 2)
            {
                Error("Felaktigt format på produktnumret");
                continue;
            }

            string vänster = delar[0];
            string höger = delar[1];

            if (!Regex.IsMatch(vänster, @"^[A-Za-z]+$"))
            {
                Error("Felaktigt format på vänstra delen av produktnumret");
                continue;
            }

            if (!int.TryParse(höger, out int nummer))
            {
                Error("Felaktigt format på högra delen av produktnumret");
                continue;
            }

            if (nummer < 200 || nummer > 500)
            {
                Error("Den numeriska delen måste vara mellan 200 och 500");
                continue;
            }

            produkter.Add(input);
        }

        produkter.Sort();

        Console.WriteLine("\nDu angav följande produkter (sorterade):");

        foreach (string produkt in produkter)
        {
            Console.WriteLine("* " + produkt);
        }

        Console.WriteLine("");
    }

    static void Error(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
