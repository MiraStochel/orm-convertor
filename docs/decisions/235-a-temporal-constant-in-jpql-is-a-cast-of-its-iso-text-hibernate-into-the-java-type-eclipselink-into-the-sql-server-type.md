# 235 — Časovou konstantu píše JPQL převodem jejího textu ISO: Hibernate na typ Javy, EclipseLink na typ SQL Serveru

Datum: 2026-12-12
Stav: platí; nahrazuje zápis temporálních literálů escapem JDBC rozh. [077](077-hibernate-wrapper-over-the-shared-jpa-layer.md) a zápis konstanty `DateTimeOffset` v JPQL rozh. [233](233-a-datetimeoffset-a-guid-and-a-duration-are-constants-of-the-model-and-a-target-without-a-literal-for-one-writes-native-sql.md)
Požadavky: F10, F11, F7–F9, S2
Podklad: zadání ([`requirements.md`](../requirements.md), F10 a F11); rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [077](077-hibernate-wrapper-over-the-shared-jpa-layer.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [161](161-a-window-aggregate-is-a-window-of-the-vocabulary-and-the-whole-row-of-a-definition-beside-columns-is-its-columns.md), [232](232-a-string-among-the-values-of-a-coalesce-or-a-case-beside-moments-is-the-moment-the-server-converts-it-into.md), [233](233-a-datetimeoffset-a-guid-and-a-duration-are-constants-of-the-model-and-a-target-without-a-literal-for-one-writes-native-sql.md), [234](234-a-string-against-a-datetime-or-a-smalldatetime-is-the-value-the-server-converts-it-into-and-sql-gets-a-moment-in-the-form-every-language-reads-alike.md); měření 2026-12-12 výpisem SQL obou implementací nad daty v SQL Serveru 2022 kontejneru sady, v JVM s pásmem UTC i `Europe/Prague` a pod jazykem spojení `British` (javové `TemporalConstantClaimsTest` obou balíků); otevřená položka *Escape `{ts}` EclipseLinku může na SQL Serveru zaokrouhlit okamžik na trojsetiny*

## Kontext

Cíle JPA psaly konstantu okamžiku, data a času dne escapem JDBC, který JPQL předepisuje pro temporální literály (Jakarta Persistence 3.2 §4.6.1): `{ts '…'}`, `{d '…'}`, `{t '…'}`, a Hibernate okamžik s posunem escapem `{ts '…±hh:mm'}` (rozh. 077, 233). Rozhodnutí 234 nechalo otevřené, co z escapu udělá EclipseLink, protože SQL Server sám čte escape ODBC `{ts '…'}` jako literál typu `datetime`. Změřili jsme výpisem SQL obou implementací a porovnáním řádků nad sloupci `datetime2(7)`, `datetime`, `date`, `time(7)` a `datetimeoffset(7)`, co databáze dostane:

| Zápis | EclipseLink 5.0.0 | Hibernate 7.4.5 |
|---|---|---|
| `{ts '…'}` | předá beze změny, server čte `datetime`: zlomek zaokrouhlí na trojsetiny (`datetime2` `…30.125` se nerovná `{ts '…30.125'}`, to je `.127`), víc než tři číslice zlomku a rok před 1753 jsou chyba | `cast('…' as datetimeoffset)` se zlomkem uříznutým na šest číslic; text čte přes pásmo JVM: pod `Europe/Prague` z `2025-03-30 02:30` (díra letního času) píše `03:30`, z `1753-01-01 00:00` píše `1752-12-31 23:57:44`; konstanta v projekci a `COALESCE` nad ní vrací okamžik posunutý o posun pásma (`10:20:30` jako `12:20:30`) |
| `{d '…'}` | předá beze změny, server čte `datetime` o půlnoci: přesné, ale rok před 1753 je chyba | `cast('…' as date)`, přesné |
| `{t '…'}` | předá beze změny, server čte `datetime` s dnešním datem: proti `time` chyba 402 vždy, v projekci dnešní datum | `cast('hh:mm:ss' as time)`, zlomek sekundy zahodí |
| `{ts '…±hh:mm'}` | chyba převodu (rozh. 233) | pod UTC správně (rozh. 233); pod `Europe/Prague` `cast('2025-03-30 03:30:00.000' as datetime2)`: místní čas pásma, posun zahozen, zlomek na milisekundy |
| holý řetězec ISO | proti atributu ho převede typem atributu a váže jako parametr, přesně; pod `BIND_PARAMETERS false` (rozh. 113, grupovací klíč s literálem) ho ale po převodu v pásmu JVM píše zase escapem, čas dne jako `{ts '1970-01-01 …'}`; v holé projekci vrací `String` | odmítne (`SemanticException`) |
| `cast('…' as LocalDateTime)` atd. | předá jméno typu Javy SQL Serveru, který ho nezná | `cast('…' as datetime2(7))`, `date`, `time`, `datetimeoffset(7)` s textem beze změny: přesné |
| `cast('…' as datetime2)` atd. | předá jméno typu SQL Serveru a text beze změny: přesné; jen členy výčtu `IN` pod `BIND_PARAMETERS false` převede typem atributu i uvnitř převodu a píše escapem | — |

Přesnými rozumíme stejné řádky a hodnoty jako zdroj v porovnání, výčtu `IN`, `BETWEEN`, mezi hodnotami `COALESCE` a `CASE`, v projekci a v argumentu `timestampdiff`, pod pásmem UTC i `Europe/Prague` a pod jazykem spojení `us_english` i `British`. Rozhodnutí 233 měřilo v kontejneru, jehož JVM běží v UTC, a závislost escapů Hibernatu na pásmu se tam neukáže; konzument ale svou aplikaci v UTC spouštět nemusí a nástroj jeho pásmo nevidí.

Escapy tedy v žádné z obou implementací nejsou literálem, za který je JPQL vydává: EclipseLink je předá databázi, jejíž výklad je `datetime`, Hibernate je převede přes typy `java.sql` v pásmu JVM. Výsledkem jsou jiné řádky bez záznamu (zaokrouhlený okamžik, posunutý okamžik, zahozený zlomek času), jiné hodnoty v projekci a chyby za běhu (čas dne v EclipseLinku, víc než tři číslice zlomku, rok před 1753) — vady F10 a F11, které rozhodnutí 053 nedovoluje vydat.

## Zvažované varianty

1. **Nechat escapy a zapsat mez.** Zamítáme. Jiné řádky bez záznamu nejsou mez, ale vada (053), a v Hibernatu závisí na pásmu, ve kterém konzument aplikaci spustí — na faktu, o kterém nástroj nic neví, takže by mez nešlo ani formulovat jako vlastnost vstupu.

2. **Každý dotaz s časovou konstantou do JPA psát nativním SQL** (rozh. 113). Bezpečné, ale z JPQL by zmizela většina dotazů s datem — porovnání s datem je jedna z nejběžnějších podmínek v katalozích LDBC, FIBEN i SEDE —, ačkoli obě implementace mají zápis, který hodnotu doručí přesně. Nativní SQL je únik pro konstrukci, kterou jazyk cíle nevysloví; tady ji vysloví.

3. **Psát escapy jen tam, kde je implementace doručí přesně, a jinde nativní SQL.** U EclipseLinku by to šlo podle hodnoty (okamžik na celé setiny sekundy od roku 1753, čas dne nikdy), u Hibernatu ne: posun pásma v díře letního času, historický posun i typ `datetimeoffset` v projekci závisejí na pásmu konzumenta, ne na hodnotě. A pravidlo podle hodnoty by z jednoho modelu poslalo `…30.12` do JPQL a `…30.125` do nativního SQL — dva mechanismy pro jednu konstantu.

4. **Psát holý řetězec ISO.** EclipseLink ho proti atributu převede a naváže přesně. Zamítáme: Hibernate řetězec proti časovému atributu odmítne, v EclipseLinku pod voláním, které literály vypisuje do textu (rozh. 113), řetězec po převodu skončí zase escapem, a holá konstanta v projekci vrátí `String`. Zápis by potřeboval tři výjimky a druhý zápis pro Hibernate.

5. **Psát konstantu převodem jejího textu ISO na časový typ, se jménem typu podle implementace.** Text jde do SQL beze změny a databáze ho převede sama, na typ, který hodnotu drží celou (`datetime2(7)`, `date`, `time(7)`, `datetimeoffset(7)`); pásmo JVM ani jazyk spojení do toho nevstupují. Hibernate v `cast` zná typy Javy a na typy SQL Serveru je přeloží, EclipseLink jméno typu předá databázi, jak je — týž fakt, na kterém stojí převod průměru do `DECIMAL(p,s)` a `BIGINT` v EclipseLinku (rozh. 161).

## Rozhodnutí

**Volíme variantu 5. Konstantu okamžiku, data, času dne a okamžiku s posunem píší oba cíle JPA jako `cast('<text ISO>' as <typ>)`: Hibernate na typ Javy `LocalDateTime`, `LocalDate`, `LocalTime`, `OffsetDateTime`, EclipseLink na typ SQL Serveru `datetime2`, `date`, `time`, `datetimeoffset`. Escapy JDBC JPQL nepíše; parser JPQL je dál čte ve zdroji.**

**Proč převod a ne literál.** JPQL má pro časovou hodnotu jen escape, a ten jsme změřili jako nespolehlivý v obou implementacích. Převod textu nechává výklad hodnoty databázi, tedy témuž místu, které ji vykládá ve zdrojích T-SQL a HQL NHibernatu (rozh. 234): všech šest cílů pak z jednoho modelu porovnává tutéž hodnotu (S2). Převod na `datetime2(7)` drží každý okamžik, který model nese, celý — i hodnotu sloupce `datetime` a `smalldatetime`, kterou model nese už převedenou (rozh. 234), protože ta leží na celých setinách či minutách a `datetime2` ji vyjádří přesně.

**Jméno typu je fakt implementace** a drží ho profil (`JpaImplementationProfile.TemporalCasts`), jako drží převody průměru (rozh. 161): visitor JPQL je jeden a jméno bere z profilu. Hibernate jméno typu SQL Serveru nezná, EclipseLink jméno typu Javy předá databázi, která ho nezná; jiná implementace JPA uvede svá jména, nebo profil bez nich nechá visitor psát escapy specifikace.

**Text.** Okamžik s `T` mezi datem a časem (`ConstantSpelling.ForSql`, týž tvar, jaký dostává SQL), datum, čas dne a okamžik s posunem v pravopisu modelu (`ConstantSpelling`). `datetime2`, `date`, `time` a `datetimeoffset` čtou každý z těchto tvarů pod každým jazykem spojení stejně (změřeno, rozh. 234).

**Okamžik s posunem v EclipseLinku** dostává tímtéž převodem zápis, který rozhodnutí 233 nenašlo: změřený `cast('… +01:00' as OffsetDateTime)` EclipseLink předal databázi, která typ Javy nezná, `datetimeoffset` zná. Deskriptor EclipseLinku proto konstantu `DateTimeOffset` uvádí; dotaz s ní zůstává v JPQL místo nativního SQL. `Guid` a `Duration` se nemění — EclipseLink jejich atribut ukládá jinak, než převod textu vyjádří (rozh. 233).

**Výjimka: výčet `IN` pod vypsanými literály.** EclipseLink pod voláním, které literály dotazu vypíše do textu (`InlineLiteralsCall`, rozh. 113, jen u dotazu s literálem v grupovacím klíči), převede každý člen výčtu `IN` typem atributu i uvnitř převodu a napíše ho escapem, který server zaokrouhlí. Dotaz, který to volání potřebuje a má ve výčtu časovou konstantu, píše EclipseLink nativním SQL se záznamem `Fallback` (`JpaImplementationProfile.InlineLiteralsConvertValueLists`). Je to průnik dvou vzácných konstrukcí a jiný zápis výčtu by nebyl týž dotaz.

**Čtení zpět.** Parser JPQL čte převod řetězcového literálu na kterékoli z osmi jmen jako konstantu skaláru (`DateTime`, `Date`, `TimeOfDay`, `DateTimeOffset`) v pravopisu modelu; text, který v tom pravopisu nečte, je `Failure` jako jiná nečitelná konstanta. Směr Hibernate → Hibernate a EclipseLink → EclipseLink tak vrátí, co cíl napsal (rozh. 077).

**Fakta drží testy u háčků:** javové `TemporalConstantClaimsTest` obou balíků (co z escapu, řetězce a převodu udělá implementace a co vrátí, pod UTC i `Europe/Prague`), xUnitové testy zápisu a čtení v `Combined/TypedConstantTest` a `Combined/DateTimeConstantTest`. Upgrade, který fakt změní, selže tam.

## Důsledky

- **Změna chování.** Dotaz s časovou konstantou do Hibernatu a EclipseLinku vrací řádky a hodnoty zdroje v každém pásmu JVM a se zlomkem sekundy celým; čas dne a rok před 1753 v EclipseLinku přestávají selhávat, okamžik s posunem jde do EclipseLinku v JPQL. Dotaz EclipseLinku s literálem v grupovacím klíči a časovou konstantou ve výčtu `IN` jde do nativního SQL.
- **Kód.** `JpaImplementationProfile` (`TemporalCasts`, `InlineLiteralsConvertValueLists`) a jejich hodnoty v obou deskriptorech; `JpqlQueryVisitor.Literal`; kontrola výčtu ve `FinalizeText` `AbstractJpaQueryBuilder`; `JpqlQueryParser.ParseCast`; množina `Constants` EclipseLinku. `AbstractWrappers` ani model se nemění (S1).
- **Dokumentace.** `architecture.md` §5, `subset.md` 2.8, `open-items.md` (položka o escapu mizí).
