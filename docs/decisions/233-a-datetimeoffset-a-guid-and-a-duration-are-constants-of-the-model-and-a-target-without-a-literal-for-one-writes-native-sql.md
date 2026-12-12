# 233 — Konstanta `DateTimeOffset`, `Guid` a `Duration` je konstantou modelu jako okamžik; cíl, jehož jazyk pro ni literál nemá, píše dotaz nativním SQL

Datum: 2026-12-12
Stav: platí; nahrazuje výčet skalárů typovaného řetězce rozh. 232; zápis konstanty `DateTimeOffset` v JPQL nahrazuje 235
Požadavky: F7–F10, F11, S1, S2
Podklad: rozhodnutí [024](024-typed-query-operand.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [067](067-a-derived-convention-is-a-statement-a-default-is-not.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [071](071-five-scalars-with-a-counterpart-in-both-ecosystems.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [232](232-a-string-among-the-values-of-a-coalesce-or-a-case-beside-moments-is-the-moment-the-server-converts-it-into.md); měření `Combined/TypedConstantServerTest`, `EFCore/EFCoreTypedConstantProviderTest`, `NHibernate/NHibernateTypedConstantProviderTest` a javové `TypedConstantClaimsTest` obou implementací JPA

## Kontext

Rozhodnutí 071 dalo modelu skaláry `DateTimeOffset` a `Duration` vedle staršího `Guid` a visitorům větev pro jejich konstantu: T-SQL a HQL v apostrofech, LINQ `DateTimeOffset.Parse("…")`, `TimeSpan.Parse("…")`, `Guid.Parse("…")`, JPQL holým řetězcem. Žádný parser takovou konstantu nevyráběl, takže větve visitorů nikdo nespustil. Ze dvou stran se to projevilo:

- **Čtečka LINQ nevezme zpět, co zapisovatel LINQ píše.** `Guid.Parse("…")` ve filtru je `Failure`, v projekci `Loss` (záznam konstanci jmenuje). Dotaz přeložený do LINQ s takovou konstantou se jako zdroj nepřeloží, a uživatelův dotaz s ní také ne.
- **Řetězec ze zdroje SQL nebo HQL proti takovému sloupci zůstává řetězcem.** Typování podle sloupce (rozh. 024, 232) zná jen `DateTime`, `Date` a `TimeOfDay`. `WHERE c.Token = '6F96…'` proto do LINQ vyjde jako `c.Token == "6F96…"`, text, který se nezkompiluje (F11), bez záznamu.

Co s konstantou dělají připnuté verze, jsme změřili, než jsme rozhodovali:

| Kdo | `DateTimeOffset` | `Guid` | `Duration` |
|---|---|---|---|
| SQL Server 2022 (T-SQL, HQL NHibernatu 5.7.0, který literál předá doslova) | řetězec převede a porovná okamžik; ISO s mezerou i `T`, se zlomkem, s `Z`; **řetězec bez posunu bere jako `+00:00`** | řetězec převede v libovolné velikosti písmen, i v závorkách | proti `time` řetězec `hh:mm:ss[.f]` převede; `1.01:30:00` i `24:00:00` odmítne; proti `bigint` a `numeric` chyba převodu |
| EF Core 10.0.10 | `Parse` vyhodnotí a vloží literál s posunem | totéž | `TimeSpan.Parse("1.01:30:00")` vloží jako `'01:30:00'`: **den mlčky zahodí** |
| LINQ NHibernatu 5.7.0 | `Parse` předá jako parametr | totéž | totéž |
| Hibernate 7.4.5 | holý řetězec odmítne (`SemanticException`); `{ts '2025-03-31 10:00:00+01:00'}`, `offset datetime …` i `cast('…' as OffsetDateTime)` porovnají okamžik správně | holý řetězec odmítne; `cast(… as UUID)` nezná; literál UUID jazyk nemá | holý řetězec odmítne; literál `90 minute` vyjde jako počet nanosekund, správně jen proti číselnému sloupci, jak Duration sám ukládá |
| EclipseLink 5.0.0 | řetězec s `T` převede sám a **posun zahodí — vrátí jiné řádky bez chyby**; s mezerou výjimka; `{ts}` s posunem a `cast` selžou | holý řetězec převede na bajty a selže | Duration bez konvertoru ukládá serializovaně (`varbinary`); žádný literál neprojde |

Přidává se k tomu fakt mapování, který nástroj už nese: vlastnost `TimeSpan` bez uvedeného typu sloupce EF Core ukládá do `time`, NHibernate do ticků v `bigint` (`GuessFromScalarType`, rozh. 071) a Hibernate do čísla nanosekund. Absenční výchozí není tvrzení (rozh. 067), takže model o uložení doby trvání bez rodiny sloupce nic neví.

## Zvažované varianty

1. **Nechat konstanty nečtené a zapsat mez.** Nejmenší zásah, nic se nevydá špatně. Zamítáme: zapisovatel LINQ by dál vydával tvar, který čtečka nevezme (dotaz přeložený tam nepřeložíme zpět), a díra se zdrojem SQL by zůstala — artefakt LINQ, který se nezkompiluje, bez záznamu, je vada F11, ne mez.

2. **Číst konstanty a psát je všude tak, jak to visitory dnes umí.** Jeden zápis, žádná nová větev. Zamítáme: Hibernate holý řetězec odmítne, EclipseLink z řetězce okamžiku s posunem posun zahodí a vrátí jiné řádky bez chyby, a to je přesně výstup, který rozhodnutí 053 nedovoluje vydat.

3. **Číst konstanty, psát je literálem tam, kde ho jazyk cíle má a kde je změřen, a jinde nechat cíl napsat celý dotaz nativním SQL.** Konstanta je v modelu faktem dotazu jako okamžik, každý cíl ji píše svým pravopisem a kde ho jazyk nemá, platí únikový mechanismus rozhodnutí 113: deskriptor řekne, které konstanty jazyk píše, a brána šablony u ostatních přepne na nativní SQL. Řádky zůstanou tytéž, záznam `Fallback` řekne proč.

4. **Jako 3, ale v cíli bez literálu odmítnout (`Failure`).** Zamítáme: dotaz má v cíli správný překlad — nativní SQL, který server převede jako ve zdroji — a odmítnutí by ho zahodilo. Rozhodnutí 113 zavedlo nativní SQL právě pro konstrukci, kterou jazyk cíle nevysloví.

U doby trvání stály proti sobě ještě dva výklady konstanty:

5. **Nést dobu trvání jako číslo jednotky.** Literál by odpovídal číselnému uložení. Zamítáme: jednotku volí framework (ticky, nanosekundy), model ji nezná a cíle by z jedné konstanty psaly různé hodnoty (S2).

6. **Nést dobu trvání jako čas `time` SQL Serveru, tedy jen pod jeden den.** Je to jediné uložení doby trvání, které SQL Server zná jako typ, a tvar, který píše EF Core sám. Mez je změřená a hlasitá: proti sloupci, který dobu trvání ukládá číslem, server řetězec odmítne chybou převodu, žádné jiné řádky.

## Rozhodnutí

**Volíme variantu 3 a pro dobu trvání variantu 6. `DateTimeOffset`, `Guid` a `Duration` se ve všech směrech chovají jako okamžik, datum a čas dne: čtečka LINQ čte jejich konstantu, šablona builderu typuje řetězec porovnaný s takovým sloupcem jeho skalárem, a každý cíl konstantu píše změřeným literálem svého jazyka. Kde jazyk cíle takový literál nemá — Hibernate pro `Guid` a `Duration`, EclipseLink pro všechny tři —, deskriptor to řekne a cíl napíše dotaz nativním SQL se záznamem `Fallback`.**

**Pravopis v modelu.** Jeden pro každý skalár, ve stejném místě jako pravopis okamžiku (`AbstractWrappers/ConstantSpelling`), a jen z tvarů, které všechny čtené jazyky i SQL Server čtou stejně:

| Skalár | Model nese | Přijímá se | Odmítá se |
|---|---|---|---|
| `DateTimeOffset` | `yyyy-MM-dd HH:mm:ss[.f] ±hh:mm` (tvar, který vypisuje SQL Server) | datum s časem dne po mezeře či `T`, volitelný zlomek, posun `±hh:mm` s mezerou i bez ní nebo `Z` | **tvar bez posunu**: SQL Server ho bere jako `+00:00`, .NET `DateTimeOffset.Parse` podle posunu stroje, takže hodnota by závisela na tom, kde program běží |
| `Guid` | 36 znaků s pomlčkami, malými písmeny | tvar s pomlčkami a tvar ve složených závorkách, v libovolné velikosti písmen | jiné tvary |
| `Duration` | `hh:mm:ss[.f]` jako čas dne | tvary času dne (`hh:mm`, `hh:mm:ss`, se zlomkem) | dny, záporná hodnota a 24 hodin a víc: SQL Server je jako `time` odmítne a EF Core den mlčky zahodí |

**Čtení LINQ.** `DateTimeOffset.Parse("…")`, `TimeSpan.Parse("…")` a `Guid.Parse("…")` s jedním řetězcovým literálem v pravopisu výše, `new Guid("…")` a `new TimeSpan(h, m, s)` z nezáporných celočíselných literálů pod jeden den. Konstruktory `DateTimeOffset` (posun je hodnota `TimeSpan`, ne literál) a cokoli jiného zůstává nepřečteno se záznamem, který konstrukci jmenuje.

**Typování řetězce.** Pravidlo rozhodnutí 024 a 232 — řetězec porovnaný se sloupcem, s poddotazem nebo s výrazem daného skaláru a řetězec mezi hodnotami `COALESCE` a `CASE` téhož skaláru dostane ten skalár — platí pro šest skalárů místo tří. To nahrazuje větu rozhodnutí 232, že `DateTimeOffset` zůstává mimo; výčet drží na všech třech místech dál jeden (`ConstantSpelling.Covers`). Řetězec, který v pravopisu skaláru nečte, je `Failure` jako dosud. Zlomek sekundy mezi hodnotami `COALESCE` a `CASE` se odmítá i u `DateTimeOffset` a `Duration` ze stejného důvodu jako u okamžiku (měřítko model nenese).

**Co píší cíle.**

| Cíl | `DateTimeOffset` | `Guid` | `Duration` |
|---|---|---|---|
| T-SQL (Dapper, MyBatis, nativní SQL), HQL NHibernatu | řetězec v apostrofech, převede ho server | totéž | totéž |
| LINQ (EF Core, druhý tvar NHibernatu) | `DateTimeOffset.Parse("…")` | `Guid.Parse("…")` | `TimeSpan.Parse("…")` |
| JPQL Hibernatu | `{ts 'yyyy-MM-dd HH:mm:ss[.f]±hh:mm'}` | nativní SQL | nativní SQL |
| JPQL EclipseLinku | nativní SQL | nativní SQL | nativní SQL |

U Hibernatu volíme ze tří změřených zápisů okamžiku s posunem escape JDBC, protože ho parser JPQL nástroje už čte (`{ts '…'}` s posunem přečte jako `DateTimeOffset`), takže směr Hibernate → Hibernate vrátí, co cíl napsal; typovaný literál `offset datetime` by potřeboval vlastní větev lexeru jen kvůli tomuto místu. Hibernate dobu trvání literálem vyslovit umí, ale jako počet nanosekund vlastního číselného uložení, což je jiná konstanta než čas `time` z varianty 6, a nativní SQL ji napíše tak jako T-SQL.

**Deskriptor.** `TargetFrameworkDescriptor.Constants` je množina skalárů, jejichž konstantu jazyk cíle píše, a stojí vedle `Functions` se stejným výkladem mlčení: skalár, který deskriptor neuvádí, pošle brána do nativního SQL (cíl s API pro nativní dotazy), jinak by dotaz odmítla. Dapper, MyBatis, EF Core a NHibernate uvádějí všechny skaláry, Hibernate všechny kromě `Guid` a `Duration`, EclipseLink všechny kromě `DateTimeOffset`, `Guid` a `Duration`. Nový framework uvede svou množinu a v `AbstractWrappers` se nic nemění (S1).

**Fakta, na kterých volba stojí, drží testy u háčků**, které na nich závisí: převod řetězce serverem `Combined/TypedConstantServerTest`, vložení literálu EF Core `EFCore/EFCoreTypedConstantProviderTest`, parametr LINQ NHibernatu a doslovný literál HQL `NHibernate/NHibernateTypedConstantProviderTest`, a co přijmou Hibernate a EclipseLink, javové `TypedConstantClaimsTest` obou balíků. Upgrade, který fakt změní, selže tam.

## Důsledky

- **Změna chování.** Dotaz LINQ s konstantou `DateTimeOffset`, `Guid` či doby trvání pod den se překládá místo odmítnutí; den a víc a tvar okamžiku bez posunu se odmítají jmenovitě. Řetězec proti sloupci těchto skalárů ze zdroje T-SQL a HQL vychází v LINQ jako typovaná konstanta, která se zkompiluje. Dotaz s takovou konstantou jde do Hibernatu (`Guid`, `Duration`) a do EclipseLinku nativním SQL.
- **Mez.** Konstanta doby trvání je čas `time`: proti sloupci, který dobu trvání ukládá číslem (ticky NHibernatu, nanosekundy Hibernatu), ji v T-SQL a HQL odmítne až server chybou převodu.
- **Kód.** `AbstractWrappers/ConstantSpelling` (pravopis všech šesti skalárů), typování řetězce v `AbstractQueryBuilder`, brána konstant a `TargetFrameworkDescriptor.Constants` se svou množinou v šesti deskriptorech; `LinqQueryParser` (`ReadParsedConstant`, `ReadConstruction`); `JpqlQueryVisitor.Literal` a `JpqlQueryParser.ParseJdbcEscape`.
- **Testy.** Pravidla `Combined/TypedConstantTest` (typování řetězce, zápis v cílech, nativní SQL, deskriptory) a `Combined/LinqTypedConstantTest` (čtení LINQ); fakta v testech jmenovaných výše.
- **Dokumentace.** `architecture.md` §5, `subset.md` 2.8, `open-items.md` (položka o těchto konstantách mizí).
