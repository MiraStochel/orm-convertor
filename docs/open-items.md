# Otevřené položky

Seznam položek k vývoji. **Rozhodnutí** končí novým souborem v [`decisions/`](./decisions/README.md) a řádkem v jeho rejstříku, **práce** kódem a aktualizací [`architecture.md`](./architecture.md), případně [`subset.md`](./subset.md) a [`traceability.md`](./traceability.md). Hotová položka odsud mizí. Pořadí v seznamu neurčuje prioritu.

## Přehled

| Položka | Oblast | Druh | Pož. |
|---|---|---|---|
| [Trvalý filtr entity a kolekce](#trvalý-filtr-entity-a-kolekce-dotaz-se-vydá-bez-filtru) | Nalezené problémy | rozhodnutí | F11, F13 |
| [Odkaz na alternativní klíč](#odkaz-na-alternativní-klíč-se-přeloží-jako-odkaz-na-primární-klíč) | Nalezené problémy | rozhodnutí | F3, F11, F13 |
| [`fetch` u joinu kolekce](#fetch-u-joinu-kolekce-může-měnit-řádky) | Nalezené problémy | práce | F7, F13 |
| [Zřetězení a `string.Join` nad NULL](#zřetězení-a-stringjoin-nad-null-ze-zdroje-linq-vyjdou-s-jinou-hodnotou) | Nalezené problémy | rozhodnutí | F13 |
| [Dotaz nad vypuštěnou částí modelu](#dotaz-nad-vlastností-nebo-entitou-kterou-nástroj-z-modelu-vypustil) | Nalezené problémy | práce | F11 |
| [První řádek skupiny v LINQ](#první-řádek-skupiny-v-linq-vyjde-jako-sql-které-server-odmítne) | Nalezené problémy | práce | F11 |
| [Nedeklarovaný výčet v entitě](#entita-si-nechá-typ-výčtu-který-výstup-nedeklaruje) | Nalezené problémy | rozhodnutí | F11, F10 |
| [Sloupec pojmenovaný jako navigace](#sloupec-pojmenovaný-jako-navigace-rozbije-artefakt-ef-core) | Nalezené problémy | práce | F11 |
| [`nameof` a dva cizí klíče](#nameof-v-anotaci-ef-core-se-nečte-a-dva-cizí-klíče-mezi-týmiž-tabulkami-se-překříží) | Nalezené problémy | práce | F3, F4, F5 |
| [Bitový sloupec proti číslu v HQL](#bitový-sloupec-porovnaný-s-číslem-odmítne-hibernate) | Nalezené problémy | práce | F7, F11 |
| [`COALESCE` okamžiku s textem](#coalesce-okamžiku-s-textovým-literálem-se-odmítá) | Nalezené problémy | práce | F11 |
| [Uzávorkovaný operand množinové operace](#uzávorkovaný-pravý-operand-množinové-operace-ve-zdroji-hql-se-nepřečte) | Nalezené problémy | práce | F7 |
| [Záznam jmenuje jiný důvod](#záznam-odmítnutí-jmenuje-jiný-důvod-než-konstrukci) | Nalezené problémy | práce | S6, F11 |
| [Meze, které katalog podmnožiny neuvádí](#meze-které-katalog-podmnožiny-neuvádí) | Nalezené problémy | práce | F11 |
| [Důvody katalogu, které neobstály](#důvody-katalogu-podmnožiny-které-měření-vyvrátilo) | Nalezené problémy | práce, rozhodnutí | F11 |
| [Odmítané konstrukce s existujícím překladem](#odmítané-konstrukce-jejichž-překlad-existuje) | Nalezené problémy | rozhodnutí | F7, F8, F10 |
| [Schéma výpisu bez cizích klíčů](#schéma-výpisu-vstupů-nenese-cizí-klíče-katalogů-fiben-a-ldbc) | Nalezené problémy | práce | T4, T6 |
| [Srovnání s jazykovým modelem](#srovnání-s-jazykovým-modelem-nemá-varianty-s-nástroji) | Experimenty | práce, rozhodnutí | T4, T5, T6 |
| [SEDE jako čtvrtá doména](#sede-jako-čtvrtá-referenční-doména) | Experimenty | práce | T1, T2, T3, T4, T5, F4, F6 |
| [Advisor nad všemi frameworky](#advisor-měří-jen-dapper-a-ef-core) | Advisor | práce | F15, T7 |
| [Srovnání s variantami a heuristikou](#srovnání-advisoru-s-jednotlivými-frameworky-a-heuristikou-chybí) | Advisor | práce | T7, F15 |
| [Izolace spouštění cizího kódu](#izolace-spouštění-cizího-kódu-advisorem) | Advisor | rozhodnutí | S4, F15, T7 |
| [Javová větev Advisoru](#javová-větev-advisoru-podle-rozh-146-nestojí) | Advisor | práce | F15, T7, S4 |
| [Buňka jako proces a cena prvního výsledku](#buňka-měření-jako-proces-a-cena-prvního-výsledku-podle-rozh-147-nestojí) | Advisor | práce | F15, T7, S4, S6 |
| [Parametrizovaný dotaz](#parametrizovaný-dotaz-advisor-nezměří) | Advisor | rozhodnutí | F15, T4, T7 |
| [Nedoplněný překlad](#advisor-měří-nedoplněný-překlad) | Advisor | rozhodnutí | F15, T7 |
| [Jednotka s víc dotazy](#jednotka-s-víc-dotazy-vstupuje-do-advisoru-jako-jeden-dotaz) | Advisor | rozhodnutí | F15, T7 |
| [ADO.NET provider v benchmarcích](#sjednocení-adonet-provideru-v-benchmarcích) | Advisor | rozhodnutí | T7 |
| [Testy Advisoru a benchmarkingu](#advisor-a-benchmarking-nemají-testy-chování) | Advisor | práce | T7, S6 |
| [Nedostupnost nativní knihovny](#advisor-hlásí-nedostupnost-nativní-knihovny-až-po-odeslání-běhu) | Advisor | práce | F15, S7 |
| [Průběžný stav běhu Advisoru](#průběžný-stav-běhu-advisoru-po-buňkách) | Advisor | rozhodnutí | S7, F15 |
| [Trvalý identifikátor vydání](#trvalý-identifikátor-vydání) | Užitečné | rozhodnutí | — |
| [Úplnost mapování po kategoriích faktů](#úplnost-mapování-po-kategoriích-faktů) | Užitečné | práce | T2, T3 |
| [Počet jednotek bez limitu a nadlineární čas](#počet-jednotek-nemá-limit-a-čas-s-ním-roste-nadlineárně) | Užitečné | rozhodnutí | S3, S4 |
| [Velký archiv a vykreslení jednotek](#velký-archiv-zablokuje-překladovou-obrazovku-při-vykreslení-jednotek) | Užitečné | rozhodnutí | S7 |
| [Vazba výkladové stránky na katalog](#výkladová-stránka-není-vázaná-na-katalog-příkladů) | Užitečné | práce | S7 |
| [Citace nahrazených rozhodnutí](#citace-nahrazených-rozhodnutí-nemá-pravidlo) | Užitečné | rozhodnutí | — |
| [Schéma a generátor klíče neoddělené](#jméno-schématu-a-jména-generátoru-klíče-jdou-do-mapování-neoddělená) | Užitečné | práce, rozhodnutí | F7, F9, F11 |

---

## Nalezené problémy

Vady nástroje 2.4.2 a rozpory dokumentace, které ukázalo spuštění překladů nástroje vedle pokusů jazykového modelu nad malými vstupy s daty (2026-12-07 a 2026-12-08, strom `a2d23c0`). Podklad není v gitu: leží ve složce `.claude-work/llm-traps` pracovní kopie měřicího stroje a odkazy `../.claude-work/llm-traps/…` vedou tam. Souhrn je [`RESULTS.md`](../.claude-work/llm-traps/RESULTS.md), část 5, průběh [`LOG.md`](../.claude-work/llm-traps/LOG.md). U každé položky stojí, zda je změřená během, nebo jen přečtená z artefaktu; „buňka“ je složka vstupu se zdrojem, schématem, překladem nástroje (`tool/`) a verdiktem běhu. Pravidlo, o které se položky opírají: `Loss` znamená tytéž řádky a konstrukce, bez níž by dotaz vrátil jiné řádky, artefakt odmítne ([`subset.md`](./subset.md#212-obecné-pravidlo-dotaz-který-by-vrátil-jiné-řádky-se-nevydá) 2.12, rozh. [070](./decisions/070-a-parser-refuses-what-would-change-the-row-set.md)).

### Záznam `Loss` u mapování, dotaz s jinými řádky

#### Trvalý filtr entity a kolekce: dotaz se vydá bez filtru
*Rozhodnutí. Podklad: [`COMPARISON-mapping-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2A.md), rozpory 6 a 7; [`COMPARISON-queries-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-queries-T2A.md), řádek qa4 `FindProductsAbovePrice`; [`TOOL-DEFECTS-f3.md`](../.claude-work/llm-traps/final/TOOL-DEFECTS-f3.md), řádek 2; vstupy [`F2c-hibernate-nhibernate`](../.claude-work/llm-traps/final/F2c-hibernate-nhibernate/README.md) a [`F3b-nhibernate-dapper`](../.claude-work/llm-traps/final/F3b-nhibernate-dapper/README.md). Plochá třída rozh. [030](./decisions/030-scope-of-version-1-0.md). Požadavky F11, F13.*

Filtr, který zdroj přikládá ke každému čtení entity či kolekce — NHibernate `<class where>` a `<bag where>`, Hibernate `@SQLRestriction`, NHibernate `<filter>` zapínaný v kódu —, dostane `Loss` u mapování a každý dotaz nad entitou vyjde bez filtru a bez vlastního záznamu, takže vrací řádky navíc (změřeno u `@SQLRestriction` a `<filter>`; `<class where>` a `<bag where>` čtením artefaktu, protože se odpověď nástroje v těch buňkách nezkompilovala kvůli výčtu). `subset.md` 2.2 u těchto atributů sama říká, že mění, co entita čte, a přesto je vede jako `Loss`. Je třeba rozhodnout mezi dvěma cestami: dotaz nad entitou s trvalým filtrem odmítat (`Failure`), nebo filtr nést — protějšek je mezi NHibernatem a Hibernatem jedna ku jedné a pro cíle se SQL a LINQ je to podmínka přidaná do dotazu. U `<filter>`, jehož zapnutí vstup nenese, zbývá jen odmítnutí nebo záznam u dotazu. Globální filtr EF Core už je faktem mapy entity (`EntityMap.RowFilter`), nad nímž šablona dotaz odmítá (rozh. [222](./decisions/222-a-global-query-filter-of-ef-core-is-a-fact-of-the-entity-and-a-query-over-the-entity-that-does-not-ignore-it-is-refused.md)); odmítnutí ostatních trvalých filtrů by stálo na témž faktu.

#### Odkaz na alternativní klíč se přeloží jako odkaz na primární klíč
*Rozhodnutí. Podklad: [`COMPARISON-mapping-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2A.md), rozpor 9; [`COMPARISON-mapping-T2B.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2B.md), řádek mb1 `FindOrdersWithCustomer`; buňky [`ma2-hibernate-nhibernate`](../.claude-work/llm-traps/task2/ma2-hibernate-nhibernate/) a [`ma4-nhibernate-dapper`](../.claude-work/llm-traps/task2/ma4-nhibernate-dapper/). Párování cizího klíče rozh. [012](./decisions/012-foreign-key-rendering.md). Požadavky F3, F11, F13.*

NHibernate `property-ref` a JPA `referencedColumnName`, které jmenují jiný unikátní sloupec než klíč odkazované entity, dostanou `Loss` „translated as one onto the key“ a join dotazu jde na primární klíč: dotaz vrací jiné protějšky (změřeno do NHibernatu, pět řádků místo čtyř; do Dapperu a EF Core čtením). Je třeba rozhodnout, zda se dotaz přes takový vztah odmítá, nebo zda model odkazovaný sloupec nese — cíle se SQL ho vysloví v `ON`, NHibernate `property-ref`, JPA `referencedColumnName`.

#### `fetch` u joinu kolekce může měnit řádky
*Práce. Podklad: [`COMPARISON-queries-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-queries-T2A.md), řádek qa4 `FindCustomersWithOrders`; buňka [`qa4-hibernate-nhibernate`](../.claude-work/llm-traps/task2/qa4-hibernate-nhibernate/). Požadavky F7, F13.*

`join fetch c.Orders` se čte jako join bez `fetch` se záznamem `Loss` a `subset.md` 2.6 uvádí, že `fetch` mění načítání, ne řádky. Hibernate od verze 6 vrací u `join fetch` kolekce kořen jednou, kdežto join bez `fetch` násobně; běh buňky dal sedm řádků místo čtyř proti referenci psané podle průvodce migrací, zdroj sám v Hibernatu spuštěn nebyl. Práce začíná javovým testem tvrzení nad Hibernatem 7.4.5 a EclipseLinkem 5.0.0; potvrdí-li rozdíl, `fetch` kolekce patří pod pravidlo 2.12 a řádek 2.6 se mění.

#### Zřetězení a `string.Join` nad NULL ze zdroje LINQ vyjdou s jinou hodnotou
*Rozhodnutí. Podklad: [`COMPARISON-queries-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-queries-T2A.md), rozpory 5 a 6; buňka [`qa2-efcore-dapper`](../.claude-work/llm-traps/task2/qa2-efcore-dapper/). Výraz jako operand rozh. [107](./decisions/107-an-expression-is-the-sixth-operand-shape-and-stands-wherever-an-operand-stands.md). Požadavek F13.*

Zřetězení nad nulovatelným sloupcem mimo stráž a `string.Join` nad ním vycházejí ze zdroje LINQ se záznamem `Loss` jako holé `+` a holé `STRING_AGG`, a hodnota je jiná než u zdroje (NULL místo textu, vynechaný prvek; změřeno). Je to vyslovená mez (`subset.md` 2.8 a 2.9), jenže `Loss` podle legendy slibuje tytéž řádky a kompenzace je mechanická: `COALESCE(sloupec, N'')` píše sám EF Core. Je třeba rozhodnout, zda parser LINQ kompenzaci do modelu vkládá, jak to rozh. [156](./decisions/156-a-linq-predicate-carries-sql-three-valued-logic-in-both-directions.md) dělá u predikátů.

### Artefakt, který cíl odmítne

#### Dotaz nad vlastností nebo entitou, kterou nástroj z modelu vypustil
*Práce. Podklad: [`COMPARISON-mapping-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2A.md), rozpory 2, 3, 5 a 8; [`COMPARISON-mapping-T2B.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2B.md), řádky mb1 `FindBuyers`, `FindProductDescriptions` a mb2 `FindLargeOrders`, `FindBusyCustomers`. Vypuštění vlastnosti rozh. [177](./decisions/177-a-property-of-an-excluded-construct-leaves-the-model-and-ef-core-does-not-map-a-navigation-without-a-principal-key.md). Požadavek F11.*

Konstrukce vyňaté oblasti mapování dostane `Loss`, vlastnost či entita z modelu vypadne nebo zůstane nad sloupcem, který neexistuje, a dotaz, který ji jmenuje, se přesto vydá bez záznamu; odmítne ho až kompilátor, framework nebo server.

| Konstrukce zdroje | Co vyjde | Kdo odmítne (změřeno, není-li řečeno jinak) |
|---|---|---|
| `formula`, `@Formula` | vlastnost nad sloupcem jména vlastnosti | server: *Invalid column name* |
| dědičnost (`<subclass>`, `@Inheritance(SINGLE_TABLE)`, TPH) | podtřídy bez klíče nevzniknou (`Failure PrimaryKey`) nebo vzniknou nad tabulkou jména třídy; dotaz nad podtřídou vydán | NHibernate „is not mapped“; Dapper neexistující tabulka; EF Core kompilátor |
| `@SecondaryTable` s `@Column(table)` | vlastnost vypuštěna, dotaz ji projektuje | NHibernate „could not resolve property“; EF Core kompilátor |
| `<natural-id>` se sloupcem jiného jména | vlastnost bez `[Column]` | server (čtením) |
| `<subselect>` třídy | `@Table` se jménem třídy | server: *Invalid object name* (čtením) |

Dotaz nad vypuštěnou vlastností nástroj jinde odmítá (cesta přes komponentu, `Failure`); tady chybí táž kontrola. U `<natural-id>` jde o mezeru parseru: rozh. 177 říká, že vlastnost pod ním je sloupcem ploché třídy, sloupcová fakta se ale nečtou. Popis dědičnosti v `subset.md` 2.1 („nesouvisející entity“) chování neodpovídá.

#### První řádek skupiny v LINQ vyjde jako SQL, které server odmítne
*Práce. Podklad: [`COMPARISON-queries-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-queries-T2A.md), rozpor 7; buňka [`qa2-efcore-dapper`](../.claude-work/llm-traps/task2/qa2-efcore-dapper/). Požadavek F11.*

`GroupBy(…).Select(g => g.OrderBy(…).First())` vyjde do Dapperu se záznamem `Loss` „the whole entity is materialized instead“ jako `SELECT * … GROUP BY`, které SQL Server odmítne (změřeno). `subset.md` 2.9 říká jen, že se tvar jako okenní funkce nečte. Dotaz má být odmítnut záznamem `Failure`; pořadovou funkci a mezivýsledek, kterými by se dal vyslovit, model nese.

#### Entita si nechá typ výčtu, který výstup nedeklaruje
*Rozhodnutí. Podklad: [`TOOL-DEFECTS-f3.md`](../.claude-work/llm-traps/final/TOOL-DEFECTS-f3.md), řádek 4; [`COMPARISON-mapping-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2A.md), rozpory 11 a 12; buňky [`m5-hibernate-efcore`](../.claude-work/llm-traps/task1/m5-hibernate-efcore/), [`ma1-nhibernate-efcore`](../.claude-work/llm-traps/task2/ma1-nhibernate-efcore/), [`ma4-nhibernate-dapper`](../.claude-work/llm-traps/task2/ma4-nhibernate-dapper/), [`ma3-efcore-hibernate`](../.claude-work/llm-traps/task2/ma3-efcore-hibernate/), [`qb1-efcore-dapper`](../.claude-work/llm-traps/task2/qb1-efcore-dapper/). Požadavky F11, F10.*

Vlastnost typu výčet dostane `Incompleteness` a entita si typ ponechá, deklarace výčtu se ale do výstupu nepřenese, ani když ji zdrojová jednotka obsahuje. Výstup se pak nezkompiluje celý, i s dotazy, které výčet nečtou, a i v témže ekosystému (NHibernate → EF Core a Dapper; změřeno). `subset.md` 2.2 uvádí jen cíl v druhém ekosystému a text záznamu říká totéž. V jedné buňce nesl `TypeName` navíc jméno typu NHibernatu, ačkoli katalog dodal `VarChar`. Je třeba rozhodnout: přenést deklaraci výčtu v témže jazyce, nebo vydat skalár podle sloupce se záznamem; pro druhý ekosystém je protějškem konvertor (`AttributeConverter`), který by rozšířil podmnožinu.

#### Sloupec pojmenovaný jako navigace rozbije artefakt EF Core
*Práce. Podklad: [`FINDINGS-n4-n5-m1-m4-m5.md`](../.claude-work/llm-traps/task1/FINDINGS-n4-n5-m1-m4-m5.md), (b) 4; buňka [`m4-nhibernate-efcore`](../.claude-work/llm-traps/task1/m4-nhibernate-efcore/). Požadavek F11.*

Má-li cizí klíč sloupec téhož jména jako navigace (`Parent`), vezme `EFCoreEntityBuilder.AppendForeignKeyProperties` navigaci za existující vlastnost cizího klíče a napíše `[ForeignKey("Parent")]` na navigaci `Parent` samotnou. EF Core model odmítne a dotaz s `LeftJoin` se nezkompiluje (CS0411); záznam nevznikne (změřeno; s ručně opravenou vlastností má odpověď nástroje všechny dotazy ve shodě). Hledání existující vlastnosti má rozlišit navigaci od skalární vlastnosti, ne jít jen po jménu.

#### `nameof` v anotaci EF Core se nečte a dva cizí klíče mezi týmiž tabulkami se překříží
*Práce. Podklad: [`FINDINGS-n4-n5-m1-m4-m5.md`](../.claude-work/llm-traps/task1/FINDINGS-n4-n5-m1-m4-m5.md), (b) 2 a 3; buňka [`m1-efcore-nhibernate`](../.claude-work/llm-traps/task1/m1-efcore-nhibernate/). Požadavky F3, F4, F5.*

Dvě vady, které se v jedné buňce sešly. (1) `[InverseProperty(nameof(Typ.Člen))]` — a podle čtení i `[Index]` a `[PrimaryKey]` s `nameof` kvalifikovaným typem — `EFCoreEntityParser.ReadPropertyName` nepřečte a vydá chybný záznam `Incompleteness`, že `[InverseProperty]` chybí (změřeno). (2) Vedou-li mezi dvěma tabulkami dva cizí klíče, dá doplnění z katalogu (`CatalogCompletion.CompleteInverseCollections`) první klíč první volné kolekci; kolekce vyjdou překřížené se záznamem `Supplied` a matoucím `Conflict` (čtením). Druhá vada potřebuje test, který ji změří samostatně, a pravidlo párování: bez jednoznačné stopy ve zdroji kolekci nepřiřazovat a ohlásit.

#### Bitový sloupec porovnaný s číslem odmítne Hibernate
*Práce. Podklad: [`TOOL-DEFECTS-java.md`](../.claude-work/llm-traps/final/TOOL-DEFECTS-java.md), část 1, se sondou [`tool-defects-probe`](../.claude-work/llm-traps/final/tool-defects-probe/); buňka [`j4-dapper-hibernate`](../.claude-work/llm-traps/task1/j4-dapper-hibernate/). Požadavky F7, F11.*

T-SQL `WHERE u.IsActive = 1` nad sloupcem `BIT`, který entita nese jako `Boolean`, vyjde do HQL Hibernatu jako `u.IsActive = 1`; Hibernate 7.4.5 dotaz odmítne (`SemanticException`, uvnitř člena množinové operace `InterpretationException`), záznam nevznikne (změřeno; s `= true` a `= false` je týž výstup ve shodě). Literál porovnaný s logickou vlastností má builder HQL Hibernatu psát jako `true`/`false`. Co s týmž tvarem udělá EclipseLink a NHibernate, změřeno není a patří k práci.

### Odmítnutí platného zdroje a záznamy

#### `COALESCE` okamžiku s textovým literálem se odmítá
*Práce. Podklad: [`TOOL-DEFECTS-java.md`](../.claude-work/llm-traps/final/TOOL-DEFECTS-java.md), část 2. Požadavek F11.*

`COALESCE(i.PaidAt, '2025-03-31')` nad `DATETIME2` SQL Server přijme a literál převede; nástroj dotaz odmítne záznamem `Failure Expression` „scalars that do not unify into one“. Odmítnutí je hlasité a řádky nemění; je třeba rozhodnout v rámci práce, zda textový literál vedle okamžiku dostane skalár druhého argumentu, jak ho typuje server, a `subset.md` 2.8 tvar jmenovitě neuvádí.

#### Uzávorkovaný pravý operand množinové operace ve zdroji HQL se nepřečte
*Práce. Podklad: [`TOOL-DEFECTS-java.md`](../.claude-work/llm-traps/final/TOOL-DEFECTS-java.md), část 3; buňka [`j2-hibernate-eclipselink`](../.claude-work/llm-traps/task1/j2-hibernate-eclipselink/). Požadavek F7.*

Zdroj HQL `A union (B intersect C)` Hibernate čte (`hibernate/SetOperationChainClaimsTest.aParenthesizedRightOperandGroupsTheRightSide`) a nástroj stejné seskupení do HQL sám píše, parser JPQL ho ale ve zdroji odmítne: „expected 'from', found '('“ (změřeno). Parser má číst tvar, který builder vydává.

#### Záznam odmítnutí jmenuje jiný důvod než konstrukci
*Práce. Podklad: [`COMPARISON-mapping-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2A.md), řádek ma3 `FindProductsOfSupplier`; [`COMPARISON-queries-T2B.md`](../.claude-work/llm-traps/task2/COMPARISON-queries-T2B.md), řádek qb2 `FindSampleLines`. Požadavky S6, F11.*

Dotaz s `Any` nad kolekcí odmítne nástroj záznamem `QueryParameter` o parametru `supplierName`, ačkoli `subset.md` 2.12 vede `Any` jako odmítané jmenovitě; nativní dotaz s `TABLESAMPLE` a zástupným symbolem `{l.*}` jmenuje jen zástupný symbol. Odmítnutí je správné, uživatel se ale nedozví, která konstrukce za ním stojí. Parser čte dál, aby jmenoval všechny důvody (2.12); tady první důvod ostatní zakryl.

### Dokumentace a vstupy

#### Meze, které katalog podmnožiny neuvádí
*Práce v [`subset.md`](./subset.md). Podklad: [`COMPARISON-queries-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-queries-T2A.md), [`COMPARISON-queries-T2B.md`](../.claude-work/llm-traps/task2/COMPARISON-queries-T2B.md), [`COMPARISON-mapping-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2A.md), [`COMPARISON-mapping-T2B.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2B.md). Požadavek F11.*

Chování nástroje je u těchto konstrukcí v pořádku nebo ho vede jiná položka; v záporné půlce `subset.md` chybí řádek:

| Konstrukce | Co nástroj dělá | Kam patří |
|---|---|---|
| T-SQL `PIVOT` | `Failure` | 2.3 |
| HQL a JPQL `size()` | `Failure` (funkce mimo slovník), jmenovitě neuvedeno | 2.8 |
| výřez bez řazení | `Convention`, doplní `ORDER BY (SELECT NULL)` | 2.7 |
| NHibernate `<subselect>` třídy (uvedena jen kolekce) | `Loss` | 2.2 |

#### Důvody katalogu podmnožiny, které měření vyvrátilo
*Práce a rozhodnutí. Podklad: [`COMPARISON-queries-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-queries-T2A.md), *Rozpory s dokumentací*; [`COMPARISON-mapping-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2A.md), *Rozpory s dokumentací*; [`COMPARISON-mapping-T2B.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2B.md). Požadavek F11.*

Řádky `subset.md`, jejichž sloupec *proč* neobstál proti překladu, který běh potvrdil ve shodě se zdrojem. Oprava věty je práce; kde věta nesla odmítnutí, rozhoduje se s položkou [Odmítané konstrukce](#odmítané-konstrukce-jejichž-překlad-existuje).

| Řádek | Tvrzení | Co ukázal běh |
|---|---|---|
| 2.5, agregát nad různými celými řádky (`count(distinct c)`, `Distinct().Count()`) | „SQL ten tvar nemá“ | `COUNT(DISTINCT klíč)`, `COUNT(*)` nad `DISTINCT` mezivýsledkem |
| 2.9, cíl EF Core: agregát přes celý výsledek | LINQ ho vysloví jen vykonávacím voláním | `GroupBy(o => 1)…DefaultIfEmpty()` jako `IQueryable` s jedním řádkem i bez shody |
| 2.8, `DATEDIFF` s týdnem | „mohly by změnit hodnotu“ | pro cíle s T-SQL (EF Core `DateDiffWeek`, Dapper, MyBatis) se hodnota nemění; platí pro NHibernate a EclipseLink |
| 2.3, dynamický příkaz MyBatisu | `<bind>` jako rodina příkazů | `<bind>` nevětví, příkaz je jeden |
| 2.1, dědičnost | hierarchie vyjde jako nesouvisející entity | podtřídy nevzniknou nebo vzniknou nad neexistující tabulkou |
| 2.1, `<natural-id>` | model nese jen plochou třídu | vlastnost je sloupcem ploché třídy (rozh. 177), sloupcová fakta nečte parser |
| 2.2, typ mimo slovník: výčet | cíl v druhém ekosystému ho nezkompiluje | nezkompiluje ho ani cíl v témže ekosystému |
| 2.2, sloupec pevné šířky, o kterém nástroj neví | chybí katalog a zdroj typ nevysloví | katalog i `sql-type` typ uvádějí a hodnota se přesto ořeže |
| 2.2 a legenda `Loss` | řádky dotazu tytéž | filtry, alternativní klíč, převod hodnoty, formule: jiné řádky nebo odmítnutý artefakt |
| 2.6, `fetch` u joinu | mění načítání, ne řádky | u kolekce v Hibernatu 6+ sporné, viz [položku](#fetch-u-joinu-kolekce-může-měnit-řádky) |

#### Odmítané konstrukce, jejichž překlad existuje
*Rozhodnutí. Podklad: [`COMPARISON-queries-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-queries-T2A.md), *Mez IR*; [`COMPARISON-mapping-T2A.md`](../.claude-work/llm-traps/task2/COMPARISON-mapping-T2A.md), rozpory 1–4; vstupy [`F2a-mybatis-efcore`](../.claude-work/llm-traps/final/F2a-mybatis-efcore/README.md), [`F2b-efcore-dapper`](../.claude-work/llm-traps/final/F2b-efcore-dapper/README.md), [`F2c-hibernate-nhibernate`](../.claude-work/llm-traps/final/F2c-hibernate-nhibernate/README.md) s ručně psaným překladem ve shodě. Dynamický příkaz rozh. [084](./decisions/084-mybatis-wrapper-over-the-shared-sql-reading.md), proměnná dotazu rozh. [109](./decisions/109-a-code-unit-carries-every-query-it-hands-over.md), vyňatá oblast mapování rozh. [030](./decisions/030-scope-of-version-1-0.md) a [177](./decisions/177-a-property-of-an-excluded-construct-leaves-the-model-and-ef-core-does-not-map-a-navigation-without-a-principal-key.md). Požadavky F7, F8, F10.*

Konstrukce, které nástroj odmítá poctivě záznamem `Failure`, ale u nichž běh doložil překlad do toho, co model už nese, nebo protějšek jedna ku jedné v cíli. Nejsou vadou; je třeba rozhodnout, které z nich podmnožina přijme, a u ostatních změnit v `subset.md` „nelze“ na mez reprezentace.

| Skupina | Konstrukce | Doložený překlad |
|---|---|---|
| dynamické SQL MyBatisu | `<if>`, `<where>`, `<choose>` s testy jen nad parametry; `<bind>`; `<if>` nad `<foreach>` | jeden statický text `(@p IS NULL OR …)`, výpočet parametru v metodě |
| skládání dotazu v LINQ | proměnná dotazu přiřazená podmíněně jen podle parametrů | týž jeden text |
| výřezy | `Take().Skip()`, `Take().Sum()` | složení konstantních výřezů, agregát nad mezivýsledkem |
| kvantifikátory a počty | `All` nad hodnotou, která smí být NULL; `Distinct().Count()`; `count(distinct c)`; `size()` | `NOT EXISTS` s `IS NULL`; počet nad `DISTINCT` mezivýsledkem; počet různých klíčů; korelovaný počet přes vztah |
| T-SQL | `OUTER APPLY (SELECT TOP (1) … ORDER BY …)`; `TOP WITH TIES` nad jedním klíčem bez NULL; `GROUP BY ROLLUP` | pořadová funkce, mezivýsledek a levý join; korelovaný počet; sjednocení seskupení (nad prázdnou tabulkou neověřeno) |
| mapování | komponenta (`<component>`, `@Embedded`, `[Owned]`); dědičnost v jedné tabulce; `@ElementCollection`; `@SecondaryTable` | rozpuštění do sloupců vlastníka nebo protějšek cíle; diskriminátor; kolekce hodnot; `<join optional>` (reference neměřená) |

#### Schéma výpisu vstupů nenese cizí klíče katalogů FIBEN a LDBC
*Práce. Šablona `schema` a `schema.sql` výpisu rozh. [207](./decisions/207-the-prompt-states-the-schema-the-schema-variant-carries-the-ddl-the-judge-compiles-with-the-promised-project-and-sets-the-assembly-name.md). Požadavky T4, T6.*

Výpis vstupů klade vedle jednotek `schema.sql` jako DDL katalogu, který nástroj pro klíč čte, s klíči a cizími klíči (`Tests/Foreign/ForeignInputs.cs`). Pro klíče `fiben:` a `ldbc:` ho skládá jen ze `schema.sql` katalogu (`database/fiben`, `database/ldbc`), které nese tabulky bez cizích klíčů; ty jsou v `constraints.sql` vedle něj a výpis je nepřikládá. Model s variantou `schema` tak dostane méně, než nástroj přečte z katalogu. Výpis má `constraints.sql` obou katalogů přiložit.

## Experimenty

T1, T2 a T3 jsou nárokované v užším rozsahu — vstup případové studie, matice kategorií a měřidlo experimentálního běhu, ne jeho čísla (rozh. [183](./decisions/183-t2-and-t3-leave-the-exempt-area-in-a-narrower-sense-the-build-holds-the-category-matrix-and-the-run-measures-the-metrics-without-promising-numbers.md), [184](./decisions/184-t1-leaves-the-exempt-area-in-a-narrower-sense-the-case-study-meets-the-criteria-counted-from-the-excerpt-and-cofoundry-becomes-its-second-application.md)); T4–T6 zůstávají vyňaté (§9, oblast 6). Experimentální běh, referenční databáze s případovou studií, její schémata v databázi případových studií a protokol srovnání s LLM jsou rozhodnuté a stojí (rozh. [173](./decisions/173-the-experiment-run-judges-the-tools-artifact-through-the-foreign-path-and-measures-mapping-completeness-by-reading-the-artifact-back.md), [174](./decisions/174-the-reference-databases-of-the-experiments-are-three-by-role-and-the-case-study-of-t1-is-the-keycloak-excerpt-judged-to-the-third-level.md), [175](./decisions/175-the-comparison-with-a-language-model-is-a-protocol-over-the-foreign-path.md), [176](./decisions/176-the-schema-of-an-excerpted-project-is-an-excerpt-created-empty-in-the-case-study-database-and-the-case-study-runs-over-it-at-the-fourth-level.md); [`architecture.md`](./architecture.md) §6.2, *Experimentální běh*); první záznam běhu v zafixovaném prostředí stojí ([2026-10-24](./runs/2026-10-24-experiment.md)).

#### Srovnání s jazykovým modelem nemá varianty s nástroji
*Práce a rozhodnutí. Protokol rozh. [175](./decisions/175-the-comparison-with-a-language-model-is-a-protocol-over-the-foreign-path.md) nad cestou cizího artefaktu rozh. [172](./decisions/172-a-foreign-artifact-enters-the-verification-levels-as-a-directory-with-a-manifest-beside-the-client.md) a výpisem vstupů a souhrnem rozh. [173](./decisions/173-the-experiment-run-judges-the-tools-artifact-through-the-foreign-path-and-measures-mapping-completeness-by-reading-the-artifact-back.md); kanál webového rozhraní rozh. [189](./decisions/189-a-web-frontend-attempt-is-a-new-conversation-with-one-self-contained-prompt-answered-in-text-without-the-web-and-paired-with-the-tool.md), kanál `api` a pilotní model rozh. [202](./decisions/202-the-driver-over-an-api-is-an-on-demand-run-over-an-openai-compatible-endpoint-and-the-pilot-model-is-qwen35-9b.md), silný model a jeho nastavení rozh. [203](./decisions/203-the-strong-model-is-claude-fable-5-1-over-the-vendors-openai-compatible-endpoint-and-the-temperature-of-the-driver-is-optional.md), tvar odpovědi a oprava obálky rozh. [204](./decisions/204-the-reply-is-a-whole-file-judged-as-one-zero-shot-as-written-and-the-import-repairs-the-envelope-of-every-other-variant.md), kanál `code` a pořadí kanálů rozh. [205](./decisions/205-the-strong-model-runs-first-through-claude-code-without-tools-on-the-subscription-with-every-request-captured-and-the-api-run-waits.md), prostředí v promptu, varianta `schema`, reference a dosazení soudce rozh. [207](./decisions/207-the-prompt-states-the-schema-the-schema-variant-carries-the-ddl-the-judge-compiles-with-the-promised-project-and-sets-the-assembly-name.md); záznamy [2026-11-01](./runs/2026-11-01-llm.md), [2026-11-03](./runs/2026-11-03-llm.md), [2026-11-05](./runs/2026-11-05-llm.md) a [2026-11-06](./runs/2026-11-06-llm.md) v [`runs/`](./runs/README.md). Požadavky T4, T5, T6.*

**Co stojí.** Protokol rozh. 175: model dostává tutéž složku výpisu vstupů jako nástroj, buňka je (klíč, cíl, varianta) se třemi pokusy, podíly T3 se počítají po pokusech i jako best-of-n, varianty a ablace jsou hodnoty pole `variant` manifestu s povinnými metadaty; sada artefakt modelu soudí během cizích artefaktů a souhrn experimentálního běhu ho staví vedle řádků nástroje po modelu, kanálu a variantě. Tři kanály — webové rozhraní (rozh. 189), `api` nad koncovým bodem kompatibilním s OpenAI (rozh. 202, 203) a `code` přes Claude Code na předplatném výrobce (rozh. 205) — a tři varianty: `zero-shot` a `few-shot` (šablony rozh. 204), které nesly všechny běhy, a `schema` (rozh. 207), kterou žádný běh nenesl; příkazy a soubory nastavení nese [`ORMConvertor/README.md`](../ORMConvertor/README.md#a-language-model-in-a-web-frontend). Pilotní model Qwen3.5-9B i silný model Claude Fable 5.1 prošly kanály nad jediným vzorkem buněk, převážně z matice, a druhý model výrobce Claude Opus 5.5 kanálem `code` nad třemi sadami — kategorie matice, které vzorek neměl, případové studie, katalogy a dlouhý dotaz, záludné vstupy —, vše se soudem a souhrnem v zafixovaném prostředí (záznamy výše).

**Co ovladač nenese.** Varianty `rag`, `repair` a `agent` s ablacemi T6: `rag` potřebuje korpus dokumentace připnutých verzí cílů, způsob hledání v něm a schéma měřeného klíče jako DDL v promptu; `repair` šablonu opravného kola s řádkem verdiktu cesty (verdikt jako proces na artefakt stojí, `foreign-run.sh`); `agent` nástroje protokolu, které ovladač definuje a model volá sám. Prompt a importér poslouží beze změny. Co je úryvek dokumentace a jak se hledá, nechává rozh. 175 navazující práci.

**Co běhy ukázaly.** Vzorek matice ([2026-11-03](./runs/2026-11-03-llm.md), [2026-11-05](./runs/2026-11-05-llm.md)) model od nástroje nerozliší: silný model dosáhl nejvyššího stupně každé buňky až na atribut `assembly` v mapování NHibernatu, který soudce dodává sám (rozh. [028](./decisions/028-assembly-name-is-not-ours-to-invent.md)). Běh druhého modelu nad třemi sadami ([2026-11-06](./runs/2026-11-06-llm.md)) už rozlišuje: nad kategoriemi, které vzorek neměl, model chybuje jen obsahem mapování NHibernatu; nad záludnými vstupy padá tam, kde fakt frameworku zná nástroj z měření a model ne (CASE v ELSE pro EclipseLink, rozh. [201](./decisions/201-a-case-in-the-else-of-a-case-is-written-for-eclipselink-as-one-case-with-the-inner-branches-appended-and-a-case-deeper-under-the-else-goes-out-in-native-sql.md)); v katalozích FIBEN a LDBC a v dlouhém dotazu v jednotlivých pokusech; `few-shot` mění verdikt jednotlivých buněk oběma směry. Čtyři nálezy běhu byly mezery protokolu, ne modelu, a rozh. [207](./decisions/207-the-prompt-states-the-schema-the-schema-variant-carries-the-ddl-the-judge-compiles-with-the-promised-project-and-sets-the-assembly-name.md) je uzavřelo (šablony `web-zero-shot-4`, `web-few-shot-3` a `web-schema-1`, `schema.sql` výpisu, schéma klíče, reference a jméno sestavení v soudci, mez parametru typu entity, sloupec `set`). Zbývá další běh silného modelu nad vzorkem 2026-11-06 celý nad novými šablonami s variantami `zero-shot`, `few-shot` a `schema`, jménem běhu od Míry (rozh. 207, *Co se netvrdí*); javová půlka změn rozh. 207 prošla sadou jen společnou cestou nad artefakty nástroje (`ForeignArtifactPathTest`); schéma odvozené z klíče a vynechání dotazu s parametrem typu entity prověří až běh cizích artefaktů.

**Co nese jen adresář běhu.** Záludné vstupy mapovacích faktů ve výpisu nejsou — doména matice nese z mapovacích faktů jen klíče a nulovatelnost a scénář `cross` jednu entitu —, žijí jako vstupy testů v `Tests/Combined`, `Tests/<framework>` a `JavaTests`: klíč, který je zároveň cizím klíčem, a sdílený složený klíč (rozh. [206](./decisions/206-a-single-part-shared-key-is-mapsid-over-a-writable-join-column-and-a-composite-shared-key-keeps-the-read-only-reference-in-both-jpa-profiles.md); `HibernateSharedKeyTest`, `EFCoreSharedKeyTest`, javové `SharedKeyClaimsTest`); přejmenovaný cizí klíč EF Core (`EFCoreRenamedForeignKeyTest`); nulovatelná část klíče a NOT NULL sloupců klíče (rozh. [054](./decisions/054-nullable-key-part-is-a-reported-loss.md), [188](./decisions/188-a-value-read-back-that-states-the-reference-counts-identity-for-auto-and-a-key-for-not-null-while-the-mybatis-id-and-the-jpa-java-type-stay-limits-of-the-measure.md); `KeyColumnNullabilityClaimsTest`); strategie generování klíče (rozh. [187](./decisions/187-auto-is-the-mechanism-native-to-the-dialect-the-jpa-parser-resolves-auto-by-the-source-implementation-and-ef-core-is-read-and-written-by-what-its-provider-does.md)); unikátní omezení nad cizím klíčem (rozh. [130](./decisions/130-a-unique-constraint-over-a-foreign-key-names-the-navigation.md); `UniqueOverForeignKeyTest`); verze nad binárním sloupcem v EclipseLinku (rozh. [179](./decisions/179-eclipselink-carries-no-version-over-a-binary-column-so-the-store-generated-version-is-a-read-only-column-with-a-loss.md)); navigace bez klíče hlavní strany a bez vztahu, dvojí navigace, vlastnost bez setteru, klíčová třída vnořená v entitě (rozh. [177](./decisions/177-a-property-of-an-excluded-construct-leaves-the-model-and-ef-core-does-not-map-a-navigation-without-a-principal-key.md), [178](./decisions/178-a-reference-navigation-without-a-relation-stays-an-unmapped-member-of-the-class-and-is-reported.md), [142](./decisions/142-a-key-class-claim-binds-first-to-the-class-nested-in-the-entity-that-names-it.md); `ExcludedConstructPropertyTest`, `PropertyWithoutSetterTest`); rezervovaná slova ve jménech tabulek a sloupců (`KeywordNameTest`). Je třeba rozhodnout, jak se vypíší jako druh vstupu s měřítkem — entity do třetího stupně, dotazy do čtvrtého nad fixturou, kterou doména matice pro cizí klíče, unikátní omezení, verze a strategie klíče nemá — a zda sada stojí jako výběr buněk existujících druhů, nebo jako nový druh výpisu.

#### SEDE jako čtvrtá referenční doména
*Práce. Rozh. [208](./decisions/208-sede-as-the-fourth-reference-domain-over-the-dba-stack-exchange-dump-judged-by-a-judge-of-our-own.md); vzor FIBEN rozh. [149](./decisions/149-fiben-as-a-third-reference-domain-run-on-demand-against-a-judge-of-our-own.md), [157](./decisions/157-a-target-cell-that-differs-by-a-stated-limit-does-not-block-the-fiben-judge.md) a [167](./decisions/167-records-of-runs-and-measurements-have-a-folder-of-their-own.md). Požadavky T1, T2, T3, T4, T5, F4, F6.*

Katalog, databáze `Sede` v obraze a běh na vyžádání v obou sadách stojí ([`architecture.md`](./architecture.md) §6.2, *Katalog SEDE*). Katalog je vygenerovaný s `--database` i `--probe` nad `Sede` kontejneru (hodnoty parametrů ze `SedeImport/Values.cs` podle jmen; dotazy bez řádků a dotazy selhávající nad daty jsou v katalogu označené). Typy sloupců jsou ze seznamu katalogu SEDE (`SedeImport/Schema/types.csv`, dotaz 835150, stažený 2026-11-07); dva sloupce, které seznam nemá, jsou provizorní. První dokončený běh v obou sadách má záznam [2026-11-08](./runs/2026-11-08-sede-2.md). Zdrojem běhu je v obou sadách text katalogu a Dapper je cílem (rozh. [209](./decisions/209-the-rows-a-catalog-run-compares-with-are-the-catalogs-text-run-as-it-stands-in-both-suites-and-dapper-is-a-target-like-the-others.md)). Zbývá: **(1) Běh podle rozh. 209 a soudce `database/sede/judge.tsv`** z jeho .NET půlky; záznam položí oba kandidáty soudce vedle sebe a rozebere dotazy s rozdílem proti zdroji — výřezy bez určujícího řazení zůstávají textem autora. **(2) Teprve pak** `subset.md`, §9, řádek T1 v `traceability.md` a oddíl doloženého běhu na `sede.html`. Mimo položku: cesta cizího artefaktu a experimentální běh klíč `sede:` nemají; zda ho mají dostat jako `fiben:`, je třeba rozhodnout.

## Advisor

Advisor byl sekundární cíl projektu. Rozšíření o další frameworky a srovnání podle T7 přijde na řadu až po experimentech.

#### Advisor měří jen Dapper a EF Core
*Práce. [Specifikace](./specifikace.tex) F15 a T7 („rozšířen o nové frameworky"), maketa obrazovky Advisoru se šesti kandidáty (kap. *Uživatelské rozhraní*). Javové frameworky nese [položka javové větve](#javová-větev-advisoru-podle-rozh-146-nestojí). Požadavky F15, T7.*

`SupportedFrameworks` drží Dapper a EF Core; NHibernate z `KnownFrameworks` vypadne bez záznamu i na výslovné vyžádání ([`architecture.md`](./architecture.md) §8). NHibernate je práce jen na .NET straně — harness nad vygenerovaným mapováním a HQL, který zůstává závazným tvarem (§9), s novou `ISession` na spuštění podle rozh. [146](./decisions/146-the-java-branch-measures-with-the-same-loop-in-its-own-container-and-an-execution-has-one-time-limit.md).

#### Srovnání Advisoru s jednotlivými frameworky a heuristikou chybí
*Práce. [Specifikace](./specifikace.tex) T7 („porovnán s jednotlivými frameworky a alespoň jednou jednoduchou heuristikou"), kap. *Vyhodnocení* a tabulka variant na maketě obrazovky Advisoru (kap. *Uživatelské rozhraní*). Požadavky T7, F15.*

Obrazovka ukazuje po dotazech všechny změřené kandidáty s poměrem k nejrychlejšímu a součet přiřazených řádků (§6.3). Variant téhož workloadu, které specifikace žádá, není: pro každého kandidáta „vše v jednom frameworku", heuristika volící každému dotazu nejrychlejšího kandidáta a ILP. Všechny se spočítají z měření, která běh už má; otevřené je jen, zda součty variant váží vahami dotazů jako účel ILP (maketa je nevažuje) a jak varianta řekne, že porušila strop paměti či počtu frameworků.

#### Izolace spouštění cizího kódu Advisorem
*[`threat-model.md`](./threat-model.md), hrozba 1; hranici pro javovou větev vyslovilo rozh. [076](./decisions/076-java-wrappers-in-csharp-jvm-in-containers.md) a umístilo rozh. [146](./decisions/146-the-java-branch-measures-with-the-same-loop-in-its-own-container-and-an-execution-has-one-time-limit.md), pro .NET větev rozh. [147](./decisions/147-a-cell-is-a-process-and-reports-the-cost-of-the-first-result-beside-the-steady-state.md). Požadavky S4, F15, T7.*

`/advisor/run` je jediné místo, kde nástroj cizí kód kompiluje a spouští: dnes ho `RoslynBenchmarkCompiler` zavede do kolektibilního `AssemblyLoadContext` a `BenchmarkExecutor` ho volá v procesu aplikace, s jejími právy a připojením, bez limitu CPU a paměti; čas drží jen mez spuštění dotazu (146). Hranice je rozhodnuta: podle 147 je každá buňka měření vlastním procesem v obou větvích (dětský proces runneru v .NET, dětský `java` služby `advisor_java`). Zbývá rozhodnout limity toho procesu — CPU, paměť, práva (S4), k nimž patří i prostředí, které zdědí: bez zásahu celé prostředí aplikace i s katalogovým připojovacím řetězcem, který měřený kód nepotřebuje (rozh. [160](./decisions/160-credentials-are-in-no-generated-source-and-no-text-about-a-run-and-progress-has-the-grain-of-the-processing.md)) — a do té doby platí jen předpoklad důvěryhodné sítě.

#### Javová větev Advisoru podle rozh. 146 nestojí
*Práce podle rozh. [146](./decisions/146-the-java-branch-measures-with-the-same-loop-in-its-own-container-and-an-execution-has-one-time-limit.md); hranici dalo rozh. [076](./decisions/076-java-wrappers-in-csharp-jvm-in-containers.md), politiku rozh. [145](./decisions/145-the-measurement-environment-and-the-iteration-policy-are-fixed.md), vzor klienta přes HTTP rozh. [078](./decisions/078-java-suite-as-a-client-of-a-running-instance.md). Požadavky F15, T7, S4.*

Hibernate, EclipseLink ani MyBatis nemá Advisor čím změřit. Rozh. 146 je měří touž smyčkou jako .NET větev ve službě `advisor_java` vedle aplikace: javový projekt vedle `JavaTests` (kompilace artefaktů `javax.tools.JavaCompiler`, továrny jako `HibernateBootstrap`, `EclipseLinkBootstrap` a `MyBatisBootstrap` javové sady, smyčka s hodnotami politiky z požadavku, `System.nanoTime()` a `ThreadMXBean#getCurrentThreadAllocatedBytes`, nová `EntityManager` či `SqlSession` na spuštění, `queryTimeout` z politiky v JDBC URL), stage obrazu ze stejného obrazu Maven a Temurin 25 jako `java-tests`, služba v compose s `cpuset` 2–3, v aplikaci klient `IBenchmarkExecutor` pro javové frameworky s adresou `Advisor:JavaRunnerUrl` (compose ji nastaví), `KnownFrameworks` a `SupportedFrameworks` o tři javové frameworky širší a kandidát bez služby vypadlý se záznamem. Odpověď služby má tvar `BenchmarkMeasurementDto`; obrazovka Advisoru pak ukáže šest kandidátů, jak ji kreslí maketa specifikace. Podle rozh. [147](./decisions/147-a-cell-is-a-process-and-reports-the-cost-of-the-first-result-beside-the-steady-state.md) služba sama neměří: pro každou buňku spustí dětský proces `java` z téhož obrazu a classpath, v němž běží smyčka, spojení mu předá standardním vstupem (rozh. [160](./decisions/160-credentials-are-in-no-generated-source-and-no-text-about-a-run-and-progress-has-the-grain-of-the-processing.md)) a vrací i jeho `SetupMilliseconds` a `FirstExecutionMilliseconds`.

#### Buňka měření jako proces a cena prvního výsledku podle rozh. 147 nestojí
*Práce podle rozh. [147](./decisions/147-a-cell-is-a-process-and-reports-the-cost-of-the-first-result-beside-the-steady-state.md); smyčku a politiku dalo rozh. [145](./decisions/145-the-measurement-environment-and-the-iteration-policy-are-fixed.md), mez času a javovou službu rozh. [146](./decisions/146-the-java-branch-measures-with-the-same-loop-in-its-own-container-and-an-execution-has-one-time-limit.md). Požadavky F15, T7, S4, S6.*

Buňka měření běží v procesu aplikace a vrací jen ustálený stav; první spuštění, v němž se frameworky liší o řády, se zahazuje a nemá definovaný stav plánu. Rozh. 147 dělá z buňky proces a přidává pět veličin: v .NET větvi `RoslynBenchmarkCompiler` zapíše sestavení do souboru a `BenchmarkExecutor` spustí nový konzolový projekt `AdvisorBenchmarking.Runner` (do seznamu `.csproj` ve stage `dotnet-build` obrazu; připojovací řetězec mu předá standardním vstupem, ne na příkazové řádce, rozh. [160](./decisions/160-credentials-are-in-no-generated-source-and-no-text-about-a-run-and-progress-has-the-grain-of-the-processing.md)), který provede `Setup` a smyčku rozh. 145 a vypíše JSON se `SetupMilliseconds`, `FirstExecutionMilliseconds` (první zahřívací spuštění, uchované) a dosavadními hodnotami; rodič proces po nejdelší přípustné době ukončí. `AdvisorRunCoordinator` před buňkou vyprázdní cache plánů měřené databáze (`ALTER DATABASE SCOPED CONFIGURATION CLEAR PROCEDURE_CACHE`), po ní přečte z `sys.dm_exec_query_stats`, `sys.dm_exec_query_plan` a `sys.dm_exec_plan_attributes` plány vzniklé od začátku buňky — `CompileMilliseconds` (součet `CompileTime`), `Plans`, `PhysicalReads` — a buňku s fyzickým čtením spustí ještě jednou celou; bez práv na pohledy vrátí serverové veličiny jako chybějící se záznamem. `BenchmarkMeasurement`, `BenchmarkMeasurementDto` a `advisor.js` nesou a ukazují nové veličiny vedle mediánu; ILP se nemění. Po implementaci `architecture.md` §8, tvar záznamu měření v [`runs/`](./runs/README.md#záznam) a hrozba 1 v `threat-model.md`.

#### Parametrizovaný dotaz Advisor nezměří
*Plyne z rozh. [083](./decisions/083-parameter-as-the-fifth-operand-shape.md). Požadavky F15, T4, T7.*

`EFCoreBenchmarkHarnessBuilder` hledá veřejnou metodu s právě jedním parametrem `DbContext`; metodu s parametry dotazu přeskočí a běh skončí „EF Core query method not found". Rozšířit hledání je snadné; rozhodnout je třeba, **čím se parametr naplní** — výchozí hodnotou typu (měří prázdný výsledek), hodnotou od volajícího (nové pole požadavku), nebo hodnotou z katalogu (váže měření na data) — a zda dotaz, jehož parametr naplnit nejde, vypadne se záznamem, nebo se běh odmítne.

#### Advisor měří nedoplněný překlad
*Rozh. [059](./decisions/059-advisor-response-carries-the-measured-translations.md) svou variantu 3 zamítlo jen pro teď; souvisí s [015](./decisions/015-mapping-fact-completion-from-the-catalog.md). Požadavky F15, T7.*

Překladová fáze `/advisor/run` volá `ConversionHandler.Convert` bez připojení, takže měří překlad bez doplnění z katalogu, kdežto `/convert` tentýž vstup doplní; odpověď to přiznává stavem měřených artefaktů. Rozhodnout, zda překladová fáze dostane tutéž `CachingCatalogReader` jako benchmarková — levné, ale mění kompilovaný harness, takže se musí přeměřit. K tomu patří agregace `CatalogReadTime` přes převody běhu, dnes u všech null.

#### Jednotka s víc dotazy vstupuje do Advisoru jako jeden dotaz
*Plyne z rozh. [108](./decisions/108-a-sql-unit-carries-a-query-per-select-numbered-by-position.md) a [109](./decisions/109-a-code-unit-carries-every-query-it-hands-over.md). Požadavky F15, T7.*

`AdvisorRunCoordinator` měří každou jednotku workloadu jedním během a ILP dostane za identifikátor jednu cenu, jednotka ale může nést víc dotazů: `DapperBenchmarkHarnessBuilder` změří první `SqlQuery`, `EFCoreBenchmarkHarnessBuilder` první metodu, na kterou narazí reflexe, ostatní vypadnou beze slova. Rozhodnout: takovou jednotku odmítnout, nebo ji rozložit na víc dotazů workloadu (`Query01`, …) — to mění počet proměnných ILP, a tedy co je dotaz workloadu.

#### Sjednocení ADO.NET provideru v benchmarcích
*Podklad: audit [2026-08-02](./audits/2026-08-02-post-step-4-audit.md), kap. 3.4.2; [srovnání frameworků](./analysis/orm-frameworks-comparison.md) a `benchmarks/README.md`. Požadavek T7.*

Dapper, EF Core, linq2db a RepoDB běží v benchmarcích na `Microsoft.Data.SqlClient`, NHibernate, EF6 a PetaPoco na `System.Data.SqlClient` (přes `benchmarks/Common`) — metodologický confound. Rozhodnout: přepnout NHibernate na `MicrosoftDataSqlClientDriver`, najít pro PetaPoco provider nad `Microsoft.Data.SqlClient` a přeměřit, nebo confound popsat v textu práce.

#### Advisor a benchmarking nemají testy chování
*Práce; §8. Požadavky T7, S6.*

Testy oblasti drží jen to, že harness nenese připojení (rozh. [160](./decisions/160-credentials-are-in-no-generated-source-and-no-text-about-a-run-and-progress-has-the-grain-of-the-processing.md)) a že politika dává spuštění touž mez jako soudci (rozh. [146](./decisions/146-the-java-branch-measures-with-the-same-loop-in-its-own-container-and-an-execution-has-one-time-limit.md)). Nepokrývají P/Invoke do ILP solveru, stavbu harnessů ani `HarnessGenerationUtilities`, které z generovaného textu tahá názvy typů, jmenné prostory a `[Table]` regulárními výrazy a nullabilitu přepisuje textovou náhradou — právě to se nejsnáz rozejde s generátorem. Proto je oblast ze záruk vyňatá vcelku; testy přijdou, až z vyňaté oblasti vystoupí.

#### Advisor hlásí nedostupnost nativní knihovny až po odeslání běhu
*Práce. Podle rozh. [076](./decisions/076-java-wrappers-in-csharp-jvm-in-containers.md) je Advisor kontejnerový a build pro Windows nevzniká. Požadavky F15, S7.*

Mimo Linux a Docker chybí `libadvisor.so`; `AdvisorRunHandler` vrátí text `DllNotFoundException` až po vyplnění a odeslání formuláře (úvod obrazovky na kontejner upozorňuje předem). Aby obrazovka nedostupnost řekla místo běhu, potřebuje koncový bod „je Advisor na tomhle hostiteli k dispozici?" — malý, ale ve vyňaté oblasti.

#### Průběžný stav běhu Advisoru po buňkách
*Rozhodnutí, až Advisor vystoupí z vyňaté oblasti 1; zrnitost buňky vyslovilo rozh. [160](./decisions/160-credentials-are-in-no-generated-source-and-no-text-about-a-run-and-progress-has-the-grain-of-the-processing.md), proces na buňku rozh. [147](./decisions/147-a-cell-is-a-process-and-reports-the-cost-of-the-first-result-beside-the-steady-state.md). Požadavky S7, F15.*

Běh trvá minuty a skládá se z buněk (dotaz × kandidát); obrazovka ukazuje jen uplynulý čas a pevnou větu o čtyřech fázích (`advisor.js`). Dokud je oblast vyňatá, S7 průběh běhu nenárokuje. Je třeba zodpovědět, jak běh buňky hlásí: proudem řádků z jednoho požadavku (`/advisor/run` zůstává jedním voláním a klient čte tělo průběžně), nebo jako běh s vlastním identifikátorem a stavem, na který se obrazovka ptá.

## Užitečné, ne nutné

Prospělo by to, ale žádná věta záruk na tom nestojí a nic tím není blokované; značky pořadí položky nedostávají.

#### Trvalý identifikátor vydání
*Podklad: audit [2026-08-23](./audits/2026-08-23-post-release-1-1-0-audit.md), kap. 8.1, a [fair-software.eu](https://fair-software.eu/). Souvisí s rozh. [098](./decisions/098-the-number-is-decided-once-per-release.md) a [186](./decisions/186-the-build-environment-is-pinned-on-content-lock-files-image-digests-and-action-commits-moved-by-dependabot.md). Záznam v registru až úplně na konci vývoje.*

Citaci nesou jen značka v gitu a `CITATION.cff`; z pěti doporučení fair-software.eu chybí záznam v registru. Rozhodnout, zda se fork cizího prototypu archivuje pod vlastním identifikátorem (kde a s jakým autorstvím — `LICENSE` nese dva držitele). Vedle registru, nebo místo něj, lze vydání označit hašem SHA-256 celého balíčku: identifikátor odvozený z obsahu ověří kdokoli bez registru a bez otázky autorství a může ho nést už příští vydání, sám ale nikam nevede, takže dohledatelnost registru nenahradí. Vydání dnes balíček nemá (rozh. 098 vydává jen značku), takže je třeba určit, co se hašuje — archiv stromu značky je ze značky odvozený, vydávaný artefakt jako obraz aplikace by byl publikováním, při kterém se 098 nahrazuje — a zda má stejný haš vyjít i z nového sestavení, což předpokládá bajtově stejné sestavení, které rozh. [186](./decisions/186-the-build-environment-is-pinned-on-content-lock-files-image-digests-and-action-commits-moved-by-dependabot.md) nenárokuje: zámek a digesty připínají vstupy sestavení, ne jeho výstup.

#### Úplnost mapování po kategoriích faktů
*Práce. Zúžení T2 rozh. [183](./decisions/183-t2-and-t3-leave-the-exempt-area-in-a-narrower-sense-the-build-holds-the-category-matrix-and-the-run-measures-the-metrics-without-promising-numbers.md); měřidlo rozh. [173](./decisions/173-the-experiment-run-judges-the-tools-artifact-through-the-foreign-path-and-measures-mapping-completeness-by-reading-the-artifact-back.md). Požadavky T2, T3.*

Souhrn experimentálního běhu dává úplnost přenesených mapovacích vlastností jen jako součet faktů skupiny, takže se tabulka T2 × T3 po mapovacích konstrukcích nedělí, ačkoli je specifikace u T2 jmenuje vedle kategorií dotazů; který fakt chybí, říká jen sloupec `detail` v `mapping-rows.tsv`. Rozdělení po kategorii faktu (`MappingFactCategory` — klíč, databázový typ, nullabilita, cizí klíč, verze …) a cíli ukáže, kterou konstrukci který cíl ztrácí, kde dnes stojí jediný podíl na cíl. `MappingCompleteness.Measure` už prochází fakt po faktu a každý nese kategorii, takže je to počítání na místě, které fakta má: řádek `mapping-rows.tsv` dostane vedle čtyř součtů sloupec `categories` s nenulovými kategoriemi ve tvaru `kategorie=expressible/carried/readBack/invented` (součty zůstávají, aby souhrn přečetl i adresáře starších běhů; test hlídá, že se rovnají součtu přes kategorie), a `Experiment/ExperimentSummary` oddíl navíc s kategoriemi v řádcích a šesti cíli ve sloupcích, vymyšlené fakty zvlášť; u MyBatisu se tam vyslovená mez rozh. [188](./decisions/188-a-value-read-back-that-states-the-reference-counts-identity-for-auto-and-a-key-for-not-null-while-the-mybatis-id-and-the-jpa-java-type-stay-limits-of-the-measure.md) ukáže pod `PrimaryKey`, u Hibernatu a EclipseLinku pod `DatabaseType`. Mění se jen projekt `Tests`; uzavírá se v §6.2 a v README *The experiment run*.

#### Počet jednotek nemá limit a čas s ním roste nadlineárně
*Rozhodnutí. Zjištění revize odolnosti [2026-10-30](./audits/2026-10-30-robustness-audit.md), nález 3.3; [`threat-model.md`](./threat-model.md), hrozba 2; strop zanoření rozh. [092](./decisions/092-input-nesting-depth-capped-before-the-descent.md) jako vzor limitu, který je faktem instance. Požadavky S3, S4.*

Čas překladu roste s počtem jednotek v jednom požadavku od zhruba pěti tisíc kvadraticky (měřeno 2026-10-30 přes HTTP, entity EF Core s referencí na sousední do NHibernatu: 2 000 jednotek do 2 s, 10 000 za 31 s, 20 000 za 149 s s odpovědí 55 MB) a požadavek nemá limit počtu ani celkové velikosti jednotek — tělo omezuje jen výchozí strop Kestrelu 30 MB (změřeno javovou půlkou [běhu mezí 2026-10-30](./runs/2026-10-30-limits-java.md): jednotka 16 MB prošla, 64 MB instance odmítla 413 nebo spojení zavřela). Pod nárokem S3 pro projekty, které nástroj dostává, ale hrozba 2 vede limit jako nenárokovaný. Je třeba rozhodnout, zda limit počtu a celkové velikosti jednotek stanovit jako fakt instance vrácený v odpovědi, po vzoru stropu zanoření, a najít, kde čas vzniká — kandidáty jsou průchody nad všemi mapami na každou entitu (rozlišení jmen, párování vztahů, junction entity).

#### Velký archiv zablokuje překladovou obrazovku při vykreslení jednotek
*Rozhodnutí. Archiv rozh. [136](./decisions/136-a-project-archive-is-unpacked-by-the-browser-with-own-code.md), editor jednotky rozh. [126](./decisions/126-line-numbers-in-the-unit-editor-by-own-code-not-an-editor-library.md); stránka v [`architecture.md`](./architecture.md) §6.3; navazuje na položku [Počet jednotek nemá limit](#počet-jednotek-nemá-limit-a-čas-s-ním-roste-nadlineárně). Požadavek S7.*

Překladová obrazovka vykreslí každou jednotku z archivu hned jako editor se sloupcem čísel řádků (`renderUnits` v `translation.js`, `attachLineNumbers` v `ui.js`) a počet jednotek z archivu nic neomezuje, takže archiv celého projektu, jehož většinu zdroj čte, záložku zablokuje. Archiv větve `main` repozitáře `keycloak/keycloak` (63 MB) dal se zdrojem Hibernate 9 274 jednotek o 57,6 milionu znaků: rozbalení trvalo 21,6 s bez ukazatele průběhu, stavba editorů s 1,37 milionu čísel řádků 5,5 s, rozvržení stránky 37 s a první překreslení nenastalo ani po dalších 8 minutách (změřeno 2026-12-04 jedním během v headless Chrome na měřicím stroji, bez pevného stavu procesoru). Příčina poslední fáze změřená není; kandidátem je `ResizeObserver` každého editoru, který při prvním pozorování rozvržení čte i zapisuje. Rozh. 136 přijímá, že archiv obřích rozměrů vyčerpá jen záložku toho, kdo ho přidal, tady to ale nastává u běžného projektu a beze zprávy. Je třeba rozhodnout, zda obrazovka staví editor až na vyžádání (jednotka jako řádek seznamu, editor po otevření), nebo archiv nad stanovený počet jednotek před vykreslením odmítne či se zeptá, a zda rozbalování hlásí průběh. Převod takového vstupu by narazil i na mez těla požadavku z navazující položky.

#### Výkladová stránka není vázaná na katalog příkladů
*Práce. Zjištění revize [2026-11-13](./audits/2026-11-13-pre-release-2-4-1-audit.md), nález 2.2; stránky v [`architecture.md`](./architecture.md) §6.3. Požadavek S7.*

`examples.html` popisuje příklady, které vydává `GET /examples` (`ORMConvertorAPI/Data/Examples.cs`), a překladová obrazovka je nabízí jako popsané na té stránce. Že stránka má oddíl pro každý klíč katalogu a žádný navíc, nedrží žádný test, takže příklad přidaný do katalogu na stránce chybí beze slova. Test patří do .NET sady vedle testů kontraktu API: čte statický zdroj stránky jako text a porovná klíče jejích oddílů (`data-example`) s katalogem. Automatický test frontendu v prohlížeči to není; ten zůstává mimo rozsah (rozh. [032](./decisions/032-frontend-as-static-pages-without-a-build.md)).

#### Citace nahrazených rozhodnutí nemá pravidlo
*Rozhodnutí. Zjištění revize [2026-11-13](./audits/2026-11-13-pre-release-2-4-1-audit.md), nález 3.5; stavy nahrazení podle rozh. [150](./decisions/150-a-part-of-a-decision-is-replaced-by-a-new-file-and-both-statuses-say-so.md).*

Rozhodnutí se stavem `nahrazeno` (033, 055, 099, 124, 125, 127, 135, 213) citují komentáře kódu a frontendu i živé dokumenty jako podklad dnešního chování; čtenář dojde k platnému znění přes řetěz stavů. Je třeba rozhodnout, zda se cituje rozhodnutí, které volbu udělalo, nebo hlava řetězu nahrazení. Nezávisle na pravidle míří tři citace v `architecture.md` na část, kterou jiné rozhodnutí nahradilo, a patří jim cíl, který platí: §5 na rozh. 029 pro výklad S4 (nahrazuje 160), §6.2 na tabulku os rozh. 182 (190) a na tabulku databází rozh. 174 (208).

#### Jméno schématu a jména generátoru klíče jdou do mapování neoddělená
*Práce a rozhodnutí. Oddělování jmen tabulek a sloupců v [`architecture.md`](./architecture.md) §5 (jméno, které je klíčovým slovem cíle); vzor odmítnutí tam, kde oddělený tvar není, rozh. [217](./decisions/217-what-the-host-of-native-sql-reads-inside-a-bracketed-name-goes-out-behind-its-escape-and-refuses-the-query-where-it-has-none.md). Požadavky F7, F9, F11.*

Jméno tabulky a sloupce, které T-SQL čte jako klíčové slovo, píše builder JPA do anotací jako oddělený identifikátor (`JpaDatabaseNames`) a builder NHibernatu do `hbm.xml` v obrácených apostrofech. Ostatní databázová jména týmž místem neprocházejí: v JPA `schema` v `@Table` a `@JoinTable`, `sequenceName` a `schema` v `@SequenceGenerator` a `table`, `schema`, `pkColumnName` a `valueColumnName` v `@TableGenerator`; v NHibernatu atribut `schema` třídy a spojovací tabulky a jméno sekvence v parametru generátoru. Entita ve schématu `Order` nebo s čítačem ve sloupci `Key` tak vyjde s holým jménem a bez záznamu. Co s holým a co s odděleným jménem na těchto místech udělá Hibernate, EclipseLink a NHibernate v připnutých verzích, změřené není. Práce začíná měřením: schéma, sekvence a tabulka čítače s vyhrazenými jmény v `hibernate/ReservedSqlNameClaimsTest` a `eclipselink/ReservedSqlNameClaimsTest` javové sady a v testu nad mapováním NHibernatu, každý nad SQL, které implementace vygeneruje. Kde implementace oddělený tvar přijme, projde jméno týmž místem jako tabulka a sloupec, takže oddělování má jeden mechanismus pro každé databázové jméno; čtečka JPA oddělovače schématu odkládá už dnes. Kde ho nepřijme, je třeba rozhodnout, zda se entita odmítá záznamem `Failure`, který jméno jmenuje, jak to rozh. 217 dělá u nativního SQL.

## Mimo rozsah

Práce, které dělat nebudeme: řádek na každou, bez značek pořadí a bez řádku v přehledu. Kde o tom padlo rozhodnutí, řádek ho cituje.

- **Konstrukce bez úplného překladu** — co se nepřekládá konstrukci po konstrukci (vyňaté oblasti, zúžení nároku, vyslovené meze), vede záporná půlka [`subset.md`](./subset.md#2-záporná-půlka-případy-bez-úplného-nebo-jednoznačného-překladu); tady se neopakuje.
- **Druhý databázový dialekt** — SQL Server 2022 je jediným dialektem jako vymezení předmětu práce, ne odložená práce; volba dialektu v rozhraní ani vícedialektová knihovna SQL nevznikají (rozh. [129](./decisions/129-sql-server-2022-stays-the-only-database-dialect.md)).
- **Jiný datový model** — migrace do grafových a dokumentových databází (OGM, ODM); nástroj překládá nad jedním relačním modelem (rozh. [175](./decisions/175-the-comparison-with-a-language-model-is-a-protocol-over-the-foreign-path.md)).
- **Překlad zápisů** — překládáme dotazy pro čtení; `INSERT`, `UPDATE`, `DELETE` a hromadné příkazy se odmítají jmenovitě ([`subset.md`](./subset.md#23-jednotka-a-předání-dotazu) 2.3; rozh. [108](./decisions/108-a-sql-unit-carries-a-query-per-select-numbered-by-position.md), [133](./decisions/133-an-add-on-package-over-a-framework-is-not-that-framework.md)).
- **Doplňkové balíčky nad frameworkem** — Dapper.Contrib, MyBatis-Plus ani obdobné (Dapper.SimpleCRUD, Dapper.FluentMap, Fluent NHibernate) se nečtou ani zčásti, záznam je jen jmenuje (rozh. [133](./decisions/133-an-add-on-package-over-a-framework-is-not-that-framework.md)).
- **Obecný cíl JPA** — čtvrtý javový cíl vedle Hibernatu a EclipseLinku nevzniká; JPA vychází jen profilem implementace (rozh. [076](./decisions/076-java-wrappers-in-csharp-jvm-in-containers.md)).
- **Nativní deskriptory javových frameworků** — `eclipselink-orm.xml` a hibernátovské `mapping.xml` se nečtou (rozh. [080](./decisions/080-eclipselink-as-the-second-profile-over-the-jpa-layer.md)); `hbm.xml` není cílovým formátem Hibernatu, ten cílíme anotacemi (rozh. [013](./decisions/013-target-framework-versions.md)).
- **Aplikační kód kolem dotazů** — volající metodu, repozitář či službu jako třídu ani procházení načtených objektů nepřekládáme; vycházejí jen dotazy, které kód frameworku předává (rozh. [109](./decisions/109-a-code-unit-carries-every-query-it-hands-over.md), [111](./decisions/111-a-unit-is-a-whole-source-file-that-declares-only-its-language.md), [114](./decisions/114-what-the-unit-states-about-a-name-decides-an-ef-core-root.md)).
- **Procházení repozitáře** — soubory projektu vybírá uživatel, nástroj je nehledá (rozh. [111](./decisions/111-a-unit-is-a-whole-source-file-that-declares-only-its-language.md)).
- **Převod schématu a migrace** — katalog se jen čte; schéma nepřevádíme a migrace negenerujeme ([`use-cases.md`](./use-cases.md#co-nástroj-nedělá)).
- **Spustitelný projekt** — fakta konzumentského projektu (`.csproj`, `pom.xml`, `hibernate.cfg.xml`, `persistence.xml`, registrace DI, připojovací řetězec, název sestavení) nevydáváme ani jako výchozí hodnotu (rozh. [040](./decisions/040-boundary-of-the-handed-over-artifact.md)).
- **Výstup podle zvyklostí konzumenta** — výstup má jeden pevný tvar (rozh. [040](./decisions/040-boundary-of-the-handed-over-artifact.md)) a jména se nepřepisují na konvenci velikosti písmen druhého jazyka (rozh. [077](./decisions/077-hibernate-wrapper-over-the-shared-jpa-layer.md)).
- **Jazykový model v nástroji** — LLM jako druhý překladový stroj, sedmý „framework" či přepínač za `/convert` nevzniká; nástroj zůstává deterministický (rozh. [172](./decisions/172-a-foreign-artifact-enters-the-verification-levels-as-a-directory-with-a-manifest-beside-the-client.md)).
- **Dotazy v přirozeném jazyce** — nástroj nedotazuje přirozeným jazykem; otázka u dotazu FIBEN je záměr pro T4 a T5 (rozh. [149](./decisions/149-fiben-as-a-third-reference-domain-run-on-demand-against-a-judge-of-our-own.md)).
- **Zobrazení mezireprezentace** — ani v dalších verzích; co z ní uživatel potřebuje, říká kniha tvrzení a záznamy (rozh. [154](./decisions/154-the-intermediate-representation-is-not-shown-to-the-user.md)).
- **Kompilace a spuštění vstupu při překladu** — Roslyn čte jednotku jen syntakticky, bez kompilace a sémantiky (rozh. [128](./decisions/128-a-csharp-unit-with-a-syntax-error-is-refused-with-a-position.md)); `OnModelCreating` se nespouští ani neinterpretuje (rozh. [132](./decisions/132-ef-core-fluent-configuration-is-read-as-a-bounded-syntactic-subset.md)).
- **Koncový bod spouštějící vygenerovaný či cizí kód** — artefakty se kompilují a spouštějí jen v sadách; jediným místem, kde nástroj cizí kód spouští, zůstává Advisor (rozh. [089](./decisions/089-differential-verification-as-the-fourth-level-over-a-query.md), [172](./decisions/172-a-foreign-artifact-enters-the-verification-levels-as-a-directory-with-a-manifest-beside-the-client.md)).
- **Hádání jazyka jednotky** — jazyk deklaruje vstup; z obsahu, jména ani přípony ho neodvozuje klient ani server (rozh. [047](./decisions/047-content-type-reaches-the-query-parser.md), [111](./decisions/111-a-unit-is-a-whole-source-file-that-declares-only-its-language.md)).
- **Vstup uložený na serveru** — rozpracovaný vstup zůstává v prohlížeči; sezení, úložiště, účty ani autentizaci kvůli němu nezavádíme (rozh. [056](./decisions/056-work-in-progress-input-stays-in-the-browser.md)).
- **Připojovací řetězec v rozhraní** — připojení ke katalogu zůstává v nastavení serveru, rozhraní ukazuje jen jeho stav (rozh. [030](./decisions/030-scope-of-version-1-0.md)).
- **Veřejně vystavená instance** — nasazení předpokládá důvěryhodnou síť nebo proxy, která řídí přístup ([`threat-model.md`](./threat-model.md#předpoklad-nasazení)).
- **Frontend s buildem** — žádný framework, balíčkovací nástroj, build krok, CDN, transpilace ani polyfilly (rozh. [032](./decisions/032-frontend-as-static-pages-without-a-build.md)); editor jednotky bez hotové knihovny editoru (rozh. [126](./decisions/126-line-numbers-in-the-unit-editor-by-own-code-not-an-editor-library.md)).
- **Automatické testy frontendu** — rozhraní se ověřuje projitím scénářů, kontrakt API testy na serveru (rozh. [032](./decisions/032-frontend-as-static-pages-without-a-build.md)).
- **Validace C# a SQL v prohlížeči** — klient pomáhá jen u XML, autoritou je server (rozh. [128](./decisions/128-a-csharp-unit-with-a-syntax-error-is-refused-with-a-position.md)).
- **Pluralizační knihovna** — heuristika jednotného a množného čísla zůstává vědomě hrubá; Humanizer ani obdobnou knihovnu nezavádíme (rozh. [050](./decisions/050-one-home-for-the-singular-plural-heuristic.md)).
- **Jiné parsery než dnešní** — HQL nečte interní parser NHibernatu ani komunitní gramatika ANTLR (rozh. [062](./decisions/062-hql-read-by-a-hand-written-parser.md)), Javu ANTLR (rozh. [076](./decisions/076-java-wrappers-in-csharp-jvm-in-containers.md)); T-SQL čte ScriptDom bez úprav gramatiky a bez ručně psaného parseru (rozh. [026](./decisions/026-home-of-shared-query-reading.md), [082](./decisions/082-t-sql-read-and-written-by-a-shared-project.md)).
- **Důkaz sémantické ekvivalence** — sady dokazují tytéž řádky dotazu pro čtení nad jednou sadou dat, ne sledování změn, načítání, cache ani transakce (rozh. [089](./decisions/089-differential-verification-as-the-fourth-level-over-a-query.md)).
- **Mutační testování překladače** — mutuje se vydaný artefakt pevným výčtem mutací, ne překladač (rozh. [089](./decisions/089-differential-verification-as-the-fourth-level-over-a-query.md)).
- **SQLite či databáze v paměti pro testy** — jiný dialekt by měřil jinde, než míříme; sady běží proti SQL Serveru (rozh. [016](./decisions/016-generated-artifact-verification-levels.md)).
- **Sandbox cizího artefaktu** — hranicí běhu je kontejner; seccomp, uživatelské jmenné prostory ani sandbox procesu nestavíme (rozh. [172](./decisions/172-a-foreign-artifact-enters-the-verification-levels-as-a-directory-with-a-manifest-beside-the-client.md)).
- **Běh benchmarků LDBC a FIBEN** — katalogy překládají definice dotazů, běh benchmarku ani jeho výsledek to není; soudce pro dotazy BI LDBC ani proud aktualizací v datech nevznikají (rozh. [110](./decisions/110-ldbc-snb-as-a-second-reference-domain.md), [117](./decisions/117-the-interactive-v1-validation-set-judges-the-ldbc-catalog-at-the-fourth-level.md), [149](./decisions/149-fiben-as-a-third-reference-domain-run-on-demand-against-a-judge-of-our-own.md)).
- **Upravená data LDBC** — upravená data, tabulka vah ani druhý data set nevznikají; text dotazu roste o úrovně, data se nezmenšují (rozh. [141](./decisions/141-one-data-set-for-the-ldbc-catalog-and-the-depth-of-a-path-query-as-a-measured-property-of-it.md)).
- **Hotové měřicí nástroje** — JMH, BenchmarkDotNet ani monitorovací služba (Prometheus s exportérem SQL Serveru); měří vlastní smyčka harnessu (rozh. [146](./decisions/146-the-java-branch-measures-with-the-same-loop-in-its-own-container-and-an-execution-has-one-time-limit.md), [147](./decisions/147-a-cell-is-a-process-and-reports-the-cost-of-the-first-result-beside-the-steady-state.md)).
- **`<id>` MyBatisu jako klíč v úplnosti mapování** — parser MyBatisu ani měřidlo T3 nečtou `<id>` výsledkové mapy jako primární klíč, protože jím MyBatis označuje identitu výsledku (rozh. [084](./decisions/084-mybatis-wrapper-over-the-shared-sql-reading.md)); artefakt MyBatisu je v míře o části klíče kratší a je to vyslovená mez míry (rozh. [188](./decisions/188-a-value-read-back-that-states-the-reference-counts-identity-for-auto-and-a-key-for-not-null-while-the-mybatis-id-and-the-jpa-java-type-stay-limits-of-the-measure.md)).
- **Databázový typ z javového typu v úplnosti mapování** — parsery JPA ani měřidlo T3 nečtou rodinu databázového typu, kterou artefakt JPA nechává javovému typu (`Integer`, `BigDecimal`, `String`); podíl obou implementací JPA je o ni nižší a je to vyslovená mez míry (rozh. [067](./decisions/067-a-derived-convention-is-a-statement-a-default-is-not.md), [188](./decisions/188-a-value-read-back-that-states-the-reference-counts-identity-for-auto-and-a-key-for-not-null-while-the-mybatis-id-and-the-jpa-java-type-stay-limits-of-the-measure.md)).
- **Práh pokrytí** — pokrytí se měří, nikdy není prahem sestavení ([`runs/README.md`](./runs/README.md#velikost-sady-a-pokrytí)).
- **Vynucení stylu sestavením** — pravidla `.editorconfig` zůstávají věcí editoru; `EnforceCodeStyleInBuild`, `TreatWarningsAsErrors` ani `dotnet format` v CI nezavádíme (rozh. [186](./decisions/186-the-build-environment-is-pinned-on-content-lock-files-image-digests-and-action-commits-moved-by-dependabot.md)).
- **Posun verzí, protože vyšla novější** — připnutá verze se posouvá jen kvůli bezpečnostnímu hlášení nebo rozdělané práci; Dependabot pro NuGet a Maven proto nezavádíme (rozh. [098](./decisions/098-the-number-is-decided-once-per-release.md), [186](./decisions/186-the-build-environment-is-pinned-on-content-lock-files-image-digests-and-action-commits-moved-by-dependabot.md)).
- **Další připínání sestavení** — přesná verze SDK, zámek Mavenu a piny obrazů pro jinou architekturu než `amd64` (rozh. [186](./decisions/186-the-build-environment-is-pinned-on-content-lock-files-image-digests-and-action-commits-moved-by-dependabot.md)).
- **Publikování nástroje** — balíček v registru, vydávaný artefakt kromě značky, předběžná vydání ani větve vydání; publikování by rozh. 098 nahradilo (rozh. [098](./decisions/098-the-number-is-decided-once-per-release.md)).
- **Changelog** — co vydání změnilo, nese anotace značky, co se kdy změnilo, historie gitu (rozh. [007](./decisions/007-documentation-structure.md), [098](./decisions/098-the-number-is-decided-once-per-release.md)).
- **Runtime cílového ekosystému v překladu** — překladová cesta nezná JVM, ani přes IKVM; Maven i JDK dodává připnutý obraz a `mvnw` nevzniká (rozh. [076](./decisions/076-java-wrappers-in-csharp-jvm-in-containers.md)).
- **Nativní knihovna Advisoru pro Windows** — `advisor.dll` nevzniká, Advisor je kontejnerový (rozh. [076](./decisions/076-java-wrappers-in-csharp-jvm-in-containers.md)).
- **Výstup benchmarků v gitu** — naměřený výstup se do gitu nevrací a historie se kvůli velikosti klonu nepřepisuje (rozh. [042](./decisions/042-measured-benchmark-output-out-of-git.md)).
- **Cizí kód pod copyleftem nebo mimo repozitář** — výňatky jen pod MIT, Apache 2.0 či BSD, ne jako submodul ani stažené při testu (rozh. [138](./decisions/138-code-of-open-source-projects-enters-as-a-marked-excerpt-under-its-own-permissive-licence.md)).
- **Přechodné období** — žádné `[Obsolete]`; změna rozhraní je jednorázový přepis (rozh. [003](./decisions/003-one-shot-migration.md)).
- **Rozdělení sdílené entitní báze** — bázi nerozdělujeme, háčky dopředu nepřidáváme a její velikost nehlídáme (rozh. [153](./decisions/153-the-shared-entity-base-is-neither-split-nor-watched.md)).
- **Společná základna výjimek** — vlastní typ výjimky bydlí u vyhazovače; rodová základna řešení ani typ výjimky v `Model` nevznikají (rozh. [097](./decisions/097-an-exception-type-lives-where-it-is-thrown.md)).
- **Druhá trasovací mapa pravidel článku** — pravidla E1–E10 a Q1–Q15 se citují tam, kde odůvodňují volbu (rozh. [096](./decisions/096-a-rule-of-the-paper-is-cited-where-it-argues.md)).
