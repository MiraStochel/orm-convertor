# 252 — `ISNULL` je funkce typovaná prvním argumentem; cíl, který ji nemá, píše `COALESCE` jen tam, kde je hodnota táž

Datum: 2026-12-16
Stav: platí; nahrazuje čtení `ISNULL` jako `COALESCE` dvou argumentů rozh. 107
Požadavky: F7, F8, F10, F11, T2, T3, S2
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [107](107-an-expression-is-the-sixth-operand-shape-and-stands-wherever-an-operand-stands.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [169](169-a-fixed-width-value-is-the-value-sql-returns-in-every-target.md), [232](232-a-string-among-the-values-of-a-coalesce-or-a-case-beside-moments-is-the-moment-the-server-converts-it-into.md); měření 2026-12-16: SQL Server (`Combined/IsNullTest`, *IsNullHasTheTypeOfItsFirstArgument*, *AReplacementOutsideTheRangeIsAnOverflow*)

## Kontext

Rozhodnutí 107 přečetlo `ISNULL(a, b)` jako „T-SQL vlastní zápis `COALESCE` dvou argumentů" a cíle ho psaly svým `coalesce`, `??`. Nález: `ISNULL(m.Country, 'unknown')` nad sloupcem `CHAR(2)` ze zdroje Dapper do Hibernatu — T-SQL vrátí `'un'`, artefakt `coalesce(m.Country, 'unknown')` vrátí `'unknown'`, bez záznamu.

Ty dvě funkce se liší typem výsledku: `ISNULL` má typ prvního argumentu a druhý do něj SQL Server převede, `COALESCE` má typ nejvyšší priority mezi argumenty. Změřili jsme nad SQL Serverem sady (`Combined/IsNullTest`):

| První argument (`NULL`) | Náhrada | `ISNULL` | `COALESCE` |
|---|---|---|---|
| `char(2)` | `'unknown'` | `un` | `unknown` |
| `varchar(3)` | `'abcdef'` | `abc` | `abcdef` |
| `char(5)` | `'ab'` | `ab␣␣␣` | `ab` |
| `int` | `2.7` | `2` | `2.7` |
| `decimal(5,2)` | `1.239` | `1.24` | `1.239` |
| `datetime` | `datetime2` `…30.1234567` | `…30.123` | `…30.1234567` |
| `date` | `datetime` `…10:20:30` | `2025-03-31` | `2025-03-31 10:20:30.000` |
| `tinyint` | `300` | chyba přetečení | `300` |
| `int`, `varchar(3)`, `float` | `0`, `''`, `1.5` | totéž | totéž |

Záleží tedy na typu prvního argumentu a na tom, zda ho náhrada unese beze změny. EF Core, HQL i JPQL mají jen `COALESCE` (`??`, `coalesce`); zápis „převeď náhradu do typu prvního argumentu" nemají obecně — převod slovníku (rozh. 113) zná pět skalárů bez délky a přesnosti, ne `char(2)` ani `decimal(5,2)`.

## Zvažované varianty

1. **Dál číst `ISNULL` jako `COALESCE`.** Zamítáme: tabulka ukazuje jiné hodnoty bez záznamu, F11 i T3.
2. **Cíl bez `ISNULL` převede náhradu do typu prvního argumentu.** Jen kde jazyk cíle převod do toho typu má — u textu s délkou, desetinného čísla s přesností a okamžiku s přesností nemá žádný z cílů. Zbytek by stejně musel jinam; dvě cesty místo jedné. Zamítáme.
3. **Odmítnout `ISNULL` v každém cíli bez něj.** Vzalo by překlad nejběžnějším tvarům (`ISNULL(x, 0)`, `ISNULL(s, '')`), u nichž jsou hodnoty prokazatelně tytéž (katalog SEDE). Zamítáme.
4. **`ISNULL` je vlastní funkce slovníku. SQL ji píše jako `ISNULL`; cíl, jehož jazyk ji nemá, ji píše svým `COALESCE`, kde brána ukáže, že je hodnota táž, a jinde nativním SQL.**

## Rozhodnutí

**Volíme variantu 4.**

- **Model.** `QueryFunction.IsNull` se dvěma argumenty; čtečka T-SQL čte `ISNULL` jako ni. Skalár výsledku je skalár prvního argumentu. Kde se `COALESCE` chová jako „první nenulová hodnota" (parametr typovaný sousedem, řetězec okamžiku mezi hodnotami podle rozh. 232, hodnota pevné šířky podle rozh. 169), chová se tak i `IsNull`.
- **Zápis.** T-SQL (Dapper, MyBatis, úniková cesta) píše `ISNULL(a, b)`. Deskriptory EF Core, NHibernatu, Hibernatu a EclipseLinku funkci nemají (rozh. 113): brána šablony takový dotaz pošle do nativního SQL se záznamem `Fallback` (`Expression`) — s výjimkou, kterou brána ukáže, a tu cíl píše svým `COALESCE`.
- **Kdy brána ukáže, že je hodnota táž** (z toho, co zná: skalár obou argumentů a u sloupce co říká mapování):

  | Skalár prvního argumentu | Náhrada |
  |---|---|
  | text proměnné šířky | prázdný řetězec; řetězec v ASCII nejvýš tak dlouhý, jakou délku uvádí mapování |
  | text pevné šířky | řetězec v ASCII právě té délky (kratší by `ISNULL` doplnil mezerami) |
  | celé číslo | celé číslo v rozsahu skaláru; hodnota téhož skaláru |
  | desetinné číslo | nula; celé číslo, jehož číslice přesnost a měřítko z mapování unesou |
  | plovoucí čárka | jakékoli číslo (`COALESCE` má týž typ) |
  | okamžik, datum, čas, GUID | řetězec, který oba převedou do typu prvního argumentu |
  | pravdivostní hodnota | hodnota téhož skaláru |

  Cokoli jiného brána neukáže a cíl píše nativním SQL. Neznámá délka textu, sloupec jiného okamžiku, desetinné číslo bez přesnosti v mapování: hodnota se může lišit, a únikové SQL ji vrátí, jak ji vrátí zdroj.

Proč brána a ne čtečka: délka a přesnost sloupce přicházejí z mapování a z katalogu (rozh. [015](015-mapping-fact-completion-from-the-catalog.md)) až po čtení dotazu — v nálezu šířku `char(2)` dodal právě katalog.

## Důsledky

- **Změna chování.** Zdroj T-SQL: `ISNULL` jde do cílů s T-SQL beze změny (dřív `COALESCE`); do EF Core, NHibernatu, Hibernatu a EclipseLinku jako `COALESCE` jen v tvarech tabulky, jinak nativním SQL (`Fallback`).
- **Kód.** `QueryFunction.IsNull`, `QueryExpression.Arity`, `SqlQueryReader`, `SqlQueryVisitor`, brána `AbstractQueryBuilder.IsNullIsCoalesce`, deskriptory čtyř cílů bez T-SQL; visitory LINQ, HQL a JPQL píší přijaté `IsNull` jako `COALESCE`. Orchestrace se nemění (S1).
- **Testy.** `Combined/IsNullTest` (fakta SQL Serveru a zápis do šesti cílů), `Combined/ExpressionOperandTest` (*IsNullComesBackAsIsNull*).
- **Dokumentace.** `architecture.md` §5, `subset.md` 1.2 a 2.8.
