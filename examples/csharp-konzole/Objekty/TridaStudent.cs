namespace CSharpCviceni;

internal static class TridaStudent
{
    public static void Spust()
    {
        Student[] studenti =
        {
            new Student("Jan", "Novák", 18, "IT4A"),
            new Student("Ema", "Dobrá", 19, "IT4B"),
            new Student("Iva", "Malá", 18, "IT4A"),
        };

        foreach (Student student in studenti)
            student.VypisInformace();
    }

    private sealed class Student
    {
        public string Jmeno { get; }
        public string Prijmeni { get; }
        public int Vek { get; }
        public string Trida { get; }

        public Student(string jmeno, string prijmeni, int vek, string trida)
        {
            Jmeno = jmeno;
            Prijmeni = prijmeni;
            Vek = vek;
            Trida = trida;
        }

        public void VypisInformace() =>
            Console.WriteLine($"{Jmeno} {Prijmeni}, věk {Vek}, třída {Trida}");
    }
}
