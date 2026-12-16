# 253 — Okamžik proti sloupci, jehož typ mapování neuvádí, váže cíl tak, jak ho váže zdroj: Dapper jako `datetime`, každý jiný zdroj celý

Datum: 2026-12-16
Stav: platí; nahrazuje část *kde typ chybí, vázat jako zdroj* rozh. 238
Požadavky: F7–F10, F11, F13, S1
Podklad: rozhodnutí [015](015-mapping-fact-completion-from-the-catalog.md), [019](019-neutral-database-type-vocabulary.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [222](222-a-global-query-filter-of-ef-core-is-a-fact-of-the-entity-and-a-query-over-the-entity-that-does-not-ignore-it-is-refused.md), [237](237-a-temporal-parameter-of-hibernate-is-bound-as-iso-text-and-a-moment-against-a-datetime-column-is-converted-into-a-datetime.md), [238](238-dapper-binds-a-moment-against-a-stated-datetime2-as-datetime2-and-nhibernate-converts-a-moment-against-a-datetime-in-native-sql.md), [241](241-a-dynamic-statement-whose-branches-are-conjuncts-under-tests-of-parameters-is-one-statement-and-a-parameter-tested-for-null-is-declared-nullable.md); měření 2026-12-16 nad sloupci `datetime2(7)` a `datetime` v LocalDB sady (`Combined/MomentBindingTest`)

## Kontext

Rozhodnutí 238 vázalo okamžik v Dapperu jako `DateTime2` jen tam, kde mapování uvádí typ sloupce `datetime2`. Kde typ neuvádí, nechalo výchozí vazbu Dapperu (`datetime`, zaokrouhlení na trojsetiny sekundy) s odůvodněním, že tak vázal zdroj. To platí pro zdroj Dapper, ne pro ostatní. Srovnání s jazykovými modely (2026-12-15) našlo dotaz Hibernatu nad entitou s `@Column(name = "PlacedAt", nullable = false)` bez `columnDefinition`, tedy obvyklé mapování JPA, které typ sloupce neuvádí. Nástroj ho do Dapperu přeložil s `new { since }` bez záznamu a proti sloupci `datetime2(7)` vrátil jiné řádky než zdroj: ovladač Javy váže okamžik celý jako `datetime2` (rozh. 237), Dapper ho zaokrouhlí.

Jak váže okamžik bez typu sloupce který framework, víme z měření rozhodnutí 237 a 238 a z měření nad LocalDB pro toto rozhodnutí:

| Zdroj nebo cíl | Vazba okamžiku proti sloupci bez uvedeného typu |
|---|---|
| Dapper 2.1.79 | `datetime`, hodnotu zaokrouhlí na trojsetiny sekundy |
| Hibernate 7.4.5, EclipseLink 5.0.0, MyBatis 3.5.19 | `datetime2`, celou (ovladač mssql-jdbc) |
| NHibernate 5.7.0 | `datetime2` vždy |
| EF Core 10.0.10, LINQ | podle typu sloupce v mapování; bez typu `datetime2` (`AJpaSourceWithoutAColumnTypeIsBoundWholeByTheTranslation`) |
| EF Core 10.0.10, nativní SQL (`FromSql` s interpolací) | `datetime2` vždy, i proti sloupci `datetime`, kde hodnotu `…30.127` nenajde; `CAST({at} AS datetime)` ji najde (`EfCoreNativeSqlFindsADatetimeOnlyWhenItConvertsTheParameter`) |

Typ sloupce tedy v těchto případech nezná ani zdroj, ani cíl. Zná ho databáze, a katalog ho pro Dapper nedoplní, protože ho Dapper nevyjádří (rozh. 015). Co ale nástroj zná vždy, je to, jak hodnotu vázal zdroj. Ze všech zdrojů ji zaokrouhluje jen Dapper.

## Zvažované varianty

1. **Ponechat výchozí vazbu cíle a vyslovit mez.** Zamítáme ze stejného důvodu jako rozhodnutí 237 a 238: překlad vrací jiné řádky než zdroj, bez záznamu, a jde to napravit. Katalog podmnožiny tu mez vedl jako „bez typu sloupce váže cíl jako jeho framework a zdroj“, což pro zdroj JPA neplatí.

2. **Pro Dapper vázat okamžik bez typu vždy jako `DateTime2`** podle konvence rozhodnutí 019, že sloupec rodiny `Timestamp` bez doslovného typu je `datetime2`. Zamítáme. Pro zdroj Dapper by se překlad Dapper → Dapper odchýlil od zdroje, a to v obou směrech: proti `datetime2` by našel řádky, které zdroj nenajde, a proti `datetime` by nenašel hodnotu, kterou zdroj najde. Tuto variantu zamítlo už rozhodnutí 238 a důvod trvá.

3. **Doplnit z katalogu typ sloupce, proti kterému parametr stojí, i pro Dapper.** Šlo by o novou poptávku dotazu po faktu entity, kterou cíl nevyjádří. Rozhodnutí 015 a 105 nic takového neznají. Pomohlo by jen tam, kde je katalog k dispozici, a nic by neřeklo o tom, co dělal zdroj. Zamítáme.

4. **Vázat okamžik proti sloupci bez uvedeného typu tak, jak ho váže zdroj.** Kdo hodnotu váže, řekne parser zdroje. Brána šablony to převede na fakty, které cíle už čtou: sloupec, který zdroj čte celý, se chová jako uvedený `datetime2`, a sloupec, který zdroj zaokrouhlí, jako `datetime`.

## Rozhodnutí

**Volíme variantu 4.**

- **Parser zdroje říká, jak zdroj váže okamžik.** Parser Dapperu nastaví builderu dotazu příznak `SourceBindsMomentsAsDatetime`, stejně jako parser EF Core nastavuje `IgnoresRowFilters` (rozh. 222). Ostatní zdroje příznak nenastaví, protože váží okamžik celý. Fakt patří zdroji, takže ho nese parser. Builder zdroj nezná (S1), zná jen to, co mu parser předá. Builder nativního SQL a druhého tvaru (rozh. 113, 118) příznak přebírá.
- **Brána převede sloupec bez uvedeného typu na fakt, který cíle znají.** Parametr okamžiku porovnaný se sloupcem, jehož mapování neuvádí rodinu ani doslovný typ, se posoudí podle příznaku:
  - **zdroj váže celý:** sloupec se počítá jako uvedený `datetime2`. Dapper váže parametr přes `DynamicParameters` jako `DbType.DateTime2` (rozh. 238). Kolekci takových okamžiků Dapper odmítá (`Failure`), protože pro seznam typ nevezme. NHibernate, EF Core a cíle Javy váží okamžik celý samy, takže se v nich nic nemění;
  - **zdroj váže jako `datetime`:** sloupec se počítá jako `datetime`. Dapper si nechává výchozí vazbu. NHibernate píše nativní SQL s `CAST(:p AS datetime)` (rozh. 238), cíle Javy převádějí parametr na `datetime` (rozh. 237). EF Core, které váže podle typu v mapování, a tady žádný typ nemá, píše dotaz nativním SQL (`Fallback`) s `CAST({p} AS datetime)`.
- **Nativní SQL EF Core převádí okamžik proti `datetime` vždy.** Měření ukázalo, že interpolovaný parametr váže jako `datetime2` i proti uvedenému sloupci `datetime`, takže převod potřebuje každý takový dotaz, ne jen ten ze zdroje Dapper. Okamžik porovnaný zároveň s `datetime` a s jiným okamžikem odmítá i tento builder (`Failure`), jako ostatní cíle (rozh. 237, 238).

**Proč příznak zdroje, a ne typ sloupce.** Překlad má vracet řádky zdroje (F13, rozh. 053). Tam, kde typ sloupce nezná nikdo, určuje řádky zdroje jeho vazba, nikoli databáze. Vázat stejně jako zdroj je jediná volba, se kterou překlad vrátí stejné řádky nad sloupcem obou typů. Každá pevná vazba by jeden z typů rozbila, a to v kterém směru překladu podle toho, jaký zdroj byl. Příznak nese jediný bit, který zdroje rozlišuje. Okamžik zaokrouhluje jen Dapper, všechny ostatní zdroje ho váží celý, a jejich rozdíly proti `datetime` už pokrývají rozhodnutí 237 a 238, protože se projeví jen nad uvedeným typem.

**Proč i směr ze zdroje Dapper.** Zaokrouhlení Dapperu je vlastnost zdroje, kterou překlad zachovává, stejně jako zachovává entitu, kterou Hibernate vydá jednou (rozh. [227](227-hibernate-hands-a-result-of-one-entity-over-once-per-entity-and-the-query-is-read-as-distinct-fetch-changes-no-rows.md)). Cíl, který by okamžik vázal celý, by nad sloupcem `datetime` nenašel hodnotu, kterou zdroj najde, a nad sloupcem `datetime2` by našel řádky, které zdroj nenajde. Převod na `datetime` dává v obou případech řádky zdroje.

**Fakta drží testy u háčků:** `Combined/MomentBindingTest` (Dapper, NHibernate, EF Core LINQ i nativní SQL nad LocalDB, překlad ze zdroje Hibernate bez typu sloupce), javové `MomentClaimsTest` tří balíků (převod na `datetime`), xUnitové `Combined/MomentParameterTest` (zápis všech cílů s příznakem i bez něj, příznak parseru Dapperu).

## Důsledky

- **Změna chování.** Dotaz ze zdroje JPA, MyBatis, NHibernate nebo EF Core s parametrem okamžiku proti sloupci bez uvedeného typu váže parametr v Dapperu jako `DateTime2`. Ze zdroje Dapper proti takovému sloupci převádí parametr na `datetime` NHibernate (nativní SQL), cíle Javy a EF Core (nativní SQL s `Fallback`). Nativní SQL EF Core převádí okamžik proti uvedenému `datetime` také. Nově se odmítá kolekce okamžiků proti sloupci bez typu v Dapperu ze zdroje, který okamžik váže celý, a okamžik proti `datetime` a jinému okamžiku zároveň v nativním SQL EF Core.
- **Mez, která se ruší.** Věta katalogu podmnožiny „bez typu sloupce váže cíl jako jeho framework a zdroj“ přestává být mezí a stává se pravidlem.
- **Kód.** `AbstractQueryBuilder.SourceBindsMomentsAsDatetime`, `BindsAsDatetime2` (dříve `ComparedWithStatedDatetime2Only`), `ConvertedForTheSource` a `Compared`. Dále `DapperSqlQueryParser`, `DapperSqlQueryBuilder`, `EFCoreLinqQueryBuilder.FinalizeQuery` a `EFCoreNativeSqlQueryBuilder.Emit`. Model se nemění (S1).
- **Dokumentace.** `architecture.md` §5, `subset.md` 2.4, `traceability.md` F13.
