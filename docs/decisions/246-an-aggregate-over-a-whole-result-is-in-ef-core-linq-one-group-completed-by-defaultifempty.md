# 246 — Agregát přes celý výsledek píše cíl EF Core jako jedinou skupinu doplněnou `DefaultIfEmpty()` a týž tvar se čte zpět

Datum: 2026-12-15
Stav: platí; nahrazuje nativní SQL pro agregát přes celý výsledek v cíli EF Core rozh. 113 a odstavec *Cíl EF Core* rozh. 242, pro dotaz, který sám promítá jen agregáty
Požadavky: F7, F8, F10, F11, T2, S1, S2
Podklad: rozhodnutí [027](027-query-artifact-verification.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [118](118-nhibernate-writes-a-linq-form-beside-its-hql.md), [155](155-sql-sum-in-ef-core-linq-is-the-projection-of-one-group-and-ef-core-sum-is-coalesce.md), [161](161-a-window-aggregate-is-a-window-of-the-vocabulary-and-the-whole-row-of-a-definition-beside-columns-is-its-columns.md), [242](242-a-slice-of-a-slice-with-stated-counts-is-one-slice-and-an-aggregate-a-linq-chain-ends-in-is-the-aggregate-over-its-whole-result.md); měření 2026-12-15 proti EF Core 10.0.10: `EFCore/EFCoreWholeResultAggregateProviderTest` (SQL přes `ToQueryString()`), `Combined/WholeResultAggregateTest` a kategorie `AggregateOverTheWholeResult` diferenční matice (řádky nad daty)

## Kontext

Dotaz `SELECT COUNT(*), SUM(x) FROM … WHERE …` bez seskupení odpoví vždy právě jedním řádkem: nad žádným řádkem je počet `0` a každý jiný agregát `NULL`. Cíl EF Core takový dotaz psal nativním SQL (`Fallback`, rozh. 113) a katalog podmnožiny k tomu uváděl důvod, že „LINQ agregát přes vše vysloví jen vykonávacím voláním" — volání `Count()` dotaz provede a artefakt je dotaz (rozh. 027) —, a že seskupení podle konstanty vrátí nad prázdnou tabulkou žádný řádek.

Druhá půlka platí, první ne. Srovnání s jazykovým modelem (2026-12-08) ukázalo řetěz, který dotazem zůstává a jeden řádek vrátí vždy: seskupení konstantou, projekce skupiny, `DefaultIfEmpty()` a druhá projekce. Změřili jsme ho:

| Řetěz EF Core 10.0.10 | SQL |
|---|---|
| `….GroupBy(o => 1).Select(g => new { N = g.Count() })` | `SELECT COUNT(*) AS [N] FROM (SELECT 1 AS [Key] …) AS [o0] GROUP BY [o0].[Key]` — nad žádným řádkem žádný řádek |
| totéž `.DefaultIfEmpty().Select(r => new { N = r.N ?? 0 })` s `N = (int?)(g.Count())` | `SELECT ISNULL([o1].[N], 0) AS [N] FROM (SELECT 1 AS empty) AS [e] LEFT JOIN (… GROUP BY [o0].[Key]) AS [o1] ON 1 = 1` — vždy jeden řádek |
| člen bez `??` (`S = r.S`) | sloupec připojené strany, nad žádným řádkem `NULL` |

Nad daty diferenční matice vrací přeložený dotaz týž řádek jako zdroj ve třech případech: nad všemi řádky, nad jediným řádkem bez hodnoty (součet `NULL`) a nad žádným řádkem (`0|0|0|NULL|0|NULL|NULL|NULL` pro dva počty, počet různých hodnot, `SUM`, `COALESCE(SUM, 0)`, `MIN`, `MAX` a `AVG`).

## Zvažované varianty

1. **Opravit jen důvod v katalogu** a nativní SQL ponechat. Zamítáme: úniková cesta je podle rozhodnutí 113 pro to, co jazyk cíle nevysloví, a tady jazyk tvar má. Agregát přes celý výsledek je běžný dotaz (počet řádků pod filtrem), ne okrajová konstrukce, a nativní SQL váže artefakt na dialekt a měří se až čtvrtým stupněm.

2. **Seskupení konstantou bez doplnění.** Zamítáme: nad žádným řádkem vrátí žádný řádek, tedy jiné řádky než zdroj (rozh. 053).

3. **Agregáty jako skalární poddotazy nad jednořádkovým zdrojem.** LINQ jednořádkový zdroj bez tabulky nemá; musel by být nativním SQL, a to je varianta 1 po částech. Zamítáme.

4. **Jediná skupina doplněná `DefaultIfEmpty()`.** Skupina nese agregáty tak, jak je cíl píše nad každou skupinou (rozh. 155, 161); `DefaultIfEmpty()` dodá řádek tam, kde skupina není; druhá projekce nad ním řekne, čím SQL odpovídá nad žádným řádkem.

## Rozhodnutí

**Volíme variantu 4.**

**Zápis** (`AbstractLinqQueryBuilder`, háček `WritesAggregateOverWholeResult`). Dotaz bez seskupení, jehož každá projekce je agregát nebo `COALESCE(SUM(x), 0)` — vlastní `Sum` providera (rozh. 155) —, a který za projekcí nic nenese, píše cíl EF Core jako

```csharp
ctx.Set<Order>()
    .Where(o => …)
    .GroupBy(o => 1)
    .Select(g => new { N = (int?)(g.Count()), S = (decimal?)g.Sum(o => o.Total) })
    .DefaultIfEmpty()
    .Select(r => new { N = r.N ?? 0, S = r.S });
```

- **Každá hodnota skupiny má typ, který unese `NULL`.** Řádek dodaný `DefaultIfEmpty()` předá každou hodnotu jako `NULL` a člen typovaný nenulovatelnou hodnotou by ho nepřečetl. Počet je `(int?)`, součet podle rozhodnutí 155 zvednutý nebo střežený počtem hodnot, průměr podle rozhodnutí 161, `MIN` a `MAX` převodem do nulovatelného typu sloupce; text a binární hodnota `NULL` unesou samy.
- **Druhá projekce odpovídá jako SQL nad žádným řádkem:** `?? 0` u počtu a u `COALESCE(SUM(x), 0)`, holý člen u ostatních agregátů.
- **Typ hodnoty musí plynout z mapování.** Bez něj není do čeho zvednout a dotaz jde nativním SQL s důvodem, jako u součtu v rozhodnutí 155.

**Co ve tvaru místo nemá** a jde dál nativním SQL (`Fallback`, rozh. 113): hodnota vedle agregátů (konstanta, výraz nad agregáty jiný než `COALESCE(SUM, 0)`), filtr jediného řádku (`HAVING` bez `GROUP BY`), řazení, výřez a `DISTINCT` za projekcí. Jsou to tvary bez užitku nad jedním řádkem a každý by chtěl vlastní pravidlo o tom, čím odpoví prázdný vstup; pravidlo držíme na tom, co jsme změřili.

**Tvar je dotazu samého.** Agregát přes celý výsledek, který je částí většího dotazu — definice (`WITH`, odvozená tabulka), člen množinové operace —, jde nativním SQL jako dosud. Změřili jsme proč: definici v tomto tvaru, kterou dotaz připojí, čte EF Core 10.0.10 nad žádným řádkem do hodnotového typu počtu a spadne (*Nullable object must have a value*); odvozená tabulka s filtrem a členy `UNION ALL` řádky zdroje vrátily, ale pravidlo po tvarech okolního dotazu nezavádíme. Agregáty dotazu samého nad definicí, kterou čte, tvar píší (změřeno nad skupinami i nad žádnou).

**Čtení** (`LinqQueryParser.PlanWholeResultGroup`). Týž tvar ve zdroji EF Core — čtyři kroky na konci řetězu, druhá projekce jmenující každou hodnotu první pod týmž jménem, holou nebo s `?? 0` — se čte jako agregáty nad řádky, které řetěz před seskupením vybere; seskupení je věcí tvaru, ne dotazu, a nezaznamená se. Čte se to, čím tvar odpovídá nad žádným řádkem:

- hodnota pod `?? 0` je počet, kterým je, nebo `COALESCE(hodnota, 0)`;
- hodnota bez `?? 0` je nad žádným řádkem `NULL`. Počet a součet, který provider nad žádnou hodnotou dává jako `0`, tam v SQL `NULL` nejsou; takový člen nemá agregát, který by odpověděl jako řetěz, a dotaz se odmítá jmenovitě (rozh. 070);
- převod do nulovatelného typu je věcí tvaru a nic nepřevádí; nad `Average` je zároveň celým číslem, ve kterém odpovídá `AVG` (rozh. 161).

Konec jiného tvaru — člen přejmenovaný, dopočítaný či vynechaný druhou projekcí, jiná náhrada než `0` — tímto tvarem není a řetěz se čte krok za krokem jako dosud (`DefaultIfEmpty` mimo korelovaný join jmenovitě `Failure`).

**Druhý tvar NHibernatu** (rozh. 118) zůstává, jak byl: řetěz jsme proti provideru NHibernate 5.7.0 neměřili, háček je pro něj vypnutý, tvar LINQ se vynechá (`Omitted`) a závazné HQL říká agregát svým jazykem.

**Kategorie T2.** `AggregateOverTheWholeResult` dostává zdroj EF Core v tomto tvaru a ztrácí `fallbackBy = EFCore`; agregát, kterým řetěz končí (rozh. 242), se čte dál a zdrojem kategorie není, protože ho jako cíl nepíšeme.

## Důsledky

- **Změna chování.** Dotaz jen z agregátů bez seskupení jde do cíle EF Core jazykem LINQ; dřív `Fallback`. Tvar se ze zdroje EF Core čte; dřív `Failure` u `DefaultIfEmpty`.
- **Kód.** `LinqBuilding/AbstractLinqQueryBuilder` (`BuildGrouping`, `BuildProjection`, `IsAggregateOverWholeResult`, háček), `LinqScope.WholeResult`, `LinqQueryVisitor.OverWholeResult` a `AggregatesAllRows`, `EFCoreLinqQueryBuilder`; `LinqParsing/LinqQueryParser` (`PlanWholeResultGroup`, `ProjectWholeResult`). Model, `AbstractWrappers` ani orchestrace se nemění (S1).
- **Testy.** `EFCore/EFCoreWholeResultAggregateProviderTest` drží fakta providera; `Combined/WholeResultAggregateTest` čtvrtý stupeň nad třemi vstupy a nad definicí, co jde dál nativním SQL (hodnota vedle agregátů, část většího dotazu), druhý tvar NHibernatu a čtení zpět; `Combined/GroupedQueryTest`; kategorie `AggregateOverTheWholeResult` v manifestu a v diferenční matici.
- **Cena.** SQL EF Core má odvozenou tabulku se seskupením a levý join na jednořádkový zdroj tam, kde zdroj má jeden `SELECT`.
- **Dokumentace.** `architecture.md` §5, `subset.md` 1.2, 1.3, 1.4, 2.9 a 2.12.
