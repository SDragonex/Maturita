+++
title = "8. WPF – události a datová vazba"
description = "Obsluha událostí, DataContext, OneWay a TwoWay, notifikace vlastností a kolekcí. Čtyři úlohy ve WPF."
date = 2026-09-09
updated = 2026-12-12
weight = 21
slug = "22-datova-vazba"
[extra]
author = "Dany Chaker"
cislo = 21
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Událost `Click` vyvolá ovládací prvek. Obsluha může změnit stav aplikace, například počet nebo položky seznamu. Datová vazba přenáší hodnotu mezi zdrojem, například vlastností modelu, a cílem, například `TextBlock.Text`.
- `DataContext` obvykle určí zdroj a `Path` jeho vlastnost. `OneWay` přenáší změny zdroje do UI. `TwoWay` přenáší změny oběma směry. `UpdateSourceTrigger` určuje, kdy změna z UI dorazí do zdroje. U `TextBox.Text` je výchozí aktualizace při ztrátě fokusu, `PropertyChanged` ji provede při změně textu.
- `INotifyPropertyChanged` oznamuje změnu hodnoty vlastnosti. Oznámíš-li změnu `Cena`, zvaž oznámení odvozené vlastnosti `VyslednaCena`. `ObservableCollection<T>` oznamuje přidání, odebrání nebo přesun položky. Změnu vlastnosti uvnitř položky oznamuje sama položka.

## Praktický příklad

Počítadlo z úlohy 8.1. V prázdném projektu WPF použij ve vnitřku okna následující rozložení.

```xml
<StackPanel Margin="16">
    <TextBlock Text="{Binding Hodnota, Mode=OneWay}" />
    <Button Content="+" Click="Pricist" />
    <Button Content="-" Click="Odecist" />
    <Button Content="Reset" Click="Resetovat" />
</StackPanel>
```

Přidej `using System.ComponentModel;` a do vygenerované třídy `MainWindow` doplň rozhraní `INotifyPropertyChanged`. Za `InitializeComponent();` nastav `DataContext = this;`. Přidej tyto členy.

```csharp
private int _hodnota;
public event PropertyChangedEventHandler? PropertyChanged;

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
```

Po otevření okna má být vidět 0. Po stisknutí `+`, `+`, `-` a `Reset` čekej postupně 1, 2, 1 a 0.

## Časté chyby

Vazba s chybným názvem vlastnosti nebo bez odpovídajícího `DataContext` může zůstat prázdná i po úspěšném překladu. Chybu hledej ve výstupu ladění. Změnu hodnoty proveď přes setter, který vyvolá událost.

## Otázky k procvičení

[Stažení a spuštění projektu WPF](@/posts/resene-priklady-csharp.md#wpf)

### 8.1 Počítadlo

Vytvoř `TextBlock` s počtem a tlačítka `+`, `-` a `Reset`. Hodnotu zobraz vazbou a ověř, že se po kliknutí aktualizuje bez přímého nastavování textu v obsluze.

{{<worked_example
  number="8.1"
  path="examples/csharp-wpf/Pocitadlo.xaml.cs"
  postup="Obsluhy tlačítek mění `Hodnota`. Vlastnost vyvolá `PropertyChanged`, takže vazba sama aktualizuje `TextBlock`."
  kontrola="Po otevření je hodnota 0. Tlačítka `+`, `+`, `−`, `Reset` zobrazí postupně 1, 2, 1 a 0."
  xaml="examples/csharp-wpf/Pocitadlo.xaml"
/>}}

### 8.2 Evidence studentů

Model `Student` má jméno, příjmení a věk. Navaž `ListBox.ItemsSource` na `ObservableCollection<Student>`. Z `TextBox` načti jméno a příjmení, vytvoř validní záznam a přidej ho tlačítkem. Druhé tlačítko odebere vybraného studenta. Ověř přidání i odebrání bez ručního přepisu seznamu.

{{<worked_example
  number="8.2"
  path="examples/csharp-wpf/EvidenceStudentu.xaml.cs"
  postup="`ListBox.ItemsSource` je navázaný na `ObservableCollection<Student>`. Tlačítka upravují kolekci a vzhled každého řádku určuje vlastnost `Popis`."
  kontrola="Přidej Emu Dobrou s věkem 19. Ověř řádek v seznamu, potom jej označ a odeber."
  xaml="examples/csharp-wpf/EvidenceStudentu.xaml"
/>}}

### 8.3 Úprava objektu

Vytvoř `Produkt` s názvem, cenou a množstvím. Implementuj `INotifyPropertyChanged`. Zobraz jednotlivé hodnoty i součin ceny a množství. Při změně ceny 30 Kč na 40 Kč a množství 2 čekej změnu celku z 60 Kč na 80 Kč.

{{<worked_example
  number="8.3"
  path="examples/csharp-wpf/UpravaProduktu.xaml.cs"
  postup="`TextBox` zapisuje cenu a množství přes `TwoWay`. Model při každé změně oznamuje i změnu odvozené vlastnosti `VyslednaCena`. Neplatný vstup zachová poslední platnou hodnotu."
  kontrola="Při množství 2 změň cenu z 30 na 40 Kč. Celkem stoupne ze 60 na 80 Kč. Záporná cena se odmítne."
  xaml="examples/csharp-wpf/UpravaProduktu.xaml"
/>}}

### 8.4 Nákupní seznam

Ulož položky s názvem, počtem a cenou za kus do `ObservableCollection`. Aplikace umí přidat a odebrat položku a zobrazí součet. Přidej 2 kusy za 20 Kč a 3 kusy za 10 Kč. Součet je 70 Kč, po odebrání druhé položky 40 Kč.

{{<worked_example
  number="8.4"
  path="examples/csharp-wpf/NakupniSeznam.xaml.cs"
  postup="Datová vazba přebírá položky z `ObservableCollection`. Při změně počtu položek událost `CollectionChanged` vyvolá také aktualizaci vlastnosti `Celkem`."
  kontrola="Přidej dva kusy za 20 Kč a tři kusy za 10 Kč. Součet je 70 Kč. Po odebrání druhé položky je 40 Kč."
  xaml="examples/csharp-wpf/NakupniSeznam.xaml"
/>}}

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).

[Microsoft Learn – datová vazba ve WPF](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/)
