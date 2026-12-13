namespace CSharpCviceni;

internal static class Nasobilka
{
    public static void Spust()
    {
        if (!Vstup.CeleCislo("Celé číslo?", out int cislo))
        {
            Console.WriteLine("Zadej celé číslo.");
            return;
        }

        for (int nasobek = 1; nasobek <= 10; nasobek++)
            Console.WriteLine($"{cislo} × {nasobek} = {(long)cislo * nasobek}");
    }
}
