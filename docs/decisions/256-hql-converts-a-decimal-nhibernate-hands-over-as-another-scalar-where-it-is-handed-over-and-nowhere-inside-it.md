# 256 — Desetinné číslo, které HQL NHibernatu předá jako jiný skalár, převádí zápis do `decimal` tam, kde ho předává nebo k němu váže parametr, a nikde uvnitř

Datum: 2026-12-16
Stav: platí
Požadavky: F7–F10, F11, F13, T2, T3, S1
Podklad: rozhodnutí [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [107](107-an-expression-is-the-sixth-operand-shape-and-stands-wherever-an-operand-stands.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [161](161-a-window-aggregate-is-a-window-of-the-vocabulary-and-the-whole-row-of-a-definition-beside-columns-is-its-columns.md), [221](221-hql-arithmetic-nhibernate-hands-over-as-a-whole-number-is-refused-in-a-projection.md); měření 2026-12-16 proti NHibernate 5.7.0 z plánu dotazu bez spojení (`NHibernate/NHibernateHqlProviderTest`, *TheProviderTypesArithmetic*, *TheProviderRefusesAConversionIntoADecimalOfAStatedSize*, *AParameterIsBoundAsTheValueItIsComparedWith*) a proti SQL Serveru sady (`Combined/HqlDecimalHandOverTest`, *AnAverageTakesTheScaleOfItsArgument*); běh katalogu SEDE nad daty, dotazy s98005, s104035, s596263 a s179026

## Kontext

Visitor HQL psal od rozhodnutí 107 každou aritmetickou operaci desetinného a celého čísla jako `cast(… as decimal)`, protože NHibernate 5.7.0 ji jinak předá jako celé číslo (tabulka rozh. 221). Převod stál u každé takové operace, kdekoli ve výrazu. Běh katalogu SEDE ukázal čtyři dotazy, jejichž artefakt NHibernatu vrátil jinou hodnotu než zdroj, bez záznamu, který by ztrátu jmenoval:

| Dotaz | Zdroj (T-SQL) | HQL artefaktu | Zdroj vrátí | Artefakt vrátí |
|---|---|---|---|---|
| s98005 | `AVG(a.Score + 0.0)` | `cast(avg(cast(a.Score + 0.0 as decimal)) as decimal)` | `4.426470` | `4.4264705882` |
| s104035 | `AVG(p.Score * 1.0)` | `cast(avg(cast(p.Score * 1.0 as decimal)) as decimal)` | `2.428051` | `2.4280517…` |
| s596263 | `SUM(commentcount) * 1.0 / count(posts.id)` | `sum(posts.CommentCount) * 1.0 / count(posts.Id)` | `1.578068916010` (`decimal`) | `1.57806891601` (`Double`) |
| s179026 | `ROUND(UpVotes*1.0/(DownVotes+UpVotes)*100.0,1)` | `round(cast(cast(… * 1.0 as decimal) / (…) as decimal) * 100.0, 1)` | `0.0` (`decimal`) | `0` (`Double`) |

Jde o dvě různé věci, obě změřené:

- **Převod uvnitř mění, co počítá server.** `AVG` nad desetinným číslem měřítka *s* odpovídá v měřítku max(*s*, 6) a podíl usekne; převod argumentu do `DECIMAL(29,10)` mu dá měřítko 10. Nad hodnotami 0, 1, 1 vrátí `AVG(v + 0.0)` `0.666666`, `AVG(CAST(v + 0.0 AS DECIMAL(29,10)))` `0.6666666666` a `CAST(AVG(v + 0.0) AS DECIMAL(29,10))` `0.6666660000` (SQL Server sady). Totéž platí o měřítku podílu a součinu: převod operandu mění typ, v němž server počítá dál.
- **Provider předá jiný skalár, než server spočítá**, i tam, kde žádná operace s celým číslem není:

  | Hodnota v projekci | Typ, který provider předá |
  |---|---|
  | operace s literálem se zlomkem (`l.Quantity + 0.0`, `l.Price + 1.5`), `sum(x) * 1.0 / count(y)` | `Double` |
  | `avg` nad takovou hodnotou; `round` nad ní | `Double` |
  | desetinná vlastnost s přesností a celé číslo (rozh. 221) | celé číslo |
  | desetinná vlastnost; `sum`, `round`, `abs` nad ní; operace dvou desetinných vlastností | `Decimal` |
  | `cast(… as decimal)` nad čímkoli z toho | `Decimal`, SQL `DECIMAL(29, 10)` |

  HQL převod do desetinného čísla s uvedenou přesností a měřítkem nemá: `cast(x as Decimal(38,6))` i `cast(x as decimal(38, 6))` jsou chyba syntaxe. A parametr váže provider jako typ, který dává hodnotě, s níž ho dotaz porovná: proti `l.Quantity * l.Price` jako `Int32`, proti `l.Quantity * 1.0` jako `Double`, proti `cast(… as decimal)` jako `Decimal`.

Kanonická podoba srovnání (rozh. 089) zaokrouhlí desetinné číslo na šest míst a číslo v plovoucí čárce na dvanáct platných číslic, takže `Double` tam, kde zdroj dává `decimal`, je rozdíl — a pro uživatele jiný typ hodnoty než ve zdroji.

## Zvažované varianty

1. **Ponechat převod u každé operace a doplnit ho u literálů a `round`.** Výsledky by provider předal jako `Decimal`, ale převod uvnitř průměru dál mění jeho měřítko a hodnotu na šestém místě (s98005, s104035). Zamítáme.
2. **Převést do přesného typu, který spočítá SQL Server** (`decimal(p, s)` podle pravidel T-SQL pro přesnost a měřítko). Převod by serveru nic neměnil a provider by předal `Decimal`. HQL NHibernatu 5.7.0 ale přesnost ani měřítko v převodu nepřijme (změřeno), takže zápis nemá jak to říct. Nedostupné.
3. **Každou promítnutou desetinnou hodnotu, kterou provider předá jako jiný skalár, psát nativním SQL** (rozh. 113). Vrací hodnotu i typ zdroje do posledního místa. Vzalo by ale z HQL běžný tvar katalogů — podíl `x * 1.0 / y`, průměr nad `x + 0.0` — tedy jazyk cíle tam, kde ho cíl má a kde převod hodnotu do desátého místa drží (F10). Zamítáme jako pravidlo; zůstává cestou pro to, co HQL neřekne vůbec.
4. **Aritmetiku a agregát psát, jak je napsal zdroj, a převod `cast(… as decimal)` postavit kolem celé hodnoty tam, kde ji provider předává nebo k ní váže parametr — kolem promítnuté hodnoty každého selectu a kolem strany porovnávané s parametrem —, jen kde ji brána typuje jako desetinnou a provider jinak; nikde uvnitř.**

## Rozhodnutí

**Volíme variantu 4.**

- **Kde převod stojí.** Kolem promítnuté hodnoty selectu (vnějšího i poddotazu, jehož hodnotu pak předává nebo porovnává) a kolem strany porovnání, na jejíž druhé straně stojí parametr, sám nebo mezi hodnotami `IN`. Uvnitř operace, funkce, `CASE` ani v argumentu agregátu převod nestojí: server počítá z typů zdroje, jako ve zdroji. Řazení a seskupení převod nedostávají, hodnotu tam porovnává jen server.
- **Kdy.** Brána typuje hodnotu jako desetinnou a provider ji podle tabulky výš jako desetinnou nepředá: v hodnotě stojí celé číslo, literál, parametr nebo poddotaz vedle desetinné hodnoty, nebo funkce mimo `round`, `abs`, `coalesce` a `case` nad desetinnými vlastnostmi. Holá vlastnost, konstanta, parametr a skalární poddotaz převod nedostávají; průměr má svůj převod z rozh. 161, který stojí kolem průměru, ne uvnitř.
- **Záznam.** `Convention` (`Expression`) jmenuje hodnotu a říká, že NHibernate převod píše jako `DECIMAL(29,10)`, který hodnotu drží na deset desetinných míst.
- **Mez.** `DECIMAL(29,10)` drží devatenáct míst celé části a deset desetinných. Hodnotu, kterou server spočítá s větším měřítkem — podíl s celým dělitelem má měřítko aspoň 12 —, předá artefakt zaokrouhlenou na deset míst; to je zúžené tvrzení cíle NHibernate a říká ho záznam. Hodnotu s více než devatenácti místy celé části převod odmítne přetečením tam, kde ji zdroj vrátí.

## Důsledky

- **Změna chování.** Zdroj T-SQL, LINQ či JPQL do NHibernatu: průměr nad aritmetikou s literálem vrací hodnotu a měřítko zdroje, podíl, součin a `round` s literálem se zlomkem přicházejí jako `decimal`, ne `Double`; aritmetika s celým číslem dál jako `decimal` (dřív převodem uvnitř, teď kolem hodnoty). Parametr porovnávaný s takovou hodnotou se váže jako `decimal`.
- **Kód.** `NHibernateHqlQueryVisitor`: `HandedOver` (projekce a strana porovnání s parametrem), `TypedAsDecimalByTheProvider`; převod uvnitř `Expression` odpadl. Orchestrace ani jiné cíle se nemění (S1).
- **Testy.** `NHibernate/NHibernateHqlProviderTest` (typy, převod se zadanou velikostí, typ parametru), `Combined/HqlDecimalHandOverTest` (fakt SQL Serveru, zápis, čtvrtý stupeň nad tvary dotazů SEDE), `Combined/ExpressionOperandTest`.
- **Java.** Zapisovač JPQL aritmetiku nepřevádí. Zda Hibernate 7.4 a EclipseLink 5.0 předávají aritmetiku s literálem se zlomkem jako `Double`, změřené není; javová sada to změří a otevřená položka to nese.
- **Dokumentace.** `architecture.md` §5 (*Výraz*), `subset.md` (řádek zdroje HQL NHibernatu a nový řádek meze cíle).
