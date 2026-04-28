using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        List<IKujund> kujundid = new List<IKujund>();

        while (true)
        {
            Console.WriteLine("\nVali kujund: 1=Ruut, 2=Ring, 3=Kolmnurk, 4=Ristkülik, 5=Täisnurkne kolmnurk, 0=Välju");
            string valik = Console.ReadLine();

            if (valik == "0") break;

            switch (valik)
            {
                case "1": // Ruut
                    Console.Write("Sisesta ruudu küljepikkus: ");
                    if (double.TryParse(Console.ReadLine(), out double külg))
                    {
                        Ruut ruut = new Ruut(külg);
                        kujundid.Add(ruut);
                        Console.WriteLine($"Pindala:   {ruut.ArvutaPindala():F2}");
                        Console.WriteLine($"Ümbermõõt: {ruut.ArvutaÜmbermõõt():F2}");
                    }
                    else
                        Console.WriteLine("⚠️ Vigane sisend! Palun sisesta number.");
                    break;

                case "2": // Ring
                    Console.Write("Sisesta ringi raadius: ");
                    if (double.TryParse(Console.ReadLine(), out double raadius))
                    {
                        Ring ring = new Ring(raadius);
                        kujundid.Add(ring);
                        Console.WriteLine($"Pindala:   {ring.ArvutaPindala():F2}");
                        Console.WriteLine($"Ümbermõõt: {ring.ArvutaÜmbermõõt():F2}");
                    }
                    else
                        Console.WriteLine("⚠️ Vigane sisend! Palun sisesta number.");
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
                        kujundid.Add(kolmnurk);
                        Console.WriteLine($"Pindala:   {kolmnurk.ArvutaPindala():F2}");
                        Console.WriteLine($"Ümbermõõt: {kolmnurk.ArvutaÜmbermõõt():F2}");
                        Console.WriteLine($"Liik:      {kolmnurk.Tüüp}");
                    }
                    else
                        Console.WriteLine("⚠️ Vigane sisend! Palun sisesta number.");
                    break;

                case "4": // Ristkülik
                    Console.Write("Sisesta ristküliku pikkus: ");
                    bool pikkusOk = double.TryParse(Console.ReadLine(), out double pikkus);
                    Console.Write("Sisesta ristküliku laius: ");
                    bool laiusOk = double.TryParse(Console.ReadLine(), out double laius);

                    if (pikkusOk && laiusOk)
                    {
                        Ristkülik rk = new Ristkülik(pikkus, laius);
                        kujundid.Add(rk);
                        Console.WriteLine($"Pindala:   {rk.ArvutaPindala():F2}");
                        Console.WriteLine($"Ümbermõõt: {rk.ArvutaÜmbermõõt():F2}");
                    }
                    else
                        Console.WriteLine("⚠️ Vigane sisend! Pikkus ja laius peavad olema numbrid.");
                    break;

                case "5": // Täisnurkne kolmnurk
                    Console.Write("Sisesta kaatet A: ");
                    bool ka = double.TryParse(Console.ReadLine(), out double kateet1);
                    Console.Write("Sisesta kaatet B: ");
                    bool kb = double.TryParse(Console.ReadLine(), out double kateet2);

                    if (ka && kb)
                    {
                        TäisnurkneKolmnurk tk = new TäisnurkneKolmnurk(kateet1, kateet2);
                        kujundid.Add(tk);
                        Console.WriteLine($"Hüpotenuus: {tk.C:F2}");
                        Console.WriteLine($"Pindala:    {tk.ArvutaPindala():F2}");
                        Console.WriteLine($"Ümbermõõt:  {tk.ArvutaÜmbermõõt():F2}");
                    }
                    else
                        Console.WriteLine("⚠️ Vigane sisend! Palun sisesta number.");
                    break;

                default:
                    Console.WriteLine("Tundmatu valik.");
                    break;
            }
        }

        // Kõik tulemused koos
        if (kujundid.Count > 0)
        {
            Console.WriteLine("\n--- Kujundite tulemused ---");
            foreach (var kujund in kujundid)
            {
                string rida = $"Tüüp: {kujund.GetType().Name,-22} | " +
                              $"Pindala: {kujund.ArvutaPindala(),8:F2} | " +
                              $"Ümbermõõt: {kujund.ArvutaÜmbermõõt(),8:F2}";

                if (kujund is Kolmnurk k)
                    rida += $" | Liik: {k.Tüüp}";

                Console.WriteLine(rida);
            }

            // Statistika
            double kogupindala = 0;
            IKujund suurim = kujundid[0];
            foreach (var kujund in kujundid)
            {
                kogupindala += kujund.ArvutaPindala();
                if (kujund.ArvutaPindala() > suurim.ArvutaPindala())
                    suurim = kujund;
            }

            Console.WriteLine("\n--- Statistika ---");
            Console.WriteLine($"Kogupindala:   {kogupindala:F2}");
            Console.WriteLine($"Suurim kujund: {suurim.GetType().Name} (pindala: {suurim.ArvutaPindala():F2})");
        }
    }
}