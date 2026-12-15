# 249 — Celé číslo na místě okamžiku datumové funkce zůstává číslem a cíl, jehož jazyk tam číslo nevezme, píše nativním SQL

Datum: 2026-12-15
Stav: platí
Požadavky: F7, F8, F10, F11, S2
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [234](234-a-string-against-a-datetime-or-a-smalldatetime-is-the-value-the-server-converts-it-into-and-sql-gets-a-moment-in-the-form-every-language-reads-alike.md), [247](247-a-quarter-a-week-and-a-millisecond-are-units-of-date-arithmetic-and-a-target-writes-the-ones-its-language-has.md); měření 2026-12-15: SQL Server (`Combined/DateUnitTest`, *AWholeNumberInThePlaceOfAMomentIsNotItsDayAsText*), Hibernate 7.4.5 (javové `hibernate/DateUnitClaimsTest`)

## Kontext

T-SQL bere na místě okamžiku `DATEADD` a `DATEDIFF` i celé číslo a čte ho jako `datetime` o tolik dní po 1. 1. 1900. Stojí na tom běžný obrat, který okamžik ořízne na začátek dne nebo týdne:

```sql
DATEADD(week, DATEDIFF(week, 0, o.PlacedAt), 0)
```

Model nese číslo jako konstantu, jak ji zdroj napsal, a cíle s T-SQL ji píší zpět beze změny. Cíl Hibernate ji psal do HQL (`timestampdiff(day, 0, o.PlacedAt)`) bez záznamu. Změřili jsme, že Hibernate 7.4.5 takový dotaz odmítne — *Parameter 2 of function 'timestampdiff()' has type 'TEMPORAL', but argument is of type 'java.lang.Integer'* —, tedy že nástroj vydával artefakt, který framework nepřijme. Katalog SEDE obrat obsahuje a s týdnem jako jednotkou (rozh. 247) se čte častěji než dřív.

## Zvažované varianty

1. **Číslo při čtení nahradit okamžikem, kterým je** — `0` literálem `'1900-01-01T00:00:00'`, jak se typuje řetězec na témže místě (rozh. 113). Změřili jsme, že to hodnotu mění: s číslem převede SQL Server na `datetime` i druhý argument a zaokrouhlení `datetime` posune poslední milisekundu dne do dne následujícího; s textem téhož dne ne.

   | Výraz nad `datetime2(3)` `2025-03-31T23:59:59.999` | Hodnota |
   |---|---|
   | `DATEDIFF(day, 0, x)` | 45746 |
   | `DATEDIFF(day, '1900-01-01T00:00:00', x)` | 45745 |

   Věrná náhrada by musela nést i převod druhého argumentu na `datetime`, tedy zaokrouhlení, které jazyky ostatních cílů nemají (rozh. 234 ho nese jen pro řetězec proti sloupci `datetime`). Zamítáme.

2. **Číslo na tom místě nečíst** (`Loss` v projekci, `Failure` v podmínce). Vzalo by překlad i cílům s T-SQL, které obrat píší přesně. Zamítáme.

3. **Ponechat číslo číslem a nechat rozhodnout cíl.** Cíl s T-SQL ho píše, jak stál. Cíl, jehož jazyk na místě okamžiku číslo nevezme, píše dotaz nativním SQL (rozh. 113), kde číslo stojí rovněž, jak stál — tytéž hodnoty.

## Rozhodnutí

**Volíme variantu 3.**

- **Model a čtení se nemění:** celé číslo na místě okamžiku `DATEADD` a `DATEDIFF` je konstanta, kterou zdroj napsal.
- **Dapper, MyBatis** a úniková cesta píší číslo beze změny.
- **Hibernate** píše dotaz s takovým argumentem nativním SQL (`Fallback`, `Expression`) — zapisovač JPQL to pozná v místě emise, jako milisekundu rozhodnutí 247.
- **EF Core** ho nativním SQL píše už dnes: `EF.Functions.DateDiff…` nemá přetížení nad číslem a okamžikem.
- **NHibernate a EclipseLink** píší nativním SQL každou datumovou funkci.

Počet `DATEADD` (první argument) je číslo vždy a pravidlo se ho netýká.

## Důsledky

- **Změna chování.** Cíl Hibernate píše dotaz s celým číslem na místě okamžiku nativním SQL se záznamem; dřív HQL, které Hibernate odmítl.
- **Kód.** `JpqlQueryVisitor` (větev datumových funkcí, `IsWholeNumber`). Model, `AbstractWrappers` ani orchestrace se nemění (S1).
- **Testy.** `Combined/ExpressionVocabularyTest` (*AWholeNumberInThePlaceOfAMomentStaysTheNumber*), `Combined/DateUnitTest` (fakt SQL Serveru), javové `hibernate/DateUnitClaimsTest` (odmítnutí Hibernatu).
- **Dokumentace.** `architecture.md` §5, `subset.md` 2.8.
