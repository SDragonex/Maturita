using System.ComponentModel;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Markup;

namespace CSharpCviceniWpf;

public partial class UpravaProduktu : UserControl
{
    public UpravaProduktu()
    {
        InitializeComponent();
        Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        DataContext = new Produkt("Sešit", 30m, 2);
    }

    public sealed class Produkt(string nazev, decimal cena, int mnozstvi) : INotifyPropertyChanged
    {
        private decimal _cena = cena;
        private int _mnozstvi = mnozstvi;

        public string Nazev { get; } = nazev;
        public decimal VyslednaCena => Cena * Mnozstvi;
        public event PropertyChangedEventHandler? PropertyChanged;

        public decimal Cena
        {
            get => _cena;
            set
            {
                if (value == _cena)
                    return;
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value));

                _ = value * Mnozstvi;
                _cena = value;
                OznamZmenu(nameof(Cena));
            }
        }

        public int Mnozstvi
        {
            get => _mnozstvi;
            set
            {
                if (value == _mnozstvi)
                    return;
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value));

                _ = Cena * value;
                _mnozstvi = value;
                OznamZmenu(nameof(Mnozstvi));
            }
        }

        private void OznamZmenu(string vlastnost)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(vlastnost));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VyslednaCena)));
        }
    }
}
