// RING - ringil on raadius
public class Ring : IKujund
{
    public double Raadius { get; set; }

    public Ring(double raadius)
    {
        Raadius = raadius;
    }

    // Math.PI annab täpse Pii väärtuse
    public double ArvutaPindala() => Math.PI * Raadius * Raadius;
    public double ArvutaÜmbermõõt() => 2 * Math.PI * Raadius;
}
