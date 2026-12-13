namespace CSharpCviceni;

internal static class Palindrom
{
    public static void Spust()
    {
        string? slovo = Vstup.Radek("Slovo?")?.Trim();
        if (string.IsNullOrEmpty(slovo))
        {
            Console.WriteLine("Zadej neprázdné slovo.");
            return;
        }

        for (int levy = 0, pravy = slovo.Length - 1; levy < pravy; levy++, pravy--)
        {
            if (char.ToUpperInvariant(slovo[levy]) != char.ToUpperInvariant(slovo[pravy]))
            {
                Console.WriteLine("Palindrom: ne");
                return;
            }
        }

        Console.WriteLine("Palindrom: ano");
    }
}
