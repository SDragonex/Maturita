+++
title = "10. Verzování a týmová spolupráce"
description = "Git, GitHub, GitHub Desktop, větve a konflikty. Tři cvičení s vlastní verzovanou aplikací."
date = 2026-12-12
updated = 2026-12-12
weight = 23
slug = "git-a-tymove-verzovani"
[extra]
author = "Dany Chaker"
cislo = 23
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Git zaznamenává historii. GitHub hostuje vzdálené repozitáře. `git init` založí místní repozitář a `git clone` zkopíruje vzdálený repozitář včetně historie. Commit zaznamená změny připravené přes `git add`.
- `git push` odesílá místní commity na vzdálený server. `git fetch` stáhne informace o vzdálených změnách. `git pull` je stáhne a podle nastavení je začlení do aktuální větve. `git status` ukáže stav pracovních souborů, `git log` historii.
- Větev označuje samostatnou linii práce, `git switch` mění aktuální větev a `git merge` spojuje změny. Při konfliktu rozhodne autor, jak má společná verze vypadat, otestuje ji a zaznamená vyřešení.
- `.gitignore` slouží například pro `bin/`, `obj/`, `.vs/` a místní nastavení. Už sledované soubory samotné pravidlo z historie neodstraní. V týmu pojmenovávej commity podle změny a u pull requestu popiš, co jsi ověřil. GitHub Desktop nabízí grafické ovládání stejných základních operací.

## Praktický příklad

V cvičném repozitáři s prvním commitem vytvoř větev z aktuální `main`. Po úpravě `Program.cs` zkontroluj rozdíl a spoj otestovanou funkci s `main`.

```shell
git switch main
git switch -c feature-kalkulacka
git diff
git add Program.cs
git diff --staged
git commit -m "Přidat sčítání do kalkulačky"
git switch main
git merge feature-kalkulacka
git log --oneline --graph --all
```

GitHub Desktop umožňuje změnit větev v nabídce aktuální větve, prohlédnout rozdíly v Changes a přepnout na History pro ověření výsledku.

## Časté chyby

Zkontroluj aktuální větev před commitem a cílovou větev před sloučením. Při konfliktu projdi obě změny a odstraň značky `<<<<<<<`, `=======` a `>>>>>>>` až při sestavení výsledné verze. Po `git add` znovu zkontroluj `git status`.

## Otázky k procvičení

### 10.1 První repozitář

Založ cvičný repozitář na GitHubu pro jednoduchou C# aplikaci. Vytvoř projekt, zaznamenej první commit a odešli jej. Změň program, udělej a odešli druhý commit a v historii ukaž rozdíl.

[Příkazy a očekávaný výsledek pro úlohu 10.1](@/posts/git-cviceni-reseni.md#10-1-prvni-repozitar)

### 10.2 Branch

Na větvi `feature-kalkulacka` přidej novou funkci, udělej commit, větev odešli na GitHub a sluč ji do hlavní větve. Na hlavní větvi ověř, že funkce funguje.

[Příkazy a očekávaný výsledek pro úlohu 10.2](@/posts/git-cviceni-reseni.md#10-2-branch)

### 10.3 Řešení konfliktu

Z jednoho commitu odvoď dvě větve a v každé jinak změň stejný řádek. Při sloučení sestav správný výsledek, spusť program a dokonči merge. Ukaž, jak výsledek poznáš v historii.

[Příkazy a očekávaný výsledek pro úlohu 10.3](@/posts/git-cviceni-reseni.md#10-3-reseni-konfliktu)

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).

[Dokumentace Gitu](https://git-scm.com/docs) · [GitHub Desktop](https://docs.github.com/en/desktop)
