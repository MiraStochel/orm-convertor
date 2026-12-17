# 262 — Dotaz poptá sloupce cizího klíče vztahu, po kterém vede join, a katalog je dodá pro dotaz tam, kde cíl cizí klíč nemapuje

Datum: 2026-12-17
Stav: platí
Požadavky: F4, F6, F7–F10, F11, S1, S2, S3
Podklad: rozhodnutí [012](012-foreign-key-rendering.md), [015](015-mapping-fact-completion-from-the-catalog.md), [101](101-a-join-along-an-association-path-is-derived-from-the-relation.md), [105](105-a-query-formulates-its-own-demand-on-the-catalog.md) a [152](152-an-association-path-that-cannot-be-derived-refuses-the-query-in-every-clause.md); měření 2026-12-17: převody tří tvarů otevřené položky do Dapperu, MyBatisu a EF Core nad katalogem testovací databáze (`Catalog/QueryRelationPairsTest`)

## Kontext

Join po asociační cestě, cestu přes referenci mimo `join` a korelaci poddotazu nad kolekcí odvozují čtečky HQL, JPQL a LINQ ze sloupcových párů vztahu (rozh. 101, 144); bez párů dotaz odmítnou nebo vynechají, co cesta čte (rozh. 152). Páry, které zdroj nevyslovil, dodává fáze katalogu (rozh. 015) — ale jen kategorie, které cíl v mapování vyjádří. Dapper a MyBatis cizí klíč do mapování nepíšou, takže pro ně fáze páry nedoplní, ač jejich dotaz je SQL, které podmínku joinu píše samo, a katalog cizí klíč drží. Poptávka dotazu (rozh. 105) nesla jen tabulky, ze kterých se typuje parametr.

Změřili jsme tři tvary, které otevřená položka jmenovala, nad katalogem testovací databáze:

| Tvar | Do Dapperu a MyBatisu dosud | Do EF Core |
|---|---|---|
| navigace EF Core se stínovým cizím klíčem (`o.Customer.Name`, `c.Orders.Any(…)`) | projekce přes cestu vypadla se záznamem `Loss` (dotaz vydal jen `o.OrderId`), korelovaný poddotaz `Failure` | páry z fáze entit, dotaz přeložený |
| `join c.Profile p` nad sdíleným klíčem bez sloupců (`<one-to-one>` NHibernatu s generátorem `foreign`) | přeložený: čtečka spojí klíč s klíčem | přeložený |
| `<association>` MyBatisu bez sloupců | přeložený: dotaz MyBatisu je SQL a podmínku joinu nese sám | páry z fáze entit |

Mezera je tedy jen tam, kde zdroj čte cestu jazykem nad entitami a pár nevyslovil — typicky stínový cizí klíč EF Core — a cíl píše SQL.

## Zvažované varianty

1. **Dodat páry ve fázi entit i cílům, které cizí klíč nemapují.** Nejméně kódu: kategorie by šla do poptávky i u Dapperu a MyBatisu. Zamítáme: fakt by vstoupil do modelu před stavbou entit, mechanické pravidlo ztrát (rozh. 004, 010) by u každého vztahu hlásilo `Loss` faktu, který zdroj nikdy neřekl, a katalog by se četl v každém převodu do Dapperu, i bez jediného dotazu — přesně to, co rozhodnutí 105 vyloučilo pro vazbu tabulky.
2. **Před čtením dotazů doplnit páry každého vztahu bez párů, má-li převod nějaký dotaz.** Jednodušší než poptávka: žádná změna čteček. Zamítáme: čte katalog a píše záznamy i o vztazích, po kterých žádný dotaz nevede, a záznam o původu nepatří žádnému dotazu, ač rozhodnutí 105 dává původ dotazu, který fakt poptal.
3. **Dodat páry pro dotaz i cílům, které cizí klíč v mapování nesou** (EF Core, NHibernate, JPA), kde je fáze entit nedodala. Zamítáme: jejich dotaz vztah naviguje přes mapování, takže páry jen pro dotaz by byly join, který mapování neříká; kde fáze entit páry nedodala, je pro to důvod, který platí i pro dotaz (nepárují se s klíčem, víc cizích klíčů, junction).
4. **Dotaz poptá páry vztahu, po kterém vede join nebo korelace, a katalog je dodá pro dotaz tam, kde cíl cizí klíč nemapuje; dotaz se pak čte znovu.**

## Rozhodnutí

**Volíme variantu 4.**

