# 259 — Dotaz jmenuje v cíli jen to, co výstup převodu deklaruje: entitu, kterou cíl odmítl, tabulku, kterou žádná entita převodu nemapuje, a sloupec bez členu píše jazyk nad entitami nativním SQL, a celý řádek takové tabulky se odmítá

Datum: 2026-12-16
Stav: platí; nahrazuje odvození výsledného typu z tabulky, kterou žádná entita výstupu nemapuje, rozh. 082 a 104 a větu rozh. 212, že takový typ zůstává u `resultType`
Požadavky: F7–F10, F11, F13, T2, T3, S1
Podklad: rozhodnutí [010](010-diagnostics-as-returned-data.md), [050](050-one-home-for-the-singular-plural-heuristic.md), [053](053-a-query-that-would-return-other-rows-is-not-emitted.md), [063](063-stated-keylessness-as-a-carried-fact.md), [067](067-a-derived-convention-is-a-statement-a-default-is-not.md), [082](082-t-sql-read-and-written-by-a-shared-project.md), [104](104-a-projection-into-a-sql-target-materializes-as-an-untyped-row.md), [105](105-a-query-formulates-its-own-demand-on-the-catalog.md), [113](113-native-sql-as-the-escape-path-and-the-vocabulary-ldbc-needs.md), [150](150-a-part-of-a-decision-is-replaced-by-a-new-file-and-both-statuses-say-so.md), [212](212-a-property-whose-getter-would-be-getclass-is-a-java-member-with-an-underscore-and-a-mybatis-query-takes-the-result-map-of-its-entity.md) a [230](230-an-entity-remembers-the-members-that-left-the-model-and-states-a-row-source-other-than-its-table-and-a-query-over-either-is-refused.md); překlad výňatků JPetStore (MyBatis) a Chinook (Dapper) při srovnání s jazykovými modely z 2026-12-16; měření 2026-12-16: nativní artefakty NHibernatu 5.7.0 a EF Core 10.0.10 spuštěné nad tabulkami bez entity výstupu (`Combined/UndeclaredEntityQueryTest`)

## Kontext

Brána úplnosti (rozh. 010) odmítne entitu, které chybí kategorie, kterou cíl vyžaduje — typicky primární klíč třídy Dapperu či MyBatisu nad tabulkou bez klíče, do NHibernatu, Hibernatu a EclipseLinku. Entita pak ve výstupu není. Dotazy převodu, které ji čtou, ale z jejího odmítnutí nevěděly nic: query buildery dostávají od orchestrace mapy entit, ne to, co z nich vyšlo. Totéž platí pro tabulku, kterou žádná entita převodu nemapuje (`SIGNON`, `PROFILE`, `BANNERDATA` výňatku JPetStore, které jeho dotazy čtou a žádná doménová třída nemapuje), a pro sloupec entity, který žádný její člen nemapuje. Co vycházelo:

| Cíl | Dotaz nad entitou, kterou cíl odmítl | Dotaz nad tabulkou bez entity převodu | Sloupec bez členu |
|---|---|---|---|
| NHibernate | HQL i LINQ nad jménem entity bez mapování: NHibernate „is not mapped", kompilátor `CS0246` | jméno odvozené konvencí (rozh. 050); u kořene záznam `Convention`, u cíle joinu beze slova; týž výsledek | jméno sloupce jako vlastnost, kterou entita nemá |
| Hibernate, EclipseLink | JPQL: „Could not resolve root entity" | jako NHibernate | jako NHibernate |
| EF Core | entitu bez klíče vydá jako `[Keyless]`, odmítne ji jen pro vadu nebo chybějící třídu; pak `ctx.Set<Entita>()` a `CS0246` | `ctx.Set<Odvozená>()`, `CS0246` | jméno sloupce jako vlastnost, `CS1061` |
| Dapper, MyBatis | SQL obstojí, celý řádek ale `Query<Entita>` či `resultType` nad třídou, která ve výstupu není | SQL obstojí; celý řádek typ odvozený z tabulky se záznamem `Convention` (rozh. 082, 104, 212), který výstup nedeklaruje | SQL obstojí |

