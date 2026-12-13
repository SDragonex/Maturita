using System.Text;

namespace CSharpCviceni;

internal static class TextovySoubor
{
    public static void Spust()
    {
        string adresar = Path.GetFullPath("data-cviceni");
        string cesta = Path.Combine(adresar, "studenti.txt");
        string[] jmena = { "Jan", "Ema", "Šárka" };

        try
        {
            Directory.CreateDirectory(adresar);
            File.WriteAllLines(cesta, jmena, Encoding.UTF8);
            Console.WriteLine($"Soubor: {cesta}");
            foreach (string jmeno in File.ReadLines(cesta, Encoding.UTF8))
                Console.WriteLine(jmeno);
        }
        catch (Exception chyba) when (chyba is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Se souborem se nepodařilo pracovat. {chyba.Message}");
        }
    }
}
