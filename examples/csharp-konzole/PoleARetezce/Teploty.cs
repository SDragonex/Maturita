namespace CSharpCviceni;

internal static class Teploty
{
    public static void Spust()
    {
        double[] teploty = { 17, 20, 21, 24, 16, 20, 22 };
        double soucet = 0;
        double minimum = teploty[0];
        double maximum = teploty[0];
        int tepleDny = 0;

        foreach (double teplota in teploty)
        {
            soucet += teplota;
            minimum = Math.Min(minimum, teplota);
            maximum = Math.Max(maximum, teplota);
            if (teplota > 20)
                tepleDny++;
        }

        Console.WriteLine($"Průměr: {soucet / teploty.Length} °C");
        Console.WriteLine($"Minimum: {minimum} °C, maximum: {maximum} °C");
        Console.WriteLine($"Dní nad 20 °C: {tepleDny}");
    }
}
