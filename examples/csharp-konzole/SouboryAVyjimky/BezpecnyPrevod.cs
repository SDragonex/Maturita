namespace CSharpCviceni;

internal static class BezpecnyPrevod
{
    public static void Spust()
    {
        string? vstup = Vstup.Radek("Věk?");
        if (!int.TryParse(vstup, out int vek) || vek < 0)
        {
            Console.WriteLine("Věk musí být nezáporné celé číslo.");
            return;
        }

        Console.WriteLine($"Věk: {vek}");
    }
}
