namespace CSharpCviceni;

internal static class Zamestnanci
{
    public static void Spust()
    {
        Zamestnanec[] tym =
        {
            new Programator("Jan", 45_000m, "C#"),
            new Ucitel("Ema", 40_000m, "matematika"),
            new Manazer("Iva", 52_000m, 4),
        };

        foreach (Zamestnanec clen in tym)
            clen.VypisInformace();
    }

    private class Zamestnanec(string jmeno, decimal plat)
    {
        protected string Jmeno { get; } = jmeno;
        protected decimal Plat { get; } = plat;

        public virtual void VypisInformace() =>
            Console.WriteLine($"{Jmeno}, plat {Plat} Kč");
    }

    private sealed class Programator(string jmeno, decimal plat, string jazyk) : Zamestnanec(jmeno, plat)
    {
        public override void VypisInformace() =>
            Console.WriteLine($"Programátor {Jmeno}, {jazyk}, plat {Plat} Kč");
    }

    private sealed class Ucitel(string jmeno, decimal plat, string predmet) : Zamestnanec(jmeno, plat)
    {
        public override void VypisInformace() =>
            Console.WriteLine($"Učitel {Jmeno}, {predmet}, plat {Plat} Kč");
    }

    private sealed class Manazer(string jmeno, decimal plat, int velikostTymu) : Zamestnanec(jmeno, plat)
    {
        public override void VypisInformace() =>
            Console.WriteLine($"Manažer {Jmeno}, tým {velikostTymu} lidí, plat {Plat} Kč");
    }
}
