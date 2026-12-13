using System.Windows;
using System.Windows.Controls;

namespace CSharpCviceniWpf;

public partial class Kalkulacka : UserControl
{
    public Kalkulacka() => InitializeComponent();

    private void Spocitat(object sender, RoutedEventArgs e)
    {
        if (!decimal.TryParse(PrvniCislo.Text, out decimal prvni) ||
            !decimal.TryParse(DruheCislo.Text, out decimal druhe))
        {
            Vysledek.Text = "Zadej dvě platná čísla.";
            return;
        }

        if (Operace.SelectedItem is not ComboBoxItem polozka || polozka.Content is not string operace)
        {
            Vysledek.Text = "Vyber operaci.";
            return;
        }

        if (operace == "/" && druhe == 0)
        {
            Vysledek.Text = "Nulou nelze dělit.";
            return;
        }

        try
        {
            decimal vysledek = operace switch
            {
                "+" => prvni + druhe,
                "-" => prvni - druhe,
                "*" => prvni * druhe,
                "/" => prvni / druhe,
                _ => throw new InvalidOperationException("Neznámá operace."),
            };
            Vysledek.Text = $"Výsledek: {vysledek}";
        }
        catch (OverflowException)
        {
            Vysledek.Text = "Výsledek je mimo rozsah typu decimal.";
        }
    }
}
