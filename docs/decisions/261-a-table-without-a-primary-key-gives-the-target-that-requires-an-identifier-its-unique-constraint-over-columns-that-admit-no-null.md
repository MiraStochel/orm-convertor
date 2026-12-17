# 261 — Tabulka bez primárního klíče dává cíli, který identifikátor vyžaduje, své unikátní omezení nad sloupci bez `NULL`

Datum: 2026-12-17
Stav: platí
Požadavky: F1, F4, F6, F11, S2
Podklad: rozhodnutí [010](010-diagnostics-as-returned-data.md), [015](015-mapping-fact-completion-from-the-catalog.md), [055](055-unique-constraint-as-a-carried-mapping-fact.md), [063](063-stated-keylessness-as-a-carried-fact.md), [064](064-absence-of-generation-as-a-catalog-fact.md), [130](130-a-unique-constraint-over-a-foreign-key-names-the-navigation.md) a [259](259-a-query-names-only-what-the-output-declares-an-undeclared-entity-table-or-member-goes-out-in-native-sql-and-a-whole-row-of-one-is-refused.md); měření 2026-12-17 proti NHibernatu 5.7.0 (`NHibernate/NHibernateUniqueKeyIdentifierProviderTest`), Hibernatu 7.4.5 a EclipseLinku 5.0.0 (javové `hibernate/UniqueKeyIdentifierClaimsTest` a `eclipselink/UniqueKeyIdentifierClaimsTest`) nad SQL Serverem sad

## Kontext

NHibernate, Hibernate a EclipseLink entitu bez identifikátoru nemapují; jejich deskriptor nese primární klíč ve stavu *vyžaduji* a brána úplnosti (rozh. 010) takovou entitu odmítne záznamem `Failure`. Zdroj Dapper klíč nevysloví nikdy a MyBatis jen jako identitu řádku výsledku (`<id>`), takže klíč těchto entit dodává katalog (rozh. 015) — z primárního klíče tabulky. Tabulka, která primární klíč nemá, tak entitu do tří cílů nepustí, i když katalog o ní hlásí unikátní omezení nad sloupci, které `NULL` nepřipouštějí. Od rozhodnutí 259 jde dotaz nad takovou entitou nativním SQL a dotaz, který ji předává celou, se odmítá; vstupy srovnání s jazykovými modely takové tabulky obsahují.

Unikátní omezení nad sloupci bez `NULL` řádky tabulky rozliší stejně jako primární klíč — je to kandidátní klíč relačního modelu a cizí klíč na něj smí odkazovat. Otázka je, co s identifikátorem nad ním udělají tři frameworky, které klíč vyžadují, a co udělají, připouští-li některý jeho sloupec `NULL` (SQL Server v unikátním omezení jeden takový řádek pro každou kombinaci dovolí). Změřili jsme to nad tabulkou bez primárního klíče s omezením nad jedním a nad dvěma sloupci, v tvarech, které buildery píšou (`<id>` s přiřazeným generátorem a `<composite-id>` z `<key-property>` na serializovatelné třídě s `Equals` a `GetHashCode`; `@Id` a `@IdClass` o dvou částech):

