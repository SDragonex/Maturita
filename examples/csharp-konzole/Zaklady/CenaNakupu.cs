namespace CSharpCviceni;

internal static class CenaNakupu
{
    public static void Spust()
    {
        if (!Vstup.DesetinneCislo("Cena jednoho kusu v Kč?", out decimal cena) || cena < 0 ||
            !Vstup.CeleCislo("Počet kusů?", out int pocet) || pocet < 0 ||
            !Vstup.DesetinneCislo("Sleva v procentech?", out decimal procenta) ||
            procenta < 0 || procenta > 100)
        {
            Console.WriteLine("Zadej nezápornou cenu a počet kusů a slevu od 0 do 100 %.");
            return;
        }

        try
        {
            decimal puvodni = cena * pocet;
            decimal sleva = puvodni * (procenta / 100m);
            Console.WriteLine($"Cena před slevou: {puvodni:F2} Kč");
            Console.WriteLine($"Sleva: {sleva:F2} Kč");
            Console.WriteLine($"Konečná cena: {puvodni - sleva:F2} Kč");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Cena nákupu je příliš vysoká.");
        }
    }
}
