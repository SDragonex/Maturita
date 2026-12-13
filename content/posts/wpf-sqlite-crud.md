+++
title = "Evidence studentů ve WPF a SQLite"
description = "Řešení maturitní úlohy 9.3. Stáhni celý projekt nebo projdi kód a vyzkoušej přidání, načtení, úpravu a smazání studenta."
date = 2026-12-12

[extra]
related_subject = "psp"
+++

[Stáhnout projekt WPF a SQLite (ZIP)](../../priklady/wpf-sqlite-crud.zip)

Aplikace eviduje jméno, příjmení, věk a třídu. Při prvním spuštění vytvoří databázi a zobrazí prázdný seznam. Po výběru řádku vyplní formulář, aby šel záznam upravit nebo smazat.

## Spuštění

1. Na Windows nainstaluj .NET 10 SDK. Rozbal stažený projekt a otevři složku s `WpfSqliteCrud.csproj`.
2. Spusť příkaz níže. Při prvním sestavení stáhne NuGet balíček `Microsoft.Data.Sqlite`.
3. Databázi najdeš v `%LOCALAPPDATA%\Maturita\WpfSqliteCrud\skola.db`. Tlačítko **Načíst znovu** znovu přečte řádky z databáze.

```powershell
dotnet run --project WpfSqliteCrud.csproj
```

## Od formuláře k databázi

| Operace | Co uděláš ve WPF | Co udělá SQLite |
| --- | --- | --- |
| Create | Vyplň formulář a klikni na **Přidat**. | `INSERT` uloží hodnoty a `RETURNING Id` vrátí identifikátor vytvořeného řádku. |
| Read | Otevři aplikaci nebo klikni na **Načíst znovu**. | `SELECT` načte řádky. `ExecuteReader` je přečte do seznamu, který je zdrojem `DataGrid`. |
| Update | Vyber studenta, změň údaje a klikni na **Uložit změny**. | `UPDATE … WHERE Id = $id` upraví vybraný řádek. |
| Delete | Vyber studenta, klikni na **Smazat** a potvrď. | `DELETE … WHERE Id = $id` odstraní vybraný řádek. |

Třída `UlozisteStudentu` obsahuje SQL a uvolňuje připojení pomocí `using`. Příkazy předávají hodnoty přes parametry jako `$prijmeni`. Příjmení s apostrofem se tak uloží jako text. Dva lidé se mohou jmenovat stejně, proto se při úpravě a mazání používá `Id`. Pokud mezitím záznam zmizel, počet změněných řádků bude nula a aplikace znovu načte seznam.

Formulář ověřuje vyplněné údaje a věk před zápisem. Po úspěšném zápisu se seznam znovu načte ze souboru. Výběr nového nebo upraveného řádku se obnoví podle jeho identifikátoru.

## Zkus celý průchod

Začni s prázdnou databází po prvním spuštění.

1. Přidej Emu Dobrou ve věku 18 let do IT4A. Přidej ještě jednu Emu Dobrou do IT4B a všimni si rozdílných ID.
2. Vyber záznam z IT4B, nastav věk na 19 a ulož změnu. Záznam z IT4A má původní věk.
3. Zadej do věku `abc` a zkus uložit. Aplikace vypíše důvod a záznam v databázi má stále věk 19.
4. Zkus smazat řádek z IT4A. Nejdřív potvrzení odmítni a ověř, že řádek zůstal. Potom smazání potvrď.
5. Ukonči aplikaci a spusť ji znovu. Zobrazí se jen řádek z IT4B s věkem 19.

U zkoušky ukaž cestu jedné změny od tlačítka přes parametr SQL po nový výpis. Vysvětli, podle čeho aplikace pozná konkrétního studenta a kde ověřuje vstup.

## Zdrojový kód

{{<example_file path="examples/wpf-sqlite-crud/WpfSqliteCrud.csproj" language="xml" />}}
{{<example_file path="examples/wpf-sqlite-crud/App.xaml" language="xml" />}}
{{<example_file path="examples/wpf-sqlite-crud/Student.cs" language="csharp" />}}
{{<example_file path="examples/wpf-sqlite-crud/UlozisteStudentu.cs" language="csharp" />}}
{{<example_file path="examples/wpf-sqlite-crud/MainWindow.xaml" language="xml" />}}
{{<example_file path="examples/wpf-sqlite-crud/MainWindow.xaml.cs" language="csharp" />}}

[Zpět k zadání 9.3](@/psp/22-sql-v-aplikacich.md#9-3-crud-aplikace) · [Microsoft Learn – parametry SQLite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/parameters) · [Stažení .NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
