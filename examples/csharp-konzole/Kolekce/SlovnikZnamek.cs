namespace CSharpCviceni;

internal static class SlovnikZnamek
{
    public static void Spust()
    {
        var znamky = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        while (true)
        {
            string? volba = Vstup.Radek("1 Přidat, 2 Změnit, 3 Vyhledat, 4 Odstranit, 5 Vypsat, 0 Konec");
            if (volba is null or "0")
                return;

            if (volba == "5")
            {
                if (znamky.Count == 0)
                    Console.WriteLine("Slovník je prázdný.");
                foreach (var dvojice in znamky)
                    Console.WriteLine($"{dvojice.Key}: {dvojice.Value}");
                continue;
            }

            if (volba is not ("1" or "2" or "3" or "4"))
            {
                Console.WriteLine("Neplatná volba.");
                continue;
            }

            string? jmeno = Vstup.Radek("Jméno?")?.Trim();
            if (string.IsNullOrEmpty(jmeno))
            {
                Console.WriteLine("Zadej jméno.");
                continue;
            }

            switch (volba)
            {
                case "1":
                case "2":
                    UlozZnamku(znamky, jmeno, pridat: volba == "1");
                    break;
                case "3":
                    Console.WriteLine(znamky.TryGetValue(jmeno, out int znamka)
                        ? $"Známka: {znamka}"
                        : "Student nebyl nalezen.");
                    break;
                case "4":
                    Console.WriteLine(znamky.Remove(jmeno) ? "Student odstraněn." : "Student nebyl nalezen.");
                    break;
            }
        }
    }

    private static void UlozZnamku(Dictionary<string, int> znamky, string jmeno, bool pridat)
    {
        if (!Vstup.CeleCislo("Známka od 1 do 5?", out int nova) || nova < 1 || nova > 5)
        {
            Console.WriteLine("Neplatná známka.");
            return;
        }

        if (pridat)
            Console.WriteLine(znamky.TryAdd(jmeno, nova) ? "Student přidán." : "Toto jméno už existuje.");
        else if (znamky.ContainsKey(jmeno))
        {
            znamky[jmeno] = nova;
            Console.WriteLine("Známka změněna.");
        }
        else
            Console.WriteLine("Student nebyl nalezen.");
    }
}
