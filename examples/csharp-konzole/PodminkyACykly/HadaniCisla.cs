namespace CSharpCviceni;

internal static class HadaniCisla
{
    public static void Spust()
    {
        const int TajneCislo = 42;
        int pokusy = 0;

        while (Vstup.Radek("Jaké číslo tipuješ?") is string radek)
        {
            if (!int.TryParse(radek, out int tip))
            {
                Console.WriteLine("Zadej celé číslo.");
                continue;
            }

            pokusy++;
            if (tip == TajneCislo)
            {
                Console.WriteLine("Správně!");
                break;
            }

            Console.WriteLine(tip < TajneCislo ? "Hledané číslo je větší." : "Hledané číslo je menší.");
        }

        Console.WriteLine($"Počet pokusů: {pokusy}");
    }
}
