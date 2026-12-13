using System.Windows;
using System.Windows.Controls;

namespace CSharpCviceniWpf;

public partial class Registrace : UserControl
{
    public Registrace() => InitializeComponent();

    private void Registrovat(object sender, RoutedEventArgs e)
    {
        string jmeno = Jmeno.Text.Trim();
        string prijmeni = Prijmeni.Text.Trim();
        if (jmeno.Length == 0 || prijmeni.Length == 0 || !int.TryParse(Vek.Text, out int vek) || vek < 0)
        {
            Vysledek.Text = "Vyplň jméno, příjmení a platný věk.";
            return;
        }

        var vybranePohlavi = Pohlavi.Children.OfType<RadioButton>().FirstOrDefault(volba => volba.IsChecked == true);
        if (vybranePohlavi is null || Obor.SelectedItem is not ComboBoxItem vybranyObor)
        {
            Vysledek.Text = "Vyber pohlaví a obor.";
            return;
        }

        if (Souhlas.IsChecked != true)
        {
            Vysledek.Text = "Potvrď souhlas s podmínkami.";
            return;
        }

        Vysledek.Text = $"{jmeno} {prijmeni}, věk {vek}, pohlaví {vybranePohlavi.Content}, obor {vybranyObor.Content}. Souhlas potvrzen.";
    }
}
