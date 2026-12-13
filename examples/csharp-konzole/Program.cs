using System.Text;
using CSharpCviceni;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var ulohy = new Dictionary<string, Action>
{
    ["1.1"] = OsobniUdaje.Spust,
    ["1.2"] = JednoduchaKalkulacka.Spust,
    ["1.3"] = PrevodJednotek.Spust,
    ["1.4"] = CenaNakupu.Spust,
    ["2.1"] = SudostAZnamenko.Spust,
    ["2.2"] = ZnamkaStudenta.Spust,
    ["2.3"] = NejvetsiZeTri.Spust,
    ["2.4"] = Nasobilka.Spust,
    ["2.5"] = SoucetCisel.Spust,
    ["2.6"] = HadaniCisla.Spust,
    ["2.7"] = VypisCisel.Spust,
    ["3.1"] = Znamky.Spust,
    ["3.2"] = Teploty.Spust,
    ["3.3"] = VyhledavaniVPoli.Spust,
    ["3.4"] = ObraceniPole.Spust,
    ["3.5"] = PraceSTextem.Spust,
    ["3.6"] = Palindrom.Spust,
    ["3.7"] = Matice.Spust,
    ["4.1"] = TridaStudent.Spust,
    ["4.2"] = TridaKniha.Spust,
    ["4.3"] = BankovniUcet.Spust,
    ["4.4"] = StatickyClen.Spust,
    ["5.1"] = Zamestnanci.Spust,
    ["5.2"] = Zvirata.Spust,
    ["5.3"] = DopravniProstredky.Spust,
    ["6.1"] = BezpecneDeleni.Spust,
    ["6.2"] = BezpecnyPrevod.Spust,
    ["6.3"] = TextovySoubor.Spust,
    ["6.4"] = EvidenceZnamek.Spust,
    ["13.1"] = SeznamStudentu.Spust,
    ["13.2"] = SeznamProduktu.Spust,
    ["13.3"] = SlovnikZnamek.Spust,
    ["13.4"] = EvidenceSkladu.Spust,
};

if (args.Length != 1 || !ulohy.TryGetValue(args[0], out var spustitUlohu))
{
    Console.WriteLine("Použití: dotnet run -- 1.1");
    Console.WriteLine($"Dostupné úlohy: {string.Join(", ", ulohy.Keys)}");
    return args.Length == 0 ? 0 : 1;
}

spustitUlohu();
return 0;
