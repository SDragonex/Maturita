+++
title = "5. Dědičnost a polymorfismus"
description = "Základní a odvozené třídy, virtual, override, abstrakce a rozhraní. Úlohy se zaměstnanci, zvířaty a vozidly."
date = 2026-09-09
updated = 2026-12-12
weight = 18
[extra]
author = "Dany Chaker"
cislo = 18
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Odvozená třída přebírá členy předka a doplňuje nebo upravuje jeho chování. Pomocí `base(…)` zavolá konstruktor předka. K soukromým členům se z potomka přímo nepřistupuje, pro vybrané členy předek může použít `protected`.
- Metodu `virtual` lze přepsat pomocí `override`. Při volání přes proměnnou typu předka se použije implementace odpovídající skutečnému objektu. Tím může jediný cyklus volat stejnou metodu u různých potomků.
- Abstraktní třídu nelze přímo vytvořit. Může předat společný stav, hotové metody i abstraktní členy, které doplní konkrétní potomek. Rozhraní stanoví dostupné operace. Třída dědí z jedné přímé základní třídy a může implementovat více rozhraní.

## Praktický příklad

Volání metody `VypisInformace()` přes proměnnou typu `Zamestnanec` ukáže, co dělají `virtual` a `override`.

```csharp
Zamestnanec[] tym = { new Zamestnanec("Iva"), new Programator("Jan") };
foreach (Zamestnanec clen in tym)
    clen.VypisInformace();

public class Zamestnanec
{
    public string Jmeno { get; }
    public Zamestnanec(string jmeno) => Jmeno = jmeno;

    public virtual void VypisInformace() =>
        Console.WriteLine($"Zaměstnanec {Jmeno}");
}

public class Programator : Zamestnanec
{
    public Programator(string jmeno) : base(jmeno) { }

    public override void VypisInformace() =>
        Console.WriteLine($"Programátor {Jmeno}");
}
```

Výpis je „Zaměstnanec Iva“ a „Programátor Jan“. Pole má typ `Zamestnanec[]`, druhá instance má vlastní přepsanou metodu.

## Časté chyby

Skrytí členu pomocí `new` ponechá volání přes proměnnou typu předka u implementace předka. Pro polymorfní volání použij `override`. Přetížení znamená shodný název s odlišnými parametry.

## Otázky k procvičení

[Stažení a spuštění konzolového projektu](@/posts/resene-priklady-csharp.md#konzolove-ulohy)

### 5.1 Zaměstnanci

Vytvoř `Zamestnanec` se jménem, platem a metodou `VypisInformace()`. Odvoď `Programator`, `Ucitel` a `Manazer`. Každý ať má vlastní výpis přes `virtual` a `override`. Ověř volání přes společnou kolekci.

{{<worked_example
  number="5.1"
  path="examples/csharp-konzole/Dedicnost/Zamestnanci.cs"
  postup="Základní třída nese jméno a plat a deklaruje virtuální metodu. Odvozené třídy ji přepíšou a doplní údaje o roli."
  kontrola="Cyklus nad polem `Zamestnanec[]` vypíše odlišné informace pro programátora, učitele a manažera."
  console={true}
/>}}

### 5.2 Zvířata

Napiš abstraktní `Zvire` se jménem, věkem a metodou `VydatZvuk()`. Odvoď `Pes`, `Kocka` a `Kralik` a v cyklu přes kolekci `Zvire` vyvolej chování každého.

{{<worked_example
  number="5.2"
  path="examples/csharp-konzole/Dedicnost/Zvirata.cs"
  postup="Abstraktní metoda `VydatZvuk` působí jako společná smlouva pro potomky. `List<Zvire>` uchovává všechny tři druhy."
  kontrola="Ve výpisu postupně Rex zaštěká, Mína zamňouká a Bob zafuní."
  console={true}
/>}}

### 5.3 Dopravní prostředky

Z `Vozidlo` odvoď `Auto`, `Motocykl` a `NakladniAuto`. Každému dej vlastní výpis. Pro rozšíření přidej `IPohyblive` s metodou `Pohyb()` a zavolej ji přes proměnnou typu rozhraní.

{{<worked_example
  number="5.3"
  path="examples/csharp-konzole/Dedicnost/DopravniProstredky.cs"
  postup="Společný typ `Vozidlo` stanoví způsob výpisu. Operaci `Pohyb` zavolej přes proměnnou typu `IPohyblive`."
  kontrola="Výpis postupně popíše auto, motocykl a nákladní auto a zavolá odpovídající verzi pohybu."
  console={true}
/>}}

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).
