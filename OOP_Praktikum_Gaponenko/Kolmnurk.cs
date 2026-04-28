using System;

// KOLMNURK - kolmnurgal on kolm külge
public class Kolmnurk : IKujund
{
    public double A { get; private set; }
    public double B { get; private set; }
    public double C { get; private set; }
    public KolmnurgaTüüp Tüüp { get; private set; }

    public Kolmnurk(double a, double b, double c)
    {
        // Kontrollime: kas selline kolmnurk on võimalik?
        if (a + b > c && a + c > b && b + c > a)
        {
            A = a; B = b; C = c;
            MääraTüüp();
        }
        else
        {
            // Viga! Nullime andmed
            Console.WriteLine("⚠️ Viga: Selliste külgedega kolmnurka ei saa eksisteerida!");
            A = 0; B = 0; C = 0;
            Tüüp = KolmnurgaTüüp.Vigane;
        }
    }

    // Privaatne meetod - ainult klass ise kasutab
    private void MääraTüüp()
    {
        if (A == B && B == C)
            Tüüp = KolmnurgaTüüp.Võrdkülgne;
        else if (A == B || B == C || A == C)
            Tüüp = KolmnurgaTüüp.Võrdhaarne;
        else
            Tüüp = KolmnurgaTüüp.Erikülgne;
    }

    public double ArvutaÜmbermõõt() => A + B + C;

    // Heroni valem
    public double ArvutaPindala()
    {
        if (Tüüp == KolmnurgaTüüp.Vigane) return 0;
        double s = ArvutaÜmbermõõt() / 2;
        return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
    }
}
