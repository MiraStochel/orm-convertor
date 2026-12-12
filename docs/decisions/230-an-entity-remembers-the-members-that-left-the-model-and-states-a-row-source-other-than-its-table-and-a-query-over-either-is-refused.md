# 230 — Člen, který opustil model, si entita pamatuje, a entita čtená přes hierarchii nebo `<subselect>` nese zdroj svých řádků; dotaz, který takový člen jmenuje nebo takovou entitu čte, se odmítá, a vlastnost nad vzorcem odchází z modelu jako člen vyňaté konstrukce

Datum: 2026-12-12
Stav: platí
Požadavky: F11, F13, S1
Podklad: rozhodnutí [030](030-scope-of-version-1-0.md), [048](048-a-fact-with-no-place-in-the-model-is-a-loss.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [177](177-a-property-of-an-excluded-construct-leaves-the-model-and-ef-core-does-not-map-a-navigation-without-a-principal-key.md), [222](222-a-global-query-filter-of-ef-core-is-a-fact-of-the-entity-and-a-query-over-the-entity-that-does-not-ignore-it-is-refused.md), [223](223-a-value-conversion-of-a-property-is-a-fact-of-its-map-and-a-query-that-reads-the-property-is-refused.md), [225](225-a-permanent-filter-of-an-entity-or-a-collection-is-a-fact-of-the-map-or-the-relation-and-a-query-over-it-is-refused.md); měření 2026-12-12: Hibernate 7.4.5 nad SQL Serverem (`hibernate/SubclassRowsClaimsTest` javové sady), NHibernate 5.7.0 spuštěním zdroje nad SQL Serverem (`NHibernate/NHibernateRowsProviderTest`), EF Core 10.0.10 jeho překladem bez spojení (`EFCore/EFCoreHierarchyProviderTest`); spuštění překladů nástroje nad daty při srovnání s jazykovými modely z 2026-12-08

## Kontext

Konstrukce vyňaté oblasti mapování dostává `Loss` u mapování (rozh. 048) a od rozhodnutí 177 vlastnost, kterou mapuje, z modelu odchází. Dotaz převodu, který takovou vlastnost nebo entitu jmenuje, se ale vydával dál, bez vlastního záznamu, a odmítl ho až kompilátor, framework nebo server. Změřeno spuštěním překladů nad daty:

| Konstrukce zdroje | Co vycházelo | Kdo odmítl |
|---|---|---|
| NHibernate `formula`, Hibernate `@Formula` | vlastnost nad sloupcem jména vlastnosti, dotaz ji čte | server: *Invalid column name* |
| JPA `@SecondaryTable` s `@Column(table)` | vlastnost vypuštěna (177), dotaz ji projektuje | NHibernate „could not resolve property“, kompilátor C# |
| dědičnost: `<subclass>`, `@Inheritance`, hierarchie EF Core konvencí | podtřída bez klíče (`Failure PrimaryKey`) nebo nad tabulkou jména třídy, dotaz nad ní vydán | NHibernate „is not mapped“, server, kompilátor |
| NHibernate `<subselect>` třídy | entita nad tabulkou jména třídy | server: *Invalid object name* |
| NHibernate `<natural-id>` se sloupcem jiného jména | vlastnost bez sloupce, dotaz ji čte | server |

Co frameworky s hierarchií dělají, jsme změřili: dotaz nad podtřídou čte v Hibernatu, NHibernatu i EF Core řádky tabulky hierarchie, které diskriminátor podtřídě přiřazuje (u spojené strategie řádky vlastní tabulky spojené s tabulkou báze); dotaz nad bází jedné tabulky čte řádky všechny. Podtřída čtená jako plochá třída je tedy jiná tabulka, nebo žádná.

`Loss` podle pravidla 2.12 katalogu podmnožiny slibuje platný artefakt s týmiž řádky (rozh. 053, 070). Tady artefakt platný není. Tutéž mezeru u filtru entity, převodu hodnoty a cizího klíče mimo klíč uzavřela rozhodnutí 222, 223, 225 a 226 jedním vzorem: fakt v mapě a brána šablony builderu.

## Zvažované varianty

1. **Ponechat.** Zamítáme: nástroj vydá artefakt, o kterém z vlastního modelu ví, že ho cíl nepřijme, a F11 žádá opak.

2. **Nést konstrukce.** Vzorec jako výraz mapy, sekundární tabulku jako join, hierarchii s diskriminátorem. Každá z nich je zvednutí hranice vyňaté oblasti 2 — nová oblast modelu se čtením a šesti zápisy —, kterou rozhodnutí 030 a 177 pro tuto verzi nezvedla; srovnání s jazykovými modely ukazuje, že překlad existuje, ne že ho tato verze nese. Zamítáme zde, ne navždy.

3. **Odmítat každý dotaz nad entitou, která o člen přišla.** Jednoduché, ale přísnější, než je třeba: dotaz, který vypuštěný člen nejmenuje, vrací tytéž řádky a entitu chudší o člen, což je přesně `Loss`. Zamítáme: odmítal by přeložitelné dotazy.

4. **Kontrolu psát do parserů dotazů.** Parsery HQL, JPQL a LINQ jméno vlastnosti znají, ale jsou tři a cesta přes komponentu se v nich odmítá každá po svém. Fakt v mapě a jedna brána šablony platí pro každý zdrojový jazyk i pro nový framework bez práce (S1). Zamítáme ve prospěch varianty 5.

5. **Dva fakty mapy entity a brána šablony.** Entita si pamatuje členy, které z modelu odešly (`EntityMap.ExcludedMembers`, jméno → konstrukce), a nese, odkud zdroj čte její řádky, není-li to tabulka mapy (`EntityMap.RowSource`). Brána odmítne dotaz, který vypuštěný člen jmenuje, a dotaz, který entitu se zdrojem řádků čte.

## Rozhodnutí

**Volíme variantu 5.**

**Člen, který opustil model, si entita pamatuje, a dotaz, který ho jmenuje, se odmítá.** Fáze, která vlastnosti vyňatých konstrukcí z modelu odstraňuje (rozh. 177), zapíše jméno každé z nich a konstrukci do `EntityMap.ExcludedMembers`. Brána šablony builderu odmítne (`Failure`, `Expression`, jménem entity a členu) dotaz, v němž sloupcový operand nad aliasem entity jmenuje takový člen — v projekci, podmínce, klíči, poddotazu i mezivýsledku. Dotaz, který entitu předává celou a člen nejmenuje, se vydává: řádky jsou tytéž, entita je chudší o člen a ztráta u mapování to říká.

**Vlastnost nad vzorcem odchází z modelu jako člen vyňaté konstrukce.** NHibernate `formula` (atribut i prvek `<property>`) a Hibernate `@Formula` čtou vlastnost ze SQL výrazu, ne ze sloupce. Vlastnost ponechaná v modelu vycházela nad sloupcem svého jména, který neexistuje, a s ní neprošlo žádné čtení celé entity. Čtečky ji proto označí jako vlastnost vyňaté konstrukce a platí pro ni vše, co rozhodnutí 177 říká o ostatních: jediná ztráta, člen ve výstupu není. Počítaný sloupec databáze (EF Core `HasComputedColumnSql`) sloupcem je a pravidlo se ho netýká.

**Členy zděděné od třídy, kterou zdroj nemapuje jako entitu, si dědící entita pamatuje stejně.** `@MappedSuperclass` a bázová třída, pro kterou kontext EF Core převodu nejmenuje sadu ani konfiguraci, hierarchii nezakládají: dědící entita čte svou tabulku. Model ale zděděné členy nechává na bázové třídě (rozh. 048), a dotaz, který je nad dědící entitou jmenuje, by vyšel nad členem, který entita nemá. Dědící entita je proto vede mezi vypuštěnými členy a dotaz se odmítá týmž záznamem. Stojí-li nad takovou třídou entita zdroje, hierarchie k dědící entitě vede přes ni a entita nese zdroj řádků jako každá podtřída. Bez kontextu v převodu EF Core neříká, které třídy model drží, a bázová třída převodu se bere za entitu.

**Entita čtená přes hierarchii nebo `<subselect>` nese zdroj svých řádků a každý dotaz nad ní se odmítá.** `EntityMap.RowSource` zapisuje:

| Zdroj | Kdy |
|---|---|
| JPA (Hibernate, EclipseLink) | entita, jejíž `extends` jmenuje jinou entitu převodu, která není `@MappedSuperclass`; kořen s `@Inheritance(strategy = TABLE_PER_CLASS)`, protože dotaz nad ním sjednocuje tabulky podtříd |
| EF Core | třída, jejíž bázová třída je entitou převodu a kontext ji z modelu nevynechává; entita s `UseTpcMappingStrategy()`; entita nad dotazem či funkcí (`ToSqlQuery`, `ToFunction`) |
| NHibernate | třída, kterou jmenuje `<subclass>`, `<joined-subclass>` nebo `<union-subclass>`, vnořený i s `extends`; báze, pod kterou stojí `<union-subclass>`; třída se `subselect` |

Brána odmítá (`Failure`, `Filtering`) před filtrem řádků rozhodnutí 222 a `IgnoreQueryFilters()` ji nezvedá: zdroj řádků není filtr, který dotaz umí vypnout. Bázová entita hierarchie jedné tabulky a spojené strategie se čte dál — její tabulka drží řádky všech tříd, entita je chudší o sloupce podtříd. Dapper a MyBatis třídu nemapují; dědičnost jejich tříd je fakt jazyka a zdroj řádků nezakládá.

**Vlastnost pod `<natural-id>` se čte jako sloupec.** Rozhodnutí 177 ji nechalo sloupcem ploché třídy a mezi nerozhodnutým uvedlo, že parser její sloupcová fakta nečte; vycházela pak bez sloupce. Čtečka mapování čte vlastnosti pod `<natural-id>` jako každou jinou a přirozený klíč nese jako unikátní omezení nad nimi, drží-li jen vlastnosti; ztrácí se, že jde o přirozený klíč.

## Důsledky

- **Model.** `EntityMap.ExcludedMembers`, `EntityMap.RowSource`.
- **Kód.** `AbstractEntityBuilder`: zápis v `DropExcludedMembers`, `SetRowSource`, `StateRowSourceOf` (tvrzení o třídě jménem, čekající na množinu entit), `MarkUnmappedBaseClass`, příznak `mapsHierarchy` u `AddStatedBaseType` a vyhodnocení v `ReportStatedBaseTypes`; brány `GateRowFilters` a `GateExcludedMembers` (`AbstractQueryBuilder`), druhá nad průchodem `ReadColumns`, který sdílí s bránou převodu hodnoty. Čtečky: `NHibernateXMLMappingParser` (vzorec, `RecordClassRowSources`, vlastnosti pod `<natural-id>`), háček anotací výrobce v `HibernateEntityParser` (`@Formula`), `JpaAnnotationReader` a `JpaMappingWriter` (`@Inheritance`, `@MappedSuperclass`), `EFCoreFluentConfigurationParser` a `EFCoreReadingContext.LeavesOut`, háček `MapsHierarchies` sdíleného čtení tříd C# a Javy. Orchestrace se nemění (S1).
- **Změna chování.** Vlastnost nad vzorcem ve výstupu není; dotaz nad podtřídou, nad `<subselect>` a nad vypuštěným či zděděným členem se odmítá, kde se dosud vydával.
- **Testy.** Fakty frameworků v testech výše; převod `Combined/ExcludedMemberQueryTest`.
- **Dokumentace.** `architecture.md` §4, §5 a §7, `subset.md` 2.1, 2.2 a 2.12, `traceability.md` F11.