Výňatek JPetStore do NHibernatu tak vydal metodu `session.Query<Account>().Join(session.Query<SIGNON>() …)` vedle záznamu, že entita `Account` vygenerována není; výňatek Chinook bez katalogu odmítl jedenáct entit a vydal dotazy nad všemi. Artefakt vypadá jako překlad a nepřeloží se — přesně to, co rozhodnutí 053 a 230 nedovolují.

## Zvažované varianty

1. **Ponechat a doplnit záznam `Convention` i u cíle joinu.** Odvozené jméno je konvence (rozh. 067) a záznam ji vysloví. Zamítáme: u odmítnuté entity nástroj ví, že typ ve výstupu není, protože ho sám nevydal, a u tabulky bez entity převodu není typ, který by konvence jmenovala, nikde — převod projektu vydá výstup bez něj. Záznam nemění to, že artefakt neprojde kompilátorem ani frameworkem.

2. **Každý takový dotaz odmítnout.** Jednoduché a bezpečné, ale přísnější, než je třeba: SQL jmenuje tabulky a sloupce, ne entity, takže Dapper a MyBatis dotaz napíšou správně a čtyři cíle s jazykem nad entitami mají nativní SQL (rozh. 113), jehož API předá řádek projekce bez entity — `ctx.Database.SqlQuery<Řádek>`, `CreateSQLQuery` se skaláry, `createNativeQuery` bez třídy. Odmítnutí by vyškrtlo dotazy, které cíl řekne.

3. **Vygenerovat entitu pro tabulku, kterou výstup nedeklaruje.** U odmítnuté entity chybí právě to, kvůli čemu byla odmítnuta (klíč), u tabulky bez entity sloupce, typy i klíč. Zamítáme: nástroj by vymýšlel model, který vstup nenese.

4. **Celý řádek předat jako netypovaný řádek** (`Query` bez typu, `resultType="map"`, `CreateSQLQuery` bez skalárů, `createNativeQuery` bez třídy). Řádky by byly tytéž. Zamítáme: zdroj celý řádek předává jako entitu a jeho kód čte její členy; netypovaný řádek je jiná smlouva. Rozhodnutí 104 ho volí jen pro projekci, jejíž řádek není entitou ani ve zdroji. EF Core by navíc třídu řádku nad sloupci, které model netypuje, nevydal.

5. **Jazyk nad entitami píše takový dotaz nativním SQL, celý řádek se odmítá.**

## Rozhodnutí

**Volíme variantu 5.**

**Výstup deklaruje entity převodu, jejichž artefakty cíl vygeneroval.** Builder entit si pamatuje, které entity vydal a proč ostatní ne (důvody záznamů `Failure` brány úplnosti, vada nástroje, nedokončené generování), a orchestrace to předá query builderům spolu s mapami. Tabulka, kterou žádná entita převodu nemapuje (ani jménem odvozeným konvencí rozh. 050), typ ve výstupu nemá nikdy.

**Jazyk nad entitami — HQL, JPQL, LINQ EF Core i NHibernatu — takový dotaz nevysloví a cíl ho píše nativním SQL.** Tabulka, kterou dotaz kdekoli čte (zdroj, join, poddotaz, mezivýsledek) a jejíž entitu výstup nedeklaruje, je konstrukce, kterou jazyk cíle nemá, stejně jako sloupec deklarované entity, který žádný její člen nemapuje (u EF Core počítaje vlastnost cizího klíče, kterou builder entity deklaruje). Pokus v jazyce cíle končí a dotaz jde únikovou cestou rozhodnutí 113 se záznamem `Fallback` na každou takovou tabulku (`Projection`), který jmenuje tabulku a důvod — žádná entita převodu ji nemapuje, nebo cíl entitu nevygeneroval a proč —, případně na každý sloupec (`Expression`). Pravidla nativního SQL platí beze změny: EF Core třídu řádku vydá jen nad sloupci, které model typuje, jinak `Failure`; NHibernate bez typu sloupce čte řádek v typech ovladače se záznamem `Incompleteness`. Druhá forma NHibernatu (rozh. 118) se nad nativním SQL nepíše.

