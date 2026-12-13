+++
title = "13. Kolekce a práce s daty v C#"
description = "Pole, List, Dictionary, kolekce objektů a ověřený příklad. Čtyři úlohy od evidence studentů po sklad."
date = 2026-09-09
updated = 2026-12-12
weight = 26
slug = "21-kolekce"
[extra]
author = "Dany Chaker"
cislo = 26
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Pole má pevnou délku. `List<T>` je seznam, který se může zvětšovat či zmenšovat a umožňuje přístup indexem. `Add` přidává, `Remove` odstraňuje odpovídající hodnotu, `Find` nebo průchod cyklem hledá prvek podle podmínky a `Count` udává aktuální počet.
- `Dictionary<TKey, TValue>` spojuje jedinečný klíč s hodnotou. Vyhledává podle klíče a běžně k tomu používá hash. `TryGetValue` umožňuje bezpečně zjistit existenci záznamu a přečíst jeho hodnotu. Zápis přes indexer přidá nebo nahradí hodnotu, `TryAdd` nepřepíše duplicitní klíč.
- Seznam se hodí pro pořadí, průchod a opakované hodnoty. Slovník použij tam, kde často čteš konkrétní záznam podle ID nebo jiného jedinečného klíče. Klíčem může být identifikátor objektu a hodnotou celý objekt. U seznamů ve WPF využiješ [`ObservableCollection<T>`](@/psp/21-datova-vazba.md).

## Praktický příklad

Následující konzolový program ukazuje tři různé úlohy: pořadí v `List`, vyhledání knihy podle ID v `Dictionary` a oznámení změn v `ObservableCollection`. Události vypisuje do konzole, takže lze sledovat rozdíl mezi přidáním položky a změnou jejího názvu ještě před vytvořením okna WPF.

V nové prázdné pracovní složce vytvoř projekt pomocí .NET 10 SDK:

```powershell
dotnet new console -n Kolekce -f net10.0
cd Kolekce
```

Nahraď celý obsah `Program.cs` následujícím kódem a spusť `dotnet run`:

```csharp
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

var nazvy = new List<string> { "Duna", "1984" };
Console.WriteLine($"List[0]: {nazvy[0]}");

var kniha = new Kniha("Duna");
var katalog = new Dictionary<int, Kniha> { [1] = kniha };
var seznam = new ObservableCollection<Kniha>();

seznam.CollectionChanged += (_, e) =>
    Console.WriteLine($"Kolekce: {e.Action}");
kniha.PropertyChanged += (_, e) =>
    Console.WriteLine($"Vlastnost: {e.PropertyName}");

seznam.Add(kniha);
if (katalog.TryGetValue(1, out var nalezena))
    Console.WriteLine($"ID 1: {nalezena.Nazev}");
if (!katalog.TryGetValue(2, out _))
    Console.WriteLine("ID 2 nenalezeno");

Console.WriteLine($"Druhý zápis ID 1: {katalog.TryAdd(1, new Kniha("1984"))}");
kniha.Nazev = "Duna (opravený název)";
kniha.Nazev = "Duna (opravený název)";
Console.WriteLine($"Katalog po změně: {katalog[1].Nazev}");
seznam.Remove(kniha);

public sealed class Kniha : INotifyPropertyChanged
{
    private string _nazev;
    public Kniha(string nazev) => _nazev = nazev;

    public string Nazev
    {
        get => _nazev;
        set
        {
            if (_nazev == value) return;
            _nazev = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Nazev)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
```

<details>
<summary>Očekávaný výstup a vysvětlení</summary>

```text
List[0]: Duna
Kolekce: Add
ID 1: Duna
ID 2 nenalezeno
Druhý zápis ID 1: False
Vlastnost: Nazev
Katalog po změně: Duna (opravený název)
Kolekce: Remove
```

`List` začíná indexem 0. `TryGetValue` pro neexistující ID vrátí `false`, takže program obslouží chybějící knihu bez výjimky. `TryAdd` odmítne druhý zápis stejného ID a původní knihu ponechá.

Přidání a odebrání vyvolají `CollectionChanged`. Změna názvu vyvolá pouze `PropertyChanged` na objektu knihy. Druhé přiřazení stejné hodnoty nic neoznámí díky podmínce v setteru. Katalog a seznam zde obsahují odkaz na tentýž objekt; proto se nový název objeví i při čtení přes slovník. Odebrání ze seznamu samo neodstraní položku ze slovníku.

