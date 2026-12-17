# 240 — Člen množinové operace s řazeným výřezem píše T-SQL jako odvozenou tabulku a řazení bez výřezu se ve členu vypouští

Datum: 2026-12-14
Stav: platí; nahrazuje větu o `OFFSET` v operandu množinové operace rozh. 060
Požadavky: F7–F10, F11, S1
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [060](060-pagination-as-a-query-instruction.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [112](112-a-query-as-a-row-source-is-a-named-intermediate-result.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md); měření 2026-12-14: `Combined/SetOperandSliceTest` nad SQL Serverem sady, javové `hibernate/SetOperationChainClaimsTest` a `eclipselink/SetOperationChainClaimsTest`

## Kontext

Člen množinové operace je v mezireprezentaci rozsah jako každý jiný a smí nést řazení i výřez (rozh. 060). Zdroj, který člen řadí a ořezává na místě, je HQL Hibernatu a LINQ (`a.Union(b.OrderBy(…).Take(n))`). Změřili jsme, co Hibernate 7.4.5 čte, nad řádky 1 až 4 (`A` = `id <= 3`, `B` = `id = 2`, `D` = `id = 4`):

| HQL | Řádky | Co to říká |
|---|---|---|
| `D union A order by v.id desc limit 1` | 3, 4 | řazení a výřez za holým řetězem patří poslednímu členu, ne řetězu |
| `A order by v.id desc limit 2 except B` | 3 | člen se ořízne na místě i před operátorem |
| `D union (A order by v.id desc limit 1)`, `(A order by v.id desc limit 1) union B` | 3, 4 a 2, 3 | totéž v závorkách na obou stranách |
| `(A order by v.id desc) limit 1` | 3 | výřez za závorkou patří dotazu v závorce |
| `(A union B) order by 1 desc` | 3, 2, 1 | řazení za závorkou množinové operace řadí složené řádky |
| `A union B order by v.id desc` | 1, 2, 3 | řazení členu bez výřezu neurčuje žádný řádek |

Builder T-SQL (Dapper, MyBatis a nativní SQL každého cíle) psal člen holý, s `TOP` v seznamu výběru a `ORDER BY` za ním. Co s takovým textem dělá SQL Server, jsme změřili také:

| T-SQL | Výsledek |
|---|---|
| `D UNION SELECT TOP (1) … WHERE id <= 3 ORDER BY id DESC` | 4 a 1: `ORDER BY` za posledním členem řadí složené řádky (klíč se hledá ve jménech prvního členu, jméno jen z posledního je chyba 207) a `TOP` bere řádky bez řazení — jiné řádky než zdroj, bez chyby |
| `SELECT TOP (2) … ORDER BY id DESC EXCEPT B` | chyba syntaxe 156: `ORDER BY` před operátorem T-SQL nemá |
| `(SELECT TOP (2) … ORDER BY id DESC) EXCEPT B`, `D UNION (SELECT TOP (1) … ORDER BY id DESC)` | chyba syntaxe 156 i v závorkách |
| `D UNION SELECT sliced.* FROM (SELECT TOP (1) … ORDER BY id DESC) AS sliced` | 3, 4 |
| totéž s `ORDER BY id DESC OFFSET 1 ROWS FETCH NEXT 1 ROWS ONLY` | 2, 4 |

Dotaz se členem, který má řazení i výřez, tedy vycházel buď s jinými řádky bez záznamu (poslední člen), nebo jako text, který server odmítne (dřívější člen). Parser JPQL takový dotaz ze zdroje Hibernate četl už dřív; čtení uzávorkovaného operandu ho jen zpřístupnilo dalším tvarům. Řazení členu bez výřezu builder psal také: v T-SQL za posledním členem neškodně řadí celek, před operátorem je chybou syntaxe, a v JPQL ho EclipseLink 5.0.0 za posledním členem odmítne jako „malformed ending" (změřeno).

## Zvažované varianty

1. **Člen s řazeným výřezem odmítnout** (`Failure`), jako se dosud odmítal `OFFSET` v operandu. Zamítáme: překlad existuje a je změřený, a odmítnutí platného zdroje má být mezí jen tam, kde cíl konstrukci nevysloví (rozh. 053, 070).

2. **Člen uzávorkovat.** Zamítáme: změřeno, SQL Server `ORDER BY` v závorce operandu nevezme.

3. **Člen vyzdvihnout do definice `WITH`.** Model definice nese (rozh. 112) a T-SQL v nich `TOP` i `OFFSET` píše. Zamítáme: definice stojí před příkazem, takže člen poddotazu, který odkazuje na řádek vnějšího dotazu, by se do ní přenést nedal, a builder by musel vymýšlet jméno viditelné v celém dotazu. Změnil by se tvar dotazu tam, kde stačí změnit jeden člen.

4. **Člen přepsat okenní funkcí** (`ROW_NUMBER() OVER (ORDER BY …)` a filtr nad ní). Zamítáme: potřebuje odvozenou tabulku tak jako tak a přidává sloupec, který je pak třeba z výběru zase vyjmout.

5. **Člen psát jako řádky odvozené tabulky,** `SELECT sliced.* FROM (<člen>) AS sliced`. Uvnitř odvozené tabulky patří `ORDER BY` s `TOP` či `OFFSET` členu. Je to tvar, který pro tytéž dotazy píše sám Hibernate (`select grp_0_.* from (select top (1) … order by …) grp_0_`).

## Rozhodnutí

**Volíme variantu 5** a k ní pravidlo pro řazení bez výřezu:

- **Člen, jehož text nese `ORDER BY` vedle výřezu,** píše builder T-SQL jako odvozenou tabulku s aliasem `sliced`: člen s řazením a `TOP` a člen s `OFFSET` (ten T-SQL píše jen za `ORDER BY`, bez řazení zdroje za `ORDER BY (SELECT NULL)` podle rozh. 060). Platí pro člen na nejvyšší úrovni, ve vnořené operaci, v poddotazu i v definici.
- **`TOP` bez řazení** zůstává v holém členu: je tam platný a znamená totéž co ve zdroji, libovolných *n* řádků členu.
- **`OFFSET` v operandu se tím překládá.** Věta rozh. 060, že ho T-SQL v operandu zapsat neumí a je `Failure`, přestává platit; měření ji vyvrátilo.
- **Řazení členu bez výřezu se vypouští** se záznamem `Loss` (`Ordering`) v T-SQL i v JPQL (`AbstractQueryBuilder.WithoutUnslicedOrdering`). Neurčuje žádný řádek operace, T-SQL ho před operátorem nemá a za posledním členem čte jako řazení celku, EclipseLink ho odmítne. Je to táž věta, kterou rozh. 061 a 112 říkají o řazení v poddotazu a v definici.
- **Odvozená tabulka chce jedno jméno na sloupec.** Člen, který vybírá všechny sloupce spojených tabulek, celý řádek vedle dalších sloupců, sloupec bez jména nebo dvě stejná jména, odmítne builder záznamem `Failure` (`Pagination`): SQL Server by odvozenou tabulku odmítl za běhu.
- **Cíle se svým jazykem se nemění:** LINQ skládá řetěz s `OrderBy` a `Take` v argumentu, HQL a JPQL výřez v operandu nepíšou a jdou nativním SQL (rozh. 113), které člen píše podle tohoto rozhodnutí.

**Proč odvozená tabulka.** Je to jediný tvar, který SQL Server pro řazený výřez uvnitř operace vezme, a mění jen člen, kterého se týká: zbytek dotazu, jeho jména a korelace zůstávají. Alias `sliced` je jedinou proměnnou rozsahu obalujícího `SELECT`, takže se s ničím nesrazí; uvnitř závorky platí jména členu jako dosud.

**Proč ne záznam.** Odvozená tabulka vrací řádky členu, jak je zdroj říká; nic se nedomýšlí a nic neztrácí, takže tvar je zápis cíle jako závorka kolem vnořené operace, ne konvence k oznámení.

**Fakta drží testy u háčků:** `Combined/SetOperandSliceTest` (server: `ORDER BY` za posledním členem, před operátorem, v závorce, odvozená tabulka s `TOP` i `OFFSET`; a SQL, které nástroj píše pro dotazy zdroje Hibernate, s řádky, jaké vrací Hibernate), `hibernate/SetOperationChainClaimsTest` (co Hibernate čte), `eclipselink/SetOperationChainClaimsTest` (řazení za posledním členem EclipseLink odmítne). Upgrade, který fakt změní, selže tam.

## Důsledky

- **Změna chování.** Člen množinové operace s řazením a výřezem vychází v T-SQL jako odvozená tabulka a vrací řádky zdroje; dřív jiné řádky nebo neplatný text. `OFFSET` v operandu se překládá. Řazení členu bez výřezu mizí s `Loss` v T-SQL i JPQL.
- **Kód.** `TransactSql/AbstractSqlQueryBuilder.RenderOperand` (`UnnamedAsDerivedTable`), `AbstractQueryBuilder.WithoutUnslicedOrdering`, `AbstractJpaQueryBuilder.RenderSetOperand`. Model se nemění (S1).
- **Dokumentace.** `architecture.md` §5 (řádek množinové operace a odstavec *Řetěz množinových operací*), `subset.md` 1.2 a 2.7.