- **Poptávka.** Čtečka, která odvozuje join, implicitní join cesty, korelaci poddotazu nebo explicitní načtení ze vztahu, jehož páry nenese vztah ani jeho protistrana, si vztah zapíše do svého builderu (`AbstractQueryBuilder.DemandRelation`, `RelationDemand`) a dál odmítá jako dosud. Je to druhá část poptávky dotazu rozhodnutí 105: data, ne volání, a žádný builder ani čtečka se databáze nedotkne. Na rozdíl od tabulek se páry poptávají při čtení, protože join, který čtečka odvodit nemohla, v modelu po čtení není.
- **Komu.** Poptávku obslouží `QueryRelationCompletion` jen pro cíl, jehož deskriptor nese cizí klíč ve stavu *neumím vyjádřit* — Dapper a MyBatis. Jejich dotaz píše podmínku joinu sám a mapování žádný cizí klíč nemá, s nímž by se mohl rozejít. Ostatním cílům zůstávají páry fáze entit.
- **Odkud.** Katalog přečte jednou dávkou tabulky entit, které poptávky jmenují. Nositelem klíče je tabulka vlastníka u vlastnícího vztahu a tabulka cíle u inverzního (rozh. 012). Páry dá jediný cizí klíč z tabulky nositele do odkazované tabulky, na kterém nestojí jiný vztah mezi týmiž entitami, v pořadí, v jakém je omezení deklaruje; sloupec, který žádný člen nemapuje, stojí v páru sám za sebe (jako stínový cizí klíč ve fázi entit). Dva a víc takových klíčů, žádný, nenalezená tabulka a chybějící či nedostupné připojení dají `Incompleteness` u dotazu, který vztah poptal první, se jménem tabulek a klíčů, a dotaz zůstává odmítnutý jako dosud.
- **Zápis.** Páry se zapíšou do vztahu v modelu až po vydání entitních artefaktů, takže mapování zůstává, jaké ho určila poptávka cíle, a pravidlo ztrát nemá co hlásit. Platí pro každý další dotaz převodu, jako vazba tabulky rozhodnutí 105.
- **Druhé čtení.** Jednotka, jejíž dotaz poptal vztah, který páry dostal, se přečte znovu týmž čtecím krokem (meze rozhodnutí 191 a 194 včetně) a její buildery nahradí buildery prvního čtení. Čtení je deterministické, takže druhé dá tytéž dotazy, teď s joinem.
- **Záznam.** `Supplied` s rysem `Join`, entitou a navigací vztahu, bez kategorie mapovacího faktu, jmenuje sloupce, tabulky a cizí klíč a říká, že sloupce slouží jen dotazům převodu, protože cíl cizí klíč nemapuje (F11). Patří dotazu, který vztah poptal první v pořadí jednotek a dotazů (S2), a přejde na jeho dotaz z druhého čtení.

## Důsledky

- **Změna chování.** Dotaz zdroje EF Core (i HQL a JPQL), který naviguje vztah bez vyslovených sloupců, vychází s katalogem do Dapperu a MyBatisu s joinem či korelací z cizího klíče katalogu: projekce přes cestu se už nevypouští se `Loss` a korelovaný poddotaz se neodmítá. Bez katalogu, při dvou cizích klíčích mezi tabulkami nebo bez cizího klíče zůstává dotaz odmítnutý jako dosud a přibude `Incompleteness`, který řekne proč. Do ostatních cílů se nic nemění.
- **Čas.** Krok má vlastní čas, který se připočte k času katalogu převodu (S3); převod, jehož dotazy nic nepoptají, katalog nečte.
- **Kód.** `QueryRelationDemand`, `AbstractQueryBuilder.DemandRelation` a `RelationDemand`; volání poptávky v `JpqlQueryParser`, `LinqQueryParser` a `NHibernateHqlQueryParser` na místech, kde chybějí páry; `DatabaseCatalog.QueryRelationCompletion`; v `ConversionHandler` krok mezi čtením a jmény dotazů a druhé čtení jednotky. Žádný builder se nemění; ve wrapperu NHibernatu přibylo jen volání poptávky ve čtečce HQL (S1).
- **Testy.** `Catalog/QueryRelationPairsTest`: oba cíle s katalogem z obrazů tabulek (join a korelace, záznam u dotazu, nic v mapování, týž SQL v Dapperu i MyBatisu), dva cizí klíče, žádný, bez katalogu, cíle s cizím klíčem v mapování beze změny, sdílený klíč NHibernatu bez poptávky; 4. stupeň Dapperu nad tabulkami testovacího schématu, řádky proti zdroji.
- **Dokumentace.** `architecture.md` §5.2 (*Poptávka dotazu*), `subset.md` (join po cestě bez párů), `traceability.md` (F6), `open-items.md` (položka odchází).
