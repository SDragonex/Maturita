+++
title = "Repozitář, větve a konflikty v Gitu"
description = "Řešení úloh 10.1 až 10.3. Od prvního commitu a pushnutí po větev, sloučení a vyřešení konfliktu."
date = 2026-12-12

[extra]
related_subject = "psp"
+++

Příkazy jsou pro PowerShell, Git a .NET SDK. Začni v nové prázdné složce `CviceniGit` mimo ostatní projekty. Všechny tři úlohy používají stejný cvičný repozitář.

## 10.1 První repozitář

Na GitHubu vytvoř prázdný repozitář `CviceniGit` bez předem vytvořeného README. V místní složce spusť příkazy a do řádku `git remote add` dosaď adresu svého cvičného repozitáře.

```powershell
git init -b main
dotnet new console
dotnet new gitignore
Set-Content -Encoding utf8 -LiteralPath Program.cs -Value 'Console.WriteLine("První verze");'
git add -- .gitignore Program.cs '*.csproj'
git commit -m "Založit konzolový projekt"
git remote add origin "https://github.com/TVUJ-UCET/CviceniGit.git"
git push -u origin main

Set-Content -Encoding utf8 -LiteralPath Program.cs -Value 'Console.WriteLine("Druhá verze");'
git add -- Program.cs
git commit -m "Upravit úvodní text"
git push
git log --oneline
```

Pokud Git požádá o identitu autora, v cvičném repozitáři nastav `git config user.name` a `git config user.email` se svými údaji. `-u` při prvním odeslání propojí místní `main` se vzdálenou větví. `git log` ukáže dva commity a na GitHubu bude vidět text druhé verze. [GitHub Docs – vzdálené repozitáře](https://docs.github.com/en/get-started/git-basics/managing-remote-repositories)

## 10.2 Branch

Přidej sčítání na nové větvi. Před sloučením zkontroluj výpis programu a stav aktuální větve.

```powershell
git switch main
git pull --ff-only
git switch -c feature-kalkulacka
Set-Content -Encoding utf8 -LiteralPath Program.cs -Value 'Console.WriteLine($"Součet 2 + 3 = {2 + 3}");'
dotnet run
git add -- Program.cs
git commit -m "Přidat sčítání"
git push -u origin feature-kalkulacka
git switch main
git merge --ff-only feature-kalkulacka
git push origin main
git log --oneline --graph --all
```

Při úspěšném `--ff-only` se `main` posune na commit z vedlejší větve. Na hlavní větvi pak `dotnet run` vypíše `Součet 2 + 3 = 5`. [Dokumentace git merge](https://git-scm.com/docs/git-merge)

## 10.3 Řešení konfliktu

Obě větve založ ze stejné verze `main`. V každé změň stejný řádek na jiný text.

```powershell
git switch main
git switch -c zmena-pozdravu
Set-Content -Encoding utf8 -LiteralPath Program.cs -Value 'Console.WriteLine("Ahoj");'
git add -- Program.cs
git commit -m "Přidat pozdrav"

git switch main
git switch -c zmena-vysledku
Set-Content -Encoding utf8 -LiteralPath Program.cs -Value 'Console.WriteLine("Výsledek je 5");'
git add -- Program.cs
git commit -m "Přidat výsledek"

git switch zmena-pozdravu
git merge zmena-vysledku
git status
```

Při konfliktu Git označí dvě verze stejného řádku. Otevři `Program.cs`, spoj obě sdělení a odstraň značky konfliktu. Tady je jedna možná výsledná podoba.

```csharp
Console.WriteLine("Ahoj");
Console.WriteLine("Výsledek je 5");
```

```powershell
dotnet run
git add -- Program.cs
git commit -m "Vyřešit konflikt v Program.cs"
git status
git log --oneline --graph --all
```

Program vypíše oba řádky. `git status` už nehlásí nesloučené soubory a graf historie ukáže commit se dvěma rodiči.

[Zpět k zadáním](@/psp/23-git-a-tymove-verzovani.md#otazky-k-procviceni)
