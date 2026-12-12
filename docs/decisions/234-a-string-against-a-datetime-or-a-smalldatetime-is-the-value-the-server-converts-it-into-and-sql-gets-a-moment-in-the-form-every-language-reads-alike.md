# 234 — Řetězec proti hodnotě `datetime` a `smalldatetime` je okamžik, na který ho server převede; T-SQL a HQL píší okamžik tvarem, který každý jazyk spojení čte stejně

Datum: 2026-12-12
Stav: platí; nahrazuje odmítnutí zlomku sekundy mezi hodnotami vedle `datetime` a `smalldatetime` rozh. [232](232-a-string-among-the-values-of-a-coalesce-or-a-case-beside-moments-is-the-moment-the-server-converts-it-into.md)
Požadavky: F10, F11, F7–F9, S2
Podklad: zadání ([`requirements.md`](../requirements.md), F10 a F11); rozhodnutí [019](019-neutral-database-type-vocabulary.md), [024](024-typed-query-operand.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [232](232-a-string-among-the-values-of-a-coalesce-or-a-case-beside-moments-is-the-moment-the-server-converts-it-into.md), [233](233-a-datetimeoffset-a-guid-and-a-duration-are-constants-of-the-model-and-a-target-without-a-literal-for-one-writes-native-sql.md); měření 2026-12-12 proti SQL Serveru 2025 (17.0.4025.3, úroveň kompatibility 170) v `Combined/LegacyMomentTest` a proti plánu dotazu NHibernatu 5.7.0 v `NHibernate/NHibernateTypedConstantProviderTest`; otevřená položka *Řetězec okamžiku proti sloupci `smalldatetime` zaokrouhlí jen server*

## Kontext

T-SQL ani HQL nemají literál okamžiku a čtečky nesou řetězec jako `ScalarType.String`. Šablona builderu ho typuje jako okamžik tam, kde okolí říká, že jde o okamžik — v porovnání se sloupcem, poddotazem či výrazem takového skaláru a mezi hodnotami `COALESCE` a `CASE` vedle okamžiků (rozh. 024, 232) —, a model ho nese s přesností, jakou zdroj napsal. Skalár `DateTime` je pro `datetime2`, `datetime` i `smalldatetime` týž a rodina databázového typu také (`Timestamp`, rozh. 019); `datetime` a `smalldatetime` ale nese `PropertyMap.SourceSqlType` doslova vedle rodiny, ať je řekne mapování (`[Column(TypeName)]`, `HasColumnType`, `sql-type`, `columnDefinition`), nebo doplní katalog. Model tedy typ sloupce zná všude, kde ho zná zdroj nebo databáze.

Co server s řetězcem udělá, záleží právě na tomto typu. Změřili jsme to (test výše):

| Řetězec proti hodnotě | Na co ho server převede | Kde selže |
|---|---|---|
| `datetime2(n)` | na `datetime2` bez zaokrouhlení na měřítko sloupce (`@second datetime2(0) > '…10:20:30.5'` je pravda) | — |
| `smalldatetime` | na `smalldatetime`, tedy na celou minutu: 29,998 s a méně dolů, 29,999 s a více nahoru (`'…10:20:31'` → `10:21`, `'…23:59:59.5'` → půlnoc dalšího dne) | víc než tři číslice zlomku (chyba 295), mimo 1900-01-01 až 2079-06-06 23:59 (chyba 242; poslední minutu roku 1899 ale převede na 1900-01-01 00:00), tvar s `T` bez vteřin |
| `datetime` | na `datetime`, tedy na trojsetiny sekundy (`.002` → `.003`, `.005` → `.007`, `.999` → další sekunda) | víc než tři číslice zlomku (chyba 241), mimo 1753-01-01 až 9999-12-31 23:59:59.997 (chyba 242), tvar s `T` bez vteřin |

Stejně se převádí řetězec ve výčtu `IN`, proti `DATEADD` nad takovým sloupcem (hodnota má typ sloupce), proti poddotazu, který ho promítá, i mezi hodnotami `COALESCE` a `CASE` vedle něj; hodnota `COALESCE` má typ nejvyšší priority, `datetime2` před `datetime` před `smalldatetime`.

Cíl, který píše řetězec — T-SQL Dapperu, MyBatisu a nativního SQL, HQL NHibernatu, který řetězec předá do SQL tak, jak stojí —, nechá převod serveru a vrátí, co zdroj. Cíl, který píše typovanou konstantu, převod neudělá: Hibernate 7.4.5 píše `cast('… .000000' as datetimeoffset)` (rozh. 232) a server pak porovná uloženou hodnotu přesně. `smalldatetime` `10:21` je tak větší než konstanta `10:20:31`, ač zdroj `PlacedAt > '2025-03-31 10:20:31'` řádek s `10:21` nevrátí; `datetime` `…30.123` drží `…30.1233333`, takže je rovno řetězci `'…30.123'`, ale ne typované konstantě téhož zápisu. Překlad tak vrací jiné řádky bez záznamu, a to právě v cílech, které řetězec nepíší.

Při měření vyšla najevo druhá věc téhož původu. **`datetime` a `smalldatetime` čtou `'yyyy-mm-dd'` a `'yyyy-mm-dd hh:mm:ss'` podle `DATEFORMAT` jazyka spojení**: pod britskou angličtinou, němčinou i češtinou je `'2025-03-04 10:20:30'` 3. dubna a `'2025-03-31 …'` chyba 242. Tvar s `T` (`'2025-03-04T10:20:30'`) a nedělený `'20250304'` čtou oba typy stejně pod každým jazykem, `datetime2`, `date` a `datetimeoffset` čtou stejně každý tvar ISO. `ConstantSpelling` i rozhodnutí 232 tvrdí, že přijímané tvary ISO čte server stejně bez ohledu na jazyk spojení; pro tyto dva typy to neplatí. Model přitom nese okamžik vždy s mezerou a T-SQL i HQL ho tak píší, takže zdroj s `T`, na jazyce nezávislý, se v cíli se SQL stává závislým — vada, kterou do překladu vnáší nástroj sám —, a cíle LINQ a JPQL, které konstantu typují, čtou tentýž model jinak než cíle se SQL, jakmile spojení mluví jazykem s `dmy` (S2).

## Zvažované varianty

1. **Odmítnout řetězec, který by server zaokrouhlil.** Kde mapování nebo katalog říká `smalldatetime`, řetězec s vteřinami `Failure`, u `datetime` se zlomkem. Bezpečné, ale odmítá dotaz, jehož význam je úplně určen: zaokrouhlení na minutu je změřený fakt serveru a typ sloupce model zná. Odmítnutí by stálo jen na tom, že nástroj nechce spočítat, co spočítat umí, a uživatel by dostal radu napsat ručně přesně tu hodnotu, kterou by nástroj napsal sám. Zamítáme.

2. **Nést převod v cíli** (`CAST('…' AS smalldatetime)`, převod v emisi visitorů). Z důvodů rozhodnutí 232 zamítáme: slovník převodů okamžik jako cíl nemá, EclipseLink nemá `Cast` vůbec, LINQ by převod musel napodobit kódem a jeden literál by měl dva výklady, řetězec v modelu a okamžik v emisi.

3. **Konstanta modelu je hodnota, na kterou server řetězec převede.** Šablona převod udělá při typování, podle typu, který model zná, a model nese výsledek. Celá minuta je přesná v `smalldatetime`, `datetime`, `datetime2` i `datetimeoffset`, takže ji porovná stejně každý cíl, ať ji píše řetězcem, parametrem EF Core či NHibernatu, převodem Hibernatu, nebo escapem JDBC EclipseLinku — proto varianta nepotřebuje měřit, jak konstantu píší cíle, které změřeny nejsou. Trojsetiny sekundy `datetime` desetinným zápisem přesné nejsou (`.003` je ve skutečnosti `.0033333`); přesná je hodnota jen tehdy, když převod dá celé setiny, a jinde varianta odmítá.

Pro jazyk spojení se nabízely dvě cesty:

- **a — odmítat tvary závislé na jazyce** proti `datetime` a `smalldatetime`, jako rozhodnutí 024 odmítá `'03/04/2025'`. Zamítáme: je to nejběžnější zápis reálných sad dotazů — katalog SEDE má sloupce `datetime` a desítky dotazů je porovnávají s `'2019-01-01'` — a jejich autoři je psali pro server s angličtinou, kde znamenají datum ISO. `'03/04/2025'` čtou různě dvě rozšířená nastavení (`mdy` angličtiny a `dmy` většiny evropských jazyků) a žádné čtení nemá přednost; `'yyyy-mm-dd'` čte jako ISO každý typ pod angličtinou a každým jazykem s `mdy` či `ymd` a `datetime2` a `date` pod všemi.
- **b — číst tvar ISO jako ISO a cílům se SQL psát tvar s `T`**, který čte každý typ pod každým jazykem stejně.

## Rozhodnutí

**Volíme variantu 3 a pro jazyk spojení cestu b. Řetězec, který šablona typuje jako okamžik proti hodnotě, o níž model ví, že je `smalldatetime` nebo `datetime`, nese model jako okamžik, na který ho převede SQL Server; kde ten okamžik neexistuje nebo ho desetinný zápis nevysloví přesně, je to `Failure`. T-SQL a HQL NHibernatu píší konstantu okamžiku tvarem `yyyy-MM-ddTHH:mm:ss[.f]`.**

**Kdy model typ zná.** `PropertyMap.SourceSqlType` sloupce jmenuje `smalldatetime` nebo `datetime`. Sloupec bez takového literálu je `datetime2`, tedy to, co rodina `Timestamp` bez literálu znamená a co z ní cíle píší (rozh. 019); mapování ani katalog nemohou říct víc, než řekly. Typ hodnoty dává sloupec, i pod `MIN` a `MAX`; poddotaz typ své jediné projekce; `DATEADD` typ svého okamžiku; `COALESCE` a `CASE` typ nejvyšší priority mezi svými okamžiky, přičemž stačí jediný okamžik `datetime2`, aby žádný převod nebyl. `CURRENT_TIMESTAMP` typ nedává: v T-SQL je `datetime`, ale v HQL a JPQL ho píše provider po svém a změřeno to není.

**Převod.** Řetězec, který prošel tvary ISO rozhodnutí 024, smí mít nejvýš tři číslice zlomku sekundy a tvar s `T` jen s vteřinami; jinak je to `Failure`, protože server by na něm selhal za běhu.

| Typ | Model nese | `Failure` |
|---|---|---|
| `smalldatetime` | okamžik zaokrouhlený na minutu, od 29,999 s nahoru | okamžik mimo 1900-01-01 až 2079-06-06 23:59 po zaokrouhlení; dokumentovaný rozsah platí i na dolní hraně, kde server poslední minutu roku 1899 přijme |
| `datetime` | okamžik zaokrouhlený na trojsetiny sekundy, padne-li na celé setiny (`.12`, `.999` → další sekunda) | výsledek mimo celé setiny (`.123` → `.1233333`) s radou napsat čas na setiny; okamžik mimo 1753-01-01 až 9999-12-31 23:59:59.997 |

Platí to v porovnání, ve výčtu `IN` a mezi hodnotami `COALESCE` a `CASE`. Mezi hodnotami vedle `datetime` a `smalldatetime` se zlomek sekundy už neodmítá — rozhoduje převod, protože měřítko, kvůli kterému ho rozhodnutí 232 odmítlo, je tu známé; vedle `datetime2` a typu, který model nezná, odmítnutí platí dál. Převod je bez záznamu: model nese tutéž hodnotu, kterou porovnává zdroj, a záznam by hlásil změnu, která nenastala.

**Zápis do SQL.** T-SQL (Dapper, MyBatis, nativní SQL všech cílů) a HQL NHibernatu, který řetězec předá do SQL tak, jak stojí (změřeno), píší okamžik s `T` místo mezery. Model nese okamžik dál s mezerou: escape JDBC `{ts '…'}` jiný tvar nezná a LINQ `DateTime.Parse` čte oba. Datum zůstává `'yyyy-mm-dd'`, protože skalár `Date` má hodnota typu `date`, a ta ho čte pod každým jazykem stejně.

**Čtení zdroje.** Tvar ISO s mezerou a samotné datum čte nástroj jako rok-měsíc-den, jak je čte server pod angličtinou. Zdroj spuštěný pod jazykem s `dmy` proti `datetime` či `smalldatetime` je čte jinak; je to uvedená mez a cíl pak drží čtení ISO pod každým jazykem.

## Důsledky

- **Změna chování.** Řetězec proti `smalldatetime` vychází v cíli zaokrouhlený na minutu, proti `datetime` s celými setinami beze změny; řetězec s víc než třemi číslicemi zlomku, mimo rozsah typu či proti `datetime` mimo celé setiny je `Failure` (`Filtering` v porovnání, `Expression` mezi hodnotami). Každý okamžik v T-SQL a HQL NHibernatu se píše s `T`.
- **Kód.** `LegacyMoment` (typ podle literálu a převod), `AbstractQueryBuilder.LegacyMomentOf` (typ hodnoty podle pravidel výše), převod v `Retype` a `TypeMomentsAmongValues`; `SqlQueryVisitor.Literal` a `NHibernateHqlQueryVisitor.Literal` píší tvar s `T` (`ConstantSpelling.ForSql`). Model, brána, deskriptory ani cíle LINQ a JPQL se nemění (S1).
- **Testy.** `Combined/LegacyMomentTest`: fakta serveru (zaokrouhlení, chyby, jazyk spojení), převod nástroje proti převodu serveru nad řadou řetězců, typování ve všech místech, odmítnutí; řádek okamžiku v `NHibernate/NHibernateTypedConstantProviderTest`.
- **Dokumentace.** `architecture.md` §5 a tabulka kroků generování, `subset.md` 2.8, `open-items.md` (položka mizí, přibývá položka o escapu `{ts}` EclipseLinku).

## Co rozhodnutí nerozhoduje

Escape `{ts '…'}` je na SQL Serveru literál typu `datetime` (změřeno: víc než tři číslice zlomku jsou chyba 241), takže porovnání `datetime2` s ním by mohlo zaokrouhlit i bez `datetime` ve schématu; zda ho ovladač JDBC EclipseLinku předá beze změny, změřeno není a vede to otevřená položka. Konstantu `Date` proti sloupci `datetime` či `smalldatetime` (vlastnost `DateOnly` nad takovým sloupcem) neukázal žádný vstup.
