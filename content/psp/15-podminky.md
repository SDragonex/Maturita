+++
title = "2. Podmínky a cykly v C#"
description = "Řízení toku programu pomocí if, switch, for, while, do while a foreach. Sedm praktických úloh."
date = 2026-09-09
updated = 2026-12-12
weight = 15
aliases = ["psp/16-cykly"]
[extra]
author = "Dany Chaker"
cislo = 15
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- `if` vykoná blok, pokud je logický výraz pravdivý. `else if` pokračuje další podmínkou a `else` zachytí zbývající případy. Podmínku lze vnořit. `&&` vyžaduje splnění obou částí, `||` alespoň jedné. Druhá část se vyhodnotí jen tehdy, když může změnit výsledek.
- `switch` vybírá větev podle hodnoty nebo vzoru. `case` značí případ a `default` může obsloužit ostatní hodnoty.
- `for` se hodí, když znáš rozsah nebo potřebuješ index. `while` vyhodnotí podmínku před tělem, takže tělo může proběhnout nulakrát. `do … while` kontroluje podmínku po těle. `foreach` prochází prvky pole nebo jiné kolekce.
- `continue` přeskočí zbytek aktuální iterace. `break` ukončí nejbližší cyklus nebo `switch`, ve kterém je zapsaný.

## Praktický příklad

Výpis z úlohy 2.7. Kontrolu ukončení proveď před kontrolou vynechání.

```csharp
for (int cislo = 1; cislo <= 100; cislo++)
{
    if (cislo == 77)
        break;

    if (cislo % 3 == 0)
        continue;

    Console.WriteLine(cislo);
}
```

První hodnoty jsou 1, 2, 4 a 5. Poslední vypsané číslo je 76. Číslo 77 se už nevypíše.

## Časté chyby

Při průchodu polem končí index před `Length`. U `while` musí obsluha vstupu probíhat v každé iteraci, i po chybě. Pokud uživatel hned zadá ukončovací nulu, počet je nulový a průměr nemá hodnotu.

## Otázky k procvičení

[Stažení a spuštění konzolového projektu](@/posts/resene-priklady-csharp.md#konzolove-ulohy)

### 2.1 Sudé nebo liché číslo

Načti celé číslo a urči jeho znaménko a paritu. Nulu označ samostatně a uveď, že je sudá. Vyzkoušej −3, 0 a 4.

{{<worked_example
  number="2.1"
  path="examples/csharp-konzole/PodminkyACykly/SudostAZnamenko.cs"
  postup="Znaménko urči samostatně přes `if`. Sudost ověř podmínkou `cislo % 2 == 0`, která platí i pro záporná sudá čísla."
  kontrola="Vstupy −3, 0 a 4 vyjdou jako záporné liché číslo, sudá nula a kladné sudé číslo."
  console={true}
/>}}

### 2.2 Známka studenta

Převeď známku 1–5 pomocí `switch` na výborný, chvalitebný, dobrý, dostatečný nebo nedostatečný. Pro jinou známku zobraz chybu.

{{<worked_example
  number="2.2"
  path="examples/csharp-konzole/PodminkyACykly/ZnamkaStudenta.cs"
  postup="Každou platnou známku obslouží jeden `case`. Větev `default` zachytí čísla mimo rozsah."
  kontrola="Známka `2` vypíše `chvalitebný`, známka `6` vypíše chybu."
  console={true}
/>}}

### 2.3 Největší ze tří čísel

Načti tři čísla a urč maximum pomocí podmínek. Jako rozšíření oznam i shodu některých vstupů. Zkus vstupy `-5`, `-2`, `-2`.

{{<worked_example
  number="2.3"
  path="examples/csharp-konzole/PodminkyACykly/NejvetsiZeTri.cs"
  postup="Začni první hodnotou a maximum nahraď, kdykoli je další hodnota větší. Podmínka s `||` zachytí shodu libovolné dvojice."
  kontrola="Pro `-5`, `-2`, `-2` vyjde maximum `-2` a oznámení shody."
  console={true}
/>}}

### 2.4 Násobilka

Načti číslo a pomocí `for` vypiš jeho násobky od 1 do 10. U sedmi má výpis začít 7 a skončit 70.

{{<worked_example
  number="2.4"
  path="examples/csharp-konzole/PodminkyACykly/Nasobilka.cs"
  postup="Proměnná cyklu počítá od 1 do 10 včetně. V každé iteraci vynásob vstup aktuální hodnotou."
  kontrola="Pro `7` dostaneš deset řádků od `7 × 1 = 7` po `7 × 10 = 70`."
  console={true}
/>}}

### 2.5 Součet čísel

Pomocí `while` načítej čísla do zadání nuly. Z dosavadních hodnot vypiš součet, počet a průměr. Pro `4`, `6`, `0` mají vyjít hodnoty 10, 2 a 5.

{{<worked_example
  number="2.5"
  path="examples/csharp-konzole/PodminkyACykly/SoucetCisel.cs"
  postup="`while` postupně čte celé řádky. Po platné nenulové hodnotě aktualizuj součet a počet. Nula ukončí cyklus před přičtením."
  kontrola="Pro `4`, `6`, `0` vyjde součet 10, počet 2 a průměr 5. Při okamžité nule se průměr nepočítá."
  console={true}
/>}}

### 2.6 Hádání čísla

Nastav tajné číslo. Po každém pokusu řekni „Hledané číslo je větší“, „Hledané číslo je menší“ nebo „Správně“. Po uhodnutí ukonči cyklus a vypiš počet pokusů včetně správného.

{{<worked_example
  number="2.6"
  path="examples/csharp-konzole/PodminkyACykly/HadaniCisla.cs"
  postup="Pokus přičti po platném tipu. Při shodě cyklus ukonči, jinak pomocí porovnání urči, kterým směrem tip změnit."
  kontrola="Tajné číslo je v ukázce `42`. Tipy `30`, `50` a `42` dají obě nápovědy, zprávu o uhodnutí a tři pokusy."
  console={true}
/>}}

### 2.7 Výpis čísel

Projdi pomocí cyklu čísla od 1 do 100. Násobky tří přeskoč přes `continue`. Na hodnotě 77 skonči přes `break`. Ověř, že ve výpisu chybí 75 a 77.

{{<worked_example
  number="2.7"
  path="examples/csharp-konzole/PodminkyACykly/VypisCisel.cs"
  postup="Při hodnotě 77 použij `break`. Při násobku tří přeskočí `continue` příkaz s výpisem."
  kontrola="Výpis začíná 1, 2, 4 a 5, končí 76 a neobsahuje 75 ani 77."
  console={true}
/>}}

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).
