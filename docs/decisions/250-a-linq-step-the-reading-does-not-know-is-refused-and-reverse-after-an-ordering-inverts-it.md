# 250 — Krok řetězu LINQ, který čtení nezná, odmítne dotaz; `Reverse()` za řazením je řazení s obrácenými klíči

Datum: 2026-12-15
Stav: platí; nahrazuje větu rozh. 070 o kroku řetězu LINQ, který parser nezná
Požadavky: F7, F8, F11, T2, T3, S1, S2
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [065](065-row-set-as-the-boundary-of-rule-053.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [060](060-pagination-as-a-query-instruction.md), [103](103-a-query-expression-is-read-as-its-rewrite-and-a-single-row-terminal-as-a-slice.md), [242](242-a-slice-of-a-slice-with-stated-counts-is-one-slice-and-an-aggregate-a-linq-chain-ends-in-is-the-aggregate-over-its-whole-result.md); měření 2026-12-15: EF Core 10 (`EFCore/EFCoreReverseProviderTest`), NHibernate 5.7.0 (`NHibernate/NHibernateLinqProviderTest`, *TheProviderRefuses*)

## Kontext

Rozhodnutí 070 nechalo krok řetězu LINQ, který parser nezná, jako `Loss` s vydaným artefaktem: „odmítnout každé neznámé volání by odmítlo i `Include` nebo `TagWith`, které řádky nemění"; kroky, o kterých parser ví, že řádky mění, měly být vyjmenované a nový se měl do výčtu přidat, jakmile se objeví. Výčet se tak doplňoval po jednom nálezu (`OfType`, `Last`, koncový `Count`, `FromSqlRaw`, temporální kroky EF Core) a mez zůstala tam, kde ji nechal poslední nález.

Dva nálezy jedné buňky ukázaly, že tahle mez obrací pravidlo 053 naruby:

- `OrderBy(p => p.UnitPrice).Reverse().Take(2)` ze zdroje EF Core: nástroj `Reverse()` vypustil se záznamem `Loss` a napsal vzestupné řazení s `TOP (2)` — dvě nejlevnější položky místo dvou nejdražších. EF Core 10 řetěz přeloží obrácením každého klíče řazení (změřeno).
- `OrderBy(…).ThenBy(…).Page(page, size)`, kde `Page` je rozšiřující metoda aplikace, jejíž tělo (`Skip((page - 1) * size).Take(size)`) ve vstupu není: nástroj ji vypustil se záznamem `Loss` a artefakt vrací všechny řádky.

Totéž platí pro operátory `System.Linq`, které slovník nenese a parser nezná: `DistinctBy`, `TakeLast`, `SkipLast`, `Order`, `OrderDescending`, `MinBy` a `MaxBy` padaly do téže větve. Záznam `Loss` přitom tvrdí, že řádky jsou tytéž (`subset.md`, tabulka záznamů), a u neznámého kroku to parser vědět nemůže.

## Zvažované varianty

1. **Dál doplňovat výčet kroků, které řádky mění.** Dnešní stav. Zamítáme: rozšiřující metodu aplikace výčet obsáhnout nemůže, protože její jméno volí aplikace, a každý operátor, který do výčtu chybí, je tichý falešný pozitiv (T3) se záznamem, který tvrdí opak.
2. **Odmítnout každý krok, který model nenese, včetně `Include`, `AsNoTracking` či `TagWith`.** Zamítáme: tyto kroky řádky prokazatelně nemění (načítají související řádky, řídí sledování, označují SQL) a jsou v řetězech EF Core a NHibernatu běžné; odmítnutí by vzalo překlad dotazům, jejichž artefakt vrací tytéž řádky (F8).
3. **Obrátit výčet: vyjmenovat kroky, o kterých čtení ví, že řádky nemění, a každý jiný neznámý krok odmítnout.** `Reverse()` za řazením číst jako řazení s obrácenými klíči.

## Rozhodnutí

**Volíme variantu 3.** Hranice pravidla 053 se tím na straně čtení LINQ vede podle toho, co čtení o kroku ví, ne podle toho, co o něm ví poslední nález.

**Kroky, které řádky nemění** — artefakt vznikne bez nich se záznamem `Loss`, který říká, že volání vypadlo:

| Kde | Kroky |
|---|---|
| `System.Linq` | `Cast`, `AsEnumerable`, `ToDictionary`, `ToLookup`, `WithCancellation`, `ConfigureAwait`; materializace (`ToList`, `ToArray`, `AsQueryable`) jako dosud beze záznamu |
| EF Core 10 | `Include`, `ThenInclude`, `IgnoreAutoIncludes`, `AsTracking`, `AsNoTracking…`, `AsSplitQuery`, `AsSingleQuery`, `TagWith`, `TagWithCallSite`, `AsAsyncEnumerable`, `Load`, `ForEach`, `IgnoreQueryFilters` (co odhaluje, nese entita, rozh. 222) |
| NHibernate 5.7.0 | `Fetch`, `FetchMany`, `ThenFetch`, `ThenFetchMany`, `WithOptions`, `SetOptions`, `WithLock`, `Cacheable`, `CacheMode`, `CacheRegion`, `Timeout`, `ToFuture` |

**Každý jiný krok, který čtení nezná, odmítne artefakt** (`Failure`) se jménem kroku: rozšiřující metoda aplikace, operátor mimo slovník, krok provideru mimo výčet. `ToHashSet` mezi neměnícími není — slučuje rovné prvky.

**`Reverse()`** za řazením téhož rozsahu obrátí směr každého jeho klíče, jak to dělá EF Core 10; výřez za ním bere řádky obráceného řazení. Nad řádky bez řazení EF Core dotaz odmítne přeložit, takže zdroj neběží, a nástroj odmítne také. Za výřezem s výřezem nekomutuje a odmítá se jako každý takový krok (rozh. 060). Provider NHibernatu 5.7.0 `Reverse()` nepřekládá vůbec (změřeno), zdroj NHibernate ho proto odmítá. Za množinovou operací je to řazení složených řádků a platí pro něj totéž co pro `OrderBy` tam (`Loss`).

Proč to není jen rozšíření výčtu o `Reverse`: obrácené řazení je jediný ze zmíněných kroků, který model nese přesně, a nese ho bez nového tvaru — změní se směr instrukcí řazení, které už v rozsahu stojí. Ostatní neznámé kroky model nenese a ani nést nemá; co s nimi, rozhoduje jedno pravidlo.

## Důsledky

- **Změna chování.** Zdroj EF Core: `Reverse()` za řazením se překládá; bez řazení `Failure`. Zdroj NHibernate: `Reverse()` `Failure`. Zdroje EF Core i NHibernate: neznámý krok (dřív `Loss` s artefaktem) je `Failure`; kroky z tabulky zůstávají `Loss`.
- **Kód.** `LinqQueryParser` (větev `Reverse`, `LeavesTheRows`, `RefuseUnknownStep`, háčky `ProviderStepLeavesTheRows` a `ProviderTranslatesReverse`), `EFCoreLinqQueryParser`, `NHibernateLinqQueryParser`, `AbstractQueryBuilder.ReverseOrdering()`. Model, deskriptory ani orchestrace se nemění (S1).
- **Testy.** `Combined/LinqUnknownStepTest`; fakta frameworků `EFCore/EFCoreReverseProviderTest` a `NHibernate/NHibernateLinqProviderTest`.
- **Dokumentace.** `architecture.md` §6, `subset.md` 2.7 a 2.12.
