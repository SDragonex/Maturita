+++
title = "6. Výjimky a práce se soubory"
description = "Běhové chyby, try, catch, finally, cesty a textové soubory. Čtyři úlohy včetně uložení známek."
date = 2026-09-09
updated = 2026-12-12
weight = 19
slug = "23-soubory-vyjimky"
[extra]
author = "Dany Chaker"
cislo = 19
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Syntaktickou chybu odhalí překladač, výjimka vznikne při běhu. Logická chyba může dát nesprávný výsledek i bez výjimky. Blok `try` vymezuje rizikovou operaci a typ `catch` určuje, kterou výjimku umíš obsloužit. `throw` výjimku vyvolá, samotné `throw;` v `catch` ji předá dál.
- `finally` je určený k úklidu při běžném opuštění bloku, i když operace vyvolá výjimku. `using` při opuštění rozsahu zavolá `Dispose`, například u `StreamReader`. Metody `File.ReadAllLines` a `File.WriteAllLines` si soubor otevřou a zavřou samy.
- Relativní cesta se vyhodnocuje vůči pracovnímu adresáři. `Path.Combine` složí části cesty a `Path.GetFullPath` ukáže výslednou absolutní cestu. U čtení souboru zvaž neexistující soubor, chybu přístupu a neplatné údaje.

## Praktický příklad

U bezpečného dělení v úloze 6.1 použij `decimal`, jehož dělení nulou vyvolá `DivideByZeroException`.

```csharp
Console.WriteLine("Zadej dvě desetinná čísla po řádcích.");
try
{
    decimal delenec = decimal.Parse(Console.ReadLine() ?? "");
    decimal delitel = decimal.Parse(Console.ReadLine() ?? "");
    Console.WriteLine(delenec / delitel);
}
catch (FormatException)
{
    Console.WriteLine("Zadej platné číslo.");
}
catch (OverflowException)
{
    Console.WriteLine("Hodnota je mimo rozsah typu decimal.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Nulou nelze dělit.");
}
```

## Časté chyby

`double` má při dělení nulou hodnoty nekonečno nebo `NaN`. U běžné kontroly věku se hodí `TryParse` a kontrola rozsahu. Před výpočtem průměru načtených známek zkontroluj, zda máš alespoň jednu platnou známku.

## Otázky k procvičení

[Stažení a spuštění konzolového projektu](@/posts/resene-priklady-csharp.md#konzolove-ulohy)

### 6.1 Bezpečné dělení

Načti dva vstupy a vyděl je. Pomocí `try-catch` zachyť chybný formát a dělení nulou. Vyzkoušej `5` a `2`, `abc` a `2` i `5` a `0`.

{{<worked_example
  number="6.1"
  path="examples/csharp-konzole/SouboryAVyjimky/BezpecneDeleni.cs"
  postup="`decimal.Parse` a samotné dělení běží uvnitř `try`. Zvlášť obsloužíš špatný formát, dělení nulou a přetečení."
  kontrola="Zkus `5` a `2`, potom `abc` a nakonec `5` a `0`. Dostaneš výsledek 2,5 a dvě různé chybové zprávy."
  console={true}
/>}}

### 6.2 Bezpečný převod

Načti věk jako text a bezpečně jej převeď. Pro neplatný formát nebo zápornou hodnotu vypiš chybové hlášení.

{{<worked_example
  number="6.2"
  path="examples/csharp-konzole/SouboryAVyjimky/BezpecnyPrevod.cs"
  postup="`int.TryParse` vrátí `false` pro text, který není celé číslo v rozsahu. Podmínka navíc odmítne záporný věk."
  kontrola="Pro `19` vyjde věk 19. `abc`, `-1` i prázdný vstup mají chybové hlášení."
  console={true}
/>}}

### 6.3 Textový soubor

Vytvoř textový soubor se jmény studentů, načti jej a jména vypiš. Ověř pořadí a správné zobrazení diakritiky, třeba u jména Šárka.

{{<worked_example
  number="6.3"
  path="examples/csharp-konzole/SouboryAVyjimky/TextovySoubor.cs"
  postup="Připrav podadresář `data-cviceni`, zapiš jména do `studenti.txt` v UTF‑8 a vrať se k nim přes `File.ReadLines`."
  kontrola="Výpis obsahuje cestu k souboru a potom v pořadí `Jan`, `Ema`, `Šárka`."
  console={true}
/>}}

### 6.4 Evidence známek

Načti známky a ulož je do souboru. Při dalším spuštění je ze souboru vrať, spočítej průměr a vypiš nejlepší a nejhorší známku. Pro rozšíření vyzkoušej první spuštění bez existujícího souboru.

{{<worked_example
  number="6.4"
  path="examples/csharp-konzole/SouboryAVyjimky/EvidenceZnamek.cs"
  postup="Volba `1` uloží ověřené známky do `data-cviceni/znamky.txt`. Volba `2` při dalším spuštění stejný soubor přečte. Neplatný nový vstup nepřepíše předchozí výsledek."
  kontrola="Při prvním spuštění vyber `1` a zadej `1 2 3`. Při druhém zvol `2`. Dostaneš průměr 2, nejlepší 1 a nejhorší 3."
  console={true}
/>}}

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).
