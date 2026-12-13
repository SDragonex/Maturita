using System.Text.RegularExpressions;

namespace CSharpCviceni;

internal static class PraceSTextem
{
    public static void Spust()
    {
        string veta = Vstup.Radek("Zadej větu.") ?? "";
        var slova = Regex.Matches(veta, @"[\p{L}\p{M}\p{N}]+#*");
        int mezery = veta.Count(znak => znak == ' ');
        bool obsahujeCSharp = slova.Any(slovo =>
            string.Equals(slovo.Value, "C#", StringComparison.OrdinalIgnoreCase));

        Console.WriteLine($"Znaků: {veta.Length}, slov: {slova.Count}, mezer: {mezery}");
        if (veta.Length > 0)
            Console.WriteLine($"První znak: „{veta[0]}“, poslední znak: „{veta[^1]}“");
        else
            Console.WriteLine("Text nemá první ani poslední znak.");

        Console.WriteLine($"Obsahuje slovo C#: {(obsahujeCSharp ? "ano" : "ne")}");
    }
}
