# 243 — `All` a `Any` mimo kvantifikátor SQL jsou `NOT EXISTS` a `EXISTS`, počet různých řádků entity je počet jejích klíčů a `size()` je korelovaný počet

Datum: 2026-12-14
Stav: platí; nahrazuje odmítnutí `All` nad jiným predikátem rozh. 119, odmítnutí kvantifikátoru s `==` a `!=` nad hodnotou, která smí být `NULL`, rozh. 156 a odmítnutí `count(distinct c)` a `Distinct().Count()` rozh. 102 pro entitu se známým klíčem
Požadavky: F7, F8, F10, F11, T2, S1, S2
Podklad: rozhodnutí [061](061-subquery-as-a-condition-operand.md), [073](073-distinct-as-a-flag-of-the-query-scope.md), [101](101-a-join-along-an-association-path-is-derived-from-the-relation.md), [102](102-aggregate-distinct-like-escape-and-a-parameter-among-listed-values-are-carried.md), [112](112-a-query-as-a-row-source-is-a-named-intermediate-result.md), [119](119-quantified-comparison-as-a-comparison-with-a-quantifier.md), [156](156-a-linq-predicate-carries-sql-three-valued-logic-in-both-directions.md); měření 2026-12-14: `Combined/LinqNullSemanticsTest`, `NHibernate/NHibernateHqlProviderTest`, javové `hibernate/CountOverAJoinVariableClaimsTest` a `eclipselink/CountOverAJoinVariableClaimsTest`

## Kontext

Čtyři konstrukce nástroj odmítal se zdůvodněním, které srovnání s jazykovým modelem (2026-12-08) nepotvrdilo:

| Konstrukce | Dosavadní důvod | Co platí |
|---|---|---|
| LINQ `All(predikát)`, který není jedním porovnáním proti prvku, a `All`/`Any` s `==` či `!=` nad hodnotou, která smí být `NULL` | kvantifikátor SQL takovou shodu nenese (119, 156) | oba providery píší `All` jako `NOT EXISTS` řádku, pro který predikát neplatí — a `EXISTS` s podmínkou model nese |
| LINQ `(… select o).Distinct().Count()` | „SQL ten tvar nemá" (102) | `COUNT(*)` nad `DISTINCT` mezivýsledkem |
| JPQL a HQL `count(distinct c)` | „`COUNT(DISTINCT *)` nemá tvar jediného agregátu" (102) | různé řádky entity jsou její různé klíče: `COUNT(DISTINCT klíč)` |
| JPQL a HQL `size(c.kolekce)` | funkce mimo slovník | korelovaný `COUNT(*)` přes vztah, jak ho implementace píší |

Změřili jsme:

| Fakt | Kde |
|---|---|
| EF Core 10.0.10: `All(p)` vrací řádky, pro které neexistuje řádek řetězu, kde `p` v logice C# neplatí; `Any(v => v == x)` nad promítnutou hodnotou páruje `NULL` s `NULL` | `Combined/LinqNullSemanticsTest`, řádky EF Core proti přeloženému SQL |
| EF Core: `Distinct().Count()` nad celou entitou za joinem počítá entitu jednou; `Select(sloupec).Distinct().Count()` počítá `NULL` jako hodnotu | tamtéž |
| NHibernate 5.7.0: `count(distinct o)` píše jako `count(distinct purchase1_.OrderId)`; `size(o.Items)` jako `(select count(items1_.OwnerId) from Items items1_ where owner0_.Id=items1_.OwnerId)` | `NHibernate/NHibernateHqlProviderTest` |
| Hibernate 7.4.5 a EclipseLink 5.0.0: `count(distinct c)` proměnné levého joinu počítá různé klíče (`1:2`, `2:1`, `3:0`), kořene za joinem `2` vedle `count(p)` = `3` | javové `CountOverAJoinVariableClaimsTest` obou implementací |

`size()` definuje Jakarta Persistence 3.2 (§4.6.17.2.2) jako počet prvků kolekce; kolekci s filtrem řádků či jiným klíčem odmítá už čtení joinu po cestě (rozh. 225, 226).

## Zvažované varianty

