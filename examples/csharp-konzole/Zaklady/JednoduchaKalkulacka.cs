namespace CSharpCviceni;

internal static class JednoduchaKalkulacka
{
    public static void Spust()
    {
        if (!Vstup.DesetinneCislo("První číslo?", out decimal prvni) ||
            !Vstup.DesetinneCislo("Druhé číslo?", out decimal druhe))
        {
            Console.WriteLine("Zadej dvě platná čísla.");
            return;
        }

        string? operace = Vstup.Radek("Operátor (+, -, *, /)?")?.Trim();
        if (operace is not ("+" or "-" or "*" or "/"))
        {
            Console.WriteLine("Neznámý operátor.");
            return;
        }

        if (operace == "/" && druhe == 0)
        {
            Console.WriteLine("Nulou nelze dělit.");
            return;
        }

        try
        {
            decimal vysledek = operace switch
            {
                "+" => prvni + druhe,
                "-" => prvni - druhe,
                "*" => prvni * druhe,
                _ => prvni / druhe,
            };
            Console.WriteLine($"Výsledek: {vysledek}");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Výsledek je mimo rozsah typu decimal.");
        }
    }
}