</details>

Kód i uvedený výstup byly ověřeny 10. 9. 2026 kompilátorem ze SDK 10.0.400 a spuštěním na .NET 10.0.11. Ukázka je určená k ověření kolekcí a událostí v konzoli. Samotné navázání a aktualizaci ovládacích prvků WPF je potřeba ověřit zvlášť v tématu [datová vazba](@/psp/21-datova-vazba.md).

## Časté chyby

Přístup přes `slovnik[klic]` při čtení chybějícího klíče vyvolá výjimku. Pokud klíč může chybět, použij `TryGetValue`. Shodné jméno dvou studentů znamená i shodný klíč, pokud jako klíč používáš jen jméno. Při výpočtu průměru nebo maxima ošetři prázdnou kolekci.

## Otázky k procvičení

[Stažení a spuštění konzolového projektu](@/posts/resene-priklady-csharp.md#konzolove-ulohy)

### 13.1 Seznam studentů

V `List<Student>` umožni přidat, odebrat a vyhledat studenta podle jména. Přidej výpis všech studentů i jejich počtu. Ověř odebrání ze seznamu a hledání jména, které chybí.

{{<worked_example
  number="13.1"
  path="examples/csharp-konzole/Kolekce/SeznamStudentu.cs"
  postup="Studenty drž v `List<Student>`. Vyhledání a odebrání pracují s prvním jménem, které odpovídá vstupu. Výpis počtu používá `Count`."
  kontrola="Přidej Emu, najdi ji, zkontroluj počet 1 a odeber ji. Počet je 0 a hledání hlásí, že student chybí."
  console={true}
/>}}

### 13.2 Seznam produktů

Eviduj `List<Produkt>` s názvem, cenou a kategorií. Přidej vložení, vyhledání a odstranění produktu. Zjisti nejdražší produkt a průměrnou cenu. Vyzkoušej také prázdný seznam.

{{<worked_example
  number="13.2"
  path="examples/csharp-konzole/Kolekce/SeznamProduktu.cs"
  postup="Produkt má název, cenu a kategorii. `Find` umožní vyhledání a odebrání podle názvu. Před `MaxBy` a `Average` ověř, že seznam má prvky."
  kontrola="Přidej sešit za 30 Kč a tužku za 10 Kč. Nejdražší je sešit a průměr je 20 Kč. Po smazání sešitu je průměr 10 Kč."
  console={true}
/>}}

### 13.3 Slovník známek

V `Dictionary<string, int>` ulož jméno a známku. Umožni přidání, změnu známky, vyhledání, odstranění a výpis. Při přidání stejného jména si zvol, zda nahlásíš duplicitu. Samostatnou změnou známky aktualizuj existujícího studenta.

{{<worked_example
  number="13.3"
  path="examples/csharp-konzole/Kolekce/SlovnikZnamek.cs"
  postup="`TryAdd` nepřepíše existující jméno. Změna používá indexer až po ověření klíče a bezpečné hledání dělá `TryGetValue`."
  kontrola="Přidej Emu se známkou 2 a zkus ji přidat znovu. Potom změň známku na 1, vyhledej ji a odstraň záznam."
  console={true}
/>}}

### 13.4 Evidence skladu

Do `Dictionary<string, int>` ulož název výrobku a počet kusů. Umožni přidat produkt, přijmout a prodat kusy, zjistit stav a vypsat zásoby pod pěti kusy. Při pokusu prodat více kusů, než máš, zůstatek zachovej.

{{<worked_example
  number="13.4"
  path="examples/csharp-konzole/Kolekce/EvidenceSkladu.cs"
  postup="Nový produkt začíná s nulovou zásobou. Příjem přičítá, prodej nejdřív zkontroluje dostatek kusů a výpis vybere stavy menší než 5."
  kontrola="Založ Sešit, přijmi 6 kusů a prodej 3. Sešit se objeví ve výpisu pod 5. Prodej dalších 4 kusů stav 3 nezmění."
  console={true}
/>}}

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).

[Microsoft Learn – kolekce](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/collections)
