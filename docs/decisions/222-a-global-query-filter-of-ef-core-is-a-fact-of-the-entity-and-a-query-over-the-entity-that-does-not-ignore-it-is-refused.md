# 222 — Globální filtr dotazu EF Core je fakt entity, ať ho uvádí konfigurace, nebo ho prozradí `IgnoreQueryFilters()` v kterékoli jednotce převodu; dotaz nad entitou, který filtr nevypíná, se odmítá

Datum: 2026-12-09
Stav: platí
Požadavky: F11, F13, S1
Podklad: rozhodnutí [030](030-scope-of-version-1-0.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [105](105-a-query-formulates-its-own-demand-on-the-catalog.md), [132](132-ef-core-fluent-configuration-is-read-as-a-bounded-syntactic-subset.md), [185](185-the-name-of-an-ef-core-set-names-the-entity-the-context-of-the-conversion-declares-through-one-reading-context-of-both-passes.md); měření 2026-12-09 proti EF Core 10.0.10 jeho vlastním překladem bez spojení (`EFCore/EFCoreQueryFilterProviderTest`); spuštění zdroje nad daty při srovnání nástroje s jazykovými modely z 2026-12-08 (vstup s filtrem nastaveným mimo vstup: překlad nástroje vracel objednávku cizí firmy)

## Kontext

Globální filtr dotazu EF Core (`HasQueryFilter`) přidá podmínku ke každému dotazu nad entitou, aniž ji dotaz napíše: typicky oddělení nájemců (`o.CompanyId == tenantId`) nebo měkké mazání (`!o.IsDeleted`). Změřeno proti EF Core 10.0.10: filtr stojí v SQL každého dotazu nad entitou, i v poddotazu; `IgnoreQueryFilters()` bez argumentů vypne všechny filtry dotazu, s argumenty (pojmenované filtry EF Core 10) jen jmenované.

Mezireprezentace žádnou podmínku entity nenese. Fluent podmnožina rozhodnutí 132 proto `HasQueryFilter` vede mezi voláními mimo podmnožinu: `Loss` u volání — a dotazy nad entitou se vydávaly bez filtru a bez záznamu, s řádky, které zdroj vynechá. Srovnání s jazykovými modely ukázalo druhou podobu téhož: filtr nastavený mimo vstup (v kontextu, který vstup nenese), jehož existenci vstup prozrazuje jen tím, že jiný dotaz nad touž entitou volá `IgnoreQueryFilters()`. To volání dostalo `Loss`, kde stojí, ostatní dotazy nad entitou vyšly beze slova a vracely řádky cizí firmy. Oba případy porušují pravidlo, na němž stojí `Loss` (`subset.md` 2.12, rozh. 053 a 070): dotaz s jinými řádky se nevydává.

Překážkou je, že nástroj čte jednotky odděleně: dotaz v jedné jednotce neví, co jiná jednotka prozradí o entitě. Mapovací fakta ale sdílí celý převod — a čtení všech dotazů předchází sestavení kteréhokoli z nich (dvě fáze orchestrace kvůli rozhodnutí 105).

## Zvažované varianty

1. **Ponechat.** Zamítáme: dotaz vrací jiné řádky beze slova, a kde filtr stojí přímo ve vstupu, `Loss` u konfigurace říká opak toho, co se s dotazy stane.

2. **`Incompleteness` u každého dotazu nad entitou, artefakt vydat.** Záznam by mez přiznal, ale artefakt by dál vracel jiné řádky; uživatel by filtr musel dopsat sám a každá jiná vada téhož druhu se v nástroji odmítá (070). Druh `Incompleteness` je pro fakt, který lze doplnit a bez něhož výstup jen není úplný — klíč, typ —, ne pro podmínku, bez níž se mění množina řádků. Zamítáme.

3. **Nést filtr v mezireprezentaci a psát ho do cílů.** Filtr je lambda nad entitou s hodnotami z kontextu (`tenantId` je pole kontextu), cíle ho mají v různé podobě (NHibernate `<filter>` se zapíná za běhu, JPA `@Where`/`@SQLRestriction` jen v Hibernatu, Dapper a MyBatis vůbec) a filtr nastavený mimo vstup nástroj nezná ani tak. Je to nová oblast modelu, ne oprava tiché vady. Zamítáme pro tuto verzi.

4. **Filtr jako fakt entity a odmítnutí dotazu.** Mapa entity nese, že ji zdroj filtruje podmínkou mimo reprezentaci (`EntityMap.RowFilter`, text toho, jak to zdroj ukazuje). Fakt zapíše čtení konfigurace u `HasQueryFilter` a čtení LINQ u `IgnoreQueryFilters()` nad kořenem dotazu; šablona builderu pak odmítne každý dotaz, který entitu s takovým faktem čte — kořen, join, poddotaz i mezivýsledek — a sám filtry nevypíná. Dotaz s `IgnoreQueryFilters()` bez argumentů čte všechny řádky u zdroje i v artefaktu a vydá se.

## Rozhodnutí

**Volíme variantu 4. Globální filtr dotazu EF Core je fakt mapy entity (`EntityMap.RowFilter`) — z `HasQueryFilter` v konfiguraci i z `IgnoreQueryFilters()` nad entitou v kterékoli jednotce převodu — a brána šablony builderu odmítá (`Failure`, `Filtering`) každý dotaz, který entitu s tím faktem čte kdekoli v sobě, nevypíná-li filtry sám voláním `IgnoreQueryFilters()` bez argumentů.** Záznam jmenuje entitu a to, jak zdroj filtr ukazuje. Dotaz, který filtry vypíná, čte všechny řádky jako jeho artefakt a vydá se se stávajícím `Loss` u volání.

Fakt je mapový, ne dotazový: patří entitě a platí pro všechny dotazy převodu, a jen mapa se mezi jednotkami sdílí. Čtení LINQ ho zapisuje do mapy, kterou dostává, a protože orchestrace čte všechny jednotky dřív, než sestaví kterýkoli dotaz, vidí ho i dotaz přečtený dřív než jednotka, která filtr prozradila. `IgnoreQueryFilters` se jmény filtrů filtr prozradí, ale dotaz neosvobodí: které filtry zbývají, čtení nerozliší.

Trvalé filtry ostatních frameworků (`<filter>` a `where` NHibernatu, filtr kolekce) tímto rozhodnutím rozhodnuté nejsou; fakt mapy je jim k dispozici.

## Důsledky

- **Model.** `EntityMap.RowFilter` — fakt o řádcích, ne podmínka; model nevaliduje, první zápis platí.
- **Kód.** `AbstractEntityBuilder.SetRowFilter` (konfigurace EF Core, `HasQueryFilter`); háček sdíleného čtení LINQ `ProviderStepIgnoresRowFilters`, který EF Core přepisuje pro `IgnoreQueryFilters()` bez argumentů — čtení pak zapíše fakt kořenové entitě a nastaví `AbstractQueryBuilder.IgnoresRowFilters`; brána `GateRowFilters` nad tabulkami celého dotazu (`QueryTables`). Orchestrace se nemění (S1).
- **Testy.** Fakt provideru `EFCore/EFCoreQueryFilterProviderTest`; převod `Combined/RowFilterTest` (filtr prozrazený jinou jednotkou, poddotaz, `HasQueryFilter` v konfiguraci, entita bez filtru).
- **Dokumentace.** `architecture.md` §5 (*Čtení LINQ*, šablona), `subset.md` 2.2 a 2.3.
