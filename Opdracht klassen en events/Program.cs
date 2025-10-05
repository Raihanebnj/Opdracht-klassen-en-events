using System;
using System.Collections.Generic;

namespace EenvoudigeBoekwinkel
{
    enum Periode { Dagelijks, Wekelijks, Maandelijks }

    class Boek
    {
        public string Isbn { get; set; }
        public string Naam { get; set; }
        public string Uitgever { get; set; }

        private double prijs;
        public double Prijs
        {
            get { return prijs; }
            set
            {
                if (value < 5) prijs = 5;
                else if (value > 50) prijs = 50;
                else prijs = value;
            }
        }

        public Boek() { }

        public Boek(string isbn, string naam, string uitgever, double prijs)
        {
            Isbn = isbn;
            Naam = naam;
            Uitgever = uitgever;
            Prijs = prijs;
        }

        public virtual void Lees()
        {
            Console.Write("ISBN: ");
            Isbn = Console.ReadLine();
            Console.Write("Naam: ");
            Naam = Console.ReadLine();
            Console.Write("Uitgever: ");
            Uitgever = Console.ReadLine();
            Console.Write("Prijs: ");
            Prijs = double.Parse(Console.ReadLine() ?? "0");
        }

        public override string ToString()
        {
            return $"Boek - {Naam} ({Isbn}), Uitgever: {Uitgever}, Prijs: {Prijs}";
        }
    }

    class Tijdschrift : Boek
    {
        public Periode VerschijningsPeriode { get; set; }

        public Tijdschrift() { }

        public Tijdschrift(string isbn, string naam, string uitgever, double prijs, Periode periode)
            : base(isbn, naam, uitgever, prijs)
        {
            VerschijningsPeriode = periode;
        }

        public override void Lees()
        {
            base.Lees();
            Console.WriteLine("Kies periode (0=Dagelijks, 1=Wekelijks, 2=Maandelijks): ");
            VerschijningsPeriode = (Periode)int.Parse(Console.ReadLine() ?? "0");
        }

        public override string ToString()
        {
            return $"Tijdschrift - {Naam} ({Isbn}), {VerschijningsPeriode}, Prijs: {Prijs}";
        }
    }

    class Bestelling<T> where T : Boek
    {
        private static int volgendeId = 1;
        public int Id { get; private set; }
        public T Item { get; set; }
        public int Aantal { get; set; }
        public DateTime Datum { get; set; }

        public Periode? AbonnementPeriode { get; set; }

        public event Action<string> BesteldEvent;

        public Bestelling(T item, int aantal, Periode? periode = null)
        {
            Id = volgendeId++;
            Item = item;
            Aantal = aantal;
            Datum = DateTime.Now;
            AbonnementPeriode = periode;
        }

        public (string, int, double) Bestel()
        {
            double totaal = Item.Prijs * Aantal;

            string bericht = $"[Bestelling #{Id}] {Item.Naam} x{Aantal} besteld. Totaal: {totaal}";
            BesteldEvent?.Invoke(bericht);

            return (Item.Isbn, Aantal, totaal);
        }

        public override string ToString()
        {
            return $"Bestelling #{Id}: {Item.Naam}, aantal: {Aantal}, datum: {Datum}";
        }
    }

    internal class Program
    {
        static void Main()
        {
            List<Boek> assortiment = new()
            {
                new Boek("511", "testboek", "test", 20),
                new Boek("984", "tweede boek", "tester", 30),
                new Tijdschrift("65411", "test tijdschrift", "tijd", 5, Periode.Wekelijks),
                new Tijdschrift("984651", "andere tijdschrift", "testen", 2, Periode.Dagelijks)
            };

            List<object> bestellingen = new();

            while (true)
            {
                Console.WriteLine("--- MENU ---");
                Console.WriteLine("1. Toon assortiment");
                Console.WriteLine("2. Plaats bestelling");
                Console.WriteLine("0. Stop");
                Console.Write("Keuze: ");
                string keuze = Console.ReadLine();

                if (keuze == "0") break;

                if (keuze == "1")
                {
                    int i = 1;
                    foreach (var item in assortiment)
                        Console.WriteLine($"{i++}. {item}");
                }
                else if (keuze == "2")
                {
                    Console.WriteLine("Kies nummer van item:");
                    for (int i = 0; i < assortiment.Count; i++)
                        Console.WriteLine($"{i + 1}. {assortiment[i].Naam}");

                    int keuzeItem = int.Parse(Console.ReadLine() ?? "1") - 1;
                    Console.Write("Aantal: ");
                    int aantal = int.Parse(Console.ReadLine() ?? "1");

                    var gekozen = assortiment[keuzeItem];

                    if (gekozen is Tijdschrift tijd)
                    {
                        Console.WriteLine("Abonnement? (0=Dagelijks, 1=Wekelijks, 2=Maandelijks, 9=geen): ");
                        int p = int.Parse(Console.ReadLine() ?? "9");
                        Periode? periode = (p == 9) ? null : (Periode)p;

                        var bestelling = new Bestelling<Tijdschrift>(tijd, aantal, periode);
                        bestelling.BesteldEvent += msg => Console.WriteLine($"EVENT: {msg}");
                        var result = bestelling.Bestel();
                        Console.WriteLine($"Tuple -> ISBN: {result.Item1}, Aantal: {result.Item2}, Totaal: {result.Item3}");
                        bestellingen.Add(bestelling);
                    }
                    else
                    {
                        var boek = (Boek)gekozen;
                        var bestelling = new Bestelling<Boek>(boek, aantal);
                        bestelling.BesteldEvent += msg => Console.WriteLine($"EVENT: {msg}");
                        var result = bestelling.Bestel();
                        Console.WriteLine($"Tuple -> ISBN: {result.Item1}, Aantal: {result.Item2}, Totaal: {result.Item3}");
                        bestellingen.Add(bestelling);
                    }
                }
            }

            Console.WriteLine("--- Overzicht Bestellingen ---");
            foreach (var b in bestellingen)
                Console.WriteLine(b);
        }
    }
}
