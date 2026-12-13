+++
title = "1. Základy programování v C#"
description = "Struktura programu, typy, operátory a vstup z konzole. Čtyři úlohy včetně výpočtu ceny po slevě."
date = 2026-09-09
updated = 2026-12-12
weight = 14
[extra]
author = "Dany Chaker"
cislo = 14
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- C# je staticky typovaný jazyk platformy .NET. Konzolová aplikace začíná v metodě `Main`. U zápisu na nejvyšší úrovni ji vytvoří překladač. Příkazy ukončuje středník, bloky vymezují složené závorky a názvy rozlišují velikost písmen. `//` označuje komentář do konce řádku, `/* … */` blokový komentář.
- Proměnná má typ a hodnotu, `const` vyžaduje hodnotu známou při překladu. `var` odvodí typ z výrazu při překladu. Hodí se `int` pro celé počty, `decimal` pro ceny, `double` pro přibližné reálné hodnoty, `bool` pro ano/ne a `string` pro text.
- Výrazy kombinují hodnoty a operátory. Závorky řídí pořadí vyhodnocení. Výpočet `5 / 2` dá `2`, zatímco `5 / 2m` dá `2,5`. `==` porovnává, `=` přiřazuje. Převod `int` na `long` je implicitní, převod `double` na `int` vyžaduje přetypování a ořízne desetinnou část.
- `Console.ReadLine()` vrací text nebo `null` na konci vstupu. `TryParse` vrátí informaci, zda převod uspěl. Pro výpis poslouží `Console.WriteLine` a interpolace řetězce `$"…"`.

## Praktický příklad

Výpočet ceny po slevě z úlohy 1.4. První tři řádky vstupu obsahují cenu za kus, počet kusů a procenta slevy. Použij desetinný oddělovač podle nastavení systému.

```csharp
Console.WriteLine("Zadej cenu za kus, počet kusů a slevu v % po řádcích.");
if (!decimal.TryParse(Console.ReadLine(), out decimal cena) || cena < 0 ||
    !int.TryParse(Console.ReadLine(), out int kusy) || kusy < 0 ||
    !decimal.TryParse(Console.ReadLine(), out decimal procenta) ||
    procenta < 0 || procenta > 100)
{
    Console.WriteLine("Neplatný vstup.");
    return;
}

decimal predSlevou = cena * kusy;
decimal sleva = predSlevou * (procenta / 100);
Console.WriteLine($"Před slevou {predSlevou:F2} Kč");
Console.WriteLine($"Sleva {sleva:F2} Kč");
Console.WriteLine($"Celkem {predSlevou - sleva:F2} Kč");
```

Pro `250`, `3` a `20` vyjde 750 Kč před slevou, sleva 150 Kč a celkem 600 Kč.

## Časté chyby

Když jsou počet i procenta typu `int`, výraz `20 / 100` vyjde jako nula. `F2` pouze formátuje výpis. Při zpracování částky je potřeba pravidlo pro zaokrouhlení zvolit zvlášť.

## Otázky k procvičení

[Stažení a spuštění konzolového projektu](@/posts/resene-priklady-csharp.md#konzolove-ulohy)

### 1.1 Osobní údaje

Načti jméno, věk, výšku v centimetrech a informaci, zda je osoba student. Vypiš jednu větu. Pro vstupy Jan, 18, 182 a ano má výsledek znít „Jmenuji se Jan, je mi 18 let, měřím 182 cm a jsem student.“ Ověř také odpověď ne.

{{<worked_example
  number="1.1"
  path="examples/csharp-konzole/Zaklady/OsobniUdaje.cs"
  postup="Načti textové a číselné údaje přes `Vstup.cs`. Z `ano` nebo `ne` vytvoř hodnotu `bool` a podle ní vyber konec věty."
  kontrola="Zadej po řádcích Jan, 18, 182 a ano. Výpis končí „a jsem student.“ S odpovědí ne končí „a nejsem student.“"
  console={true}
/>}}

### 1.2 Jednoduchá kalkulačka

Načti dvě desetinná čísla a jeden z operátorů `+`, `-`, `*` nebo `/`. Vypiš výsledek a ošetři dělení nulou. Vyzkoušej také neznámou operaci.

{{<worked_example
  number="1.2"
  path="examples/csharp-konzole/Zaklady/JednoduchaKalkulacka.cs"
  postup="Převeď obě hodnoty na `decimal`, ověř operátor a před dělením zkontroluj dělitel. `switch` vybere výpočet."
  kontrola="Zadej `5`, `2`, `/`. Výsledek je 2,5. Pro `5`, `0`, `/` program zobrazí chybu."
  console={true}
/>}}

### 1.3 Převod jednotek

Načti počet kilometrů a převeď je na metry, centimetry a milimetry. Převodní poměry ulož do pojmenovaných konstant. Pro 1,5 km očekávej 1 500 m, 150 000 cm a 1 500 000 mm.

{{<worked_example
  number="1.3"
  path="examples/csharp-konzole/Zaklady/PrevodJednotek.cs"
  postup="Jeden kilometr má 1 000 metrů, 100 000 centimetrů a 1 000 000 milimetrů. Poměry ulož jako konstanty a vynásob jimi vstup."
  kontrola="Pro 2 km mají vyjít 2 000 m, 200 000 cm a 2 000 000 mm."
  console={true}
/>}}

### 1.4 Výpočet ceny nákupu

Napiš program podle zadání příkladu. Načti cenu výrobku, počet kusů a slevu v procentech. Vypiš původní cenu, výši slevy a konečnou cenu. Zkontroluj také slevu 0 % a 100 %.

{{<worked_example
  number="1.4"
  path="examples/csharp-konzole/Zaklady/CenaNakupu.cs"
  postup="Cenu před slevou vynásob podílem `procenta / 100m`. Z původní částky odečti vypočtenou slevu."
  kontrola="Pro cenu 250 Kč, tři kusy a 20 % vyjde 750 Kč před slevou, sleva 150 Kč a celkem 600 Kč."
  console={true}
/>}}

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).
