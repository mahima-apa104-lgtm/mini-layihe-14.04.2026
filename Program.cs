using System;
using System.Collections.Generic;
using System.Linq;

class Telebe
{
    public int Id { get; set; }
    public string Ad { get; set; }
    public int Yas { get; set; }
}

class Program
{
    static List<Telebe> telebeler = new List<Telebe>();
    static int idCounter = 1;

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Telebe elave et");
            Console.WriteLine("2. Telebeleri goster");
            Console.WriteLine("3. Telebe sil");
            Console.WriteLine("4. Telebe yenile");
            Console.WriteLine("5. Cixis");

            Console.Write("Secim: ");
            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1": AddStudent(); break;
                case "2": ListStudents(); break;
                case "3": DeleteStudent(); break;
                case "4": UpdateStudent(); break;
                case "5": return;
                default: Console.WriteLine("Yanlis secim!"); break;
            }
        }
    }

    static void AddStudent()
    {
        Console.Write("Ad: ");
        string ad = Console.ReadLine();

        Console.Write("Yas: ");
        int yas = int.Parse(Console.ReadLine());

        telebeler.Add(new Telebe { Id = idCounter++, Ad = ad, Yas = yas });

        Console.WriteLine("Elave edildi!");
    }

    static void ListStudents()
    {
        if (!telebeler.Any())
        {
            Console.WriteLine("Bosdur.");
            return;
        }

        foreach (var t in telebeler)
        {
            Console.WriteLine($"ID: {t.Id}, Ad: {t.Ad}, Yas: {t.Yas}");
        }
    }

    static void DeleteStudent()
    {
        Console.Write("Silinecek ID: ");
        int id = int.Parse(Console.ReadLine());

        var telebe = telebeler.FirstOrDefault(t => t.Id == id);

        if (telebe != null)
        {
            telebeler.Remove(telebe);
            Console.WriteLine("Silindi!");
        }
        else
        {
            Console.WriteLine("Tapilmadi!");
        }
    }

    static void UpdateStudent()
    {
        Console.Write("Yenilenecek ID: ");
        int id = int.Parse(Console.ReadLine());

        var telebe = telebeler.FirstOrDefault(t => t.Id == id);

        if (telebe != null)
        {
            Console.Write("Yeni ad: ");
            telebe.Ad = Console.ReadLine();

            Console.Write("Yeni yas: ");
            telebe.Yas = int.Parse(Console.ReadLine());

            Console.WriteLine("Yenilendi!");
        }
        else
        {
            Console.WriteLine("Tapilmadi!");
        }
    }
}