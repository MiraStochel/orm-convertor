# 265 — Číslo se zapisuje tak, aby ho server počítal v typu, v jakém ho počítal zdroj: plovoucí konstanta s exponentem a převod průměru v měřítku, které T-SQL dá jeho argumentu

Datum: 2026-12-22
Stav: platí; nahrazuje větu rozh. 161, že měřítko průměru dává jen mapování sloupce a jinde je nejvýš šest míst
Požadavky: F7, F9, F10, F11, F13, T3, S1
Podklad: rozhodnutí [024](024-typed-query-operand.md), [149](149-fiben-as-a-third-reference-domain-run-on-demand-against-a-judge-of-our-own.md), [161](161-a-window-aggregate-is-a-window-of-the-vocabulary-and-the-whole-row-of-a-definition-beside-columns-is-its-columns.md) a [260](260-jpql-writes-a-decimal-literal-as-its-conversion-into-the-decimal-t-sql-types-it-as.md); měření 2026-12-22 proti Hibernatu 7.4.5, EclipseLinku 5.0.0 a NHibernatu 5.7.0 (javové `hibernate/DecimalLiteralClaimsTest` a `eclipselink/DecimalLiteralClaimsTest`, .NET `NHibernate/NHibernateHqlProviderTest`) a proti SQL Serveru LocalDB (`Combined/SqlDecimalTypeTest`)

## Kontext

Rozhodnutí 260 zapisuje do JPQL desetinný literál tak, aby server počítal desetinné číslo zdroje. Zbyla opačná polovina: číslo, které zdroj počítá v plovoucí čárce. Model nese text konstanty bez přípony a její skalár, takže `2.0` z LINQ dojde jako `Double` s textem `2`. Zapisovače ho psaly holé a T-SQL i JPQL z něj četly celé číslo: `i.Up / 2.0`, v EF Core polovina, vyšlo do pěti cílů jako `i.Up / 2`, tedy celočíselné dělení bez záznamu. `1.5` vyšlo jako desetinné číslo.

| Zápis v dotazu | Hibernate 7.4.5, typ na serveru | EclipseLink 5.0.0, typ na serveru | NHibernate 5.7.0, SQL |
|---|---|---|---|
| `1.5`, `1.5d`, `1.5f` | `numeric` (do SQL jde `1.5`) | `float` (vázaný parametr) | `1.5`, tedy `numeric` |
| `1.5E0` | `float` | `float` | HQL exponent nečte |
| `cast(1.5 as Double)` / `cast(1.5 as double)` | `float` | — | `cast(1.5 as FLOAT(53))` |
| `avg(score + 1.5)` | `2.166666` | `2.1666666666666665` | — |
| `avg(score + 1.5E0)` | `2.1666666666666665` | `2.1666666666666665` | — |

Totéž číslo tedy na serveru znamená dvě věci podle implementace, a čtečka JPQL ho četla vždy jako desetinné. U EclipseLinku tím překlad počítal jinak než zdroj.

Druhé místo, kde se typ ztrácel, je průměr. T-SQL dá `AVG` nad desetinným číslem měřítko argumentu, nejméně šest. Převod rozhodnutí 161 bral měřítko jen ze sloupce, takže nad výrazem psal šest vždy: `AVG(x * 1.0 / y)`, u kterého server počítá dvanáct míst, se zaokrouhlil na šest.

## Zvažované varianty

