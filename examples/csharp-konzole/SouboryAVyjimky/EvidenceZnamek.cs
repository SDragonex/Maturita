namespace CSharpCviceni;

internal static class EvidenceZnamek
{
    public static void Spust()
    {
        string adresar = Path.GetFullPath("data-cviceni");
        string cesta = Path.Combine(adresar, "znamky.txt");
        string? volba = Vstup.Radek("1 Uložit známky, 2 načíst známky");

        try
        {
            if (volba == "1")
                UlozZnamky(adresar, cesta);
            else if (volba == "2")
                VypisZnamky(cesta);
            else
                Console.WriteLine("Zadej volbu 1 nebo 2.");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Soubor se známkami zatím neexistuje.");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("Soubor se známkami zatím neexistuje.");
        }
        catch (Exception chyba) when (chyba is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Se souborem se nepodařilo pracovat. {chyba.Message}");
        }
    }

    private static void UlozZnamky(string adresar, string cesta)
    {
        string vstup = Vstup.Radek("Zadej známky 1 až 5 oddělené mezerou.") ?? "";
        var znamky = PrectiZnamky(vstup);
        if (znamky is null)
        {
            Console.WriteLine("Zadej alespoň jednu známku a používej hodnoty od 1 do 5.");
            return;
        }

        Directory.CreateDirectory(adresar);
        string docasnySoubor = Path.Combine(adresar, Path.GetRandomFileName());
        try
        {
            File.WriteAllText(docasnySoubor, string.Join(" ", znamky));
            File.Move(docasnySoubor, cesta, overwrite: true);
        }
        finally
        {
            File.Delete(docasnySoubor);
        }

        Console.WriteLine("Známky uloženy.");
    }

    private static void VypisZnamky(string cesta)
    {
        var znamky = PrectiZnamky(File.ReadAllText(cesta));
        if (znamky is null)
        {
            Console.WriteLine("Soubor je prázdný nebo obsahuje neplatné známky.");
            return;
        }

        Console.WriteLine($"Průměr: {znamky.Average()}");
        Console.WriteLine($"Nejlepší: {znamky.Min()}, nejhorší: {znamky.Max()}");
    }

    private static int[]? PrectiZnamky(string text)
    {
        string[] hodnoty = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (hodnoty.Length == 0)
            return null;

        int[] znamky = new int[hodnoty.Length];
        for (int index = 0; index < hodnoty.Length; index++)
        {
            if (!int.TryParse(hodnoty[index], out int znamka) || znamka < 1 || znamka > 5)
                return null;

            znamky[index] = znamka;
        }

        return znamky;
    }
}
