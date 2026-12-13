using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace CSharpCviceniWpf;

public partial class EvidenceStudentu : UserControl
{
    public ObservableCollection<Student> Studenti { get; } = new();

    public EvidenceStudentu()
    {
        InitializeComponent();
        DataContext = this;
    }

    private void Pridat(object sender, RoutedEventArgs e)
    {
        string jmeno = Jmeno.Text.Trim();
        string prijmeni = Prijmeni.Text.Trim();
        if (jmeno.Length == 0 || prijmeni.Length == 0 || !int.TryParse(Vek.Text, out int vek) || vek < 0)
        {
            Stav.Text = "Vyplň jméno, příjmení a platný věk.";
            return;
        }

        Studenti.Add(new Student(jmeno, prijmeni, vek));
        Jmeno.Clear();
        Prijmeni.Clear();
        Vek.Clear();
        Stav.Text = "Student přidán.";
    }

    private void Odebrat(object sender, RoutedEventArgs e)
    {
        if (Seznam.SelectedItem is not Student vybrany)
        {
            Stav.Text = "Vyber studenta ze seznamu.";
            return;
        }

        Studenti.Remove(vybrany);
        Stav.Text = "Student odebrán.";
    }

    public sealed class Student(string jmeno, string prijmeni, int vek)
    {
        public string Jmeno { get; } = jmeno;
        public string Prijmeni { get; } = prijmeni;
        public int Vek { get; } = vek;
        public string Popis => $"{Jmeno} {Prijmeni}, věk {Vek}";
    }
}
