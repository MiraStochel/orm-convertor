# 241 — Dynamický příkaz, jehož větve jsou konjunkty pod testy parametrů, je jeden příkaz, a parametr testovaný na NULL je v podpisu nullovatelný

Datum: 2026-12-14
Stav: platí; nahrazuje odmítnutí `<if>`, `<choose>` a `<bind>` rozh. 084 a odmítnutí proměnné dotazu přiřazené pod podmínkou rozh. 109 tam, kde větev přidává konjunkt pod testem hodnot volajícího
Požadavky: F7, F8, F10, F11, S1, S2
Podklad: rozhodnutí [002](002-is-null-as-comparison-operator.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [070](070-a-parser-refuses-what-would-change-the-row-set.md), [083](083-parameter-as-the-fifth-operand-shape.md), [084](084-mybatis-wrapper-over-the-shared-sql-reading.md), [109](109-a-code-unit-carries-every-query-it-hands-over.md); měření 2026-12-14: javové `mybatis/MyBatisDynamicStatementClaimsTest`, `NHibernate/NHibernateHqlProviderTest`, kategorie `FilterUnderATestOfAParameter` diferenční matice v obou sadách

## Kontext

Dvě konstrukce skládají dotaz podle hodnot, které dodá volající, a obě nástroj odmítal jako dotaz složený za běhu:

- **MyBatis** — `<select>` s `<if test>`, `<choose>` a `<bind>` (rozh. 084): příkaz je *rodina příkazů* s různými množinami řádků a mezireprezentace rodinu nenese.
- **LINQ** — proměnná, do které kód dotaz skládá: `IQueryable<T> q = …; if (x != null) q = q.Where(…);` (rozh. 109): provider dostane strom, který text neurčuje.

Srovnání překladů nástroje s pokusy jazykového modelu nad malými vstupy s daty (2026-12-08) ukázalo, že obě odmítnutí mají pro nejběžnější tvar překlad do toho, co model už nese: větev, která přidává podmínku pod testem parametru, je podmínka `(@p IS NULL OR …)` jednoho statického příkazu. Argument rozh. 084 — artefakt za každého člena rodiny dává exponenciální počet a jeden člen vrací jiné řádky — proti jednomu příkazu, který vrací řádky *každého* člena, neplatí.

Co jsme změřili, než jsme rozhodli:

| Fakt | Kde |
|---|---|
| Test parametru na `NULL` (`@p IS NULL OR sloupec = @p`) model nese a všech šest cílů ho píše; s hodnotou i s `NULL` vrací řádky zdroje | kategorie `FilterUnderATestOfAParameter`, čtvrtý stupeň obou sad |
| NHibernate 5.7.0 píše `:p is null or c.X = :p` jako `? is null or …` a `SetParameter` s `int?` hodnotu `null` naváže | `NHibernate/NHibernateHqlProviderTest`, čtvrtý stupeň kategorie |
| OGNL: `null` není rovno `''`; text z mezer není prázdný; `null` příznak není nastaven; `null` číslo se nerovná žádnému číslu | `mybatis/MyBatisDynamicStatementClaimsTest` |
| OGNL: číslo `0` *je* rovno `''` — test proti `''` nad číselným parametrem filtr pro nulu vynechá | tamtéž |
| `<bind>` počítá hodnotu v OGNL před příkazem; zřetězení textu s `null` OGNL odmítne výjimkou | tamtéž |
| MyBatis 3.5.19 předá `null` bez `jdbcType` bez typu a SQL Server ho má za `varbinary`: `#{p} + 'x'` je pro `null` chyba, i když ho hlídá test na `NULL`; s `jdbcType` je `null` typovaný | tamtéž |
| Statický příkaz, který nástroj pro `<if>` a `<choose>` píše, vrací nad všemi kombinacemi hodnot (i `NULL`) tytéž řádky jako dynamický | tamtéž |

## Zvažované varianty

1. **Nechat odmítnuté** a v katalogu podmnožiny změnit „nelze" na mez reprezentace. Zamítáme pro tvar, kde překlad existuje a je exaktní: odmítnutí platného zdroje je mezí jen tam, kde by artefakt vrátil jiné řádky nebo ho cíl nevysloví (rozh. 053, 070). `<if test="x != null">` je nejčastější dynamické SQL MyBatisu a podmíněné `Where` nejčastější skládání `IQueryable`.

2. **Nést rodinu v modelu** — instrukce „podmínka platí, jen když test" a cíle by ji psaly svou dynamikou (`<if>` v MyBatisu, `if` kolem `Where` v LINQ, skládání textu v ostatních). Zamítáme: čtyři cíle by text dotazu skládaly za běhu ze řetězců, což žádný z nich jako dotazový artefakt nepíše, a holý tvar dotazu (`SqlQuery`, `HqlQuery`, `JpqlQuery`) by rodinu nevyslovil vůbec. Model by nesl pojem, který většina cílů zahodí (argument rozh. 084, který platí dál).

3. **Artefakt za každého člena rodiny.** Zamítnuto už rozh. 084: exponenciální počet a jména, která zdroj neřekl.

4. **Jeden příkaz s testem jako podmínkou.** Větev, která přidává konjunkt `X` pod testem `T`, se čte jako konjunkt „`T` neplatí, nebo `X`". Příkaz vrací pro každé hodnoty parametrů řádky toho člena rodiny, kterého by zdroj pro ně sestavil. Model se nemění: test parametru na `NULL` je operátor (rozh. 002) nad operandem parametru (rozh. 083).

5. Pro `<bind>`: **spočítat hodnotu v generované metodě** — překlad výrazu OGNL do hostitelského jazyka každého cíle. Zamítáme: byl by to překladač výrazů OGNL do C# a Javy, který s dotazem nesouvisí, a sémantika OGNL se od obou liší (zřetězení s `null` OGNL odmítne, C# i Java ne). Zdroj LINQ má pro totéž pravidlo: lokální proměnná spočtená před dotazem je parametr, jehož hodnotu počítá volající, se záznamem `Loss`.

## Rozhodnutí

**Volíme variantu 4** a pro `<bind>` pravidlo lokální proměnné LINQ.

**MyBatis** (`MyBatisStatementText`, `MyBatisOgnlTest`):

- `<if test="T">AND X</if>` se rozvine na `AND (¬T OR (X))`; první podmínka ve `<where>` (a v `<trim prefix="WHERE">` se strháváním `AND`) smí být bez `AND`. `<choose>` je disjunkce větví, každá pod svým testem a pod neplatností všech testů před ní; `<otherwise>` pod neplatností všech, a bez něj je posledním členem neplatnost všech.
- Přepis je exaktní, jen když větev je **konjunkt**: začíná `AND` (nebo je první ve `<where>`) a nemá `OR` mimo závorky, takže závorky kolem ní nemění prioritu a bez ní se text před ní a za ní spojí stejně jako v členu rodiny, který větev vynechá. Větev začínající `OR`, větev s klauzulí, sloupcem či joinem a `<if>` jinde než v podmínce se odmítá jmenovitě (`Failure`).
- Test se čte jako podmínka SQL nad parametry dvakrát — text pravdivý právě tam, kde test platí, a text pravdivý právě tam, kde neplatí —, protože OGNL rozhoduje dvouhodnotově a SQL má tři hodnoty; negace se bere přepnutím, nikdy jako `NOT`. Čte se jen to, co SQL nad navázanou hodnotou opakuje přesně: test na `null`; text proti `''` (jen nad parametrem, o kterém zdroj říká, že je text; zapsán se znakem za hodnotou, `@p + 'x' = 'x'`, protože SQL Server text z mezer s prázdným srovná); celé číslo proti číslu a příznak (jen nad parametrem, jehož typ zdroj uvádí); `and`, `or`, `not`, závorky. Text proti textu (OGNL `equals`, databáze kolace), uspořádání, volání (`list.size()`, `isEmpty()`), cesta do objektu a test seznamu, který váže `<foreach>`, se nečtou a příkaz se odmítá s důvodem.
- `<bind name value>` nic nevětví: jméno je parametr příkazu jako každý zástupný znak, a záznam `Loss` (`QueryParameter`) říká, že jeho hodnotu počítá volající.
- **Cíl MyBatis** píše zástupný znak parametru testovaného na `NULL` s `jdbcType` jeho skaláru (`#{p,jdbcType=NVARCHAR}`), protože `null` bez typu SQL Server vedle textu odmítne (změřeno).

**LINQ** (`QueryVariables.CompositionOf`, `LinqQueryParser.ReadGuard`):

- Lokální proměnná deklarovaná dotazem, která se v témže bloku dál jen přepisuje pokračováním sebe sama — `q = q.Where(…)` —, a to buď přímo, nebo jako jediný příkaz `if` bez `else`, se čte jako jeden dotaz: každé čtení proměnné pokračuje od zápisu před ním. Pokračování pod `if` smí jen filtrovat (`Where`), protože filtr je jediný krok, jehož nepřítomnost podmínka zastoupí; každé jiné čtení proměnné stojí až za posledním zápisem a pokračuje ji.
- Podmínka `if` se čte týmž dvouhodnotovým pravidlem jako test OGNL: `== null`, `is null`, `HasValue`, příznak, `string.IsNullOrEmpty`, porovnání s číslem či `bool`, `&&`, `||`, `!`. Hodnota deklarovaná typem, který `null` nedrží (`bool`, `int`), test na `NULL` nedostává. Text proti textu (C# ordinálně, databáze kolací), volání a cokoli jiného proměnnou vrací mezi dotazy složené za běhu (`Failure`).
- `else`, pokračování pod `if`, které není filtr, zápis v cyklu, `?:` mezi dvěma dotazy a proměnná vrácená bez pokračování zůstávají odmítnuté jako dosud (rozh. 109).

**Parametr testovaný na `NULL` je nullovatelný.** Parametr, který dotaz sám testuje na `NULL`, je hodnota, kterou volající smí vynechat, a deklarace generované metody to musí dovolit: `int?`, `string?` v C#, obalový typ v Javě. Brána to odvozuje z podmínkového stromu jako skalár (`QueryParameter.MayBeNull`, nastavuje `ResolveParameters`); žádný parser to neuvádí. Dosavadní pravidlo — parametr je nenullovatelný, protože porovnání `NULL` netestuje (rozh. 002, 083) — platí pro každý jiný parametr dál.

**Proč jeden příkaz, a ne mez.** Rodina příkazů byla mezí, protože ji žádný cíl jako dotaz nevysloví a jeden její člen vrací jiné řádky. Příkaz „test neplatí, nebo podmínka" je člen, který vrací řádky všech; je to tvar, jakým tutéž věc píše ručně každý, kdo dynamické SQL nemá (`(@p IS NULL OR …)`), a jakým ji ve srovnání psal jazykový model. Mezí zůstává to, co se jako podmínka nad navázanou hodnotou zapsat nedá.

**Co se netvrdí.** Plán dotazu: `(@p IS NULL OR sloupec = @p)` server optimalizuje jinak než příkaz bez podmínky; řádky jsou tytéž, čas ne (rozh. 040 o nastavení konzumenta se netýká). Test seznamu `<foreach>` (`ids != null and !ids.isEmpty()`) překlad nemá: prázdnost seznamu není hodnota, kterou by SQL nad rozvinutým seznamem testovalo, a tři cíle by pro ni potřebovaly příznak spočtený v metodě.

## Důsledky

- **Změna chování.** MyBatis `<if>`, `<where>` s `<if>`, `<choose>` a `<bind>` a LINQ dotaz skládaný filtry pod `if` se překládají; dřív `Failure`. Generovaná metoda deklaruje parametr testovaný na `NULL` jako nullovatelný ve všech šesti cílech.
- **Kód.** `MyBatisWrappers/MyBatisOgnlTest` (nový), `MyBatisStatementText` (`AppendIf`, `AppendChoose`, `AppendBind`, `ReadBranch`); `LinqParsing/QueryVariables` (`CompositionOf`, `TryFollow` s podmínkou zápisu), `LinqQueryParser` (`ChainStep.Guard`, `ReadGuard`, `HandleWhere`); `Model/QueryParameter.MayBeNull` a `AbstractQueryBuilder.ResolveParameters`; podpisy `CSharpParameters`, `JpaQueryMethod.Parameters`, `MyBatisSqlQueryBuilder.JavaParameters` a `Placeholders` (`jdbcType`). Wrappery cílů ani orchestrace se nemění (S1).
- **Testy.** `MyBatis/MyBatisQueryTest` (čtení a odmítnutí po důvodech), `Combined/CodeQueryUnitTest`, kategorie `FilterUnderATestOfAParameter` (všech šest zdrojů, 1. až 4. stupeň, argument `null` diferenční matice v obou sadách), javový `mybatis/MyBatisDynamicStatementClaimsTest`, `NHibernate/NHibernateHqlProviderTest`.
- **Čtení F8.** „Dynamicky parametrizované dotazy" čteme dál jako parametr, ne jako dynamické SQL; podmínka pod testem parametru je ale podmínkou nad parametrem a do nároku patří (`subset.md` část 3).
- **Dokumentace.** `architecture.md` §5 (MyBatis, LINQ, parametry), `subset.md` 1.3, 1.6, 2.3, 2.4 a část 3, §9 a *Guarantees* kořenového `README.md`.
