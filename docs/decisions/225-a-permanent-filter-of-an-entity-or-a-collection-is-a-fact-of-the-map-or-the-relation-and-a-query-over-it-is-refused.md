# 225 — Trvalý filtr entity je fakt její mapy a filtr kolekce fakt jejího vztahu, u NHibernatu, Hibernatu i EclipseLinku; dotaz nad takovou entitou a dotaz, který takovou kolekci naviguje, se odmítá, filtr se nenese

Datum: 2026-12-10
Stav: platí
Požadavky: F11, F13, S1
Podklad: rozhodnutí [030](030-scope-of-version-1-0.md), [048](048-a-fact-with-no-place-in-the-model-is-a-loss.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [101](101-a-join-along-an-association-path-is-derived-from-the-relation.md), [222](222-a-global-query-filter-of-ef-core-is-a-fact-of-the-entity-and-a-query-over-the-entity-that-does-not-ignore-it-is-refused.md); měření 2026-12-10: NHibernate 5.7.0 spuštěním zdroje nad SQL Serverem (`NHibernate/NHibernateRowsProviderTest`), Hibernate 7.4.5 a EclipseLink 5.0.0 nad SQL Serverem (`hibernate/RowRestrictionClaimsTest`, `eclipselink/AdditionalCriteriaClaimsTest` javové sady); spuštění zdrojů nad daty při srovnání nástroje s jazykovými modely z 2026-12-08

## Kontext

Mapování umí k entitě či ke kolekci přiložit podmínku, kterou framework přidá ke každému čtení, aniž ji dotaz napíše. Změřeno:

| Framework | Konstrukce | Co dělá s dotazem |
|---|---|---|
| NHibernate 5.7.0 | `where` na `<class>` | chybí řádky v každém dotazu nad entitou, i když entita stojí v joinu |
| NHibernate 5.7.0 | `where` na kolekci (`<bag>`, `<set>`, `<list>`, `<map>`) | chybí řádky v každém joinu přes kolekci; táž entita čtená přímo je má |
| NHibernate 5.7.0 | `<filter>` třídy a kolekce | bez zapnutí všechny řádky, po `EnableFilter` jen vyhovující, v dotazu nad entitou i v joinu přes kolekci |
| Hibernate 7.4.5 | `@SQLRestriction` na třídě, `@SoftDelete` | chybí řádky v každém dotazu nad entitou, i v entity joinu |
| Hibernate 7.4.5 | `@SQLRestriction` na kolekci | chybí řádky v joinu přes kolekci |
| Hibernate 7.4.5 | `@Filter` s `@FilterDef` na třídě a na kolekci | bez zapnutí všechny řádky, po `enableFilter` jen vyhovující, v dotazu nad entitou i v joinu přes kolekci |
| EclipseLink 5.0.0 | `@AdditionalCriteria` | chybí řádky v každém dotazu nad entitou, i v entity joinu |

Mezireprezentace podmínku entity ani kolekce nenese. Čtečky dávaly každé z těchto konstrukcí `Loss` u mapování (rozh. 048, plochá třída rozh. 030) a dotazy se vydávaly bez filtru a bez vlastního záznamu: vracely smazané řádky, řádky cizí firmy, uzavřené objednávky. `Loss` přitom podle pravidla 2.12 katalogu podmnožiny slibuje tytéž řádky (rozh. 053, 070). Pro globální filtr EF Core totéž uzavřelo rozhodnutí 222 faktem `EntityMap.RowFilter` a branou šablony; ostatní trvalé filtry nechalo otevřené.

Filtr zapínaný za běhu (`<filter>`, `@Filter`) má navíc to, co filtr EF Core nastavený mimo vstup: zda platí, neříká mapování ani dotaz, ale kód, který relaci otevírá, a ten vstupem být nemusí.

## Zvažované varianty

1. **Ponechat `Loss`.** Zamítáme: dotaz vrací jiné řádky beze slova a záznam u mapování říká o dotazech opak.

2. **Nést filtr a psát ho do cílů.** Mezi NHibernatem a Hibernatem je protějšek jedna ku jedné (`where` ↔ `@SQLRestriction`), pro cíle se SQL a LINQ by to byla podmínka přidaná do každého dotazu nad entitou a do každého joinu přes kolekci. Podmínka je ale úlomek SQL zdroje se jmény sloupců bez aliasu, která by nástroj musel přečíst, svázat s tabulkou a přepsat do jazyka každého cíle; filtr s parametrem (`:company`) by potřeboval hodnotu, kterou nenese žádná jednotka; a filtr zapínaný za běhu nelze nést vůbec, protože vstup neříká, zda platí. Je to nová oblast modelu — podmínka jako fakt mapy s vlastním čtením a šesti zápisy —, tatáž, kterou rozhodnutí 222 pro tuto verzi zamítlo u EF Core. Zamítáme ze stejného důvodu; dvě různé odpovědi na tutéž otázku podle frameworku by navíc byly dva mechanismy tam, kde stačí jeden.

3. **Nést jen filtr bez parametru, filtr zapínaný za běhu odmítat.** Polovina varianty 2 se všemi jejími náklady a s hranicí, kterou by uživatel musel znát. Zamítáme.

4. **Fakt a odmítnutí, jako u EF Core.** Filtr entity zapíše čtečka do `EntityMap.RowFilter`, a brána šablony z rozhodnutí 222 pak beze změny odmítne každý dotaz, který entitu čte — kořen, join, poddotaz i mezivýsledek. Filtr kolekce je fakt vztahu (`Relation.RowFilter`): platí jen pro navigaci, která ho uvádí, ne pro entitu na jejím konci ani pro referenci zpět, a odmítnout se proto má jen dotaz, který kolekci naviguje. To ví parser, ne brána: join odvozený ze vztahu je v modelu týž jako join psaný podmínkou (rozh. 101).

## Rozhodnutí

**Volíme variantu 4. Trvalý filtr entity — NHibernate `where` a `<filter>` na `<class>`, Hibernate `@SQLRestriction`, `@SoftDelete`, `@Filter` a `@Filters` na třídě, EclipseLink `@AdditionalCriteria` — je fakt mapy entity (`EntityMap.RowFilter`) a brána šablony builderu odmítá (`Failure`, `Filtering`) každý dotaz, který entitu čte. Filtr kolekce — NHibernate `where` a `<filter>` na kolekci a na jejím `<many-to-many>`, Hibernate `@SQLRestriction`, `@Filter` a `@Filters` na atributu — je fakt vztahu (`Relation.RowFilter`) a parsery HQL, JPQL a LINQ odmítají (`Failure`, `Join`) dotaz, který vztah naviguje: joinem po asociační cestě, cestou mimo `join` i korelací poddotazu. Filtr se nenese.**

Filtr zapínaný za běhu se odmítá stejně jako stálý: mapování ho deklaruje proto, aby ho relace zapínaly, a vstup, který zapnutí neukazuje, ho tím nevylučuje. Dotaz vydaný bez něj by vracel řádky, které zdroj se zapnutým filtrem vynechá; dotaz vydaný s ním by je vynechal i tam, kde zdroj filtr nezapíná. Ani jeden není překlad.

Záznam `Loss` u mapování zůstává: entita a kolekce bez filtru jsou artefakt chudší o podmínku. Fakt sdílí mapa, takže platí pro dotazy všech jednotek převodu. Dotaz přes kolekci bez filtru nad touž entitou se vydává, stejně jako dotaz, který entitu na konci filtrované kolekce čte přímo.

Nerozhodnuté zůstává oddělení nájemců anotací (`@TenantId` Hibernatu, `@Multitenant` EclipseLinku): změřeno není, a dokud není, vede je `Loss` anotace výrobce.

## Důsledky

- **Model.** `EntityMap.RowFilter` beze změny; `Relation.RowFilter` — fakt jedné strany vztahu, první zápis platí.
- **Kód.** `AbstractEntityBuilder.SetCollectionRowFilter`; zápis v `NHibernateXMLMappingParser` (`RecordClassRowFilters`, `RecordCollectionRowFilters`), v háčku anotací výrobce `HibernateAnnotationReader` a `EclipseLinkAnnotationReader` (`JpaEntityFacts.RowFilter`, `JpaAttributeFacts.RowFilter`, zápis v `JpaMappingWriter`); odmítnutí při navigaci `RelationJoin.Uncarried`, na které se ptají `NHibernateHqlQueryParser`, `JpqlQueryParser` a `LinqQueryParser` všude, kde odvozují join ze vztahu. Orchestrace se nemění (S1).
- **Testy.** Fakty frameworků v testech výše; převod `Combined/RowFilterTest` (třída a kolekce NHibernatu, `<filter>`, anotace Hibernatu a EclipseLinku, dotaz přes nefiltrovanou kolekci).
- **Dokumentace.** `architecture.md` §4 a §5, `subset.md` 2.2 a 2.6.
