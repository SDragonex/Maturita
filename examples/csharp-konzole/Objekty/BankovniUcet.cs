namespace CSharpCviceni;

internal sealed class BankovniUcet
{
    public string Majitel { get; }
    public string CisloUctu { get; }
    public decimal Zustatek { get; private set; }

    public BankovniUcet(string majitel, string cisloUctu)
    {
        Majitel = majitel;
        CisloUctu = cisloUctu;
    }

    public bool VlozitCastku(decimal castka)
    {
        if (castka <= 0 || castka > decimal.MaxValue - Zustatek)
            return false;

        Zustatek += castka;
        return true;
    }

    public bool VybratCastku(decimal castka)
    {
        if (castka <= 0 || castka > Zustatek)
            return false;

        Zustatek -= castka;
        return true;
    }

    public void VypisZustatek() =>
        Console.WriteLine($"{Majitel}, účet {CisloUctu}, zůstatek {Zustatek} Kč");

    public static void Spust()
    {
        var ucet = new BankovniUcet("Jan", "123456/0100");
        ucet.VlozitCastku(500m);
        Console.WriteLine(ucet.VybratCastku(600m) ? "Vybráno." : "Výběr zamítnut.");
        ucet.VybratCastku(150m);
        ucet.VypisZustatek();
    }
}
