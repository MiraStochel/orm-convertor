# 239 — Textová konstanta je text, který píše: SQL ji píše národním literálem, kde opouští ASCII, a dotazový jazyk bez národního literálu jde nativním SQL

Datum: 2026-12-12
Stav: platí
Požadavky: F7–F10, F11, S1
Podklad: rozhodnutí [024](024-typed-query-operand.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [118](118-nhibernate-writes-a-linq-form-beside-its-hql.md), [149](149-fiben-as-a-third-reference-domain-run-on-demand-against-a-judge-of-our-own.md), [233](233-a-datetimeoffset-a-guid-and-a-duration-are-constants-of-the-model-and-a-target-without-a-literal-for-one-writes-native-sql.md); měření 2026-12-12 nad kolací `SQL_Latin1_General_CP1_CI_AS` (kódová stránka 1252, bez `ť` a `č`): `Combined/NationalConstantTest` v LocalDB sady, javové `hibernate/NationalConstantClaimsTest` a `eclipselink/InlineParameterClaimsTest`

## Kontext

Mezireprezentace nese textovou konstantu jako hodnotu bez výzdoby (rozh. 024) a cíle ji píší literálem svého jazyka. Visitor T-SQL (Dapper, MyBatis a nativní SQL každého cíle), HQL NHibernatu i JPQL obou implementací ji psaly jako `'…'`. SQL Server čte takový literál jako `varchar` v kódové stránce kolace databáze: znak mimo ni nahradí jiným (`'Žluťoučký'` vrátí jako `Žlutoucký`) a dotaz najde jiné řádky, než říká text, bez záznamu. Změřili jsme, co s konstantou `Žluťoučký` dělá server a co šest frameworků:

| Kde | `'…'` | národní tvar |
|---|---|---|
| SQL Server proti `nvarchar` | řádek nenajde, v projekci vrátí `Žlutoucký`; totéž v `LIKE 'Žluť%'` | `N'…'` řádek najde, i v `LIKE` |
| SQL Server proti `varchar` (`café`, znak kódové stránky) | najde | `N'café'` najde (server převede sloupec) |
| Dapper 2.1.79, MyBatis, nativní SQL | posílají text, jak ho nástroj napíše | — |
| NHibernate 5.7.0, HQL | předá `'…'`, řádek nenajde | `N'…'` parser HQL odmítne; tvar LINQ konstantu váže a řádek najde |
| Hibernate 7.4.5, JPQL | předá `'…'` i proti atributu s `@Nationalized`, v rovnosti, `LIKE`, `IN`, `concat`, `cast(… as String)` i v projekci | `N'…'` je chyba syntaxe; `sql('N''…''')` v porovnání odmítne („Cannot compare … java.lang.Object“); `hibernate.use_nationalized_character_data` literál nemění |
| EclipseLink 5.0.0, JPQL | literál váže jako parametr a řádek najde; pod nápovědou `BIND_PARAMETERS false` (rozh. 113) předá `'…'` a nenajde | `UseNationalCharacterVaryingTypeForString` platformy literál nemění |
| EF Core 10.0.10, LINQ | — | konstantu proti sloupci, který mapuje jako Unicode, píše `N'…'` a řádek najde; proti `varchar` (`café`) najde také |

Text v ASCII je v každé kódové stránce, kterou SQL Server zná, týž; ztratit se může jen znak mimo ASCII. Zdroj T-SQL přitom rozlišuje `'…'` a `N'…'`, kdežto řetězec JPQL, HQL a LINQ je text Javy či C# bez takového rozlišení.

## Zvažované varianty

1. **Mez jen vyslovit.** Zamítáme ze stejného důvodu jako rozh. 237 a 238: jiné řádky, které jde napravit, mezí nejsou (053).

2. **Psát `N'…'` vždy.** Zamítáme. Textu v ASCII `N` nepřidá nic, změnilo by ale každý dotaz s textovou konstantou: překlad Dapper → Dapper by přestal vracet zdroj, jak byl, a proti sloupci `varchar` by server porovnával převedený sloupec, tedy jiný plán, ačkoli řádky by byly tytéž. Hranice mezi oběma tvary má ležet tam, kde se tvar liší ve výsledku.

3. **Řídit se typem sloupce: `N` jen proti `nvarchar`.** Zamítáme. Typ sloupce model často nenese — zdroj Dapper či MyBatis ho neuvádí a katalog ho pro cíl, který ho nevyjádří, nedoplní (rozh. 015) — a konstanta v projekci, konkatenaci či `CASE` žádný sloupec nemá. Proti `varchar` je `N'…'` správně také (změřeno).

4. **Nést v modelu příznak národnosti ze zdroje T-SQL** a literál bez `N` psát zase bez `N`. Zamítáme. Co takový literál znamená, závisí na kódové stránce databáze zdroje, kterou nástroj nezná; věrně by se přenášela ztráta, nikoli hodnota. Ostatní zdrojové jazyky by příznak nesly vždy, takže by rozlišoval jen T-SQL — a cíle JPQL a HQL by ani ztrátu nenapodobily, protože literál Javy či C# ji nemá.

5. **Ve Hibernatu a NHibernatu psát konstantu přes `sql(…)`, nastavení nebo převod.** Zamítáme: změřeno, žádná podoba v jazyce cíle znak nedoručí.

6. **Konstanta je text, který píše; každý cíl ho doručí celý.** SQL píše národní literál tam, kde text opouští ASCII; jazyk, který národní literál nemá a konstantu předá bez `N`, jde nativním SQL.

## Rozhodnutí

**Volíme variantu 6:**

- **Model se nemění.** Textová konstanta (skalár `String` a `Char`) je text, který zdroj píše; čtečka T-SQL čte `'…'` a `N'…'` stejně.
- **Visitor T-SQL** píše konstantu, jejíž text obsahuje znak mimo ASCII (nad U+007F), jako `N'…'`, jinak jako dosud `'…'` (`NationalText.SqlLiteral`). Totéž platí pro oddělovač `STRING_AGG` a znak `ESCAPE`. Týká se Dapperu, MyBatisu a nativního SQL všech cílů.
- **Cíl, jehož dotazový jazyk takovou konstantu předá bez `N`** (`TargetFrameworkDescriptor.NationalStrings` = `false`: NHibernate 5.7.0 a Hibernate 7.4.5), píše dotaz nativním SQL s `Fallback` (`Expression`). Pozná to brána u konstanty, oddělovače a znaku `ESCAPE`, stejně jako u konstanty, pro niž jazyk nemá literál (rozh. 233). Druhý tvar NHibernatu (LINQ) únikovou cestu nedoprovází (rozh. 118).
- **EclipseLink** konstantu váže, takže jeho JPQL zůstává. Dotaz pod nápovědou, která literály vypíše (rozh. 113), s takovou konstantou jde nativním SQL (`InlineLiteralsWithoutN` profilu), jako tam už jde textový parametr.
- **EF Core** se nemění.

**Proč hranice ASCII.** Je to jediná hranice, kterou nástroj zná bez kolace databáze: znak v ASCII drží každá kódová stránka SQL Serveru, znak nad ní kterákoli z nich postrádat může. Pod hranicí se proto nemění nic, ani text, ani plán; nad ní dostane cíl hodnotu, kterou text říká, ať je sloupec `nvarchar`, nebo `varchar`.

**Proč nativní SQL.** Je to únik rozhodnutí 113 pro konstrukci, kterou jazyk cíle nevysloví, a týž mechanismus, jaký rozh. 233 zvolilo pro konstantu bez literálu: jedna brána, jeden záznam. Nativní SQL konstantu napíše národním literálem.

**Zdroj T-SQL s `'…'` mimo ASCII** se čte jako text, který píše, a cíl vrátí řádky toho textu. Kde kódová stránka databáze zdroje znak nemá, vracel zdroj jiné řádky, než text říká; je to vyslovená mez čtení, obdobná `HAVING` EclipseLinku (rozh. 113, 149): překlad se řídí textem a jazykem, ne ztrátou implementace zdroje.

**Fakta drží testy u háčků:** `Combined/NationalConstantTest` (server, Dapper, NHibernate a EF Core nad LocalDB a dotazy, které nástroj píše), `hibernate/NationalConstantClaimsTest`, `eclipselink/InlineParameterClaimsTest`; zápis xUnitové `Combined/NationalConstantWritingTest`. Upgrade, který fakt změní, selže tam.

## Důsledky

- **Změna chování.** Textová konstanta, oddělovač či znak `ESCAPE` mimo ASCII se v SQL píše `N'…'`. Dotaz s nimi jde do NHibernatu a Hibernatu nativním SQL, do EclipseLinku nativním SQL jen pod nápovědou vypsaných literálů. Text v ASCII se nemění nikde.
- **Kód.** `AbstractWrappers/NationalText`; `TargetFrameworkDescriptor.NationalStrings`; brána `AbstractQueryBuilder` (`GateOperand`, oddělovač a `ESCAPE`) a příznak `HoldsNationalText`; `SqlQueryVisitor.Literal`, `ExpressionSpelling.EscapePattern`; `JpaImplementationProfile.InlineLiteralsWithoutN` a `AbstractJpaQueryBuilder.FinalizeText`. Model se nemění (S1).
- **Dokumentace.** `architecture.md` §5, `subset.md` 2.4 a 2.8, `traceability.md` F11.
