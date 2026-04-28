using System;

// TÄISNURKNE KOLMNURK - kasutaja annab kaks kaatetti
public class TäisnurkneKolmnurk : IKujund
{
    public double A { get; private set; } // kaatet
    public double B { get; private set; } // kaatet
    public double C { get; private set; } // hüpotenuus (arvutame ise)

    public TäisnurkneKolmnurk(double a, double b)
    {
        A = a;
        B = b;
        // Pythagorase teoreem: c = sqrt(a² + b²)
        C = Math.Sqrt(A * A + B * B);
    }

    // Pindala = (a * b) / 2
    public double ArvutaPindala() => (A * B) / 2;

    // Ümbermõõt = a + b + hüpotenuus
    public double ArvutaÜmbermõõt() => A + B + C;
}
