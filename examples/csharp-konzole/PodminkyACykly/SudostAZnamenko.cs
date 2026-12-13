namespace CSharpCviceni;

internal static class SudostAZnamenko
{
    public static void Spust()
    {
        if (!Vstup.CeleCislo("Celé číslo?", out int cislo))
        {
            Console.WriteLine("Zadej celé číslo.");
            return;
        }

        string typ;
        if (cislo > 0)
            typ = "kladné číslo";
        else if (cislo < 0)
            typ = "záporné číslo";
        else
            typ = "nula";

        string parita = cislo % 2 == 0 ? "sudé" : "liché";
        Console.WriteLine($"{cislo}: {typ}, {parita}.");
    }
}
