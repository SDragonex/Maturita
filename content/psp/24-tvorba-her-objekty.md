+++
title = "11. Tvorba her – herní objekty a prostředí"
description = "Unity v 2D, scény, komponenty, pohyb, animace a kolize. Čtyři úlohy od pohybu po přechod mezi scénami."
date = 2026-12-12
updated = 2026-12-12
weight = 24
slug = "tvorba-her-objekty"
[extra]
author = "Dany Chaker"
cislo = 24
subject = "psp"
status = "study"
+++

## Co vysvětlit u zkoušky

- Herní engine zajišťuje například vykreslování, vstupy, fyziku, scény a běh skriptů. Scéna sdružuje objekty jedné části hry. V Unity má každý `GameObject` transformaci (pozice, rotace, měřítko) a jeho chování doplňují komponenty.
- Ve 2D použij například `SpriteRenderer` pro grafiku, `Rigidbody2D` a `Collider2D` pro fyziku. Čti směr ze vstupu hráče a rychlost ukládej jako nastavení. Při přímé změně transformace násob rychlost časem snímku. U fyzikálního pohybu synchronizuj změny s fyzikálním krokem.
- Pevné kolidery tvoří překážky. Trigger zjišťuje překryv bez fyzického zastavení, což se hodí pro sběratelné předměty a cíle. `Animator` může přepínat klid a chůzi podle parametru rychlosti.
- V projektu odděl scény, skripty, grafiku a prefaby. Prefab dovolí opakovaně použít stejnou sestavu komponent pro předmět nebo překážku. Scény pro načítání přidej do seznamu scén sestavení.

## Praktický příklad

V Unity sestav jednu testovací scénu pro pohyb a kolize. Hráči přidej grafiku, `Rigidbody2D` bez gravitace a `Collider2D`. Ohranič herní plochu zdmi s obyčejnými 2D kolidery. Přidej minci a cíl se zapnutým `Is Trigger`. Skript hráče posílá fyzice zvolený směr a rychlost, skript mince při vstupu hráče předá bod a minci deaktivuje.

V režimu Play zkus do zdi jet přímo i šikmo. Hráč má zůstat uvnitř. Po přejetí mince očekávej jeden bod a žádnou viditelnou minci. Pro cíl stanov ověřitelnou podmínku, například sebranou minci.

## Časté chyby

`Collider2D` a 3D `Collider` používají různé fyzikální systémy. U 2D triggeru potřebuje být alespoň jeden z objektů ve dvojici připojený k `Rigidbody2D`. Při pohybu bez normalizace může být diagonála rychlejší než přímý pohyb.

## Otázky k procvičení

### 11.1 Pohyb hráče

Vytvoř 2D scénu. Ovládej hráče klávesami, dovol nastavit rychlost a omez pohyb na hratelnou plochu. Ověř všechna čtyři ohraničení.

### 11.2 Sbírání předmětů

Rozmísti po scéně více předmětů. Při dotyku s hráčem předmět zmizí a skóre se zvýší. Opětovný průchod stejným místem už bod nepřičte.

### 11.3 Kolize

Přidej hráče, překážky a cíl. Vytvoř průchozí cestu k cíli, při které hráč nedokáže projít přes překážku.

### 11.4 Více scén

Připrav hlavní menu, první úroveň a scénu Konec hry. Po startu načti úroveň a po splnění podmínky načti závěrečnou scénu. Otestuj celý průchod od spuštění projektu.

## Zdroje a platnost

Okruh a zadání vycházejí z podkladů od vyučující [Programování v C#](@/posts/site-a-programovani.md#programovani-v-c).

[Unity – vývoj 2D her](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/2d-game-development)
