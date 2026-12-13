namespace CSharpCviceni;

internal static class EvidenceSkladu
{
    public static void Spust()
    {
        var sklad = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        while (true)
        {
            string? volba = Vstup.Radek("1 Přidat produkt, 2 Příjem, 3 Prodej, 4 Stav, 5 Pod 5 kusů, 0 Konec");
            if (volba is null or "0")
                return;

            if (volba == "5")
            {
                var nizkeZasoby = sklad.Where(polozka => polozka.Value < 5).ToList();
                if (nizkeZasoby.Count == 0)
                    Console.WriteLine("Žádný produkt nemá zásobu pod 5 kusů.");
                foreach (var polozka in nizkeZasoby)
                    Console.WriteLine($"{polozka.Key}: {polozka.Value} ks");
                continue;
            }

            if (volba is not ("1" or "2" or "3" or "4"))
            {
                Console.WriteLine("Neplatná volba.");
                continue;
            }

            string? nazev = Vstup.Radek("Název produktu?")?.Trim();
            if (string.IsNullOrEmpty(nazev))
            {
                Console.WriteLine("Zadej název produktu.");
                continue;
            }

            if (volba == "1")
                Console.WriteLine(sklad.TryAdd(nazev, 0) ? "Produkt založen s nulovou zásobou." : "Produkt už existuje.");
            else if (!sklad.TryGetValue(nazev, out int stav))
                Console.WriteLine("Produkt nebyl nalezen.");
            else if (volba == "4")
                Console.WriteLine($"Na skladě: {stav} ks");
            else
                ZmenZasobu(sklad, nazev, stav, prijem: volba == "2");
        }
    }

    private static void ZmenZasobu(Dictionary<string, int> sklad, string nazev, int stav, bool prijem)
    {
        if (!Vstup.CeleCislo("Počet kusů?", out int kusy) || kusy <= 0)
        {
            Console.WriteLine("Počet kusů musí být kladný.");
            return;
        }

        if (prijem && kusy > int.MaxValue - stav)
        {
            Console.WriteLine("Zásoba by překročila rozsah typu int.");
            return;
        }

        if (!prijem && kusy > stav)
        {
            Console.WriteLine("Na skladě není dost kusů.");
            return;
        }

        int novyStav = prijem ? stav + kusy : stav - kusy;
        sklad[nazev] = novyStav;
        Console.WriteLine($"Nový stav: {novyStav} ks");
    }
}
