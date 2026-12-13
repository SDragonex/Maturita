namespace CSharpCviceni;

internal static class OsobniUdaje
{
    public static void Spust()
    {
        string? jmeno = Vstup.Radek("Jméno?")?.Trim();
        if (string.IsNullOrEmpty(jmeno) ||
            !Vstup.CeleCislo("Věk?", out int vek) || vek < 0 ||
            !Vstup.DesetinneCislo("Výška v cm?", out decimal vyska) || vyska <= 0)
        {
            Console.WriteLine("Zkontroluj jméno, věk a výšku.");
            return;
        }

        string? odpoved = Vstup.Radek("Jsi student? (ano/ne)")?.Trim().ToLowerInvariant();
        if (odpoved is not ("ano" or "ne"))
        {
            Console.WriteLine("Zadej ano nebo ne.");
            return;
        }

        bool student = odpoved == "ano";
        string popis = student ? "jsem student" : "nejsem student";
        Console.WriteLine($"Jmenuji se {jmeno}, je mi {vek} let, měřím {vyska} cm a {popis}.");
    }
}
