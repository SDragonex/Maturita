namespace CSharpCviceni;

internal static class Zvirata
{
    public static void Spust()
    {
        var zvirata = new List<Zvire>
        {
            new Pes("Rex", 4),
            new Kocka("Mína", 3),
            new Kralik("Bob", 2),
        };

        foreach (Zvire zvire in zvirata)
        {
            Console.Write($"{zvire.Jmeno} ({zvire.Vek}) ");
            zvire.VydatZvuk();
        }
    }

    private abstract class Zvire(string jmeno, int vek)
    {
        public string Jmeno { get; } = jmeno;
        public int Vek { get; } = vek;
        public abstract void VydatZvuk();
    }

    private sealed class Pes(string jmeno, int vek) : Zvire(jmeno, vek)
    {
        public override void VydatZvuk() => Console.WriteLine("zaštěká.");
    }

    private sealed class Kocka(string jmeno, int vek) : Zvire(jmeno, vek)
    {
        public override void VydatZvuk() => Console.WriteLine("zamňouká.");
    }

    private sealed class Kralik(string jmeno, int vek) : Zvire(jmeno, vek)
    {
        public override void VydatZvuk() => Console.WriteLine("zafuní.");
    }
}
