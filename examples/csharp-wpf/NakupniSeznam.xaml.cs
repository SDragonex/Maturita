using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace CSharpCviceniWpf;

public partial class NakupniSeznam : UserControl, INotifyPropertyChanged
{
    public ObservableCollection<Polozka> Polozky { get; } = new();
    public decimal Celkem => Polozky.Sum(polozka => polozka.Mezisoucet);
    public event PropertyChangedEventHandler? PropertyChanged;

    public NakupniSeznam()
    {
        InitializeComponent();
        Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        DataContext = this;
        Polozky.CollectionChanged += (_, _) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Celkem)));
    }

    private void Pridat(object sender, RoutedEventArgs e)
    {
        string nazev = Nazev.Text.Trim();
        if (nazev.Length == 0 || !int.TryParse(Pocet.Text, out int pocet) || pocet < 1 ||
            !decimal.TryParse(Cena.Text, out decimal cena) || cena < 0)
        {
            Stav.Text = "Zadej název, kladný celý počet kusů a nezápornou cenu.";
            return;
        }

        try
        {
            _ = Celkem + cena * pocet;
        }
        catch (OverflowException)
        {
            Stav.Text = "Celková cena je příliš vysoká.";
            return;
        }

        Polozky.Add(new Polozka(nazev, pocet, cena));
        Nazev.Clear();
        Pocet.Clear();
        Cena.Clear();
        Stav.Text = "Položka přidána.";
    }

    private void Odebrat(object sender, RoutedEventArgs e)
    {
        if (Seznam.SelectedItem is not Polozka vybrana)
        {
            Stav.Text = "Vyber položku ze seznamu.";
            return;
        }

        Polozky.Remove(vybrana);
        Stav.Text = "Položka odebrána.";
    }

    public sealed class Polozka(string nazev, int pocet, decimal cena)
    {
        public string Nazev { get; } = nazev;
        public int Pocet { get; } = pocet;
        public decimal Cena { get; } = cena;
        public decimal Mezisoucet => Cena * Pocet;
    }
}