1. **Nechat odmítnuté.** Zamítáme: u každé ze čtyř existuje překlad do konstrukcí, které model nese, a u dvou byl důvod v katalogu nepravdivý („SQL ten tvar nemá").

2. **Rozšířit model** — kvantifikátor s párováním `NULL`, agregát nad celým řádkem, funkce `Size`. Zamítáme: každý by byl druhým tvarem faktu, který model už vysloví (`EXISTS`, `COUNT` nad klíčem, skalární poddotaz), a šest builderů by ho muselo psát nebo odmítat.

3. **Přepsat při čtení do nesených konstrukcí.** Čtečka zná sémantiku svého zdroje a mapování entity; přepis je na jednom místě a cíle se nemění.

## Rozhodnutí

**Volíme variantu 3.**

**`All` a `Any` (čtečka LINQ).** Kvantifikované porovnání rozh. 119 zůstává tam, kde je exaktní. Jinde:

- `All(p)` nad jakýmkoli predikátem se čte jako `NOT EXISTS` nad řetězem s filtrem „`p` neplatí": predikát se neguje, jak ho neguje provider zdroje (rozh. 156 — EF Core s testy na `NULL`, NHibernate jako `NOT`), takže řádky jsou řádky zdroje. `EXISTS` je dvouhodnotový a jeho negace stojí, jak je napsaná.
- `Any(v => v == x)` nad promítnutou hodnotou, která smí být `NULL`, se čte jako `EXISTS` s porovnáním, jak ho provider porovnává.
- Nad řetězem končícím projekcí je prvkem promítnutá hodnota, ne řádek: projekce z řetězu odchází (`EXISTS` žádnou hodnotu nečte) a predikát dostane promítnutý výraz na místo prvku. Projekce více hodnot se odmítá jmenovitě.
- Negace kvantifikátoru v EF Core nad hodnotou, která smí být `NULL`, zůstává odmítnutá (rozh. 156).

**Počet různých řádků entity.**

- JPQL a HQL `count(distinct c)`: nad klíčem o jednom sloupci `COUNT(DISTINCT c.klíč)`, jak ho píší všechny tři implementace. Nad klíčem o více sloupcích zůstává operand celého řádku a brána ho odmítá (`Failure`, `Aggregation`): T-SQL nemá `COUNT(DISTINCT a, b)` a tvar s mezivýsledkem by dotaz přestavěl uvnitř brány.
- LINQ `Distinct().Count()`: rozsah promítne sloupce klíče entity místo celého řádku, `DISTINCT` stojí nad nimi a počet nad výsledkem rozsahu jako nad mezivýsledkem (rozh. 112) — jeden tvar pro klíč o jednom i více sloupcích. Entita bez známého klíče a spojený řádek více entit se odmítají jmenovitě. `Count()` za `Distinct()` nad projekcí pojmenovaných sloupců je počet řádků jejího výsledku (rozh. 242).

**`size()` (čtečky JPQL a HQL).** `size(c.kolekce)` se čte jako skalární poddotaz `(SELECT COUNT(*) FROM <cíl vztahu> kolekce WHERE <páry sloupců vztahu>)`: podmínka se odvozuje ze vztahu jako u joinu po asociační cestě (rozh. 101) a řádky poddotazu nesou jméno kolekce — jediné jméno, které jim zdroj dal. Co odmítá join po cestě (vztah bez sloupců, N:M přes spojovací entitu, filtr kolekce, jiný klíč), odmítá i počet; `size` nad referencí a nad jménem, které dotaz deklaruje jako alias, se odmítá jmenovitě.

**Proč při čtení, a ne v bráně.** Každý z přepisů stojí na faktu zdroje — jak provider neguje, co je klíč entity, který vztah kolekce jmenuje — a ten zná čtečka. Brána by musela dotaz přestavovat pro všech šest cílů podle sémantiky, která jí nepatří.

## Důsledky

- **Změna chování.** Čtyři konstrukce se překládají; dřív `Failure`. `count(distinct c)` nad složeným klíčem zůstává odmítnutý s upřesněnou větou.
- **Kód.** `LinqParsing/LinqQueryParser` (`All`, `Any`, `OverTheRowsOfTheChain`, `countsDistinctRows`, `ProjectTheKeys`); `JakartaPersistence/JpqlQueryParser` a `NHibernateWrappers/NHibernateHqlQueryParser` (`AggregateOfVariable`, `ParseSize`). Model, `AbstractWrappers` (kromě věty záznamu) ani orchestrace se nemění (S1).
- **Testy.** `Combined/LinqNullSemanticsTest`, `Combined/QuantifiedComparisonTest`, `Combined/CountOfAVariableTest`, `Combined/CollectionSizeTest`, `NHibernate/NHibernateHqlProviderTest`, javové `CountOverAJoinVariableClaimsTest`.
- **Dokumentace.** `architecture.md` §5, `subset.md` 2.5, 2.7 a 2.8.
