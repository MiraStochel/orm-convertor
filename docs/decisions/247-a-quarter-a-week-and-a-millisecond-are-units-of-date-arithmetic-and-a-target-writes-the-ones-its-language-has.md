# 247 — Čtvrtletí, týden a milisekunda jsou jednotky datumové aritmetiky a cíl píše ty, které jeho jazyk má

Datum: 2026-12-15
Stav: platí; nahrazuje výčet šesti jednotek `DateUnit` rozh. 113
Požadavky: F7, F8, F10, F11, T2, S1, S2
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [107](107-an-expression-is-the-sixth-operand-shape-and-stands-wherever-an-operand-stands.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md); měření 2026-12-15: EF Core 10.0.10 přes `ToQueryString()` (`EFCore/EFCoreDateUnitProviderTest`), řádky nad daty (`Combined/DateUnitTest`), Hibernate 7.4.5 proti SQL Serveru (javové `hibernate/DateUnitClaimsTest`)

## Kontext

Rozhodnutí 113 vzalo do slovníku `DATEADD` a `DATEDIFF` s uzavřeným výčtem šesti jednotek (rok až sekunda). Datepart mimo ně čtečka T-SQL nečetla a katalog podmnožiny to u týdne, čtvrtletí a milisekundy zdůvodňoval větou „mohly by změnit hodnotu". Srovnání s jazykovým modelem (2026-12-08) ten důvod vyvrátilo pro cíl, který jednotku má: `DATEDIFF(WEEK, …)` přeložené do EF Core jako `EF.Functions.DateDiffWeek` vrátilo hodnoty zdroje, kdežto nástroj sloupec vypustil (`Loss`).

Hodnotu by změnil cíl, který jednotku počítá jinak než T-SQL — ten počítá překročené hranice, u týdne hranici neděle bez ohledu na `DATEFIRST`. To je vlastnost cíle, ne jednotky, a dá se změřit. Změřili jsme:

| Cíl | Čtvrtletí | Týden | Milisekunda |
|---|---|---|---|
| T-SQL (Dapper, MyBatis, úniková cesta) | `quarter` | `week` | `millisecond` |
| EF Core 10.0.10, rozdíl | žádná metoda `EF.Functions` | `DateDiffWeek` → `DATEDIFF(week, …)` | `DateDiffMillisecond` → `DATEDIFF(millisecond, …)` |
| EF Core 10.0.10, přičtení | .NET nemá `AddQuarters` | .NET nemá `AddWeeks` | `AddMilliseconds(n)` → `DATEADD(millisecond, CAST(n AS int), …)` |
| Hibernate 7.4.5, `timestampdiff` a `timestampadd` | hodnoty `DATEDIFF` a `DATEADD` | hodnoty `DATEDIFF` a `DATEADD` — sobotní noc a nedělní ráno jsou týden od sebe | není jednotkou HQL: *Could not interpret path expression 'millisecond'* |
| NHibernate 5.7.0, EclipseLink 5.0.0 | datumovou aritmetiku nemají vůbec (rozh. 113) | | |

## Zvažované varianty

1. **Opravit jen důvod v katalogu** („slovník jednotku nenese") a nečíst dál. Zamítáme: tři z šesti cílů píší jednotku slovem T-SQL beze změny, dva další ji z větší části mají, a vypuštěný sloupec či odmítnutý filtr je cena za nic.

2. **Jednotku nést jen do cílů s T-SQL** a pro ostatní dotaz odmítnout. Zamítáme: cíl, jehož jazyk tvar nemá, píše dotaz nativním SQL (rozh. 113); odmítnutí by pro stejnou situaci zavedlo druhé pravidlo.

3. **Přepsat při čtení na jednotku, kterou mají všichni** — týden jako sedm dní, čtvrtletí jako tři měsíce. Pro `DATEADD` je přepis přesný, pro `DATEDIFF` ne: rozdíl v týdnech je počet nedělních hranic, ne podíl dní sedmi, a rozdíl ve čtvrtletích není podíl měsíců třemi. Dvě pravidla pro jednu jednotku podle funkce; zamítáme.

4. **Tři jednotky do výčtu a cíl píše ty, které jeho jazyk má.** Čte je každý zdroj, který je vysloví; cíl bez slova pro jednotku píše dotaz nativním SQL v místě emise, týmž kanálem jako datum bez času s `AddHours` (rozh. 113).

## Rozhodnutí

**Volíme variantu 4. `DateUnit` nese vedle šesti jednotek čtvrtletí, týden a milisekundu.**

- **Čtení.** T-SQL: `quarter`, `qq`, `q`; `week`, `wk`, `ww`; `millisecond`, `ms`. LINQ zdroje EF Core: `EF.Functions.DateDiffWeek`, `DateDiffMillisecond`, `AddMilliseconds`. HQL 7.4: `week` a `quarter` v `timestampdiff` i `timestampadd`.
- **Zápis.** T-SQL píše všechny tři. EF Core píše rozdíl v týdnech a milisekundách a přičtení milisekund; rozdíl ve čtvrtletích a přičtení týdnů či čtvrtletí píše nativním SQL (`Fallback`, `Expression`), stejně jako přičtení milisekund k datu bez času. Hibernate píše týden a čtvrtletí; milisekundu nativním SQL. NHibernate a EclipseLink píší nativním SQL každý dotaz s datumovou funkcí, jako dosud.
- **Mimo slovník zůstávají** ostatní dateparty T-SQL (den roku, den týdne, mikrosekunda, nanosekunda, ISO týden): srovnání je neukázalo a žádný z katalogů je nenese, takže je neměříme a nebereme. Čtečka je jmenuje a podle rozhodnutí 070 sloupec vypustí, nebo dotaz odmítne.

**Proč o jednotce rozhoduje místo emise, ne deskriptor.** Deskriptor nese funkce (`Functions`), a obě funkce cíle EF Core i Hibernate mají. Která jednotka má slovo, záleží u EF Core navíc na funkci (milisekundy přičte, čtvrtletí neodečte) — tabulka jednotek po funkcích v deskriptoru by opakovala, co visitor píše, a nikdo jiný by ji nečetl.

## Důsledky

- **Změna chování.** `DATEADD` a `DATEDIFF` s týdnem, čtvrtletím a milisekundou se čtou a překládají; dřív `Loss` v projekci a `Failure` v podmínce.
- **Kód.** `Model/DateUnit`; `SqlQueryReader.ReadDateFunction`, `SqlQueryVisitor.DatePart`; `LinqQueryVisitor.DateAdd`, `EFCoreLinqQueryVisitor.DateDiff`, `EFCoreLinqQueryParser.TryReadProviderFunction`, `LinqQueryParser` (`AddMilliseconds`); `JpqlQueryVisitor` (jednotka a milisekunda), `JpqlQueryParser.ParseDateFunction`. `AbstractWrappers` ani orchestrace se nemění (S1).
- **Testy.** `EFCore/EFCoreDateUnitProviderTest`, javové `hibernate/DateUnitClaimsTest` (fakta frameworků); `Combined/ExpressionVocabularyTest` (tvary po cílech, čtení zpět), `Combined/DateUnitTest` (čtvrtý stupeň v EF Core).
- **Dokumentace.** `architecture.md` §4.4 a §5, `subset.md` 1.2 a 2.8.
