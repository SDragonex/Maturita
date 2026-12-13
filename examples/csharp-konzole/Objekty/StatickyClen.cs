namespace CSharpCviceni;

internal static class StatickyClen
{
    public static void Spust()
    {
        var auta = new[]
        {
            new Auto("Škoda", "Fabia", 2021),
            new Auto("Toyota", "Yaris", 2022),
            new Auto("Honda", "Jazz", 2023),
        };

        foreach (Auto auto in auta)
            Console.WriteLine($"{auto.Znacka} {auto.Model}, rok {auto.RokVyroby}");

        Console.WriteLine($"Počet vytvořených aut: {Auto.Pocet}");
    }

    private sealed class Auto
    {
        public static int Pocet { get; private set; }
        public string Znacka { get; }
        public string Model { get; }
        public int RokVyroby { get; }

        public Auto(string znacka, string model, int rokVyroby)
        {
            Znacka = znacka;
            Model = model;
            RokVyroby = rokVyroby;
            Pocet++;
        }
    }
}
