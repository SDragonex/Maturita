# Protokol ověření

## Kontrola veřejného webu a místních úprav k 13. 12. 2026

Na GitHub Pages běžel commit `ade61be`. Všech 190 adres ze sitemap vrátilo HTTP 200. Šlo stáhnout 52 PDF a čtyři ZIPy. Devět scénářů v Chromiu prošlo. Na mobilu i počítači fungovalo hledání, návrat do filtrovaného katalogu, odkazy na procvičování a tisk pracovních listů. Při blokovaném úložišti se dialog Vzhled neotevřel. [Veřejný web](https://sdragonex.github.io/Maturita/) · [Běh GitHub Actions](https://github.com/SDragonex/Maturita/actions/runs/49141806420)

Místní úpravy opravily dialog Vzhled, odkazy v rozcestníku a u Revizora a odstranily animaci, která po načtení schovávala obsah. Kontrola všech 194 výstupních HTML souborů potvrdila, že jméno autora zůstalo v patičce a v části O projektu. Opakované kredity se neobjevily ani v textu 52 kontrolovaných PDF.

Produkční sestavení, místní náhled i sestavení v kořeni prošly včetně kontroly 169 studijních stránek, odkazů, vyhledávacího indexu a 25 testů Pythonu. V místním náhledu prošlo všech deset scénářů v Chromiu včetně nového testu dialogu Vzhled. Znovu se ověřilo 33 konzolových a sedm WPF úloh, oba příklady SQLite, tři postupy v Gitu a uložení a opětovné načtení dat ve WPF CRUD.

Změny jsou zatím místní. Aktualizované akce GitHub Pages čekají na první vzdálený běh. Školní soubory pro rok 2027 vracely HTTP 403, takže otevřené termíny, kritéria a rozdíly v seznamech zůstávají k ověření.

## Řešené příklady C# k 13. 12. 2026

[Přehled příkladů a archivů](../content/posts/resene-priklady-csharp.md) zahrnuje 45 nových řešení k zadáním od vyučující. U úlohy 9.3 je samostatný projekt CRUD. Sedm herních úloh zůstává k ověření v Unity.

- Konzolový projekt sestavený ze ZIPu v .NET 10 prošel u všech 33 úloh. Kontrola zahrnovala chybné vstupy, dělení nulou, prázdné kolekce a načtení známek po novém spuštění.
- Projekt WPF ze ZIPu prošel ve skutečném okně u všech sedmi úloh. Ověřené jsou obsluhy tlačítek, validace formulářů, změny vazeb i aktualizace zobrazených součtů.
- V SQLite prošly oba skripty včetně sedmi sad výsledků a kontroly cizího klíče.
- Postup Gitu prošel v izolovaném cvičném repozitáři s místním vzdáleným repozitářem. Ověřily se počáteční commity, odeslání obou větví, sloučení a skutečný konflikt s následným merge commitem.
- Sestavil se místní náhled i produkční výstup. V Chromiu prošlo všech 42 rozbalovacích řešení, tři odkazy na postupy Gitu, vyhledání přehledu a stažení všech tří archivů. Rozbalení kódu fungovalo klávesnicí i bez JavaScriptu při šířce 390 px.

## Řešení úlohy 9.3 WPF a SQLite k 12. 12. 2026

[Projekt evidence studentů](../content/posts/wpf-sqlite-crud.md) byl sestaven ze ZIPu v .NET 10. V běžícím okně prošlo přidání, načtení, úprava i smazání. Ověřen je neplatný věk, prázdné jméno, shodná jména s odlišným ID, příjmení s apostrofem, odmítnutí i potvrzení smazání a data po novém spuštění. Úprava dříve vybraného, mezitím smazaného řádku zachovala nově vložený záznam.

Prošlo produkční sestavení, místní náhled, kontrola odkazů a 25 testů Pythonu. V Chromiu byly při šířkách 390 a 1440 px ověřeny cesta ze zadání a zpět, rozbalení kódu a stažení stejného ZIPu, ze kterého se sestavila ověřená aplikace. Řešení se zobrazilo i ve výsledcích vyhledávání.

Ověření herních úloh v režimu Play je odložené. Místní prostředí nemá Unity Editor a cloudový běh by vyžadoval projekt v Unity Build Automation s připojením ke zdrojům. [Unity – připojení zdrojového repozitáře](https://docs.unity.com/en-us/build-automation/get-started-with-build-automation/connect-your-version-control-system)

## Programování a dokumentace maturitní práce k 12. 12. 2026

Obě strany přehledu MO27 od vyučující byly zkontrolovány. Názvy a pořadí všech 13 okruhů i číslování a názvy 53 dodaných úloh odpovídají podkladům. Přehled určuje pořadí programování. Úplný rozpis a číslování IT4 čekají na kontrolu školního PDF. Dokumentace maturitní práce používá strukturu a styly ze vzoru pro IT s titulní stranou „Brno 2025“.

- Prošlo 25 testů Pythonu a úspěšně se sestavila produkční verze i lokální náhled. Kontrola odkazů ověřila kotvy a přesměrování. Obě sestavení vytvořila 24 PDF rozborů a 24 PDF pracovních listů.
- V Chromiu prošlo 9 stávajících scénářů. Na šířkách 390 a 1440 px byla navíc ověřena nová část katalogu, všech 13 okruhů s 53 zadáními, pořadí stránek, návrat s filtrem a dřívější adresy. Globální hledání otevřelo nové téma SQL.
- V .NET 8 byly přeloženy a spuštěny konzolové ukázky k základům, cyklům, polím, třídám, dědičnosti, výjimkám a kolekcím. Ve WPF se ověřilo přihlášení s testovacími údaji a změny hodnoty počítadla v navázaném `TextBlock`. U SQL prošla tvorba tabulky, vložení dat a parametrizované čtení z C#.

Po této kontrole zůstaly k ověření herní scénáře v Unity a úplné řešení úlohy CRUD ve WPF.

## Školní podklady pro maturitu 2027

Kontrola proběhla **12. 12. 2026**. Indexovaná verze oficiální stránky školy uváděla písemné práce z ČJL a AJ v dubnu 2027. Přesné dny písemek, ústních zkoušek a obhajob IT4A a IT4B zůstávaly otevřené. Škola avizovala zveřejnění kritérií nejpozději v březnu. CERMAT a metodiku MŠMT šlo otevřít přímo. [Rozpis SŠTE Brno](https://www.sstebrno.cz/pro-studenty/maturity/) · [Kalendář CERMAT](https://maturita.cermat.gov.cz/menu/maturitni-zkouska/maturitni-kalendar.html) · [Metodika MŠMT](https://msmt.gov.cz/media/wp-content/uploads/2026/09/metodika-vyhl.-177_podzim2026.pdf)

Přímá stránka školy a všechny čtyři nové školní PDF odkazy vrátily HTTP 403. Přístup k dokumentům je potřeba pro ověření roku, oboru a případné třídy, forem zkoušek, názvů a počtů témat i podoby seznamu četby. [Originály a rozpis toho, co zbývá ověřit](../content/posts/jak-maturita-funguje.md#skolni-podklady-a-archiv)

V archivu je seznam četby označen **2025/2026** a podklady AJ a IT uvádějí **jaro a podzim 2026**. Archiv IT má v záhlaví obor **18-20-M/01 Informační technologie**. U níže uvedených pracovních listů se vydání i překlad liší od údajů na první straně archivního seznamu. [Archiv četby](../static/MZ-KNIHY.pdf) · [Archiv AJ](../static/MZ-AJ.pdf) · [Archiv IT](../static/MZ-IT.pdf)

| Dílo | Školní archiv 2025/2026 | Vydání použité v pracovním listu na webu |
|---|---|---|
| Lakomec | Artur, 2008, V. Mikeš | Městská knihovna v Praze, 2012, Jaroslav Vrchlický. [Pracovní list](../content/cjl/06-lakomec.md#cvicny-pracovni-list) |
| Romeo a Julie | Atlantis, 2006, M. Hilský | Městská knihovna v Praze, druhé elektronické vydání 2020, Josef Václav Sládek. [Pracovní list](../content/cjl/08-romeo-a-julie.md#cvicny-pracovni-list) |

Při místní kontrole prošlo produkční sestavení, sestavení v kořeni a náhled v podcestě. Sestavení ověřila 169 studijních stránek a místní odkazy. Prošlo 23 jednotkových testů a 9 scénářů v Chromiu včetně hledání, návratu z knihy, tisku katalogu a mobilní navigace.

## Starší ověření ze září 2026

Kontroly proběhly **9.–10. 9. 2026** na Windows v místním pracovním stromu. Web se připravuje pro jaro a podzim 2027. Technická kontrola a věcná revize jsou evidované odděleně.

## Technická kontrola

Prostředí: Python 3.14.5, Zola 0.23.4, Pagefind 1.5.2. CI používá Python 3.12 a Node.js 22; vzdálený GitHub workflow zde nebyl spuštěn.

| Kontrola | Výsledek |
|---|---|
| Jednotkové testy | **22/22 prošlo**: matematika, odkazy, fragmenty, konfigurace hledání, sousední témata a ochrana výstupních složek |
| Obsah | **169 stránek**: AJ 20, ČJL 97, ASW 26, PSP 26; čísla, metadata, povinné části, odkazy a pokrytí rozcestníky v pořádku |
| Produkční sestavení | `py -3 scripts/build.py` prošlo pro `https://sdragonex.github.io/Maturita` |
| Zola | Kontrola vnitřních odkazů a sestavení bez chyby; externí odkazy se hromadně neověřují |
| Pagefind | **179 indexovaných stránek**, jazyk `cs`; zahrnuje také rozcestníky a průvodce |
| Výstupní HTML | Lokální soubory, fragmenty, čeština, konfigurace hledání a sousední témata v pořádku |
| Kořen webu | Sestavení a validátor prošly pro `http://127.0.0.1:8766` |
| Podcesta | Sestavení a validátor prošly pro `http://127.0.0.1:8765/Maturita` |
| PDF přes HTTP | Všechny tři soubory vracejí HTTP 200, `application/pdf` a úvodní signaturu PDF |
| Kontrola změn | `git diff --check` po úpravě zápisu zalomení v AJ bez chyb |

Pagefind očekávaně vynechává přesměrovací dokument `posts/page/1/` bez obalu HTML a upozorňuje, že pro češtinu nepodporuje stemming. Hledání bez diakritiky funguje; automatické spojování všech tvarů českých slov tím není zaručeno.

## Prohlížeč

Místní náhled byl zkoušen v prohlížeči Codex při šířkách 1280, 390 a 320 px. U kontrolovaného článku PSP, úvodu a seznamu 97 knih nebyl zjištěn vodorovný přesah dokumentu:

- Pod `/Maturita/` hledání `EtherChannel` a Enter otevřely PSP 10 se správnou adresou.
- V kořeni webu hledání `rimanka` našlo *Moravia, A.: Římanka* a Enter otevřel příslušnou stránku.
- Neexistující heslo zobrazilo české oznámení bez výsledků. Escape zavřel nabídku hledání.
- Mobilní panel převzal zaměření a znepřístupnil podklad; Escape jej zavřel s návratem zaměření na původní tlačítko.
- Na PSP 10 fungovalo odkrytí odpovědi a odkaz na PDF vedl do správné podcesty. Dostupnost PDF je doložena také kontrolou HTTP.
- Na počítači jsou přímo dostupné předměty v postranním panelu. Kontrolován přepínač motivu a zachování volby po obnovení.

Zkouška odhalila a oprava odstranila načítání `/pagefind/` místo `/Maturita/pagefind/`. `pagefind-config` nyní výslovně nastavuje `bundle-path` a `base-url` včetně závěrečného lomítka; validátor obě hodnoty kontroluje. Opraven byl také obrácený směr sousedních témat, úzké mobilní hledání a chybějící přístupný popisek vstupu.

Nejde o audit každé stránky na všech zařízeních ani o úplný audit přístupnosti. Tisk a vykreslení PDF v různých prohlížečích nejsou tímto potvrzeny.

## Obsahová revize

Všech 169 témat má studijní text. Automatický validátor potvrzuje strukturu a pokrytí, **nikoli správnost každého tvrzení**. Literární stránky jsou stručné přehledy pro další práci s četbou. Samotné zadání odborného příkladu nedokládá úspěšnou laboratorní zkoušku; konkrétně spuštěné ukázky mají samostatný záznam níže.

Cíleně bylo redakčně přečteno **37 přehledů**:

- ČJL: 4, 14, 15, 16, 24, 29, 39, 47, 49, 50, 55, 61, 65, 69, 79, 83, 88, 90, 91, 96.
- PSP: 3, 6, 7, 8, 10, 14, 17, 18, 19, 20, 21, 22, 23.
- ASW: 17, 22, 24, 25.

Externí zdroje byly cíleně použity pro šest oprav nebo zpřesnění; odkazy jsou u příslušných textů:

| Stránka | Oprava nebo zpřesnění |
|---|---|
| ČJL 15 | Posloupnost Tomanovy cesty podle úplného textu a rozlišení balady od sbírky |
| ČJL 69 | *Šlépěje* patří do Povídek z jedné kapsy; odstraněna záměna se *Šlépějí* z Božích muk |
| PSP 7 | Síťový prefix nezávisí jen na shodě prvních oktetů; příklad dvou `/26` a poznámka k `/31` |
| PSP 10 | LACP vyžaduje alespoň jednu stranu `active`; odlišen statický režim `on` |
| PSP 21 a 22 | Správné `INotifyPropertyChanged`, rozlišení události a aktualizace vazby; opraveno vykreslení generických typů |

Tento vzorek nemá potvrzení každé věty z primárních zdrojů. Zbývá systematická revize podle konkrétních vydání, provedení IT úkolů v určeném prostředí a soustavná jazyková revize AJ.

## Platnost a zbývající vstupy

Průvodce uvádí kontrolu oficiálních zdrojů k **9. 9. 2026**. Jarní interval 3.–6. 5. 2027 dokládá sdělení MŠMT; neurčuje den a čas jednotlivých předmětů. Školní dokumenty uložené v projektu jsou z roku 2026. Přesné podzimní termíny, školní rozpis, kritéria a platnost seznamů pro 2027 zatím nejsou doloženy.

Chybí osobní seznam 20 knih a schválené zadání maturitní práce. U nejednoznačných výborů a cyklů musí škola potvrdit rozsah. Nová verze nebyla publikována; protokol dokládá místní sestavení.

## Úpravy vzhledu a podkladů — 10. 9. 2026

Tento záznam se týká odstranění odběrů, tmavšího motivu, filtrů seznamů a metodiky podle nově dodaného PDF. Dřívější obsahová revize výše se tím nerozšiřuje.

| Kontrola | Výsledek |
|---|---|
| `py -3 scripts/build.py` | Úspěšné produkční sestavení pro `https://sdragonex.github.io/Maturita` |
| `py -3 scripts/build.py --preview` | Úspěšný náhled pod `/Maturita/` |
| `py -3 scripts/build.py --base-url http://127.0.0.1:8766 --output-dir temp/root-site` | Úspěšné sestavení v kořeni webu |
| Kontroly v sestavení | 22 úspěšných testů, 169 studijních stránek, Zola check/build, Pagefind (179 indexovaných stránek) a validátor místních odkazů |
| `node --check static/js/study.js` a `git diff --check` | Bez chyb |
| Odstranění odběrů | V žádném ze tří výstupů nejsou `atom.xml`, `rss.xml`, `feed.json` ani HTML odkazy na ně; konfigurace má `generate_feeds = false` |
| HTML bez spuštění JavaScriptu | Všechny rozcestníky obsahují původní počty 20 / 97 / 26 / 26 položek, tabulky ani řádky nejsou skryté; skrytý je pouze neaktivní filtr |
| Nové PDF přes HTTP | HTTP 200, `application/pdf`, 91 691 bajtů, signatura PDF a shodný SHA-256 s dodaným souborem |
| Rozbory knih | `git diff --name-only -- content/cjl` je prázdný; texty všech 97 rozborů nebyly v této etapě upraveny |

V prohlížeči Codex v náhledu pod `/Maturita/` byly ověřeny tyto případy:

- Literatura: `capek` vrací tři knihy, `capek bila` jednu; název `1984` vrací Orwellovu knihu č. 53 a číslo `6` jen Lakomce č. 6. Kategorie 19. století vrací 26 položek; její kombinace s Čapkem zobrazí českou zprávu bez výsledků. Zrušení filtru obnoví všech 97 knih.
- Odkaz „Přejít k seznamu“ umístí filtr pod horní navigaci. Skok z obsahu na kategorii skrytou filtrem obnoví seznam a odhalí cíl odkazu.
- AJ: `housing` vrací jedno téma z 20. ASW: `blender` vrací tři témata z 26. PSP: kategorie C# vrací 13 témat; následné číslo `21` jedno téma, které lze otevřít.
- Článek PSP 21 zobrazuje `21 z 26` a označuje aktivní předmět v navigaci. Globální hledání `EtherChannel` a Enter otevřou PSP 10 na správné adrese.
- Tmavé pozadí má vypočtenou barvu `rgb(11, 12, 14)`; přepnutí na světlý motiv vrátí bílou a tmavý motiv se zachová po přechodu na jinou stránku. Kontrolována také stránka 404 bez odkazů odběrů.
- Při šířce 320 px se ovládání filtru skládá pod sebe, kategorie se vejde do stránky a kombinace slov vrací správný výsledek. Dokument nemá vodorovný přesah. Kontrolováno také zobrazení na počítači.

Zdrojové PDF bylo přečteno včetně členění částí a označení **© 2014 CZVV, verze 1.0**. Metodika přebírá jeho osnovu, nepřipisuje mu termíny, bodování ani potvrzenou platnost pro rok 2027. Úprava osnovy jednotlivých rozborů zůstává výslovně odložená.

Tiskové CSS nyní vynucuje světlý motiv a ponechává počet výsledků, aby filtrovaný tisk nepůsobil jako úplný seznam. Tiskový dialog, vícestránkový výstup a automatické rozbalení odpovědí nebyly ověřeny. Stejně tak nejde o úplný audit přístupnosti, všech mobilních zařízení ani o nové vzdálené nasazení.

## Řešené odborné příklady — pokračování 10. 9. 2026

Rozšířeny byly pouze PSP 7 a PSP 21. Číslování a informace o nepotvrzených školních podkladech 2027 zůstaly zachovány.

| Téma | Provedené ověření |
|---|---|
| PSP 7: IPv4 | Přesný blok Pythonu z Markdownu spuštěn v Pythonu 3.14.5; výstup automaticky porovnán s článkem. Ověřeny masky, síť, broadcast, rozsahy a 62 hostitelských adres pro oba `/26`. Další výpočty prověřily úkol `.190/.194`, změnu na `/24`, čtyři podsítě a výjimky `/31` a `/32`. |
| PSP 21: kolekce C# | Přesný blok C# z Markdownu přeložen kompilátorem Roslyn ze SDK 10.0.400 s nullable a varováními jako chybami; spuštěn na .NET 10.0.11. Osm řádků výstupu se přesně shoduje s článkem. |
| Varianty C# | Odebrání oznámení změny odstranilo pouze řádek `Vlastnost: Nazev`; změněný název ve slovníku zůstal. Po odebrání knihy z kolekce vrací samostatný slovník `ContainsKey(1) == true`. |
| Nezávislá kontrola textu | Oba rozšířené zdrojové články prošly další kontrolou výpočtů a vysvětlení bez konkrétního nálezu; nejde o plošnou revizi ostatních témat. |

Výchozí `dotnet run` a následný restore s místní konfigurací zastavilo odepřené čtení uživatelského `NuGet.Config`. Pro ověření programu byl proto použit přímo místní `Roslyn/bincore/csc.dll`, referenční sestavení `Microsoft.NETCore.App.Ref/10.0.11/ref/net10.0`, vlastní `runtimeconfig.json` a spuštění výsledné DLL přes `dotnet`. Externí balíčky nebyly potřeba. To dokládá překlad a chování ukázky, nikoli úspěšný průchod NuGet restore v tomto omezeném prostředí. Pracovní soubory a výstupy variant jsou v ignorované složce `temp/overeni-kolekce/`.

Zdroje jsou uvedené přímo u textů: RFC 4632 a RFC 3021, dokumentace Pythonu a Microsoft Learn pro `TryGetValue`, `TryAdd`, `ObservableCollection` a oznámení změny vlastnosti. Síťový výpočet nepotvrzuje konektivitu skutečných zařízení a konzolové události nenahrazují ověření datové vazby v okně WPF.

V prohlížeči byly ověřeny vykreslené generické typy C#, rozbalení očekávaného výstupu a kontrola úkolu IPv4. Záhlaví i metadata změny ukazují `updated = 2026-09-10`. Mobilní kontrola při 320 px odhalila přesah dlouhého nadpisu a širokých tabulek; opraveno zalamováním nadpisů a posunem uvnitř tabulek. Po opravě mají obě stránky šířku dokumentu 305 px při dostupné šířce 305 px, tabulku lze posunout šipkou doprava a kód má vlastní posuvnou oblast. Odstavce a tabulky v rozbalených řešeních mají sjednocené styly. Opět zkontrolován filtr literatury `capek`: tři knihy a bez vodorovného přesahu dokumentu.

Po závěrečných úpravách znovu prošla produkční sestava, náhled pod `/Maturita/` i sestava v kořeni: 22 testů, 169 témat, 179 indexovaných stránek a kontrola místních odkazů. Texty `content/cjl/` zůstávají beze změny. Nové příklady ani úpravy vzhledu nebyly vzdáleně nasazeny.

## Fáze 1, 2, 3, 4 a 5 Redesignu UI — 16. 10. 2026

Implementace proběhla podle `docs/UI-PLAN.md` a interaktivního prototypu `docs/prototypes/studijni-stranka.html`.

| Etapa | Provedené úpravy | Výsledek kontroly |
|---|---|---|
| **Fáze 1: Typografie a čtení** | Sjednocení typografického měřítka v `_variables.scss` (`--reading-size: 1.125rem`, `--reading-line-height: 1.7`, `--reading-max-width: 68ch`), nadpisy H1–H4, teplý papírový světlý motiv (`#f8f7f4`) a AMOLED tmavý motiv (`#0b0c0e`). Odstranění `90vw` a responzivních okrajů z odstavců v `_content.scss`, odstranění pseudo-elementů `#`/`##`/`###` a čárkovaných čar z H2/H3. Modernizace informačních boxů (`Poznámka`, `Tip`, `Důležité`, `Varování`, `Častá chyba`). Ochrana všech tabulek proti horizontálnímu přetečení stránky. | Články Housing (AJ 1), Lakomec (ČJL 6) a PSP 7 mají souvislou typografii bez vodorovného posuvu celé stránky na 320, 390 i 1440 px. |
| **Fáze 2: Rozvržení a orientace** | Převod layoutu z původního procentního floatu (`float: right; width: 58.333%`) na standardní 3-sloupcový grid (`left-rail` 220 px \| čtecí plocha max 68ch \| `right-rail` 200 px) od 1280 px. Kompaktní fixní hlavička (56 px) s dotykovými cíli 44 × 44 px, logem MATURITA, vyhledáváním Pagefind a přepínačem motivu. Zpřístupněný mobilní šuplík (`#sidebar`) s `inert`, otevíracím tlačítkem `menu` a klávesou Escape. Pravý sloupec obsahu (`.right-rail`) na desktopu a rozbalovací `<details class="inline-toc">` pod 1280 px (bez duplicitního odkazu na název tématu). Scroll spy v `study.js` pro aktivní kapitolu. Odsazení skoků pod pevnou hlavičku (`scroll-padding-top: calc(var(--topbar-h) + 1.5rem)`). | 22/22 jednotkových testů OK, 169/169 studijních stránek zkontrolováno, Zola check/build OK, Pagefind 179 indexovaných stránek OK, `check_site.py` bez chyb v náhledu i produkci. Skoky na kotvy nezakrývají nadpis. |
| **Fáze 3: Katalog a hledání** | Samostatná šablona katalogu a styly `_catalog.scss`. Přesun filtru na začátek viewportu před dlouhou metodiku, sbalení školních pravidel do `<details class="catalog-rules">` při zachování viditelného varování o platnosti. Kompaktní řádky katalogových tabulek (`.catalog-table`) s jasnou hierarchií autora (`.catalog-author`) a díla (`.catalog-title`). Obousměrná synchronizace stavu filtru do URL parametrů (`?q=...&cat=...`) přes `history.replaceState` s plnou podporou tlačítka Zpět/Vpřed (`popstate`) a návratu z historie prohlížeče (`pageshow`). Zpřístupněný stav nulového výsledku s tlačítkem pro zrušení filtru. Responzivní chování filtru i tabulek na mobilu bez vodorovného posuvu. | 22/22 jednotkových testů OK, 169/169 témat OK, Zola a Pagefind (179 stránek) bez chyb. Produkční sestavení i náhled `/Maturita/` plně validní. |
| **Fáze 4: Formátování učiva** | Stylový a sémantický systém komponent v `_study-components.scss` a `templates/shortcodes/` (otázka a rozbalovací řešení `.study-solution-block` / nativní `<details>`, řešený příklad `.study-example`, informační boxy `.study-callout` pro Poznámku/Tip/Důležité/Varování/Častou chybu sjednocené s GitHub alerty, dvojjazyčný slovníček `.study-vocab-pair`, modelový projev `.study-speech` s `lang="en"`, literární ukázky `.literary-quote` s citací autora a díla, ochrana tabulek `.table-scroll`, automatické rozbalení a obnova řešení před/po tisku v `study.js`). Vytvořena neindexovaná vzorová stránka `content/posts/vzorova-stranka.md` se všemi prvky a diakritikou pro budoucí ověřování. | 22/22 jednotkových testů OK, 169 studijních stránek OK, Zola check/build OK (182 stránek), Pagefind zachovává přesně 179 indexovaných stránek (vzorová stránka vynechána pomocí `data-pagefind-ignore`). |
| **Fáze 5: Nastavení čtení a tisk** | Implementován přepínač velikosti písma 18 / 20 / 22 px přímo v horní liště i v samostatném přístupném dialogu `#reading-dialog` („Vzhled a čtení“) s volbou světlého / tmavého / systémového motivu a tlačítkem pro obnovení výchozích hodnot. Velikost písma je načítána přímo v `<head>` bez probliknutí a ukládá se do `localStorage` s bezpečným fallbackem. Vytvořen tiskový dialog `#print-dialog` s volbou „Tisk včetně řešení“ vs „Tisk bez řešení“ a u katalogu „Tisk výběru“ vs „Tisk celého seznamu“. Dočasná úprava DOM před tiskem je po dokončení či zrušení dialogu v `afterprint` spolehlivě obnovena. Přímý tisk (Ctrl+P) tiskne kompletní učivo včetně řešení. Vytvořen samostatný tiskový styl `_print.scss` (čisté A4 rozvržení, opakování hlaviček tabulek, zákaz zalomení uvnitř bloků). | 22/22 jednotkových testů OK, 169/169 témat OK, Zola a Pagefind (179 stránek) bez chyb. Produkční sestavení i náhled `/Maturita/` plně validní. |
| **Fáze 6: Sjednocení a kontrola** | Kompletní modernizace domovské stránky (`templates/index.html` a `sass/_home.scss`). Úvodní lišta s kontextem školy/oboru, rychlým přepínačem motivu, tlačítkem „Vzhled“ a odkazem na projekt. Zkrácený Hero blok s vyhledáváním Pagefind, kompaktní upozornění na termíny jarních testů 2027 a platnost podkladů. Přehledná mřížka 4 předmětů (2 sloupce desktop / 1 mobil) s dynamickým počtem položek a odkazem na studijní plán. 3 karty sekundárních zdrojů (Maturitní práce, Jak rozebrat knihu, Odborné zdroje). Čistá patička s autorským kreditem Dany Chaker (SDragonex) a navigací. Odstraněn veškerý nepoužívaný kód starého blogu z `_home.scss`. Přidány responzivní styly stránkování témat `.topic-pagination` (min. 44 px). Zpřístupněny globální dialogy vzhledu a tisku na všech stránkách. Opravena relativní cesta obrázku ve vzorové stránce. Odstraněn `display: block` z tabulek a sjednocen plnohodnotný `display: table; width: 100%` s obalem `.table-scroll`, čímž bylo odstraněno smrštění sloupců a prázdný prostor uvnitř ohraničení. | Kompletní regresní sada úspěšná: 22/22 testů OK, 169 studijních stránek OK, Zola check/build OK (182 stránek, 5 sekcí), Pagefind 179 indexovaných stránek OK. Validována produkce (`public/`), náhled (`temp/preview/Maturita`) i kořen (`temp/root-site`) skriptem `check_site.py`. Nulový vodorovný posuv na 320, 390, 768, 1024 i 1440 px. |




## Opakování kontrol

```powershell
py -3 scripts/build.py
py -3 scripts/build.py --preview
py -3 scripts/build.py --base-url http://127.0.0.1:8766 --output-dir temp/root-site
```

Pracovní logy jsou pouze místně v ignorované složce `temp/`; v repozitáři je tento protokol. Po změně závislostí, šablon či obsahu zopakuj odpovídající kontrolu a zapiš nový výsledek.

[Dokumentace](README.md) · [Plán](PLAN.md) · [Obsah a zdroje](OBSAH.md) · [Údržba](UDRZBA.md)
