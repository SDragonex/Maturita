using System.Windows;
using System.Windows.Controls;

namespace CSharpCviceniWpf;

public partial class Prihlaseni : UserControl
{
    public Prihlaseni() => InitializeComponent();

    private void Prihlasit(object sender, RoutedEventArgs e)
    {
        bool platneUdaje = Jmeno.Text.Trim() == "student" && Heslo.Password == "demo";
        Vysledek.Text = platneUdaje ? "Přihlášeno." : "Neplatné přihlašovací údaje.";
        Heslo.Clear();
    }
}
