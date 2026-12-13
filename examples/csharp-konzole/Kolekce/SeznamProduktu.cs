namespace CSharpCviceni;

internal static class SeznamProduktu
{
    public static void Spust()
    {
        var produkty = new List<Produkt>();
        while (true)
        {
            string? volba = Vstup.Radek("1 Přidat, 2 Vyhledat, 3 Odstranit, 4 Nejdražší, 5 Průměr, 0 Konec");
            switch (volba)
            {
                case null:
                case "0":
                    return;
                case "1":
                    Produkt? novy = NactiProdukt();
                    if (novy is not null)
                    {
                        produkty.Add(novy);
                        Console.WriteLine("Produkt přidán.");
                    }
                    break;
                case "2":
                case "3":
                    string? nazev = Vstup.Radek("Název produktu?")?.Trim();
                    Produkt? nalezeny = produkty.Find(produkt => string.Equals(
                        produkt.Nazev, nazev, StringComparison.OrdinalIgnoreCase));
                    if (nalezeny is null)
                        Console.WriteLine("Produkt nebyl nalezen.");
                    else if (volba == "3")
                    {
                        produkty.Remove(nalezeny);
                        Console.WriteLine("Produkt odstraněn.");
                    }
                    else
                        Console.WriteLine($"{nalezeny.Nazev}, {nalezeny.Kategorie}, {nalezeny.Cena:F2} Kč");
                    break;
                case "4":
                case "5":
                    if (produkty.Count == 0)
                        Console.WriteLine("Seznam je prázdný.");
                    else if (volba == "4")
                    {
                        Produkt nejdrazsi = produkty.MaxBy(produkt => produkt.Cena)!;
                        Console.WriteLine($"Nejdražší: {nejdrazsi.Nazev}, {nejdrazsi.Cena:F2} Kč");
                    }
                    else
                        VypisPrumer(produkty);
                    break;
                default:
                    Console.WriteLine("Neplatná volba.");
                    break;
            }
        }
    }

    private static Produkt? NactiProdukt()
    {
        string? nazev = Vstup.Radek("Název?")?.Trim();
        if (string.IsNullOrEmpty(nazev) ||
            !Vstup.DesetinneCislo("Cena?", out decimal cena) || cena < 0 ||
            Vstup.Radek("Kategorie?")?.Trim() is not { Length: > 0 } kategorie)
        {
            Console.WriteLine("Vyplň název, nezápornou cenu a kategorii.");
            return null;
        }

        return new Produkt(nazev, cena, kategorie);
    }

    private static void VypisPrumer(List<Produkt> produkty)
    {
        try
        {
            Console.WriteLine($"Průměrná cena: {produkty.Average(produkt => produkt.Cena):F2} Kč");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Součet cen je mimo rozsah typu decimal.");
        }
    }

    private sealed record Produkt(string Nazev, decimal Cena, string Kategorie);
}
