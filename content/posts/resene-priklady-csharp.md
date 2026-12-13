+++
title = "Řešené příklady z C#"
description = "Spustitelné konzolové a WPF příklady, SQL dotazy a postupy pro Git k úlohám od vyučující."
date = 2026-12-12

[extra]
related_subject = "psp"
+++

Řešení na webu rozbalíš přímo pod jednotlivými zadáními. V ZIPech je stejný zdrojový kód jako na stránkách.

## Konzolové úlohy

[Stáhnout konzolové úlohy (ZIP)](../../priklady/csharp-konzole.zip)

Rozbal archiv a v terminálu otevři složku s `CSharpCviceni.csproj`. Potřebuješ .NET 10 SDK. Za `--` zadej číslo úlohy, kterou chceš spustit. Příkaz bez čísla vypíše dostupné úlohy. [Stažení .NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```shell
dotnet run -- 2.5
```

V `Program.cs` najdeš přiřazení čísel k metodám `Spust` a v `Vstup.cs` načítání a převody vstupu. Desetinná čísla zadávej s oddělovačem podle nastavení systému. Úlohy se soubory ukládají data do `data-cviceni` v pracovní složce.

[Základy](@/psp/14-csharp-zaklady.md#otazky-k-procviceni) · [Podmínky a cykly](@/psp/15-podminky.md#otazky-k-procviceni) · [Pole a řetězce](@/psp/16-pole-retezce.md#otazky-k-procviceni) · [Objekty](@/psp/17-tridy-objekty.md#otazky-k-procviceni) · [Dědičnost](@/psp/18-dedicnost-polymorfismus.md#otazky-k-procviceni) · [Soubory a výjimky](@/psp/19-soubory-vyjimky.md#otazky-k-procviceni) · [Kolekce](@/psp/26-kolekce.md#otazky-k-procviceni)

## WPF

[Stáhnout sedm úloh ve WPF (ZIP)](../../priklady/csharp-wpf.zip)

Ve Windows s .NET 10 SDK rozbal archiv a spusť projekt. V levé části okna vyber kartu s číslem zadání. Každá úloha má vlastní dvojici souborů XAML a C#.

```powershell
dotnet run --project CSharpCviceniWpf.csproj
```

[Rozhraní WPF](@/psp/20-wpf-xaml.md#otazky-k-procviceni) · [Události a datová vazba](@/psp/21-datova-vazba.md#otazky-k-procviceni) · [Samostatný projekt CRUD se SQLite](@/posts/wpf-sqlite-crud.md)

## SQL

[Stáhnout skripty SQLite (ZIP)](../../priklady/csharp-sql.zip)

Každý skript spusť v nové databázi. S nainstalovaným příkazem `sqlite3` můžeš ve složce se skripty použít dočasnou databázi v paměti. Druhou úlohu spustíš výměnou názvu souboru za `9.2-knihovna.sql`.

```shell
sqlite3 :memory: ".read 9.1-skola.sql"
```

[Zadání a očekávané výsledky SQL](@/psp/22-sql-v-aplikacich.md#otazky-k-procviceni)

## Git

Postup začíná vytvořením cvičného repozitáře. Na jeho historii potom navazuje nová větev, sloučení a záměrný konflikt k vyřešení. [Řešení tří úloh z Gitu](@/posts/git-cviceni-reseni.md)