| Situace | NHibernate 5.7.0 | Hibernate 7.4.5 | EclipseLink 5.0.0 |
|---|---|---|---|
| sloupce omezení bez `NULL`: dotaz nad entitou, filtr, načtení podle identifikátoru, projekce | každý řádek jako vlastní entita, filtr a projekce jako nad primárním klíčem | totéž | totéž |
| sloupec připouští `NULL`, řádek s `NULL` v jednosloupcovém identifikátoru | dotaz nad entitou vrátí na jeho místě `null` | `null` na jeho místě | celý dotaz selže (EclipseLink-6044, „Primary keys must not contain null") |
| totéž s `NULL` v jedné části složeného identifikátoru | `null` na jeho místě | `null` na jeho místě | celý dotaz selže (EclipseLink-6044) |
| projekce nad týmiž řádky | oba řádky | oba řádky | oba řádky |

Domněnka otevřené položky, že Hibernate vrací za řádek s `NULL` v části složeného identifikátoru prázdný objekt, se nepotvrdila: verze 7.4.5 vrací `null`. Pro rozhodnutí to vyjde nastejno — řádek, který zdroj předá celý, cíl nepředá.

## Zvažované varianty

1. **Ponechat odmítnutí a vyslovit mez.** Entita nad tabulkou bez primárního klíče by do NHibernatu, Hibernatu a EclipseLinku dál nevycházela a její dotazy dál šly nativním SQL nebo se odmítaly. Zamítáme: měření ukazuje, že identifikátor nad unikátním omezením bez `NULL` dává ve všech třech řádky zdroje, takže odmítnutí by vyškrtlo převod, který cíl nese beze ztráty. F6 žádá úplné mapování z neúplného vstupu doplněním z databáze a katalog fakt, který k tomu stačí, drží.
2. **Vzít jakékoli unikátní omezení, i se sloupcem, který `NULL` připouští.** Víc entit by vyšlo. Zamítáme: NHibernate a Hibernate by řádek s `NULL` v identifikátoru předaly jako `null` — dotaz nad entitou vrátí jinou množinu objektů než zdroj, bez slova —, EclipseLink by takovým řádkem shodil celý dotaz. To je přesně tichá změna řádků, kterou rozhodnutí 053 a 070 nedovolují. Výjimka „jen když tabulka žádný takový řádek nemá" by stála na datech, ne na schématu, a převod je nečte.
3. **Dodat identifikátor z omezení každému cíli, který klíč umí vyjádřit** (i EF Core a MyBatis). Zamítáme: EF Core entitu bez klíče vyjádří (`[Keyless]`) a každý řádek tabulky předá i bez identifikátoru, MyBatis řádek mapuje i bez `<id>` a Dapper klíč nezná vůbec. Tam by identifikátor nebyl doplněním chybějícího faktu, ale novým tvrzením — EF Core by entitu začal sledovat podle identity, kterou zdroj neuvádí a schéma neuvádí jako primární klíč. Doplněk je oprávněný jen tam, kde bez něj cíl entitu odmítne.
4. **Dodat jako identifikátor unikátní omezení nad sloupci bez `NULL`, jen cíli, který klíč vyžaduje, a jen tam, kde zdroj klíč nevyslovil ani nepopřel.**

## Rozhodnutí

**Volíme variantu 4.**

- **Kdy.** Fáze katalogu dodá identifikátor z unikátního omezení, když tabulka entity primární klíč nemá, cíl klíč vyžaduje (deskriptor ho má ve stavu *vyžaduji*: NHibernate, Hibernate, EclipseLink), zdroj klíč neuvedl a zdroj ho nepopřel. Tabulka s primárním klíčem dostává klíč jako dosud z něj; zdrojem uvedený klíč nad tabulkou bez primárního klíče zůstává, jak ho zdroj uvedl.
- **Které omezení.** Kandidátem je unikátní omezení tabulky, jehož každý sloupec `NULL` nepřipouští a mapuje ho skalární vlastnost entity; sloupec mapovaný jen navigací kandidáta vylučuje, protože část identifikátoru potřebuje vlastnost (tak jako u primárního klíče z katalogu). Z více kandidátů se bere ten s nejmenším počtem sloupců, pak první podle jména (řadicí porovnání), takže totéž schéma dá vždy týž identifikátor (S2). Strategie částí jde z katalogu jako u primárního klíče (rozh. 064): IDENTITY → `Identity`, bez defaultu `Assigned`, sloupec s defaultem `Incompleteness`.
- **Záznam.** `Supplied` kategorie `PrimaryKey` jmenuje sloupce, omezení a tabulku a říká, že tabulka primární klíč nemá a cíl identifikátor vyžaduje; kvalifikuje-li se víc omezení, vyjmenuje je a řekne, podle čeho se vybíralo (F11). Má-li tabulka unikátní omezení a žádné se nekvalifikuje, vydá fáze `Incompleteness` kategorie `PrimaryKey`, který u každého omezení řekne proč (sloupec připouští `NULL`, sloupec bez skalární vlastnosti); brána pak entitu odmítne jako dosud.
- **Omezení, které se stalo identifikátorem, se nedodává podruhé jako unikátní omezení.** Jeho unikátnost cíl vyjádří identifikátorem samým; ostatní omezení tabulky se dodávají dál podle rozhodnutí 055 a 130.
- **Vyslovená bezklíčovost.** Zdroj, který tvrdí, že entita klíč nemá (`[Keyless]`, `HasNoKey`), identifikátor z omezení nedostane: priorita zdrojů (pravidlo E9, rozh. 015) dává jeho tvrzení přednost před katalogem a rozhodnutí 063 už z téhož důvodu nedodává popřený primární klíč. Konflikt se nevydává — unikátní omezení bezklíčovosti neodporuje, bezklíčová entita nad tabulkou s unikátním omezením je běžné mapování —, takže entita do tří cílů dál vychází jako odmítnutá se záznamem, který jmenuje popření klíče.
- **Fakt zůstává „zdroj klíč neuvedl".** Model nese identifikátor jako každý doplněný primární klíč; že pochází z unikátního omezení, říká záznam, ne nový člen modelu. Cizí klíč jiné tabulky, který na omezení odkazuje, se s identifikátorem páruje jako s primárním klíčem.
- **Jedinečný index bez omezení** katalog nečte (obraz tabulky nese omezení, rozh. 055), takže identifikátorem být nemůže; filtrovaný index by navíc rozlišoval jen část řádků.

## Důsledky

- **Změna chování.** Entita Dapperu či MyBatisu (i jiného zdroje bez klíče) nad tabulkou bez primárního klíče s unikátním omezením nad sloupci bez `NULL` vychází s katalogem do NHibernatu, Hibernatu a EclipseLinku s identifikátorem nad omezením; její dotazy jdou jazykem cíle místo nativního SQL a dotaz, který ji předává celou, se už neodmítá (rozh. 259 se nemění — entita teď ve výstupu je). Do Dapperu, EF Core a MyBatisu se nic nemění.
- **Kód.** `CatalogCompletion.CompleteKeyFromUniqueConstraint` (volba omezení a záznamy), `CompleteEntity` (kdy), `CompleteUniqueConstraints` (omezení identifikátoru se přeskočí). Buildery, mezireprezentace ani orchestrace se nemění (S1).
- **Testy.** Fakty: `NHibernate/NHibernateUniqueKeyIdentifierProviderTest`, javové `hibernate/UniqueKeyIdentifierClaimsTest` a `eclipselink/UniqueKeyIdentifierClaimsTest`. Chování: `Catalog/UniqueKeyIdentifierTest` (všech šest cílů s katalogem z obrazů tabulek: volba, záznam, sloupec s `NULL`, popřený klíč, omezení nedodané podruhé; a 4. stupeň NHibernatu nad tabulkou testovacího schématu s jednosloupcovým i složeným omezením, řádky proti zdroji).
- **Dokumentace.** `architecture.md` §5.2 (*Co katalog dodává*), `subset.md` 2.2 (entita bez primárního klíče), `traceability.md` (F6), `open-items.md` (položka odchází).
