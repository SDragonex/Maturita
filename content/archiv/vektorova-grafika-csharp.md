+++
title = "Vektorová grafika v C# – archiv 2026"
description = "Vektorová grafika v C# – výklad, praktický příklad a ověření znalostí."
date = 2026-09-09
path = "psp/26-vektorova-grafika-csharp"
template = "page.html"
[extra]
author = "Dany Chaker"
archive = true
+++

Vektorová grafika byla v archivu IT pro rok 2026 samostatným tématem. Aktuální podklady od vyučující jsou v [seznamu okruhů programování](@/posts/site-a-programovani.md#programovani-v-c).

## Co vysvětlit u zkoušky

Ve WPF tvoří vektorovou grafiku například Line, Rectangle, Ellipse, Polygon a Path. Shape je UI prvek s vlastnostmi Fill, Stroke a rozměry; Geometry popisuje tvar a Drawing může být lehčí pro větší množství kresby. Canvas umísťuje prvky souřadnicemi, jiné panely slouží pro běžný layout. Souřadnice se obvykle vyjadřují v jednotkách nezávislých na zařízení. Transformace zahrnují posun, rotaci a měřítko; pořadí jejich skládání ovlivňuje výsledek. RenderTransform mění vykreslení bez stejného přepočtu layoutu jako LayoutTransform. Hit testing zjišťuje zásah myší do prvku.

## Praktický příklad

V Canvas vytvoř obdélník a elipsu s různým Fill a Stroke. Umožni výběr a posun tvaru. Potom změň měřítko zobrazení a ověř souřadnice myši i šířku obrysu. Pro větší množství tvarů zvaž vhodnější kreslicí reprezentaci.

## Časté chyby

Zvětšení vektorového tvaru a bitmapy má jiné důsledky. Pevné souřadnice plátna neřeší automaticky responzivní formulář.

## Otázky k procvičení

Jak se liší Shape a Geometry? Proč záleží na pořadí posunu a rotace?

<details>
<summary>Kontrola odpovědi</summary>

Shape je UI prvek, Geometry popisuje geometrii. Transformace se skládají a obecně nejsou zaměnitelné.

</details>

## Samostatný úkol

Zpracuj uvedený příklad bez čtení výkladu. Potom změň jeden vstup nebo podmínku a vysvětli, co se změní ve výsledku. Ulož výstup a připoj krátké zdůvodnění svého postupu.

## Zdroje a platnost

[Školní PDF pro rok 2026](../../MZ-IT.pdf) · [Odborné zdroje](@/posts/odborne-zdroje.md)
