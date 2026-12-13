+++
title = "9. Databáze a SQL v aplikacích"
description = "Relační návrh, klíče, SQL a napojení C# na SQLite. Úlohy s databází školy, knihovny a aplikací CRUD."
date = 2026-12-12
updated = 2026-12-12
weight = 22
slug = "sql-v-aplikacich"
[extra]
author = "Dany Chaker"
cislo = 22
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Tabulka má sloupce (atributy) a řádky (záznamy). Primární klíč jednoznačně identifikuje řádek, cizí klíč odkazuje na existující klíč související tabulky. Vztah 1:N může spojit autora s jeho knihami. Vztah M:N řeší spojovací tabulka se dvěma cizími klíči.
- CRUD odpovídá příkazům `INSERT`, `SELECT`, `UPDATE` a `DELETE`. `WHERE` vybírá řádky, `ORDER BY` určuje pořadí, `JOIN` propojí tabulky a `GROUP BY` umožní souhrn, například počet výpůjček každé knihy.
- V C# otevři připojení, sestav příkaz a předávej vstup parametry. `ExecuteReader` čte výsledné řádky, `ExecuteNonQuery` provádí změny. Připojení, příkaz i čtečku můžeš uzavřít pomocí `using`. Transakce spojí více zápisů, pokud musí uspět společně.

## Praktický příklad

V databázi SQLite `skola.db` vytvoř tabulku `Student` a přidej zkušební záznamy. V SQL nejdřív ověř, že filtr vypíše pouze studenty z IT4A.

```sql
CREATE TABLE Student (
    Id INTEGER PRIMARY KEY,
    Jmeno TEXT NOT NULL,
    Prijmeni TEXT NOT NULL,
    Vek INTEGER NOT NULL,
    Trida TEXT NOT NULL
);

INSERT INTO Student (Jmeno, Prijmeni, Vek, Trida) VALUES
    ('Jan', 'Novák', 18, 'IT4A'),
    ('Ema', 'Dobrá', 19, 'IT4A'),
    ('Iva', 'Bílá', 18, 'IT4B');

SELECT Jmeno, Prijmeni
FROM Student
WHERE Trida = 'IT4A'
ORDER BY Prijmeni, Jmeno;
```

Výsledkem je Ema Dobrá a Jan Novák. V projektu C# s balíčkem `Microsoft.Data.Sqlite` můžeš dotaz provést přes parametr `$trida`. Hodnotu cesty nastav na svou existující databázi v pracovním adresáři.

```csharp
using Microsoft.Data.Sqlite;

using var pripojeni = new SqliteConnection("Data Source=skola.db;Mode=ReadWrite");
pripojeni.Open();

using var dotaz = pripojeni.CreateCommand();
dotaz.CommandText = """
    SELECT Jmeno, Prijmeni
    FROM Student
    WHERE Trida = $trida
    ORDER BY Prijmeni, Jmeno
    """;
dotaz.Parameters.AddWithValue("$trida", "IT4A");

using var zaznamy = dotaz.ExecuteReader();
while (zaznamy.Read())
    Console.WriteLine($"{zaznamy.GetString(0)} {zaznamy.GetString(1)}");
```

## Časté chyby

`UPDATE` a `DELETE` bez `WHERE` zasáhnou všechny řádky. Při změně konkrétního studenta použij `Id`, protože jména se mohou opakovat. Pokud má přehled výpůjček obsahovat i knihy s nulou, zkus `LEFT JOIN` a `COUNT` nad klíčem výpůjčky.

## Otázky k procvičení

[Stažení a spuštění skriptů SQLite](@/posts/resene-priklady-csharp.md#sql)

### 9.1 Databáze studentů

Navrhni `Skola` s tabulkou `Student(Id, Jmeno, Prijmeni, Vek, Trida)`. Napiš příkazy pro vložení studenta, změnu věku, odstranění a výpis všech. Přidej filtr jedné třídy a řazení podle příjmení.

{{<worked_example
  number="9.1"
  path="examples/csharp-sql/9.1-skola.sql"
  postup="Jako primární klíč slouží `Id`. Změna i smazání v ukázce vybírají konkrétní `Id`. `WHERE` filtruje třídu a `ORDER BY` řadí výsledek podle příjmení."
  kontrola="V prázdné databázi zůstanou tři studenti. Ema má věk 19, v IT4A jsou Jan a Ema a seřazený výpis začíná Adamem Bílým."
  language="sql"
/>}}

### 9.2 Databáze knihovny

Navrhni tabulky `Knihy`, `Autori` a `Vypujcky` s primárními a cizími klíči. Definuj, kdy je kniha stále vypůjčená, například podle chybějícího data vrácení. Napiš dotazy pro všechny knihy, knihy vybraného autora, právě vypůjčené knihy a počet výpůjček každé knihy.

{{<worked_example
  number="9.2"
  path="examples/csharp-sql/9.2-knihovna.sql"
  postup="`Knihy.AutorId` a `Vypujcky.KnihaId` jsou cizí klíče. `VracenoDne IS NULL` označuje otevřenou výpůjčku. `LEFT JOIN` a `COUNT(v.Id)` zachovají i knihu bez výpůjčky."
  kontrola="Výpis pro Karla Čapka obsahuje Bílou nemoc a R.U.R. Vypůjčená je jen Bílá nemoc. Počty výpůjček jsou 2, 0 a 1 pro Bílou nemoc, R.U.R. a Máj."
  language="sql"
/>}}

### 9.3 CRUD aplikace

Napoj WPF formulář na tabulku studentů. Nejprve připoj načtení seznamu, potom přidání, úpravu a odstranění záznamu. Ověř, že změny zůstávají i po zavření a opětovném spuštění aplikace.

[Kompletní řešení s projektem ke stažení](@/posts/wpf-sqlite-crud.md)

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).

[Microsoft Learn – Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/) · [SQL parametry](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/parameters)
