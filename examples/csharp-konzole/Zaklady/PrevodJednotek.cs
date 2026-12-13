namespace CSharpCviceni;

internal static class PrevodJednotek
{
    public static void Spust()
    {
        const decimal MetruNaKilometr = 1_000m;
        const decimal CentimetruNaKilometr = 100_000m;
        const decimal MilimetruNaKilometr = 1_000_000m;

        if (!Vstup.DesetinneCislo("Vzdálenost v km?", out decimal kilometry) || kilometry < 0)
        {
            Console.WriteLine("Zadej nezápornou vzdálenost v kilometrech.");
            return;
        }

        try
        {
            decimal milimetry = kilometry * MilimetruNaKilometr;
            Console.WriteLine($"{kilometry * MetruNaKilometr} m");
            Console.WriteLine($"{kilometry * CentimetruNaKilometr} cm");
            Console.WriteLine($"{milimetry} mm");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Vzdálenost je pro převod příliš velká.");
        }
    }
}
