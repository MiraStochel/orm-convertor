# 242 — Výřez z výřezu se stanovenými počty je jeden výřez a agregát, kterým řetěz LINQ končí, je agregát přes celý jeho výsledek

Datum: 2026-12-14
Stav: platí; nahrazuje odmítnutí `Skip` po `Take` a opakovaného výřezu rozh. 060 pro počty zapsané číslem a odmítnutí koncového agregátu LINQ rozh. 070 pro agregát nad sloupcem a počet řádků; odstavec *Cíl EF Core* nahrazuje 246
Požadavky: F7, F8, F10, F11, T2, S1, S2
Podklad: rozhodnutí [060](060-pagination-as-a-query-instruction.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [085](085-a-row-count-is-a-number-or-a-parameter.md), [103](103-a-query-expression-is-read-as-its-rewrite-and-a-single-row-terminal-as-a-slice.md), [112](112-a-query-as-a-row-source-is-a-named-intermediate-result.md), [155](155-sql-sum-in-ef-core-linq-is-the-projection-of-one-group-and-ef-core-sum-is-coalesce.md); měření 2026-12-14: `Combined/LinqNullSemanticsTest` (řádky a hodnoty, které pro tytéž řetězy vrací EF Core 10.0.10)

## Kontext

Řetěz LINQ zdroje EF Core nástroj odmítal ve dvou tvarech, které srovnání s jazykovým modelem (2026-12-08) ukázalo jako přeložitelné:

- **`Take(n).Skip(m)`** a každý další výřez za výřezem: model nese jeden výřez v normálním tvaru offset-pak-limit (rozh. 060) a „přepsat aritmetiku mlčky by byla reinterpretace".
- **Koncový agregát** — `Count()`, `Sum(…)`, `Max(…)` na konci řetězu celého dotazu: krok „rozhoduje, co se vrátí" a model ho nenesl (rozh. 070); a agregát za výřezem (`Take(3).Sum(…)`) s výřezem nekomutuje.

Agregát přes celý výsledek bez seskupení přitom model nese ze zdrojů SQL, HQL i JPQL (`SELECT COUNT(*) FROM …`) a pět cílů ho píše svým jazykem; uvnitř predikátu jako skalární poddotaz ho čtečka LINQ četla už dřív (rozh. 061). Výřez jako mezivýsledek, nad kterým dotaz pokračuje, model nese také (rozh. 112).

Změřili jsme proti EF Core samému (čtvrtý stupeň, `LinqNullSemanticsTest`): `Take(4).Skip(1)` a `Skip(1).Take(4).Take(2)` vrací řádky složeného výřezu; `Count()`, `Count(predikát)`, `LongCount()`, `Sum`, `Min`, `Max`, `Average` a `Sum` za výřezem vrací hodnoty, které vrací přeložené SQL; `Sum` přes žádný řádek je `0`; `Select(sloupec).Count()` počítá i řádky s `NULL`, kdežto `COUNT(sloupec)` je vynechá.

## Zvažované varianty

1. **Nechat odmítnuté** s důvodem „mez reprezentace". Zamítáme: oba tvary mají exaktní překlad do toho, co model nese.

2. **Druhý výřez nést jako druhou instrukci** (výřez výřezu jako vnořený rozsah). Zamítáme pro stanovené počty: složení dvou výřezů je jeden výřez a model by nesl dva tvary jednoho faktu. Pro počet vázaný volajícím by složený počet byl výraz (`@n - 1`), který počet řádků nenese (rozh. 085) — tam zůstává odmítnutí.

3. **Složit výřezy aritmeticky,** kde všechny dotčené počty zdroj zapsal číslem: `Skip(m)` po `Take(n)` jsou řádky *m* až *n*−1 dosavadního výřezu, druhé `Skip` přičítá k offsetu, druhé `Take` nechává menší limit.

4. **Koncový agregát jako agregát přes celý výsledek** — projekce jediného agregátu v rozsahu řetězu; kde řetěz před ním řádky ořezává nebo skládá, stojí agregát nad jeho výsledkem jako nad mezivýsledkem (rozh. 112).

## Rozhodnutí

**Volíme varianty 3 a 4.**

**Výřez z výřezu.** Čtečka LINQ skládá výřezy, dokud je každý dotčený počet nezáporné číslo zapsané v textu: `Take(4).Skip(1)` je offset 1 a limit 3, `Take(5).First()` je limit 1. Je to aritmetika nad čísly, která zdroj napsal, s jediným výsledkem — ne volba mezi čteními. Složení, po kterém nezbude žádný řádek (`Take(2).Skip(2)`), a složení s počtem vázaným volajícím se odmítají jmenovitě (`Failure`, `Pagination`).

**Agregát, kterým řetěz končí** (`Count`, `LongCount`, `Sum`, `Average`, `Min`, `Max`, i asynchronně; `PlanClosingAggregate`, plán sdílený se skalárním poddotazem `PlanTerminalAggregate`):

- nad sloupcem (`Sum(p => p.Sloupec)`) a počet řádků (`Count()`, `Count(predikát)` s predikátem ve `Where`) se čte jako projekce agregátu v rozsahu řetězu;
- `Sum` zdroje EF Core je `COALESCE(SUM(x), 0)` (rozh. 155), průměr se čte podle rozh. 161;
- hodnota nemá v řetězu jméno a cíl, který plní řádek podle jmen sloupců, ho potřebuje: sloupec se jmenuje po agregovaném sloupci, počet řádků po volání (`Count`) — jména, která zdroj napsal;
- **za výřezem** se agregovaný sloupec promítne a agregát stojí nad výsledkem rozsahu: `Take(3).Sum(p => p.Cena)` je `SELECT COALESCE(SUM(p.Cena), 0) FROM (SELECT TOP (3) … ORDER BY …)`, mezivýsledek pojmenovaný parametrem lambdy (rozh. 112);
- `Count()` nad projekcí počítá řádky jejího výsledku; sloupec za řádky stojí (`COUNT(sloupec)`, `COUNT(DISTINCT sloupec)` rozh. 102) jen tam, kde mapování čtené entity říká, že `NULL` nedrží, a před projekcí nestojí krok, který by přivedl jiný řádek — jinde by `COUNT` nad sloupcem `NULL` vynechal a EF Core ho počítá.

**Co zůstává odmítnuté, jmenovitě:** agregát nad výrazem (`Sum(c => c.A * 2)`) a `Aggregate`; počet řádků výřezu nad celými řádky (`Take(5).Count()` — rozsah nemá pojmenovaný sloupec, nad kterým by počet stál); agregát nad množinovou operací; koncové `Any`, `All`, `Contains`, které odpovídají hodnotou pravdy.

**Proč to není reinterpretace.** Věta rozh. 060 mířila na případ, kdy by čtečka mezi dvěma čteními volila. Složení výřezů se stanovenými počty má čtení jedno a provider ho provádí stejně; ověřili jsme ho proti řádkům, které EF Core vrací sám. Koncový agregát je dotaz o jednom řádku, který SQL píše bez seskupení; odmítnutí bylo náhradou za čtení, které nikdo nenapsal, ne mezí jazyka.

**Cíl EF Core.** Agregát přes celý výsledek LINQ jako `IQueryable` nepíše (jen voláním, které dotaz vykoná), takže cíl EF Core takový dotaz píše nativním SQL jako dosud (`Fallback`, rozh. 113).

## Důsledky

- **Změna chování.** Výřez z výřezu se stanovenými počty a agregát, kterým řetěz končí, se ze zdrojů LINQ překládají; dřív `Failure`. `Select(sloupec).Count()` nad sloupcem, který smí být `NULL`, se čte jako počet řádků, ne jako `COUNT(sloupec)`.
- **Kód.** `LinqParsing/LinqQueryParser`: `HandleSkipOrTake` (složení), `PlanClosingAggregate`, `PlanTerminalAggregate`, `AggregateOver`, `SelectsAColumnWithoutNull`. Model, `AbstractWrappers` ani orchestrace se nemění (S1).
- **Testy.** `Combined/LinqNullSemanticsTest` (teorie *Read* a *Closed*, proti řádkům a hodnotám EF Core), `Combined/LinqSingleRowTerminalTest`, `Combined/PaginationQueryTest`, `Combined/QueryFaithfulnessTest`.
- **Dokumentace.** `architecture.md` §5 (kroky LINQ), `subset.md` 1.4, 2.7 a 2.12.