1. **Obě meze vyslovit.** Celočíselné dělení místo podílu je jiná hodnota, ne jiný typ, a vznikala v nejběžnějším zápisu C#. Zamítáme.
2. **Upravit text konstanty při čtení LINQ** (nést `2.0` nebo `2E0`). Model by nesl pravopis jednoho jazyka a každý další zdroj plovoucí konstanty by to musel zopakovat; `2.0` navíc server čte jako desetinné. Zamítáme.
3. **Zapsat převod `CAST(2 AS FLOAT)` ve všech cílech.** Jeden tvar, ale delší tam, kde jazyk plovoucí literál má, a EF Core sám píše `2.0E0`. Volíme ho jen tam, kde jazyk exponent nečte.
4. **Měřítko průměru ponechat na šesti a mez vyslovit.** Pravidla T-SQL pro přesnost a měřítko jsou čtyři vzorce a jeden strop, server je umí potvrdit výraz po výrazu a čísla k nim mapování nese. Zamítáme.
5. **Zapisovač píše plovoucí konstantu pravopisem, který server čte jako `float`; čtečka JPQL dá číslu se zlomkem typ, v jakém ho počítá její implementace; měřítko průměru se odvodí pravidly T-SQL.**

## Rozhodnutí

**Volíme variantu 5.**

- **Zápis.** T-SQL (Dapper, MyBatis, nativní SQL) a JPQL píší konstantu `Double` a `Float` s exponentem (`2E0`, `1.5E0`, `ConstantSpelling.FloatingPoint`), HQL NHibernatu převodem `cast(2 as double)`. LINQ zůstává u přípony `d`, kterou EF Core zapisuje jako `2.0E0`. Konstanta s exponentem se nemění.
- **Čtení.** Číslo s exponentem je `Double` v obou implementacích. Číslo se zlomkem bez exponentu je v Hibernatu desetinné, v EclipseLinku `Double` (`JpqlQueryParser.FractionalLiteral`). Jako strana porovnání, mez `BETWEEN`, prvek výčtu `IN`, argument `COALESCE` a větev `CASE` zůstává v obou desetinné: číslo se tu porovnává nebo vybírá, nepočítá se s ním, a vedle desetinného sloupce s ním tvoří jeden typ. Převod, který píše HQL, se čte zpět jako konstanta.
- **Průměr.** Měřítko argumentu dává `SqlDecimalType`: sloupec podle mapování, literál podle zápisu, celé číslo podle typu, operace a `ABS` či `ROUND` nad celými čísly podle celočíselného typu výsledku, ostatní operace podle vzorců SQL Serveru včetně stropu 38 míst. Kde některá část přesnost nestanoví, platí dál šest míst. NHibernate převádí do `DECIMAL(29,10)`, protože jeho HQL jinou velikost nemá; mez na deseti místech zůstává vyslovená.
- **Záznam.** Žádný. Zápis nic nemění na hodnotě zdroje, naopak ji drží.

**Co zbývá mezí.** Hibernate předá desetinnou hodnotu výrazu s holým literálem jako `Double`; překlad předá desetinné číslo téže hodnoty.

## Důsledky

- **Změna chování.** Zdroj EF Core a NHibernate LINQ s konstantou `double`: podíl celým číslem zapsaným `2.0` je podíl, ne celočíselné dělení, a součin i průměr se počítají v plovoucí čárce. Zdroj EclipseLink s číslem se zlomkem se v SQL, HQL a JPQL počítá v plovoucí čárce. V LINQ přebírá konstanta typ desetinné hodnoty, vedle které stojí (rozhodnutí 149), protože C# nad `decimal` a `double` operátor nemá; tam se počítá desetinně. Průměr nad výrazem drží v JPQL měřítko zdroje.
- **Kód.** `ConstantSpelling.FloatingPoint` a `.Number`, zapisovače `SqlQueryVisitor`, `JpqlQueryVisitor`, `NHibernateHqlQueryVisitor`, čtečky `JpqlQueryParser` a `NHibernateHqlQueryParser`, `JakartaPersistence/SqlDecimalType`.
- **Testy.** `Combined/FloatingPointConstantTest`, `Combined/SqlDecimalTypeTest` (každá operace proti serveru), `Combined/JpqlDecimalLiteralTest`; měření v sadách uvedených v podkladu.
- **Dokumentace.** `architecture.md` §5, `subset.md`; dvě položky v `open-items.md` odpadají.
