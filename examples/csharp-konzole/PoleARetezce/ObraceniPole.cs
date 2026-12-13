namespace CSharpCviceni;

internal static class ObraceniPole
{
    public static void Spust()
    {
        int[] puvodni = { 4, 1, 7 };
        int[] obracene = new int[puvodni.Length];

        for (int index = 0; index < puvodni.Length; index++)
            obracene[index] = puvodni[puvodni.Length - 1 - index];

        Console.WriteLine($"Původní: {string.Join(", ", puvodni)}");
        Console.WriteLine($"Obrácené: {string.Join(", ", obracene)}");
    }
}
