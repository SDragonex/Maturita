namespace CSharpCviceni;

internal static class NejvetsiZeTri
{
    public static void Spust()
    {
        if (!Vstup.DesetinneCislo("První číslo?", out decimal prvni) ||
            !Vstup.DesetinneCislo("Druhé číslo?", out decimal druhe) ||
            !Vstup.DesetinneCislo("Třetí číslo?", out decimal treti))
        {
            Console.WriteLine("Zadej tři platná čísla.");
            return;
        }

        decimal nejvetsi = prvni;
        if (druhe > nejvetsi)
            nejvetsi = druhe;
        if (treti > nejvetsi)
            nejvetsi = treti;

        Console.WriteLine($"Největší číslo: {nejvetsi}");
        if (prvni == druhe || prvni == treti || druhe == treti)
            Console.WriteLine("Některá čísla jsou stejná.");
    }
}
