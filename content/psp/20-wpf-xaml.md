+++
title = "7. WPF – tvorba uživatelského rozhraní"
description = "XAML, rozložení formulářů, základní prvky, menu a dialogy. Doplněno třemi cvičnými formuláři."
date = 2026-09-09
updated = 2026-12-12
weight = 20
slug = "19-wpf-xaml"
aliases = ["psp/24-vyberove-prvky", "psp/25-dialog-menu"]
[extra]
author = "Dany Chaker"
cislo = 20
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- WPF vytváří aplikace pro Windows. `App.xaml` určuje například startovní okno. XAML popisuje strom prvků a jejich vlastnosti, `.xaml.cs` obsahuje logiku okna. `x:Class` odpovídá jmennému prostoru a třídě v C#, `InitializeComponent()` vytvoří prvky podle XAML.
- `Grid` rozkládá prvky do řádků a sloupců. `StackPanel` je skládá za sebe. `TextBox` přijímá text, `TextBlock` ho zobrazuje, `Label` může popsat vstup a `Button` vyvolá `Click`. Pro heslo slouží `PasswordBox`.
- `ComboBox` nabízí výběr z rozbalovacího seznamu, `ListBox` z viditelného seznamu. `SelectedItem` může být `null`. `RadioButton` se shodným `GroupName` vybírá jednu možnost ze skupiny, `CheckBox` přepíná samostatnou volbu.
- `Menu` obsahuje příkazy jako `MenuItem`. `MessageBox.Show` zobrazí krátkou zprávu nebo potvrzení a vrátí výsledek. Vlastní modální okno otevřeš přes `ShowDialog()`, jeho výsledek si přečteš z návratové hodnoty. U formuláře napojeného na data se hodí [datová vazba](@/psp/21-datova-vazba.md).

## Praktický příklad

Formulář z úlohy 7.1. Začni prázdným projektem WPF ve Windows. Do `MainWindow.xaml` vlož tento `StackPanel` místo prázdného `Grid`, vnější element `Window` ponech.

```xml
<StackPanel Margin="16">
    <Label Content="_Uživatelské jméno" Target="{Binding ElementName=Jmeno}" />
    <TextBox x:Name="Jmeno" />
    <Label Content="_Heslo" Target="{Binding ElementName=Heslo}" />
    <PasswordBox x:Name="Heslo" />
    <Button Content="Přihlásit" Click="Prihlasit" Margin="0,8" />
    <TextBlock x:Name="Vysledek" />
</StackPanel>
```

Do třídy `MainWindow` v `MainWindow.xaml.cs` přidej obsluhu stisku. Pro cvičení použij zkušební dvojici `student` a `demo`.

```csharp
private void Prihlasit(object sender, RoutedEventArgs e)
{
    bool spravneUdaje = Jmeno.Text == "student" && Heslo.Password == "demo";
    Vysledek.Text = spravneUdaje ? "Přihlášeno." : "Neplatné údaje.";
    Heslo.Clear();
}
```

## Časté chyby

Řádek `Grid.Row` se počítá od nuly a příslušný řádek musí být v `RowDefinitions`. Při čtení `SelectedItem` počítej s prázdným výběrem. Ve zkušebním formuláři používej smyšlené údaje a heslo nevypisuj.

## Otázky k procvičení

[Stažení a spuštění projektu WPF](@/posts/resene-priklady-csharp.md#wpf)

### 7.1 Přihlašovací formulář

Přidej `TextBox` pro uživatelské jméno, `PasswordBox`, tlačítko Přihlásit a `TextBlock` pro výsledek. Po kliknutí ověř zkušební přihlašovací údaje. Vyzkoušej správné údaje i chybné heslo.

{{<worked_example
  number="7.1"
  path="examples/csharp-wpf/Prihlaseni.xaml.cs"
  postup="Událost `Click` porovná jméno z `TextBox` a heslo z `PasswordBox` se zkušební dvojicí. Po kontrole heslo z pole vymaže."
  kontrola="Na kartě 7.1 použij `student` a `demo`, potom zkus jiné heslo. Výsledky jsou přihlášení a chybové hlášení."
  xaml="examples/csharp-wpf/Prihlaseni.xaml"
/>}}

### 7.2 Kalkulačka

V `Grid` rozlož dva `TextBox`, `ComboBox` s operacemi, `Button` a `TextBlock` s výsledkem. Ověř desetinný vstup, nevybranou operaci a dělení nulou.

{{<worked_example
  number="7.2"
  path="examples/csharp-wpf/Kalkulacka.xaml.cs"
  postup="`Grid` určuje řádky a sloupce. Po kliknutí se načtou čísla a vybraná položka `ComboBox`. Výsledek se vypíše v `TextBlock`."
  kontrola="Zadej 5 a 2, vyber dělení a ověř 2,5. Zkus také dělitel 0 a kliknutí bez výběru operace."
  xaml="examples/csharp-wpf/Kalkulacka.xaml"
/>}}

### 7.3 Registrace studenta

Vytvoř formulář pro jméno, příjmení a věk. Pohlaví vyber přes `RadioButton`, obor přes `ComboBox` a souhlas přes `CheckBox`. Tlačítko Registrovat vypíše zadané údaje. Vyzkoušej i chybějící obor nebo souhlas.

{{<worked_example
  number="7.3"
  path="examples/csharp-wpf/Registrace.xaml.cs"
  postup="`RadioButton` ve stejné skupině dovolí vybrat jednu hodnotu. Obsluha ověří údaje, volby i souhlas a pak zobrazí výpis formuláře."
  kontrola="Zadej Emu Dobrou, věk 19 a vyber pohlaví a obor. Bez souhlasu registrace zobrazí výzvu, se souhlasem vypíše údaje."
  xaml="examples/csharp-wpf/Registrace.xaml"
/>}}

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).
