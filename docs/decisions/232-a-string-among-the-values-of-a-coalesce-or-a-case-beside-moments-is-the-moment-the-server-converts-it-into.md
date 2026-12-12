# 232 — Textový literál mezi hodnotami `COALESCE` a `CASE`, jejichž ostatní hodnoty jsou okamžik, je okamžik, na který ho server převede; řetězec porovnaný s výrazem-okamžikem také

Datum: 2026-12-12
Stav: platí; výčet skalárů typovaného řetězce (bez `DateTimeOffset`) nahrazuje [233](233-a-datetimeoffset-a-guid-and-a-duration-are-constants-of-the-model-and-a-target-without-a-literal-for-one-writes-native-sql.md); odmítnutí zlomku sekundy mezi hodnotami vedle `datetime` a `smalldatetime` nahrazuje [234](234-a-string-against-a-datetime-or-a-smalldatetime-is-the-value-the-server-converts-it-into-and-sql-gets-a-moment-in-the-form-every-language-reads-alike.md)
Požadavky: F11, F7–F10, S2
Podklad: zadání ([`requirements.md`](../requirements.md), F11: „syntaktickou správnost generovaných souborů“); rozhodnutí [024](024-typed-query-operand.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [061](061-subquery-as-a-condition-operand.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [107](107-an-expression-is-the-sixth-operand-shape-and-stands-wherever-an-operand-stands.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md); měření 2026-12-12 proti SQL Serveru 2025 (`Combined/MomentAmongValuesTest`, *TheServerGivesTheValueTheTypeOfTheMomentAndConvertsTheString*), spuštěním všech směrů kategorie `CoalesceOfAMomentWithAString` nad daty v obou sadách a výpisem SQL, které z ní píše Hibernate 7.4.5; spuštění překladů nástroje nad daty při srovnání s jazykovými modely z 2026-12-08; otevřená položka *`COALESCE` okamžiku s textovým literálem se odmítá*

## Kontext

T-SQL ani HQL nemají literál okamžiku: píší ho řetězcem a jejich gramatiky ho od řetězce nerozliší, takže čtečky nesou `ScalarType.String` (rozh. 024). Šablona builderu řetězec typuje tam, kde okolí říká, že jde o okamžik: v porovnání podle časového sloupce nebo poddotazu na druhé straně (rozh. 024, 061) a na místě okamžiku funkcí `DATEADD` a `DATEDIFF` podle pozice (rozh. 113). Třetí místo, kde zdroj řetězec jako okamžik píše, pravidlo nemělo: hodnotu `COALESCE` a `CASE` vedle okamžiku.

```sql
SELECT DATEDIFF(day, i.IssuedAt, COALESCE(i.PaidAt, '2025-03-31')) AS Age FROM Invoices AS i
```

Brána výrazů (rozh. 107) odvodí pro argumenty skaláry `DateTime` a `String`, které se nesjednotí, a dotaz odmítne: `Failure` (`Expression`), „scalars that do not unify into one“. Odmítnutí je hlasité a řádky nemění, ale odmítá platný a běžný zdroj: výchozí hodnota za chybějící datum je idiom každé evidence s nepovinným datem.

Co s takovým výrazem dělá server, jsme změřili (SQL Server 2025, test výše):

| Výraz | Typ hodnoty | Hodnota řetězce |
|---|---|---|
| `COALESCE(@datetime2, '2025-03-31')` | `datetime2` | `2025-03-31 00:00:00` |
| `COALESCE('2025-03-31', @datetime2)` | `datetime2` | totéž; pozice nerozhoduje |
| `ISNULL(@datetime2, '2025-03-31')` | `datetime2` | totéž |
| `CASE WHEN … THEN '2025-03-31 10:20:30' ELSE @datetime2 END` | `datetime2` | `2025-03-31 10:20:30` |
| `COALESCE(@date, '2025-03-31')` | `date` | `2025-03-31` |
| `COALESCE(@time, '10:20:30')` | `time` | `10:20:30` |
| `COALESCE(@datetime2_3, '2025-03-31 10:20:30.1239')` | `datetime2(3)` | `2025-03-31 10:20:30.124` |

Hodnota má typ nejvyšší priority mezi argumenty, datum, čas i okamžik mají prioritu nad textem, a řetězec se proto převádí na ně — včetně měřítka: zlomek sekundy se zaokrouhlí na měřítko okamžiku vedle (vedle `datetime2(0)` na celou sekundu). Řetězec, který se převést nedá (`'n/a'`), shodí dotaz za běhu chybou 241, a to jen na řádku, kde na něj dojde. Řetězec s časem dne vedle sloupce `date` server mlčky ořízne na datum. Zápis mimo ISO 8601 (`'03/04/2025'`) čte podle jazyka spojení: pod `us_english` 4. března, pod češtinou 3. dubna.

Při měření vyšla najevo sousední díra téhož druhu. Řetězec porovnaný s *výrazem*, jehož hodnota je okamžik (`DATEADD(day, 1, o.PlacedAt) > '2025-01-01'`), pravidlo rozhodnutí 024 netypovalo, protože se ptá jen na sloupec a poddotaz. Brána ho propustila a cíl LINQ vydal `o.PlacedAt.AddDays(1) > "2025-01-01"`, text, který se nezkompiluje (F11), bez záznamu.

## Zvažované varianty

1. **Ponechat odmítnutí a zapsat ho do katalogu podmnožiny.** Nejmenší zásah a žádné riziko jiné hodnoty. Zamítáme: překlad existuje ve všech šesti cílech, pravidlo, které ho dává, už šablona má pro dvě sousední místa, a mez by stála jen na tom, že třetí místo nikdo nedopsal. Díru v porovnání s výrazem by varianta neřešila vůbec.

2. **Nechat řetězec řetězcem a bránu naučit, že text vedle okamžiku se sjednotí na okamžik.** Cíle se SQL a HQL by vypsaly řetězec zpět a převod by nechaly serveru, jak to dělá zdroj. LINQ ale `DateTime? ?? string` nezkompiluje, takže by cíl potřeboval vlastní převod při zápisu, a visitor by při něm musel znovu odvodit, co brána už ví. Byly by to dva výklady jednoho literálu — řetězec v modelu, okamžik v emisi — a týž rozpor, kvůli kterému rozhodnutí 024 dalo konstantě skalár v modelu, ne v emisi. Zamítáme.

3. **Obalit řetězec převodem (`CAST('2025-03-31' AS datetime2)`).** Význam by nesl model výslovně. Slovník převodů ale okamžik jako cíl převodu nemá (rozh. 113: `INT`, `BIGINT`, `REAL`, `FLOAT`, `NVARCHAR(MAX)`), EclipseLink nemá `Cast` vůbec, a konstanta okamžiku v modelu už existuje. Převod navíc k pevné konstantě nic nepřidá. Zamítáme.

4. **Typovat literál skalárem hodnot vedle něj.** Řetězec mezi hodnotami `COALESCE` a `CASE` dostane časový skalár ostatních hodnot, tedy přesně typ, na který ho převádí server, a model dál nese konstantu okamžiku, kterou každý visitor umí.

## Rozhodnutí

**Volíme variantu 4. Řetězcový literál mezi hodnotami `COALESCE` nebo `CASE`, jejichž ostatní hodnoty mají jeden časový skalár, se v šabloně builderu typuje tímto skalárem — tak, jak ho typuje server. Stejným pravidlem dostává časový skalár řetězec porovnaný s výrazem, jehož hodnota je okamžik. Je to jedno pravidlo rozhodnutí 024 na dvou dalších místech, ne nový mechanismus.**

**Kdy se typuje.** Výraz je `COALESCE` (čtečka T-SQL tak čte i `ISNULL`) nebo `CASE` a aspoň jedna jeho hodnota je řetězcový literál. Ostatní hodnoty, které skalár mají, mají všechny týž a je to `DateTime`, `Date` nebo `TimeOfDay`; hodnota bez skaláru (parametr, literál `NULL`) se nepočítá, jako se nepočítá ve sjednocení brány. Pozice literálu nerozhoduje, protože nerozhoduje ani na serveru. Výraz se typuje po svých listech, takže vnořený `COALESCE` nebo `CASE` už odpovídá okamžikem, kterým se staly jeho literály, a `DATEDIFF(day, a, COALESCE(b, '2025-03-31'))` projde celý.

**Kdy ne.** Vedle textu zůstává řetězec řetězcem, ať se čte jakkoli (`COALESCE(c.Name, '2025-03-31')`). Vedle hodnoty jiného skaláru, vedle dvou různých časových skalárů (datum a okamžik) a vedle `DateTimeOffset` pravidlo nezasahuje a rozhoduje brána jako dosud, tedy `Failure` neslučitelných skalárů. `DateTimeOffset` zůstává mimo, jako je mimo v porovnání: rozhodnutí 024 typuje řetězec na `DateTime`, `Date` a `TimeOfDay` a tato tři místa mají držet jeden výčet.

**Zápis řetězce.** Platí totéž, co rozhodnutí 024 stanovilo pro porovnání: přijímají se rozšířené tvary ISO 8601 — datum, datum s časem dne po mezeře či `T`, čas dne, v porovnání každý s volitelným zlomkem —, protože jen ty čte T-SQL i HQL stejně bez ohledu na jazyk spojení. Model nese okamžik vždy s časem dne a zlomek jen tehdy, když ho zdroj napsal. Jiný řetězec je `Failure` (`Expression`) se jménem řetězce a výrazu: server by na něm selhal až za běhu, nebo by ho četl podle jazyka spojení. Čas dne vedle hodnoty `Date` je táž chyba; server by ho mlčky ořízl, což je změna hodnoty, kterou rozhodnutí 053 nepřipouští.

**Zlomek sekundy se mezi hodnotami odmítá.** Server ho zaokrouhlí na měřítko okamžiku vedle a to měřítko model nenese. Cíl, který píše řetězec (T-SQL, HQL NHibernatu), by zaokrouhlil se serverem; cíl, který píše typovanou konstantu, ne — Hibernate 7.4.5 z `{ts '…'}` píše `cast('… .000000' as datetimeoffset)` a zlomek nese celý (změřeno výpisem SQL kategorie). Dva cíle by tak z jednoho modelu vrátily různé hodnoty (S2), proto `Failure` (`Expression`) s radou napsat okamžik na sekundy. V porovnání zlomek zůstává: tam server řetězec na měřítko sloupce nezaokrouhluje (změřeno proti `datetime2(0)`).

**Porovnání s výrazem.** Skalár druhé strany porovnání dává vedle sloupce a poddotazu i výraz: `DATEADD`, `COALESCE` a `CASE` nad okamžiky, `GETDATE()`. Strana, která je výraz, se typuje první, aby řetězec proti ní viděl skalár, který výraz má po otypování svých vlastních literálů. Řetězec mimo ISO 8601 je tu `Failure` (`Filtering`) jako u sloupce. Výraz jiného skaláru (`UPPER(c.Name) = '2025-01-01'`, `DATEDIFF(…) > 0`) nemění nic.

**Co píší cíle.** Nic nového: konstanta časového skaláru má větev v každém visitoru. T-SQL (Dapper, MyBatis, nativní SQL) a HQL NHibernatu ji píší řetězcem ISO, který server převede jako ve zdroji; LINQ `DateTime.Parse("…")`, `DateOnly.Parse`, `TimeOnly.Parse` vpravo od `??`; JPQL escapem JDBC `{ts '…'}`, `{d '…'}`, `{t '…'}`. Že všech šest cílů vrátí hodnotu zdroje, drží kategorie `CoalesceOfAMomentWithAString` ve všech směrech nad daty: zákazník bez objednávky v levém joinu dostává konstantu.

**Čtení LINQ.** Aby kategorii uměl vyslovit i zdroj LINQ, čte sdílená čtečka LINQ přetypování `(DateTime?)x`, `(DateOnly?)x` a `(TimeOnly?)x` jako hodnotu samu. Je to zdvih, který zapisovatel LINQ sám dává levé straně `??` nad hodnotou, již C# typuje jako nenullovatelnou (řádek vnější strany joinu); nic nepřevádí, C# do něj přetypuje jen z téhož typu a SQL má pro obojí jeden typ. Čtečka tak bere zpět tvar, který zapisovatel vydává; dosud ho četla se záznamem `Loss` a projekci zahodila.

## Důsledky

- **Změna chování.** Dotaz s řetězcem vedle okamžiku v `COALESCE` nebo `CASE` se překládá místo odmítnutí. Dotaz, který porovnává výraz-okamžik s řetězcem mimo ISO 8601, se nově odmítá (`Failure`); dosud vycházel a v cíli LINQ se nezkompiloval. Dotaz, který ho porovnává s řetězcem ISO, vychází ve všech cílech s konstantou okamžiku.
- **Kód.** `AbstractQueryBuilder.TypeMomentsAmongValues`, volané z `TypeDateArguments`; `TemporalScalarOf` bere i výraz a `TypeTemporalLiterals` nad porovnáním typuje stranu-výraz první; hláskování a slova záznamu sdílí `Spell` a `Expected`. `LinqQueryParser.ReadNumericCast` čte zdvih okamžiku. Model, brána, visitory ani deskriptory se nemění a nový framework nic neplatí (S1).
- **Testy.** `Combined/MomentAmongValuesTest` (fakta serveru, typování, co zůstává, odmítnutí, zdvih v LINQ); kategorie `CoalesceOfAMomentWithAString` v manifestu tvarů a v diferenciální matici obou sad.
- **Dokumentace.** `architecture.md` §5 (*Výraz*) a tabulka kroků generování, `subset.md` 1 a 2.8, `open-items.md` (položka o `COALESCE` mizí, přibývá položka o `smalldatetime`).

## Co rozhodnutí nerozhoduje

Aritmetiku okamžiku s řetězcem ani řetězec jako argument `YEAR`, `MONTH` a `DAY` pravidlo netypuje; žádný vstup je neukázal. Sloupec `smalldatetime` zaokrouhluje řetězec na minutu i v porovnání, takže řetězec s vteřinami proti němu dává v cíli s typovanou konstantou jiný výsledek už podle rozhodnutí 024; model typ `smalldatetime` od `datetime2` nerozlišuje a vede to otevřená položka.
