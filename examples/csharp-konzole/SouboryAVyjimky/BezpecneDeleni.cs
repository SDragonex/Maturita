namespace CSharpCviceni;

internal static class BezpecneDeleni
{
    public static void Spust()
    {
        try
        {
            decimal delenec = decimal.Parse(Vstup.Radek("Dělenec?") ?? "");
            decimal delitel = decimal.Parse(Vstup.Radek("Dělitel?") ?? "");
            Console.WriteLine($"Výsledek: {delenec / delitel}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Zadej platné číslo.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Nulou nelze dělit.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Vstup nebo výsledek je mimo rozsah typu decimal.");
        }
    }
}
