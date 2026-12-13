namespace CSharpCviceni;

internal static class DopravniProstredky
{
    public static void Spust()
    {
        Vozidlo[] vozidla = { new Auto(5), new Motocykl(), new NakladniAuto(12) };

        foreach (Vozidlo vozidlo in vozidla)
        {
            vozidlo.VypisInformace();
            IPohyblive pohyblive = vozidlo;
            pohyblive.Pohyb();
        }
    }

    private interface IPohyblive
    {
        void Pohyb();
    }

    private abstract class Vozidlo : IPohyblive
    {
        public abstract void VypisInformace();
        public abstract void Pohyb();
    }

    private sealed class Auto(int pocetMist) : Vozidlo
    {
        public override void VypisInformace() => Console.WriteLine($"Auto pro {pocetMist} osob.");
        public override void Pohyb() => Console.WriteLine("Auto jede po silnici.");
    }

    private sealed class Motocykl : Vozidlo
    {
        public override void VypisInformace() => Console.WriteLine("Motocykl má dvě kola.");
        public override void Pohyb() => Console.WriteLine("Motocykl projíždí zatáčkou.");
    }

    private sealed class NakladniAuto(int nosnostTun) : Vozidlo
    {
        public override void VypisInformace() => Console.WriteLine($"Nákladní auto má nosnost {nosnostTun} t.");
        public override void Pohyb() => Console.WriteLine("Nákladní auto převáží náklad.");
    }
}
