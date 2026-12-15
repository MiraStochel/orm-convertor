# 244 — Výřez s remízami je příznak výřezu a `APPLY` na `SELECT` korelovaný rovnostmi je join na jeho řádky očíslované po korelované hodnotě

Datum: 2026-12-14
Stav: platí; nahrazuje odmítnutí `TOP … WITH TIES` a `fetch … with ties` rozh. 060 a 085 a odmítnutí `CROSS APPLY` a `OUTER APPLY` rozh. 112 pro `SELECT` korelovaný rovnostmi sloupců
Požadavky: F7, F8, F10, F11, T2, S1, S2
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [060](060-pagination-as-a-query-instruction.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [085](085-a-row-count-is-a-number-or-a-parameter.md), [112](112-a-query-as-a-row-source-is-a-named-intermediate-result.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md); měření 2026-12-14: kategorie `SliceWithTies` a `LatestRowPerGroupByApply` diferenční matice v obou sadách, javové `hibernate/SliceSpellingClaimsTest`

## Kontext

Tři konstrukce T-SQL nástroj odmítal jako tvary, které mezireprezentace nenese, a srovnání s jazykovým modelem (2026-12-08) ukázalo pro každou překlad:

| Konstrukce | Dosavadní stav | Doložený překlad |
|---|---|---|
| `TOP (n) WITH TIES … ORDER BY` | `Failure`: „počet řádků je číslo, nebo parametr" (060, 085) | řádky s pořadím `RANK() <= n`; v T-SQL a HQL 7.4 týž tvar nativně |
| `OUTER APPLY (SELECT TOP (1) … WHERE vnitřní = vnější ORDER BY …)` | `Failure`: laterální odkaz (112) | levý join na řádky očíslované `ROW_NUMBER()` po korelované hodnotě — tvar „nejlepší řádek skupiny" |
| `GROUP BY ROLLUP`, `CUBE`, `GROUPING SETS` | `Failure`: model je nenese (070) | sjednocení seskupení |

Změřili jsme: Hibernate 7.4.5 čte `fetch first n rows with ties` jako řádky tvořící remízu s posledním (`hibernate/SliceSpellingClaimsTest`); SQL Server vrací pro přepis `APPLY` na join nad očíslovanými řádky tytéž řádky jako pro `APPLY` — včetně řádku bez shody u `OUTER APPLY` — a pro `TOP (2) WITH TIES` tři řádky tam, kde se druhý a třetí řádek v klíči řazení shodují (kategorie `LatestRowPerGroupByApply` a `SliceWithTies`, čtvrtý stupeň ve všech šesti cílech).

## Zvažované varianty

**Výřez s remízami.**

1. *Přepsat při čtení na `RANK()` v mezivýsledku a filtr nad ním.* Exaktní, ale mění tvar dotazu i tam, kde ho cíl vysloví přímo (T-SQL), přidává sloupec pořadí se jménem, které zdroj neřekl, a tři cíle bez okenní funkce by stejně psaly nativní SQL — s delším textem, než je zdroj.
2. *Příznak výřezu v modelu.* Výřez nese limit a k němu fakt „a řádky, které s posledním tvoří remízu". Cíl, jehož jazyk tvar má, ho píše; ostatní píší dotaz nativním SQL (rozh. 113), kde stojí, jak stál.

**`APPLY`.**

3. *Laterální join v modelu* — join na poddotaz, který vidí řádky před sebou. T-SQL a HQL 7.4 ho mají, LINQ ho vysloví korelovaným `SelectMany`. Zamítáme: definice dnes řádky kolem sebe nevidí (rozh. 112) a to pravidlo drží zápis `WITH` ve všech cílech; laterální definice by musela stát na místě, tři zapisovače by dostaly druhý tvar joinu a dva cíle ho stejně nemají.
4. *Přepsat při čtení na join.* `APPLY` na `SELECT`, který je s řádky před sebou spojen jen rovnostmi sloupců, vrací pro řádek právě ty řádky `SELECT`u, jejichž korelované sloupce se rovnají hodnotám řádku — tedy join na `SELECT` bez korelace s rovnostmi v `ON`. `TOP (n) … ORDER BY` uvnitř je prvních *n* řádků pro každou hodnotu korelovaných sloupců: `ROW_NUMBER() OVER (PARTITION BY korelované ORDER BY řazení)`. Vše v konstrukcích, které model nese (rozh. 112, 113).

**`ROLLUP`.**

5. *Sjednocení seskupení* (`UNION ALL` po úrovních, s `NULL` za souhrnné sloupce). Zamítáme: souhrnný řádek potřebuje typovaný literál `NULL` v projekci, který slovník nemá, zdroj se čte tolikrát, kolik je úrovní, a chování nad prázdnou tabulkou (řádek celkového součtu) jsme neměřili. Překlad existuje, do podmnožiny ho nebereme.

## Rozhodnutí

**Volíme varianty 2 a 4; `ROLLUP`, `CUBE` a `GROUPING SETS` zůstávají odmítnuté jako mez reprezentace.**

**Výřez s remízami** (`PaginationInstruction.WithTies`):

- čtou ho T-SQL (`TOP (n) WITH TIES`, i s vázaným počtem) a HQL 7.4 (`fetch first|next n row|rows with ties`); `PERCENT` zůstává odmítnutý;
- brána drží, že stojí na limitu bez offsetu a na řazení — jinak `Failure` (`Pagination`); SQL Server ho jinak nepíše;
- deskriptor říká, zda jazyk cíle tvar má (`SlicesWithTies`): Dapper a MyBatis ano a píší ho, jak stál. EF Core, NHibernate, Hibernate a EclipseLink píší dotaz nativním SQL (`Fallback`, `Pagination`). Hibernate tvar v HQL má, ale výřez celého dotazu píše cíl na objekt dotazu (`setMaxResults`), kde remízy nejsou; nativní SQL je tam jediný zápis, který se s ostatními výřezy nerozchází.

**`CROSS APPLY` a `OUTER APPLY`** (`SqlQueryReader.ReadApply`) se čtou jako vnitřní a levý join na odvozenou tabulku, když:

- aplikovaný je jeden `SELECT` pod aliasem nad tabulkami, bez seskupení, `DISTINCT` a `OFFSET`;
- jeho `WHERE` je konjunkce, v níž korelaci nesou rovnosti sloupce `SELECT`u se sloupcem řádku před ním, a nic dalšího v `SELECT`u řádek zvenčí nejmenuje (každý sloupec je kvalifikovaný vlastním aliasem, žádný vnořený dotaz);
- `TOP`, pokud je, je počet řádků (číslo či parametr) nad `ORDER BY`.

Odvozená tabulka promítne korelované sloupce vedle svých (pod jménem, které už mají, jinak pod jménem sloupce) a pro `TOP` pořadí `ROW_NUMBER()` pod jménem `RowNumber`; `ON` nese rovnosti a `RowNumber <= n`. Čtení se oznamuje záznamem `Convention`, protože přidává sloupce a jedno jméno. Cokoli mimo podmínky — korelace nerovností nebo pod `OR`, agregát, hvězdička v aplikovaném `SELECT`u nebo nad jeho aliasem (vrátila by přidané sloupce), srážka jména, tabulková funkce — se odmítá jmenovitě s podmínkou, která neplatí (`Failure`, `Join`). HQL `join lateral` zůstává odmítnutý.

**Proč dvě různé cesty.** Remízy jsou vlastnost výřezu, kterou dva jazyky cíle píší přímo; přepis by jim tvar zdroje vzal. `APPLY` jazyk žádného dalšího cíle jako join na definici nepíše a přepis je do tvaru, který podmnožina už měří (kategorie `BestRowPerGroup`), takže nový pojem v modelu by nic nepřidal.

**Co se netvrdí.** Pořadí mezi řádky, které se v řazení `TOP (1)` shodují, je nedeterministické u `APPLY` i u `ROW_NUMBER()` — zdroj i překlad vyberou jeden z nich, ne nutně týž.

## Důsledky

- **Změna chování.** `TOP … WITH TIES`, `fetch … with ties` a `APPLY` na `SELECT` korelovaný rovnostmi se překládají; dřív `Failure`.
- **Kód.** `Model/PaginationInstruction.WithTies`, `AbstractQueryBuilder.Paginate` a brána, `QueryClauses.WithTies`, `TargetFrameworkDescriptor.SlicesWithTies` (Dapper, MyBatis), `AbstractSqlQueryBuilder.BuildPagination`; `SqlQueryReader.ReadPagination`, `ReadApply`; `HibernateJpqlQueryParser.TryReadDialectClause`. Orchestrace se nemění; příznak deskriptoru má výchozí hodnotu, takže nový wrapper nic nedoplňuje (S1).
- **Testy.** Kategorie `SliceWithTies` (zdroje Dapper, Hibernate, MyBatis) a `LatestRowPerGroupByApply` (Dapper, MyBatis) v manifestu a v diferenční matici obou sad; `Combined/PaginationQueryTest`, `Combined/LateralJoinTest`.
- **Dokumentace.** `architecture.md` §4.4 a §5, `subset.md` 1.2, 1.3, 2.6, 2.7 a 2.9.
