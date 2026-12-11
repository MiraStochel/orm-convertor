# 226 — Cizí klíč, který odkazuje na jiný sloupec než primární klíč, je fakt vztahu a dotaz, který vztah naviguje, se odmítá; odkazovaný sloupec se nenese

Datum: 2026-12-10
Stav: platí
Požadavky: F3, F11, F13, S1
Podklad: rozhodnutí [012](012-foreign-key-rendering.md), [048](048-a-fact-with-no-place-in-the-model-is-a-loss.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [101](101-a-join-along-an-association-path-is-derived-from-the-relation.md), [132](132-ef-core-fluent-configuration-is-read-as-a-bounded-syntactic-subset.md), [144](144-a-path-through-an-association-outside-join-is-an-implicit-join-or-the-foreign-key-column.md), [225](225-a-permanent-filter-of-an-entity-or-a-collection-is-a-fact-of-the-map-or-the-relation-and-a-query-over-it-is-refused.md); měření 2026-12-10: NHibernate 5.7.0 spuštěním zdroje nad SQL Serverem (`NHibernate/NHibernateRowsProviderTest`), Hibernate 7.4.5 a EclipseLink 5.0.0 nad SQL Serverem (`AlternateKeyClaimsTest` javové sady v obou balíčcích), EF Core 10.0.10 jeho překladem bez spojení (`EFCore/EFCorePrincipalKeyProviderTest`); spuštění zdrojů nad daty při srovnání nástroje s jazykovými modely z 2026-12-08

## Kontext

Vztah smí odkazovat na jiný unikátní sloupec odkazované entity než na její primární klíč: NHibernate `property-ref` na `<many-to-one>`, na `<key>` kolekce a na `<many-to-many>`, JPA `referencedColumnName`, EF Core `HasPrincipalKey`. Změřeno u všech čtyř frameworků: join po takové asociaci porovnává cizí klíč s odkazovaným sloupcem, ne s klíčem — objednávka s kódem zákazníka 1 dosáhne zákazníka, jehož kód je 1, ne zákazníka s identifikátorem 1.

Mezireprezentace páruje sloupce cizího klíče s primárním klíčem odkazované entity v jeho pořadí (rozh. 012) a odkazovaný sloupec nenese. Čtečky odkaz hlásí jako `Loss` (rozh. 048) a vztah překládají jako vztah na klíč. Join, který parser dotazu z takového vztahu odvodí (rozh. 101, 144), pak míří na primární klíč, a dotaz vrací jiné protějšky než zdroj; cesta `o.Payer.Id` se navíc čte jako sloupec cizího klíče, který drží kód, ne identifikátor. Dotaz vyjde bez vlastního záznamu, ač `Loss` slibuje tytéž řádky (rozh. 053, 070).

## Zvažované varianty

1. **Ponechat.** Zamítáme: tichá změna řádků.

2. **Nést odkazovaný sloupec.** `ColumnPair` už nese mapu cílové vlastnosti, takže by párování mohlo mířit jinam než na klíč, a cíle mají protějšek: NHibernate `property-ref`, JPA `referencedColumnName`, EF Core `HasPrincipalKey`, cíle se SQL sloupec v `ON`. Jenže na párování s klíčem stojí všechno, co vztah čte: rozlišení sdíleného klíče, odvození sloupců z katalogu, kontrola počtu párů proti klíči, výchozí jméno sloupce JPA, cizí klíč jako cesta bez joinu, syntéza spojovací entity. EF Core píše mapování anotacemi a `HasPrincipalKey` anotaci nemá (rozh. 132 čte fluent konfiguraci, nepíše ji); `property-ref` NHibernatu jmenuje vlastnost, která musí být v odkazované třídě mapovaná jako unikátní, a model unikátnost jednoho sloupce na straně cíle vztahu nedrží jako fakt vztahu. Je to přestavba párování napříč šesti buildery kvůli konstrukci, která se ve čtených projektech vyskytuje vzácně. Zamítáme pro tuto verzi; pole vztahu, které odkaz dnes jen jmenuje, je místo, kde by jeho nesení začalo.

3. **Odmítat každý dotaz nad entitou s takovým vztahem.** Dotaz, který vztah nenaviguje, vrací totéž co zdroj. Zamítáme: odmítal by přeložitelné dotazy, tentýž důvod, pro který rozhodnutí 223 neodmítá dotaz, který převedenou vlastnost nečte.

4. **Fakt vztahu a odmítnutí navigace.** Vztah nese, jak zdroj odkaz uvádí (`Relation.AlternateKey`), a parser dotazu, který ze vztahu odvozuje join, dotaz odmítne — z kterékoli strany vztahu: cizí klíč je jeden, a kolekce zákazníka vede přes týž sloupec jako reference objednávky.

## Rozhodnutí

**Volíme variantu 4. Odkaz cizího klíče na jiný sloupec než primární klíč je fakt vztahu (`Relation.AlternateKey`) a parsery HQL, JPQL a LINQ odmítají (`Failure`, `Join`) dotaz, který vztah naviguje z kterékoli jeho strany: joinem po asociační cestě, cestou mimo `join` včetně cesty ke klíči odkazované entity, i korelací poddotazu. Odkazovaný sloupec se nenese a vztah se v mapování dál překládá jako vztah na klíč se záznamem `Loss`.**

Zda odkaz míří jinam než na klíč, se posuzuje až nad celou sadou entit, protože klíč odkazované entity může stát v jiné jednotce: `referencedColumnName` proti sloupcům klíče, `property-ref` a `HasPrincipalKey` proti jeho vlastnostem. Odkaz, který jmenuje klíč, nic neříká a faktem není; odkaz na entitu mimo převod se neposoudí, a cesta přes takový vztah se odmítá už proto, že cíl v převodu není. `property-ref` na `<one-to-one>` jiným klíčem není: jmenuje referenci na protější straně, která cizí klíč drží (rozh. 012).

Cesta v projekci LINQ, kterou parser nepřečte, se podle obecného pravidla vypustí se záznamem `Loss` a dotaz zůstává: navigace v LINQ je levý join, takže bez ní jsou řádky tytéž.

Test nulovosti reference (`o.payer is null`) se čte dál: je to nulovost sloupce cizího klíče, který vztah uvádí, ať odkazuje kamkoli.

## Důsledky

- **Model.** `Relation.AlternateKey` — fakt cizího klíče; stačí ho uvést jedna strana vztahu.
- **Kód.** `AbstractEntityBuilder.AddStatedReferencedColumns` posuzuje i odkaz jmenovaný vlastnostmi a odkaz, který čtečka už ohlásila, a `ReportStatedReferencedColumns` fakt zapisuje; zápis nároku v `NHibernateXMLMappingParser` (`property-ref`), `JpaMappingWriter` (`referencedColumnName`, beze změny) a `EFCoreFluentConfigurationParser` s `EFCoreEntityParser` (`HasPrincipalKey` ve `FluentRelationship`); odmítnutí `RelationJoin.Uncarried`, sdílené s filtrem kolekce (rozh. 225). Orchestrace se nemění (S1).
- **Testy.** Fakty frameworků v testech výše; převod `Combined/AlternateKeyTest`.
- **Dokumentace.** `architecture.md` §4 a §5, `subset.md` 2.2 a 2.6.