**Celý řádek takové tabulky se odmítá v každém cíli.** Dotaz, který předává celý řádek tabulky, jejíž entitu výstup nedeklaruje (dotaz bez projekce, `t.*`, `select t`), by ho předal jako entitu — Dapper `Query<T>`, MyBatis `resultType` či `resultMap`, `FromSql`, `AddEntity`, `createNativeQuery` s třídou. Odmítá se záznamem `Failure` (`Projection`) se jménem tabulky, entity, je-li, a důvodu. Tím se nahrazuje část rozhodnutí 082 a 104 (a s ní věta rozhodnutí 212): typ odvozený ze jména tabulky se záznamem `Convention` zůstává jen tam, kde jmenuje entitu, kterou výstup deklaruje — třídu Dapperu, jejíž tabulku zdroj nevyslovil —; kde nejmenuje žádnou, dotaz se odmítá.

**SQL cíl jinak nemění nic.** Dotaz Dapperu a MyBatisu, který tabulku bez entity nebo odmítnutou entitu jen čte, vychází, jak vycházel: SQL jmenuje tabulky a projekce je netypovaný řádek (rozh. 104).

**Převod bez entit.** Dotazová jednotka bez jednotek, které deklarují její entity, má všechny tabulky bez entity převodu: projekce vyjde v SQL cílech jako dosud a v ostatních nativním SQL, celý řádek se odmítne se záznamem, který jmenuje tabulku. Sonda jednoho dotazu (UC4) má za vstup entitu a dotaz; bez entity nástroj neví, jak se řádek jmenuje ani jaké má sloupce, a neodhaduje to.

## Důsledky

- **Kód.** `AbstractEntityBuilder.WhyNotGenerated`; `AbstractQueryBuilder.NotDeclared`, předávaný i builderu únikové cesty a druhé formy, brána `GateUndeclaredNames` za bránou vypuštěných členů (`AbstractQueryBuilder.Declared.cs`), háček `MemberPathOf` (LINQ odpovídá svými `ILinqMembers`), `UndeclaredRow` a odmítnutí celého řádku v `AbstractSqlQueryBuilder.BuildSource`. Orchestrace předá query builderu jednu odpověď builderu entit, jako mu předává mapy; žádný wrapper se nemění (S1). Builder dotazu mimo převod (bez `NotDeclared`) nebrání nic.
- **Změna chování.** Dotaz nad entitou, kterou cíl odmítl, a nad tabulkou bez entity převodu jde v NHibernatu, Hibernatu, EclipseLinku a EF Core nativním SQL, kde vycházel v jazyce cíle nad jménem, které výstup nedeklaruje; celý řádek takové tabulky se odmítá i v Dapperu a MyBatisu, kde vycházel typ odvozený z tabulky. Případové studie a příklady nad výňatky JPetStore a Chinook tím mění počty přeložených a odmítnutých dotazů.
- **Testy.** `Combined/UndeclaredEntityQueryTest`: všech šest cílů bez katalogu (artefakt nejmenuje typ, který výstup nedeklaruje), .NET cíle s katalogem testovací databáze nad tabulkou bez klíče, tabulkou bez entity a sloupcem bez členu, řádky porovnané se zdrojem. Testy, které ze zdroje Dapper či MyBatis měří jazyk NHibernatu, Hibernatu a EclipseLinku (matice kategorií, `QueryShapeInputs.Keys`, a testy JPQL ze SQL), převádějí nad katalogem, který dodá jen klíče tabulek; dosud měřily dotaz nad entitou, kterou výstup nedeklaroval.
- **Dokumentace.** `architecture.md` §5 (oddíl o bránách a o jménech entit v dotazu), `subset.md` 2.11, `open-items.md` (položka o unikátním klíči drží jen jeho volbu za identifikátor).
- **Nerozhodnuto.** Zda katalog dodá jako identifikátor unikátní omezení bez `NULL` tam, kde tabulka primární klíč nemá, zůstává otevřenou položkou; s ním by entita a s ní dotaz v jazyce cíle vyšly.
