namespace CSharpCviceni;

internal static class Znamky
{
    public static void Spust()
    {
        int[] znamky = { 1, 3, 2, 1, 4 };
        int soucet = 0;
        int nejlepsi = znamky[0];
        int nejhorsi = znamky[0];
        int jednicky = 0;

        foreach (int znamka in znamky)
        {
            soucet += znamka;
            nejlepsi = Math.Min(nejlepsi, znamka);
            nejhorsi = Math.Max(nejhorsi, znamka);
            if (znamka == 1)
                jednicky++;
        }

        Console.WriteLine($"Průměr: {(double)soucet / znamky.Length}");
        Console.WriteLine($"Nejlepší: {nejlepsi}, nejhorší: {nejhorsi}, jedničky: {jednicky}");
    }
}
