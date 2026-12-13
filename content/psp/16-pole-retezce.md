+++
title = "3. Pole a řetězce v C#"
description = "Jednorozměrná pole, matice, vyhledávání a práce s textem. Sedm cvičení s kontrolními vstupy."
date = 2026-09-09
updated = 2026-12-12
weight = 16
slug = "20-pole-retezce"
[extra]
author = "Dany Chaker"
cislo = 16
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Pole má po vytvoření pevnou délku. `int[] znamky = { 1, 3, 2 };` ho deklaruje a naplní. Index začíná nulou, poslední prvek má index `Length - 1`. `for` umožní pracovat s indexem, `foreach` přímo s prvky.
- `int[,] matice = new int[3, 3];` vytvoří obdélníkové pole. Prvek čti jako `matice[radek, sloupec]`. Počet řádků a sloupců získáš přes `GetLength(0)` a `GetLength(1)`. Pro průchod použij dva vnořené cykly.
- Při lineárním hledání procházíš pole, dokud prvek nenajdeš nebo nedojdeš na konec. `Array.IndexOf` vrací u běžného jednorozměrného pole index první shody a `-1`, když shoda chybí.
- `string` je alias `System.String`. Řetězec je neměnný. Metody `Trim`, `Replace` a `ToUpperInvariant` vracejí nový text. `Split` rozděluje text, `Contains` kontroluje podřetězec a `StringComparison` umožní zvolit pravidlo porovnání.

## Praktický příklad

Úloha 3.1. U známek je nejlepší číselné minimum a nejhorší maximum.

```csharp
int[] znamky = { 1, 3, 2, 1, 4 };
int soucet = 0;
int nejlepsi = znamky[0];
int nejhorsi = znamky[0];
int jednicky = 0;

foreach (int znamka in znamky)
{
    soucet += znamka;
    nejlepsi = Math.Min(nejlepsi, znamka);
    nejhorsi = Math.Max(nejhorsi, znamka);
    if (znamka == 1)
        jednicky++;
}

Console.WriteLine($"Průměr {(double)soucet / znamky.Length}");
Console.WriteLine($"Nejlepší {nejlepsi}, nejhorší {nejhorsi}, jedničky {jednicky}");
```

Vyjde průměr 2,2, nejlepší známka 1, nejhorší 4 a dvě jedničky. Přístup k prvnímu prvku je zde bezpečný, protože zadání určuje pět známek.

## Časté chyby

Před přístupem k prvnímu nebo poslednímu znaku ověř, že řetězec není prázdný. Při hledání celého slova může samotné `Contains` najít i část delšího slova. Při dělení textu ošetři více mezer za sebou.

## Otázky k procvičení

[Stažení a spuštění konzolového projektu](@/posts/resene-priklady-csharp.md#konzolove-ulohy)

### 3.1 Známky

Z pěti známek zjisti průměr, nejlepší a nejhorší známku a počet jedniček. Pro pole `{ 2, 5, 1, 1, 2 }` má průměr vyjít 2,2.

{{<worked_example
  number="3.1"
  path="examples/csharp-konzole/PoleARetezce/Znamky.cs"
  postup="V jednom průchodu sečti známky, aktualizuj minimum a maximum a počítej jedničky. Pro desetinný průměr převeď součet na `double`."
  kontrola="Pole `1, 3, 2, 1, 4` dá průměr 2,2, nejlepší známku 1, nejhorší 4 a dvě jedničky."
  console={true}
/>}}

### 3.2 Teploty

Do pole ulož sedm denních teplot. Vypočítej průměr, maximum, minimum a počet dní nad 20 °C. Den s přesně 20 °C nezapočítej.

{{<worked_example
  number="3.2"
  path="examples/csharp-konzole/PoleARetezce/Teploty.cs"
  postup="Při výpočtu minima a maxima začni první teplotou. Podmínka `teplota > 20` započítá jen dny nad hranicí."
  kontrola="Z ukázkového týdne vyjde průměr 20 °C, minimum 16 °C, maximum 24 °C a tři dny nad 20 °C."
  console={true}
/>}}

### 3.3 Vyhledávání v poli

Ulož jména studentů do pole. Podle zadaného jména vypiš, zda je v poli, a při shodě uveď jeho index. Zkus jméno na pozici 0 i jméno, které chybí.

{{<worked_example
  number="3.3"
  path="examples/csharp-konzole/PoleARetezce/VyhledavaniVPoli.cs"
  postup="`Array.FindIndex` najde index prvního jména podle zadaného porovnání. V ukázce se ignoruje velikost písmen."
  kontrola="`Jan` vyjde na indexu 0, `šárka` na indexu 2 a `Petr` v poli chybí."
  console={true}
/>}}

### 3.4 Obrácení pole

Vypiš celá čísla v původním a opačném pořadí. Pro `{ 4, 1, 7 }` čekej výstup 7, 1, 4. Jako rozšíření vytvoř druhé pole s obráceným pořadím.

{{<worked_example
  number="3.4"
  path="examples/csharp-konzole/PoleARetezce/ObraceniPole.cs"
  postup="Index `i` v novém poli odpovídá indexu `Length - 1 - i` v původním poli."
  kontrola="Z původního `4, 1, 7` vznikne nové pole `7, 1, 4`. Původní pořadí zůstane stejné."
  console={true}
/>}}

### 3.5 Práce s textem

Načti větu a zjisti počet znaků, slov a mezer, první a poslední znak a výskyt slova „C#“. Vyzkoušej větu s více mezerami, případ s interpunkcí za „C#“ i prázdný vstup.

{{<worked_example
  number="3.5"
  path="examples/csharp-konzole/PoleARetezce/PraceSTextem.cs"
  postup="`Length` počítá znaky v reprezentaci řetězce a `Count` počítá obyčejné mezery. Regulární výraz vyhledá slova z písmen a číslic s případným `#` na konci. Výskyt `C#` ověř mezi celými nalezenými slovy."
  kontrola="Věta `Učím se  C#.` má 12 znaků, tři slova a tři mezery. První znak je `U`, poslední tečka a výsledek pro `C#` je ano."
  console={true}
/>}}

### 3.6 Palindrom

Urči, zda se slovo čte stejně zepředu i zezadu. Pro `RADAR` vyjde ano, pro `PROGRAM` ne. Rozšíření zohlední i různou velikost písmen, například `Radar`.

{{<worked_example
  number="3.6"
  path="examples/csharp-konzole/PoleARetezce/Palindrom.cs"
  postup="Porovnávej znaky od krajů dovnitř. `ToUpperInvariant` umožní porovnat velké a malé písmeno stejně."
  kontrola="`Radar` vyjde ano, `PROGRAM` ne. U jednopísmenného slova se cyklus přeskočí a výsledek je ano."
  console={true}
/>}}

### 3.7 Matice

Naplň a vypiš matici 3 × 3. Najdi součet a maximum. Zkus i součet hlavní diagonály, tedy prvků `[0, 0]`, `[1, 1]` a `[2, 2]`. Pro čísla 1 až 9 vyjde součet 45, maximum 9 a diagonála 15.

{{<worked_example
  number="3.7"
  path="examples/csharp-konzole/PoleARetezce/Matice.cs"
  postup="Vnořené cykly naplní řádky a sloupce. Na hlavní diagonále se oba indexy rovnají."
  kontrola="Matice s hodnotami 1 až 9 vytiskne tři řádky. Součet je 45, maximum 9 a diagonála 15."
  console={true}
/>}}

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).
