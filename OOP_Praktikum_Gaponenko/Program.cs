using System;

public class Program
{
    public static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nVali kujund: 1=Ruut, 2=Ring, 3=Kolmnurk, 4=Ristkülik, 0=Välju");
            string valik = Console.ReadLine();

            if (valik == "0") break;

            switch (valik)
            {
                case "1": // Ruut
                    Console.Write("Sisesta ruudu küljepikkus: ");
                    if (double.TryParse(Console.ReadLine(), out double külg))
                    {
                        Ruut ruut = new Ruut(külg);
                        Console.WriteLine($"Pindala: {ruut.ArvutaPindala():F2}");
                        Console.WriteLine($"Ümbermõõt: {ruut.ArvutaÜmbermõõt():F2}");
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Vigane sisend! Palun sisesta number.");
                    }
                    break;

                case "2": // Ring
                    Console.Write("Sisesta ringi raadius: ");
                    if (double.TryParse(Console.ReadLine(), out double raadius))
                    {
                        Ring ring = new Ring(raadius);
                        Console.WriteLine($"Pindala: {ring.ArvutaPindala():F2}");
                        Console.WriteLine($"Ümbermõõt: {ring.ArvutaÜmbermõõt():F2}");
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Vigane sisend! Palun sisesta number.");
                    }
                    break;

                case "3": // Kolmnurk
                    Console.Write("Sisesta külg A: ");
                    bool aOk = double.TryParse(Console.ReadLine(), out double a);

                    Console.Write("Sisesta külg B: ");
                    bool bOk = double.TryParse(Console.ReadLine(), out double b);

                    Console.Write("Sisesta külg C: ");
                    bool cOk = double.TryParse(Console.ReadLine(), out double c);

                    if (aOk && bOk && cOk)
                    {
                        Kolmnurk kolmnurk = new Kolmnurk(a, b, c);
                        Console.WriteLine($"Pindala: {kolmnurk.ArvutaPindala():F2}");
                        Console.WriteLine($"Ümbermõõt: {kolmnurk.ArvutaÜmbermõõt():F2}");
                        Console.WriteLine($"Liik: {kolmnurk.Tüüp}");
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Vigane sisend! Palun sisesta numbrid.");
                    }
                    break;

                case "4": // Ristkülik
                    Console.Write("Sisesta ristküliku pikkus: ");
                    bool pikkusOk = double.TryParse(Console.ReadLine(), out double pikkus);

                    Console.Write("Sisesta ristküliku laius: ");
                    bool laiusOk = double.TryParse(Console.ReadLine(), out double laius);

                    if (pikkusOk && laiusOk)
                    {
                        Ristkülik r = new Ristkülik(pikkus, laius);
                        Console.WriteLine($"Pindala: {r.ArvutaPindala():F2}");
                        Console.WriteLine($"Ümbermõõt: {r.ArvutaÜmbermõõt():F2}");
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Vigane sisend! Pikkus ja laius peavad olema numbrid.");
                    }
                    break;

                default:
                    Console.WriteLine("Tundmatu valik.");
                    break;
            }
        }
    }
}