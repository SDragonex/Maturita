+++
title = "12. Tvorba her – herní logika"
description = "Skóre, životy, události, stavy hry a testování přechodů. Tři úlohy s herní logikou."
date = 2026-12-12
updated = 2026-12-12
weight = 25
slug = "tvorba-her-logika"
[extra]
author = "Dany Chaker"
cislo = 25
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Herní logika říká, jak se mění stav při vstupu hráče, sběru předmětů nebo kolizi. Sleduje například skóre, životy a režim hry. Z trvalých stavů jako hra a pauza vycházejí pravidla pro povolené akce.
- Odděl pravidla od UI. Při sebrání předmětu herní logika změní skóre, UI zobrazí výsledek. Při dosažení limitu nebo ztrátě posledního života rozhodne logika o konci. Změna scény je jeden ze způsobů, jak výsledek předvést.
- Stav definuj například jako `enum`. Povolené přechody vycházejí z událostí. Z menu spustíš hru, z běžící hry přejdeš do pauzy, výhry nebo prohry a z pauzy se vrátíš do hry. Po konci zůstane výsledek stabilní do restartu nebo návratu do menu.
- V editoru testuj běžný průchod i hraniční situace. Sleduj hodnoty při kolizi a ověř, že se stejná událost nezapočítá víckrát.

## Praktický příklad

Toto jsou přechody pro hru, ve které hráč vyhraje při pěti bodech a prohraje po ztrátě tří životů. V UI aktualizuj skóre a životy po provedení přechodu.

| Před událostí | Událost | Výsledek |
| --- | --- | --- |
| Menu | Start | Hra, skóre 0, životy 3 |
| Hra, skóre 4 | Sebrání předmětu | Výhra, skóre 5 |
| Hra, jeden život | Zásah | Prohra, životy 0 |
| Hra | Pauza | Pauza, hodnoty se zachovají |
| Pauza | Zásah | Pauza, životy se zachovají |
| Pauza | Pokračovat | Hra |
| Výhra nebo prohra | Znovu | Hra, skóre 0, životy 3 |

## Časté chyby

Při trvající kolizi může herní událost přijít opakovaně. Rozhodni, zda má jeden dotek odebrat jeden život, nebo zda má platit časový odstup. Po dosažení konce vypni sbírání a zásahy. Po restartu obnov i předměty, ne jen čísla v UI.

## Otázky k procvičení

### 12.1 Hra na skóre

Rozmísti sběratelné objekty. Po sebrání přičti bod, aktualizuj výpis skóre a po dosažení cíle vyhlás výhru. Ověř přesnou hranici vítězství.

### 12.2 Životy hráče

Nastav tři počáteční životy. Při kontaktu s nebezpečným objektem odečti život. Na nule ukonči hru. Ověř i to, že další kontakt po prohře nezmění výsledek.

### 12.3 Herní stav

Vytvoř menu, běžící hru, pauzu, výhru a prohru. Řiď přechody událostmi a podmínkami. Ověř, že hra jde pozastavit a obnovit a že se po restartu nastaví nový stav.

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).

[Unity – práce se scénami](https://docs.unity.com/en-us/engine/6000.0/manual/working-with-scenes)
