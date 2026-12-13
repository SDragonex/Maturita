using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace CSharpCviceniWpf;

public partial class Pocitadlo : UserControl, INotifyPropertyChanged
{
    private int _hodnota;
    public event PropertyChangedEventHandler? PropertyChanged;

    public Pocitadlo()
    {
        InitializeComponent();
        DataContext = this;
    }

    public int Hodnota
    {
        get => _hodnota;
        private set
        {
            if (_hodnota == value)
                return;

            _hodnota = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Hodnota)));
        }
    }

    private void Pricist(object sender, RoutedEventArgs e) => Hodnota++;
    private void Odecist(object sender, RoutedEventArgs e) => Hodnota--;
    private void Resetovat(object sender, RoutedEventArgs e) => Hodnota = 0;
}
