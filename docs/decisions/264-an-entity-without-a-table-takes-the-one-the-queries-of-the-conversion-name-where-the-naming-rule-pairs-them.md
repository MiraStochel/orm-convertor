# 264 — Entita, kterou ani zdroj, ani katalog nemapuje na tabulku, dostane v cíli tabulku a schéma, které jmenují dotazy téhož převodu, je-li dvojice podle pravidla pojmenování jediná

Datum: 2026-12-22
Stav: platí
Požadavky: F1, F2, F8, F10, F11, F13, S1, S6
Podklad: rozhodnutí [015](015-mapping-fact-completion-from-the-catalog.md), [028](028-assembly-name-is-not-ours-to-invent.md), [050](050-one-home-for-the-singular-plural-heuristic.md), [105](105-a-query-formulates-its-own-demand-on-the-catalog.md) a [259](259-a-query-names-only-what-the-output-declares-an-undeclared-entity-table-or-member-goes-out-in-native-sql-and-a-whole-row-of-one-is-refused.md); ověření 2026-12-22 nad vstupy `matrix` a `benchmark` ve směru Dapper → EF Core bez katalogu

## Kontext

Dapper a MyBatis nemapují třídu na tabulku. Tabulku i se schématem jmenuje text každého dotazu (`FROM Sales.OrderLines`), třída `OrderLine` neví nic. S katalogem ji doplní fáze rozhodnutí 015. Bez katalogu vydal nástroj do EF Core třídu bez `[Table]`, dotaz zapsal v LINQ nad `ctx.Set<OrderLine>()` a EF Core pak četl tabulku jména třídy ve výchozím schématu, tedy jinou, než jakou jmenuje zdroj: `Invalid object name 'OrderLine'`. V běhu experimentů to byla příčina selhání pěti buněk ze sedmi ve směru Dapper → EF Core bez katalogu, zatímco dotaz, který padl na nativní SQL, vracel správné řádky, protože jeho text schéma nese.

Nejde o chybějící fakt, který by musela nahradit konvence. Fakt ve vstupu je, jen ve druhé jednotce převodu. Nevíme jedinou věc: která třída k tabulce patří. A tu dvojici už nástroj na jiném místě dělá — pravidlo pojmenování rozhodnutí 050 páruje třídu s tabulkou, když katalog hledá tabulku entity.

## Zvažované varianty

1. **Ponechat konvenci a vyslovit mez v katalogu mezí.** Nejméně práce. Cíl by ale dál četl tabulku, o které zdroj tvrdí opak, a mez by zněla: „text dotazu tabulku jmenuje, my ji zahodíme". Zamítáme.
2. **Bez katalogu do EF Core nevydávat LINQ, ale nativní SQL.** Text by schéma nesl a řádky by souhlasily. Entita by ale dál mapovala nesprávnou tabulku a výstup by přišel o to, kvůli čemu uživatel do EF Core překládá. Zamítáme.
3. **Mapovat entitu na tabulku, kterou jmenují dotazy, bez ohledu na jméno** — například tu, ze které dotaz vrací celou třídu. Třída výsledku v Dapperu ale není třídou tabulky: plní se i z joinu či agregace, takže by se vazba často uhodla špatně. Zamítáme.
4. **Mapovat ji na tabulku, kterou jmenují dotazy, jen kde ji s ní páruje pravidlo rozhodnutí 050 a dvojice je jediná; říci o tom záznamem.**

## Rozhodnutí

**Volíme variantu 4.**

- **Kdy.** Zdroj jmenuje tabulky jen v dotazech (`IQueryParser.TablesAreNamedByQueriesAlone`: Dapper, MyBatis), entita nemá tabulku ani po doplnění z katalogu a cíl umí tabulku vyslovit. Katalog má tedy vždy přednost.
- **Co.** Tabulka a schéma tak, jak je text píše. Mezivýsledek (`WITH`, odvozená tabulka) tabulkou není, tabulka čtená uvnitř něho ano.
- **Jednoznačnost.** Jedna entita bez tabulky pro jméno a jedna tabulka pro entitu. Jmenují-li dotazy dvě vyhovující tabulky (`Sales.OrderLines` a `Archive.OrderLines`), entita zůstane bez tabulky a záznam `Incompleteness` obě jmenuje. `Orders` a `dbo.Orders` jsou tabulka jedna, protože `dbo` je výchozí schéma; `Orders` a `Sales.Orders` jsou možnosti dvě.
- **Záznam.** `Convention` s jednotkou dotazu: tabulku řekl zdroj, dvojici jsme udělali my.
- **Co z toho neplyne.** Dvojice mapuje třídu a nic víc. Typ parametru se z ní neodvozuje, protože brána rozhodnutí 105 bere jen vyslovené mapování (`EntityMap.TableIsConvention`), a katalog ji při poptávce dotazu smí nahradit.
- **Jen pro entitu, kterou cíl vydá.** Odmítne-li cíl entitu (NHibernate, Hibernate a EclipseLink bez klíče), dvojice se vrátí zpět: mapování neodchází s žádným artefaktem a dotaz nad tabulkou je dál dotazem nad tabulkou bez entity, který rozhodnutí 259 posílá do nativního SQL.

Pravidlo 028 — nevymýšlet, co vstup neříká — tím neporušujeme. Jméno tabulky vstup říká a jméno třídy také; přidáváme jen spojení, které by bez nás stejně udělala konvence cíle, a udělala by ho proti textu.

## Důsledky

- **Změna chování.** Dapper a MyBatis do EF Core bez katalogu: `[Table("OrderLines", Schema = "Sales")]` a LINQ čte tabulku zdroje.
- **Kód.** `OrmConvertor/QueryTableBinding`; `ConversionHandler` čte dotazy pro jména tabulek ještě před generováním entit a podruhé nad hotovými mapami, takže záznamy čtení vznikají jednou. `AbstractQueryBuilder.TablesNamed`.
- **Cena.** Druhé čtení textu dotazů, jen když je entita bez tabulky.
- **Testy.** `Combined/TableNamedByQueriesTest`.
- **Dokumentace.** `architecture.md` (doplnění z katalogu), `subset.md`; položka v `open-items.md` odpadá.
