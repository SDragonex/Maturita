namespace CSharpCviceni;

internal static class SeznamStudentu
{
    public static void Spust()
    {
        var studenti = new List<Student>();
        while (true)
        {
            string? volba = Vstup.Radek("1 Přidat, 2 Odebrat, 3 Vyhledat, 4 Vypsat, 5 Počet, 0 Konec");
            switch (volba)
            {
                case null:
                case "0":
                    return;
                case "1":
                    string? jmeno = Vstup.Radek("Jméno?")?.Trim();
                    if (string.IsNullOrEmpty(jmeno))
                        Console.WriteLine("Zadej jméno.");
                    else
                    {
                        studenti.Add(new Student(jmeno));
                        Console.WriteLine("Student přidán.");
                    }
                    break;
                case "2":
                case "3":
                    string? hledaneJmeno = Vstup.Radek("Jméno studenta?")?.Trim();
                    Student? nalezeny = studenti.Find(student => string.Equals(
                        student.Jmeno, hledaneJmeno, StringComparison.OrdinalIgnoreCase));
                    if (nalezeny is null)
                        Console.WriteLine("Student nebyl nalezen.");
                    else if (volba == "2")
                    {
                        studenti.Remove(nalezeny);
                        Console.WriteLine("Student odebrán.");
                    }
                    else
                        Console.WriteLine($"Nalezen: {nalezeny.Jmeno}");
                    break;
                case "4":
                    if (studenti.Count == 0)
                        Console.WriteLine("Seznam je prázdný.");
                    foreach (Student student in studenti)
                        Console.WriteLine(student.Jmeno);
                    break;
                case "5":
                    Console.WriteLine($"Počet studentů: {studenti.Count}");
                    break;
                default:
                    Console.WriteLine("Neplatná volba.");
                    break;
            }
        }
    }

    private sealed record Student(string Jmeno);
}
