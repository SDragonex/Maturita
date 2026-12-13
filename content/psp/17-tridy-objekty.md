+++
title = "4. Objektově orientované programování"
description = "Třídy, objekty, konstruktory, vlastnosti a zapouzdření. Praktické úlohy Student, Kniha, účet a Auto."
date = 2026-09-09
updated = 2026-12-12
weight = 17
[extra]
author = "Dany Chaker"
cislo = 17
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Třída popisuje data a chování, objekt je její konkrétní instance. Pole třídy uchovává hodnotu, vlastnost určuje, jak se k hodnotě přistupuje, a metoda provádí operaci. Konstruktor má název třídy a nastavuje počáteční stav při použití `new`.
- `public` zpřístupní člen volajícímu, `private` ho nechá uvnitř typu, `protected` jej zpřístupní také odvozeným třídám. Zapouzdření udržuje pravidla stavu uvnitř objektu. Účet například kontroluje operace, které smějí změnit zůstatek.
- Instanční člen patří objektu. Člen `static` patří třídě a lze ho používat bez instance. Počítadlo vytvořených aut tedy sdílejí všechny objekty `Auto`.

## Praktický příklad

U účtu z úlohy 4.3 se zůstatek mění při vkladu nebo výběru. Výběr, který se nepodaří, vrátí `false` a zůstatek ponechá.

```csharp
var ucet = new BankovniUcet("Jan", "123456/0100");
ucet.VlozitCastku(500m);
Console.WriteLine(ucet.VybratCastku(600m)); // False
ucet.VybratCastku(150m);
ucet.VypisZustatek(); // 350 Kč

public class BankovniUcet
{
    public string Majitel { get; }
    public string CisloUctu { get; }
    public decimal Zustatek { get; private set; }

    public BankovniUcet(string majitel, string cisloUctu)
    {
        Majitel = majitel;
        CisloUctu = cisloUctu;
    }

    public void VlozitCastku(decimal castka)
    {
        if (castka <= 0)
            throw new ArgumentOutOfRangeException(nameof(castka));

        Zustatek += castka;
    }

    public bool VybratCastku(decimal castka)
    {
        if (castka <= 0 || castka > Zustatek)
            return false;

        Zustatek -= castka;
        return true;
    }

    public void VypisZustatek() => Console.WriteLine($"{Zustatek} Kč");
}
```

## Časté chyby

Veřejný setter u zůstatku umožní obejít ověření. Bez `static` má každý objekt vlastní hodnotu počítadla. Statická metoda potřebuje pro přístup k instančnímu členu konkrétní objekt.

## Otázky k procvičení

[Stažení a spuštění konzolového projektu](@/posts/resene-priklady-csharp.md#konzolove-ulohy)

### 4.1 Třída Student

Vytvoř třídu `Student` se jménem, příjmením, věkem a třídou. Přidej konstruktor a metodu `VypisInformace()`. Ve vstupním bodě programu vytvoř alespoň tři studenty a vypiš údaje každého.

{{<worked_example
  number="4.1"
  path="examples/csharp-konzole/Objekty/TridaStudent.cs"
  postup="Konstruktor při vytvoření uloží údaje do vlastností. Smyčka volá `VypisInformace` na každém objektu zvlášť."
  kontrola="Na výstupu jsou tři různí studenti a u každého jeho věk a třída."
  console={true}
/>}}

### 4.2 Třída Kniha

Doplň vlastnosti `Nazev`, `Autor`, `RokVydani` a `Cena`. Vytvoř několik knih a přes `VypisInformace()` vypiš jejich údaje.

{{<worked_example
  number="4.2"
  path="examples/csharp-konzole/Objekty/TridaKniha.cs"
  postup="Názvy, autory, roky a cvičné ceny ulož do instančních vlastností. Metoda sestaví výpis z hodnot daného objektu."
  kontrola="Výpis obsahuje dva řádky pro Kytici a Máj. Obě ceny mají dvě desetinná místa."
  console={true}
/>}}

### 4.3 Bankovní účet

Napiš `BankovniUcet` s majitelem, číslem účtu a zůstatkem. Vložení, výběr a výpis zpřístupni metodami `VlozitCastku()`, `VybratCastku()` a `VypisZustatek()`. Ověř, že vnější kód může zůstatek přečíst a že jej smí změnit pouze operace účtu.

{{<worked_example
  number="4.3"
  path="examples/csharp-konzole/Objekty/BankovniUcet.cs"
  postup="Zůstatek má soukromý setter. Záporný nebo nulový vklad i výběr vyšší než zůstatek operace odmítne."
  kontrola="Po vkladu 500 Kč se výběr 600 Kč zamítne. Po následném výběru 150 Kč je zůstatek 350 Kč."
  console={true}
/>}}

### 4.4 Statický člen

Vytvoř `Auto` se značkou, modelem a rokem výroby. Statickým členem počítej vytvořené objekty. Po třech voláních `new Auto(…)` má počítadlo ukázat 3.

{{<worked_example
  number="4.4"
  path="examples/csharp-konzole/Objekty/StatickyClen.cs"
  postup="Statická vlastnost `Pocet` patří třídě `Auto`. Každé volání konstruktoru ji zvýší o jedna."
  kontrola="Ukázka po vytvoření tří aut vypíše tři různé objekty a hodnotu `Auto.Pocet` rovnou 3."
  console={true}
/>}}

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).
