namespace CSharpCviceni;

internal static class VyhledavaniVPoli
{
    public static void Spust()
    {
        string[] studenti = { "Jan", "Ema", "Šárka", "Iva" };
        string? dotaz = Vstup.Radek("Jméno studenta?")?.Trim();
        int index = Array.FindIndex(studenti,
            jmeno => string.Equals(jmeno, dotaz, StringComparison.OrdinalIgnoreCase));

        if (index >= 0)
            Console.WriteLine($"{studenti[index]} je na indexu {index}.");
        else
            Console.WriteLine("Student nebyl nalezen.");
    }
}
