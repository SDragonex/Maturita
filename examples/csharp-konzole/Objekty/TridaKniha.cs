namespace CSharpCviceni;

internal static class TridaKniha
{
    public static void Spust()
    {
        var knihy = new[]
        {
            new Kniha("Kytice", "Karel Jaromír Erben", 1853, 199m),
            new Kniha("Máj", "Karel Hynek Mácha", 1836, 149m),
        };

        foreach (Kniha kniha in knihy)
            kniha.VypisInformace();
    }

    private sealed class Kniha
    {
        public string Nazev { get; }
        public string Autor { get; }
        public int RokVydani { get; }
        public decimal Cena { get; }

        public Kniha(string nazev, string autor, int rokVydani, decimal cena)
        {
            Nazev = nazev;
            Autor = autor;
            RokVydani = rokVydani;
            Cena = cena;
        }

        public void VypisInformace() =>
            Console.WriteLine($"{Nazev} ({RokVydani}), {Autor}, {Cena:F2} Kč");
    }
}
