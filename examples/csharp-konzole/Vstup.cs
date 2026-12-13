namespace CSharpCviceni;

internal static class Vstup
{
    public static string? Radek(string vyzva)
    {
        Console.WriteLine(vyzva);
        return Console.ReadLine();
    }

    public static bool CeleCislo(string vyzva, out int hodnota) =>
        int.TryParse(Radek(vyzva), out hodnota);

    public static bool DesetinneCislo(string vyzva, out decimal hodnota) =>
        decimal.TryParse(Radek(vyzva), out hodnota);
}
