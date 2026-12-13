namespace CSharpCviceni;

internal static class SoucetCisel
{
    public static void Spust()
    {
        decimal soucet = 0;
        int pocet = 0;

        Console.WriteLine("Zadávej celá čísla po řádcích. Nulou skončíš.");
        while (Console.ReadLine() is string radek)
        {
            if (!int.TryParse(radek, out int cislo))
            {
                Console.WriteLine("Neplatné číslo. Zkus další vstup.");
                continue;
            }

            if (cislo == 0)
                break;

            soucet += cislo;
            pocet++;
        }

        Console.WriteLine($"Součet: {soucet}");
        Console.WriteLine($"Počet: {pocet}");
        if (pocet > 0)
            Console.WriteLine($"Průměr: {soucet / pocet}");
        else
            Console.WriteLine("Průměr nelze vypočítat.");
    }
}
