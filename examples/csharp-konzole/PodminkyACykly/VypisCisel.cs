namespace CSharpCviceni;

internal static class VypisCisel
{
    public static void Spust()
    {
        for (int cislo = 1; cislo <= 100; cislo++)
        {
            if (cislo == 77)
                break;
            if (cislo % 3 == 0)
                continue;

            Console.WriteLine(cislo);
        }
    }
}
