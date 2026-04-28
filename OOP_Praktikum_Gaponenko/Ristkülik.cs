// RISTKÜLIK - ristküllikul on pikkus ja laius
public class Ristkülik : IKujund
{
    public double Pikkus { get; set; }
    public double Laius { get; set; }

    public Ristkülik(double pikkus, double laius)
    {
        Pikkus = pikkus;
        Laius = laius;
    }

    // Pindala = pikkus * laius
    public double ArvutaPindala() => Pikkus * Laius;

    // Ümbermõõt = 2 * (pikkus + laius)
    public double ArvutaÜmbermõõt() => 2 * (Pikkus + Laius);
}
