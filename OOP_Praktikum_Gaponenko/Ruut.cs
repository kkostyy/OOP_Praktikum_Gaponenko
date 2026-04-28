// RUUT - ruudul on üks külg
public class Ruut : IKujund
{
    public double Külg { get; set; }

    public Ruut(double külg)
    {
        Külg = külg;
    }

    // Pindala = külg * külg
    public double ArvutaPindala() => Külg * Külg;

    // Ümbermõõt = 4 * külg
    public double ArvutaÜmbermõõt() => 4 * Külg;
}
