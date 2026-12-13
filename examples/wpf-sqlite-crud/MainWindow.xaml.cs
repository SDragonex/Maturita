using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.Sqlite;

namespace WpfSqliteCrud;

public partial class MainWindow : Window
{
    private readonly string _cesta;
    private readonly UlozisteStudentu _uloziste;

    public MainWindow() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Maturita", "WpfSqliteCrud", "skola.db"))
    {
    }

    public MainWindow(string cesta)
    {
        InitializeComponent();
        _cesta = Path.GetFullPath(cesta);
        _uloziste = new UlozisteStudentu(_cesta);
    }

    private void NacistZnovu(object sender, RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_cesta)!);
            _uloziste.PripravTabulku();
            ObnovSeznam((Seznam.SelectedItem as Student)?.Id);
            Formular.IsEnabled = true;
            Stav.Text = "Databáze načtena.";
        }
        catch (Exception chyba) when (chyba is SqliteException or IOException or UnauthorizedAccessException)
        {
            Stav.Text = $"Databázi se nepodařilo načíst. {chyba.Message}";
        }
    }

    private void ObnovSeznam(long? vybraneId)
    {
        var studenti = _uloziste.NactiVsechny();
        Seznam.ItemsSource = studenti;
        Seznam.SelectedItem = studenti.FirstOrDefault(student => student.Id == vybraneId);
        VyplnFormular();
    }

    private void PriVyberu(object sender, SelectionChangedEventArgs e) => VyplnFormular();

    private void VyplnFormular()
    {
        var student = Seznam.SelectedItem as Student;
        Jmeno.Text = student?.Jmeno ?? "";
        Prijmeni.Text = student?.Prijmeni ?? "";
        Vek.Text = student?.Vek.ToString() ?? "";
        Trida.Text = student?.Trida ?? "";
        UlozitTlacitko.IsEnabled = student is not null;
        SmazatTlacitko.IsEnabled = student is not null;
    }

    private void Vycistit(object sender, RoutedEventArgs e)
    {
        Seznam.SelectedItem = null;
        VyplnFormular();
        Jmeno.Focus();
    }

    private Student? PrectiFormular(long id)
    {
        string jmeno = Jmeno.Text.Trim();
        string prijmeni = Prijmeni.Text.Trim();
        string trida = Trida.Text.Trim();

        if (jmeno.Length == 0 || prijmeni.Length == 0 || trida.Length == 0)
        {
            Stav.Text = "Vyplň jméno, příjmení a třídu.";
            return null;
        }

        if (!int.TryParse(Vek.Text, out int vek) || vek < 0)
        {
            Stav.Text = "Zadej věk jako nezáporné celé číslo.";
            Vek.Focus();
            return null;
        }

        return new Student(id, jmeno, prijmeni, vek, trida);
    }

    private void Pridat(object sender, RoutedEventArgs e)
    {
        if (PrectiFormular(0) is Student novy)
            ZapisAZobraz(() => (_uloziste.Vloz(novy), "Student přidán."));
    }

    private void Ulozit(object sender, RoutedEventArgs e)
    {
        if (Seznam.SelectedItem is Student vybrany && PrectiFormular(vybrany.Id) is Student upraveny)
        {
            ZapisAZobraz(() => _uloziste.Uprav(upraveny)
                ? (upraveny.Id, "Změny uloženy.")
                : (null, "Záznam už v databázi není."));
        }
    }

    private void Smazat(object sender, RoutedEventArgs e)
    {
        if (Seznam.SelectedItem is not Student vybrany)
            return;

        var potvrzeni = MessageBox.Show(this, $"Smazat záznam {vybrany.Id} ({vybrany.Jmeno} {vybrany.Prijmeni})?",
            "Smazání studenta", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
        if (potvrzeni == MessageBoxResult.Yes)
        {
            ZapisAZobraz(() => (null, _uloziste.Smaz(vybrany.Id)
                ? "Student smazán."
                : "Záznam už v databázi není."));
        }
    }

    private void ZapisAZobraz(Func<(long? Id, string Zprava)> zapis)
    {
        (long? Id, string Zprava) vysledek;
        try
        {
            vysledek = zapis();
        }
        catch (SqliteException chyba)
        {
            Stav.Text = $"Zápis se nepodařil. {chyba.Message}";
            return;
        }

        try
        {
            ObnovSeznam(vysledek.Id);
            Stav.Text = vysledek.Zprava;
        }
        catch (SqliteException chyba)
        {
            Stav.Text = $"{vysledek.Zprava} Seznam se nepodařilo znovu načíst. {chyba.Message}";
        }
    }
}
