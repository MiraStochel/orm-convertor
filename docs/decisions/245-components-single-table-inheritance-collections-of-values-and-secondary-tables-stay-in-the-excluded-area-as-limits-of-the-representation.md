# 245 — Komponenty, dědičnost v jedné tabulce, kolekce hodnot a sekundární tabulky zůstávají ve vyňaté oblasti jako mez reprezentace

Datum: 2026-12-14
Stav: platí
Požadavky: F7, F9, F10, F11, S1
Podklad: rozhodnutí [001](001-entity-reference-by-name.md), [006](006-flat-composite-key-rendering.md), [030](030-scope-of-version-1-0.md), [048](048-a-fact-with-no-place-in-the-model-is-a-loss.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [177](177-a-property-of-an-excluded-construct-leaves-the-model-and-ef-core-does-not-map-a-navigation-without-a-principal-key.md), [230](230-an-entity-remembers-the-members-that-left-the-model-and-states-a-row-source-other-than-its-table-and-a-query-over-either-is-refused.md)

## Kontext

Vyňatá oblast mapování (rozh. 030, `subset.md` 2.1) drží čtyři konstrukce, u kterých srovnání s jazykovým modelem (2026-12-08) doložilo správný překlad do konstrukce cíle:

| Konstrukce | Zdroje | Doložený překlad |
|---|---|---|
| komponenta | NHibernate `<component>`, JPA `@Embedded`, EF Core `[Owned]`, `[ComplexType]` | rozpuštění do sloupců vlastníka (Dapper, EF Core) nebo protějšek cíle (`<component>` ↔ `@Embedded`) |
| dědičnost v jedné tabulce | `<subclass>`, `@Inheritance(SINGLE_TABLE)`, TPH konvencí EF Core | diskriminátor v cíli; v SQL podmínka nad sloupcem diskriminátoru |
| kolekce hodnot | `@ElementCollection`, `<set><element>` | kolekce hodnot cíle; v SQL join na tabulku kolekce |
| sekundární tabulka | `@SecondaryTable` s `@Column(table)`, `<join>` | `<join optional>` (reference neměřená) |

Nástroj se u všech čtyř chová podle rozh. 177 a 230: prvek se hlásí `Loss`, vlastnost, kterou mapuje, z modelu odchází, a dotaz, který ji jmenuje nebo stojí nad podtřídou, se odmítá (`Failure`). Katalog podmnožiny důvod uváděl jako „model nese jen plochou třídu", což je pravdivý popis mezireprezentace, ne nemožnost překladu — rozh. 177 to samo říká („zamítáme zde, ne navždy").

Otázka je, zda některou z nich podmnožina přijme teď.

## Zvažované varianty

1. **Přijmout všechny čtyři protějškem cíle.** Model by nesl hodnotový typ uvnitř třídy, hierarchii s diskriminátorem, tabulku hodnot bez identity a druhou tabulku za jednou třídou. Každý ze čtyř pojmů by muselo šest builderů entity psát nebo hlásit a tři čtečky dotazů číst v cestách (`c.ShipTo.City`, dotaz nad podtřídou, `member of`, sloupec druhé tabulky). Dapper a MyBatis protějšek nemají pro žádný; EF Core v datových anotacích pro dědičnost s vlastním diskriminátorem a pro sekundární tabulku také ne (jen fluent API, které cíl nepíše, rozh. 132).

2. **Přijmout rozpuštěním do toho, co model nese** — komponentu jako vlastnosti vlastníka (precedent plochého klíče, rozh. 006), podtřídu jako plochou entitu nad tabulkou kořene s podmínkou diskriminátoru v každém dotazu, kolekci hodnot a sekundární tabulku jako syntetizovanou entitu se vztahem (precedent spojovací entity, rozh. 005). Mapování cíle by pak nebylo mapováním zdroje: třída konzumenta ztratí tvar (`c.ShipTo.City` → `c.ShipToCity`), načtení podtřídy přes entitu by bez podmínky vrátilo řádky sourozenců, a jména rozpuštěných vlastností a syntetizovaných entit by nástroj vymýšlel.

3. **Nepřijmout a říct, čím to je.** Konstrukce zůstávají ve vyňaté oblasti; katalog a věty záznamů uvádějí, že jde o mez reprezentace, pro kterou překlad existuje, ne o konstrukci bez překladu.

## Rozhodnutí

**Volíme variantu 3.**

Rozhodují tři důvody, každý proti jedné z variant přijetí:

- **Rozpuštění mění, co entita čte a jak vypadá.** Mapování je artefakt, který konzument převezme a přes který čte i zapisuje (F7, F9). Dotazové konstrukce, které jsme přijali rozh. 241 až 244, se přepisují do tvaru, který vrací tytéž řádky a nic dalšího nemění; rozpuštěná komponenta mění tvar třídy v kódu konzumenta a plochá podtřída bez diskriminátoru v mapování čte při načtení entity řádky, které zdroj nečte. To je jiný druh změny než přepis dotazu a pravidlo „řádky tytéž" (rozh. 053) by pro mapování neplatilo.
- **Protějšek cíle potřebuje nový pojem v modelu pro každou ze čtyř konstrukcí** a práci v každém z šesti builderů a tří čteček dotazů. Invariant plochého modelu (rozh. 001, 030) by padl čtyřikrát, pokaždé s vlastní maticí „cíl vyjádří / nevyjádří", a dvě z měření, na která by se rozhodnutí muselo opřít (čtení sekundární tabulky vnějším joinem, hodnota diskriminátoru TPH konvencí), nemáme.
- **Odmítnutí je dnes poctivé a úplné.** Od rozh. 177 a 230 žádný z případů nevrací jiné řádky ani artefakt, který cíl odmítne: prvek se hlásí, vlastnost odchází a dotaz nad ní se odmítá jménem. Vyňatá oblast je hranice záruk, kterou rozh. 030 vymezilo předem, ne vada.

Co se mění, je znění: `subset.md` 2.1 uvádí u těchto konstrukcí důvod „mezireprezentace je nenese; překlad do konstrukce cíle existuje" místo věty, která zněla jako nemožnost, a otevřená položka, která rozhodnutí žádala, mizí. Přijetí komponenty rozpuštěním zůstává nejlevnějším dalším krokem, pokud se hranice vyňaté oblasti bude posouvat; vyžádá si vlastní rozhodnutí s měřením jmen sloupců, která každý ze tří zdrojů pro vnořený typ odvozuje.

## Důsledky

- **Chování se nemění.** Záznamy `Loss` a `Failure` podle rozh. 177 a 230 platí dál.
- **Dokumentace.** `subset.md` 2.1 (důvod a druh hranice), `open-items.md` (položka mizí).
- **Kód a testy.** Žádné.
