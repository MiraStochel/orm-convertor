# Otevřené položky

Seznam položek k vývoji. **Rozhodnutí** končí novým souborem v [`decisions/`](./decisions/README.md) a řádkem v jeho rejstříku, **práce** kódem a aktualizací [`architecture.md`](./architecture.md), případně [`subset.md`](./subset.md) a [`traceability.md`](./traceability.md). Hotová položka odsud mizí. Pořadí v seznamu neurčuje prioritu.

## Přehled

| Položka | Oblast | Druh | Pož. |
|---|---|---|---|
| [Řádky a testovací dotazy externích vstupů](#externí-vstupy-experimentů-nemají-řádky-ani-testovací-dotazy) | Experimenty | práce | T4–T6 |
| [Plán běhů metodiky a běhy, které nevznikly](#tabulka-běhů-v-metodice-experimentů-jmenuje-běhy-které-nevznikly) | Experimenty | rozhodnutí | T4–T6 |
| [Nerozhodnuté položky a čekající řádky](#pět-položek-běhu-verze-1-nemá-výsledek-a-řádky-druhého-dodavatele-čekají) | Experimenty | rozhodnutí | T4–T6 |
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
| [Počet jednotek bez limitu a nadlineární čas](#počet-jednotek-nemá-limit-a-čas-s-ním-roste-nadlineárně) | Užitečné | rozhodnutí | S3, S4 |
| [Velký archiv a vykreslení jednotek](#velký-archiv-zablokuje-překladovou-obrazovku-při-vykreslení-jednotek) | Užitečné | rozhodnutí | S7 |
| [Vazba výkladové stránky na katalog](#výkladová-stránka-není-vázaná-na-katalog-příkladů) | Užitečné | práce | S7 |
| [Citace nahrazených rozhodnutí](#citace-nahrazených-rozhodnutí-nemá-pravidlo) | Užitečné | rozhodnutí | — |
| [Schéma a generátor klíče neoddělené](#jméno-schématu-a-jména-generátoru-klíče-jdou-do-mapování-neoddělená) | Užitečné | práce, rozhodnutí | F7, F9, F11 |
| [Výčet jako typ modelu](#výčet-jako-typ-modelu) | Užitečné | rozhodnutí | F10, F11 |
| [Sloupec stínového cizího klíče EF Core](#jméno-sloupce-stínového-cizího-klíče-ef-core-čtečka-neodvodí) | Užitečné | rozhodnutí | F1, F4, F10 |
| [Soudce SEDE a řadicí klíč katalogu](#soudce-sede-drží-texty-které-své-řádky-neurčují-a-katalog-dává-jednomu-dotazu-za-řadicí-klíč-celý-řádek) | Užitečné | práce | T3 |
| [Nárok o čtení dotazů a tichá místa](#nárok-o-čtení-dotazů-stojí-vedle-tichých-míst-katalogu) | Užitečné | rozhodnutí | F7–F11, F13 |
| [Typ řádku výběru MyBatisu](#typ-řádku-na-který-mybatis-výběr-mapuje-dotaz-nenese) | Užitečné | rozhodnutí | F8, F10, T1 |
| [Vlastnost nad sloupcem, který v tabulce není](#vlastnost-bez-nalezeného-sloupce-jde-do-mapování-pod-svým-jménem) | Užitečné | rozhodnutí | F6, F8, F11 |
| [Cíl joinu HQL téhož jména jako alias dotazu kolem](#cíl-joinu-hql-téhož-jména-jako-alias-dotazu-kolem-vyjde-bez-jmenného-prostoru) | Užitečné | práce | F10, F11 |
| [Spojení přes kolekci téhož jména](#kolekce-téhož-jména-na-dvou-entitách-spojí-dotaz-přes-klíč-té-druhé) | Užitečné | práce | F4, F10 |
| [Povinnost reference nad nulovatelným klíčem](#reference-nad-nulovatelným-cizím-klíčem-vyjde-z-ef-core-jako-povinná) | Užitečné | práce | F4, F9 |
| [Typ NHibernatu podle sloupce, ne podle třídy](#nhibernate-dostane-typ-sloupce-který-nesedí-na-typ-vlastnosti) | Užitečné | rozhodnutí | F6, F9 |
| [Číselný typ sloupce v EF Core bez schématu](#ef-core-bez-schématu-nepřečte-sloupec-užší-než-vlastnost) | Užitečné | rozhodnutí | F6, F9 |
| [Koncové mezery `char(n)` ze zdroje EF Core do EclipseLinku](#ze-zdroje-ef-core-bez-schématu-eclipselink-uřízne-mezery-charn-beze-slova) | Užitečné | práce | F6, F9 |
| [`SELECT *` do Dapperu s jinými jmény sloupců](#dotaz-do-dapperu-nechá-prázdné-vlastnosti-které-se-jmenují-jinak-než-sloupec) | Užitečné | rozhodnutí | F7, F10 |
| [První řádek z volání Dapperu](#dotaz-z-queryfirstordefault-vrátí-všechny-řádky) | Užitečné | práce | F10 |
| [Prázdný seznam parametru](#prázdný-seznam-v-parametru-skončí-v-mybatisu-a-v-hql-nhibernatu-chybou) | Užitečné | rozhodnutí | F10, F11 |
| [Parametr `null` v EF Core a v LINQ NHibernatu](#parametr-s-hodnotou-null-najde-v-linq-řádky-které-zdroj-nenajde) | Užitečné | rozhodnutí | F10, F11 |
| [Schéma tabulky v textu SQL](#schéma-z-katalogu-se-do-textu-sql-nedostane) | Užitečné | rozhodnutí | F6, F7 |
| [Drobné nesrovnalosti](#drobné-nesrovnalosti-v-dokumentaci-v-záznamech-a-ve-složce-experimentů) | Užitečné | práce, rozhodnutí | — |

---

## Experimenty

T1, T2 a T3 jsou nárokované v užším rozsahu — vstup případové studie, matice kategorií a měřidlo experimentálního běhu, ne jeho čísla (rozh. [183](./decisions/183-t2-and-t3-leave-the-exempt-area-in-a-narrower-sense-the-build-holds-the-category-matrix-and-the-run-measures-the-metrics-without-promising-numbers.md), [184](./decisions/184-t1-leaves-the-exempt-area-in-a-narrower-sense-the-case-study-meets-the-criteria-counted-from-the-excerpt-and-cofoundry-becomes-its-second-application.md)); T4–T6 zůstávají vyňaté (§9, oblast 6). Experimentální běh, referenční databáze s případovou studií, její schémata v databázi případových studií a protokol srovnání s LLM jsou rozhodnuté a stojí (rozh. [173](./decisions/173-the-experiment-run-judges-the-tools-artifact-through-the-foreign-path-and-measures-mapping-completeness-by-reading-the-artifact-back.md), [174](./decisions/174-the-reference-databases-of-the-experiments-are-three-by-role-and-the-case-study-of-t1-is-the-keycloak-excerpt-judged-to-the-third-level.md), [175](./decisions/175-the-comparison-with-a-language-model-is-a-protocol-over-the-foreign-path.md), [176](./decisions/176-the-schema-of-an-excerpted-project-is-an-excerpt-created-empty-in-the-case-study-database-and-the-case-study-runs-over-it-at-the-fourth-level.md); [`architecture.md`](./architecture.md) §6.2, *Experimentální běh*); záznamy běhů jsou v [`runs/`](./runs/README.md#popsané-běhy). Katalog SEDE má soudce (rozh. [257](./decisions/257-the-sede-judge-holds-the-queries-two-documented-runs-of-the-text-agree-on-and-names-the-others-as-left-out.md)). Srovnání nástroje s jazykovými modely (T4–T6) se vede ve složce [`experiments/`](../experiments/README.md) podle její metodiky; provedené změny nese její changelog, zde stojí jen práce, která ve složce zbývá.

#### Externí vstupy experimentů nemají řádky ani testovací dotazy
*Práce ve složce [`experiments/`](../experiments/README.md), bez rozhodnutí; změnu zapíše její changelog. Podklad: [kontrola obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md) a její [`inputs/`](../experiments/analyses/2026-12-28-content/inputs/). Požadavky T4–T6.*

Pět projektů populace `external` (vše kromě `jpetstore-MyBatis`) má prázdné tabulky a žádný testovací dotaz (`items`), takže „správně“ u nich znamená jen to, že framework překlad přijme. Kontrola obsahu řádky, dotazy i referenční SQL má a běh zdroje je potvrdil; ve vstupech nejsou.

Nová verze vstupů:

| Část | Co udělat |
|---|---|
| řádky a dotazy | převést do `fixture.sql`, `items` a `reference/` každého vstupu a znovu potvrdit během zdroje (`source-run`) |
| `keycloak-Hibernate` | opravit dvanáct pojmenovaných dotazů, které Hibernate odmítá: `link.USER_ID` a `m.GROUP_ID` jsou sloupce, ne atributy (`link.user.id`, `m.group.id`) |
| `cofoundry-EFCore` | přidat výčty `WorkFlowStatus` a `PublishStatusQuery` z téhož commitu projektu a porovnat výstup nástroje před změnou a po ní |
| čtyři dotazy `cofoundry-EFCore`, které vracejí celou entitu uvnitř řádku | soudci takový řádek neporovnají: buď je to naučit, nebo dotazy nechat bez testu a říct to v metodice |
| metodika a doklady | `METHODOLOGY.md` (3.1, 13), `NOTICE.md` vstupů, changelog, zkouška |

Prompt pak jmenuje každý dotaz s parametry a sloupci, takže nové běhy nad těmito projekty nejsou srovnatelné s dosavadními. Práce se proto vyplatí až před dalším během, který je zahrne. Dosavadní odpovědi jsou nad těmito řádky už posouzené.

#### Tabulka běhů v metodice experimentů jmenuje běhy, které nevznikly
*Rozhodnutí ve složce [`experiments/`](../experiments/README.md); změnu zapíše její changelog. Plán je v [`METHODOLOGY.md`](../experiments/METHODOLOGY.md#12-the-runs-of-version-2) 12, provedené běhy v jejím [`README.md`](../experiments/README.md#runs). Požadavky T4–T6.*

Tabulka oddílu 12 jmenuje pro hlavní, externí, benchmarkový a další běh tři modely přes `api-batch` (Claude Haiku 5.5, Claude Sonnet 5.5, Claude Fable 5.2), model druhého dodavatele přes `api` (GPT-6.2 Sol) a běh kanálů (Qwen3.5-9B na `local`, Claude Code, ručně OpenAI Codex a ChatGPT). Z těch tří modelů běžel přes `api-batch` jen Claude Haiku 5.5, běh kanálů verze 2 nevznikl a GPT-6.2 Sol přišel otevřeným balíčkem přes OpenAI Codex, ne přes `api`. Odstavec pod tabulkou říká, co vzniklo; tabulka sama se dál čte jako plán.

Je třeba rozhodnout, zda se zbylé běhy udělají, nebo zda je metodika vypustí. Pak tabulka jmenuje jen to, co běželo, a meze (oddíl 11) říkají, že čísla hlavního, externího a benchmarkového běhu jsou čísla jednoho modelu.

#### Pět položek běhu verze 1 nemá výsledek a řádky druhého dodavatele čekají
*Rozhodnutí ve složce [`experiments/`](../experiments/README.md); změnu zapíše její changelog. Pravidlo hodnocení je v [`METHODOLOGY.md`](../experiments/METHODOLOGY.md#63-outcome-of-an-item) 6.3. Požadavky T4–T6.*

V běhu [`2026-12-17-headline`](../experiments/runs/2026-12-17-headline/findings.md) četli dva hodnotitelé pět položek modelu Claude Haiku 5.5 různě a třetí je nečetl: `FindOrderTotals` a `FindTopLineValues` (`adversarial-model`, `no-schema`), `FindOrderCounts` dvakrát (`adversarial-tool`, po jednom pokusu v `schema` a v `no-schema`) a `FindOrdersSince` (`untranslatable`, `schema`). Jsou `unresolved` a nevstupují do podílu ohlášených ani tichých chyb. Manifest běhu [`2026-12-23-subscription`](../experiments/runs/2026-12-23-subscription/findings.md) vede 42 řádků varianty `few-shot` producenta `gpt-6-2-sol-subscription-xhigh` jako čekající; jeho pokusy dělal jiný člověk na jiném místě.

Je třeba rozhodnout, zda pět položek přečte člověk (`exp rate sheet --unresolved`), nebo zůstanou nerozhodnuté jako mez běhu verze 1, a zda se řádky `few-shot` udělají, nebo je `deviations` manifestu označí za neprovedené.

## Advisor

Advisor je sekundární cíl projektu (rozh. [171](./decisions/171-the-advisor-comes-after-the-experiments-if-time-remains.md)).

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

Testy oblasti drží jen to, že harness nenese připojení (rozh. [160](./decisions/160-credentials-are-in-no-generated-source-and-no-text-about-a-run-and-progress-has-the-grain-of-the-processing.md)) a že politika dává spuštění touž mez jako soudci (rozh. [146](./decisions/146-the-java-branch-measures-with-the-same-loop-in-its-own-container-and-an-execution-has-one-time-limit.md)). Nepokrývají P/Invoke do ILP solveru, stavbu harnessů ani `HarnessGenerationUtilities`, které z generovaného textu tahá názvy typů, jmenné prostory a `[Table]` regulárními výrazy a nullabilitu přepisuje textovou náhradou — právě to se nejsnáz rozejde s generátorem. Proto je oblast ze záruk vyňatá vcelku.

#### Advisor hlásí nedostupnost nativní knihovny až po odeslání běhu
*Práce. Podle rozh. [076](./decisions/076-java-wrappers-in-csharp-jvm-in-containers.md) je Advisor kontejnerový a build pro Windows nevzniká. Požadavky F15, S7.*

Mimo Linux a Docker chybí `libadvisor.so`; `AdvisorRunHandler` vrátí text `DllNotFoundException` až po vyplnění a odeslání formuláře (úvod obrazovky na kontejner upozorňuje předem). Aby obrazovka nedostupnost řekla místo běhu, potřebuje koncový bod „je Advisor na tomhle hostiteli k dispozici?" — malý, ale ve vyňaté oblasti.

#### Průběžný stav běhu Advisoru po buňkách
*Rozhodnutí, až Advisor vystoupí z vyňaté oblasti 1; zrnitost buňky vyslovilo rozh. [160](./decisions/160-credentials-are-in-no-generated-source-and-no-text-about-a-run-and-progress-has-the-grain-of-the-processing.md), proces na buňku rozh. [147](./decisions/147-a-cell-is-a-process-and-reports-the-cost-of-the-first-result-beside-the-steady-state.md). Požadavky S7, F15.*

Běh trvá minuty a skládá se z buněk (dotaz × kandidát); obrazovka ukazuje jen uplynulý čas a pevnou větu o čtyřech fázích (`advisor.js`). Dokud je oblast vyňatá, S7 průběh běhu nenárokuje. Je třeba zodpovědět, jak běh buňky hlásí: proudem řádků z jednoho požadavku (`/advisor/run` zůstává jedním voláním a klient čte tělo průběžně), nebo jako běh s vlastním identifikátorem a stavem, na který se obrazovka ptá.

## Užitečné, ne nutné

Prospělo by to, ale žádná věta záruk na tom nestojí a nic tím není blokované; značky pořadí položky nedostávají.

#### Trvalý identifikátor vydání
*Podklad: audit [2026-08-23](./audits/2026-08-23-post-release-1-1-0-audit.md), kap. 8.1, a [fair-software.eu](https://fair-software.eu/). Souvisí s rozh. [098](./decisions/098-the-number-is-decided-once-per-release.md) a [186](./decisions/186-the-build-environment-is-pinned-on-content-lock-files-image-digests-and-action-commits-moved-by-dependabot.md).*

Citaci nesou jen značka v gitu a `CITATION.cff`; z pěti doporučení fair-software.eu chybí záznam v registru. Rozhodnout, zda se fork cizího prototypu archivuje pod vlastním identifikátorem (kde a s jakým autorstvím — `LICENSE` nese dva držitele). Vedle registru, nebo místo něj, lze vydání označit hašem SHA-256 celého balíčku: identifikátor odvozený z obsahu ověří kdokoli bez registru a bez otázky autorství a může ho nést vydání, sám ale nikam nevede, takže dohledatelnost registru nenahradí. Vydání dnes balíček nemá (rozh. 098 vydává jen značku), takže je třeba určit, co se hašuje — archiv stromu značky je ze značky odvozený, vydávaný artefakt jako obraz aplikace by byl publikováním, při kterém se 098 nahrazuje — a zda má stejný haš vyjít i z nového sestavení, což předpokládá bajtově stejné sestavení, které rozh. [186](./decisions/186-the-build-environment-is-pinned-on-content-lock-files-image-digests-and-action-commits-moved-by-dependabot.md) nenárokuje: zámek a digesty připínají vstupy sestavení, ne jeho výstup.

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

Rozhodnutí se stavem `nahrazeno` (033, 055, 099, 124, 125, 127, 135, 213) citují komentáře kódu a frontendu i živé dokumenty jako podklad dnešního chování; čtenář dojde k platnému znění přes řetěz stavů. Je třeba rozhodnout, zda se cituje rozhodnutí, které volbu udělalo, nebo hlava řetězu nahrazení.

#### Výčet jako typ modelu
*Rozhodnutí. Dnešní stav rozh. [231](./decisions/231-a-property-typed-by-an-enumeration-is-written-as-the-scalar-its-column-holds-the-enumeration-is-not-carried.md); převod hodnoty rozh. [223](./decisions/223-a-value-conversion-of-a-property-is-a-fact-of-its-map-and-a-query-that-reads-the-property-is-refused.md). Požadavky F10, F11.*

Vlastnost typu výčet vychází skalárem uložené hodnoty a výčet se nenese. Rozšířením podmnožiny by byl výčet jako typ modelu: deklarace přenesená v témže jazyce a přeložená mezi C# a Javou, způsob uložení (číslo, pořadí, jméno členu) jako fakt vlastnosti a jeho zápis prostředkem každého cíle (`@Enumerated`, `EnumStringType`, `HasConversion`, u Dapperu a MyBatisu převod v dotazu). Je třeba rozhodnout, zda deklarace je nový druh artefaktu, jak se čte výčet z jiného sestavení a co s literálem výčtu v dotazu.

#### Jméno schématu a jména generátoru klíče jdou do mapování neoddělená
*Práce a rozhodnutí. Oddělování jmen tabulek, sloupců a schématu NHibernatu v [`architecture.md`](./architecture.md) §5 (jméno, které T-SQL čte jen oddělené); vzor odmítnutí tam, kde oddělený tvar není, rozh. [217](./decisions/217-what-the-host-of-native-sql-reads-inside-a-bracketed-name-goes-out-behind-its-escape-and-refuses-the-query-where-it-has-none.md). Požadavky F7, F9, F11.*

Jméno tabulky a sloupce, které T-SQL čte jen oddělené (klíčové slovo, jméno, které není identifikátorem), píše builder JPA do anotací jako oddělený identifikátor (`JpaDatabaseNames`) a builder NHibernatu do `hbm.xml` v obrácených apostrofech, NHibernate i schéma třídy a spojovací tabulky. Ostatní databázová jména týmž místem neprocházejí: v JPA `schema` v `@Table` a `@JoinTable`, `sequenceName` a `schema` v `@SequenceGenerator` a `table`, `schema`, `pkColumnName` a `valueColumnName` v `@TableGenerator`; v NHibernatu jméno sekvence a tabulky čítače v parametru generátoru. Entita ve schématu `Order` nebo s čítačem ve sloupci `Key` tak vyjde do JPA s holým jménem a bez záznamu. NHibernate 5.7.0 jméno sekvence v obrácených apostrofech oddělí, schéma, které sekvence bere od třídy, ale zapíše bez apostrofů neoddělené (`create sequence Order.[Line Key]`) a kvalifikované jméno `Sales.`Seq`` oddělení ztratí (`NHibernate/NHibernateDelimitedNameProviderTest`), takže sekvence ve schématu, které T-SQL čte jen oddělené, oddělený tvar nemá. Co s holým a co s odděleným jménem na těchto místech udělá Hibernate a EclipseLink v připnutých verzích, změřené není. Práce začíná měřením: schéma, sekvence a tabulka čítače s vyhrazenými jmény v `hibernate/ReservedSqlNameClaimsTest` a `eclipselink/ReservedSqlNameClaimsTest` javové sady, každý nad SQL, které implementace vygeneruje. Kde implementace oddělený tvar přijme, projde jméno týmž místem jako tabulka a sloupec, takže oddělování má jeden mechanismus pro každé databázové jméno; čtečka JPA oddělovače schématu odkládá už dnes. Kde ho nepřijme, je třeba rozhodnout, zda se entita odmítá záznamem `Failure`, který jméno jmenuje, jak to rozh. 217 dělá u nativního SQL.

#### Jméno sloupce stínového cizího klíče EF Core čtečka neodvodí
*Rozhodnutí. Poptávka dotazu v katalogu rozh. [262](./decisions/262-a-query-demands-the-foreign-key-columns-of-a-relation-it-joins-along-and-the-catalog-supplies-them-for-the-query-where-the-target-maps-no-foreign-key.md); konvenční navigace a sloupce cizího klíče v [`architecture.md`](./architecture.md) §5. Požadavky F1, F4, F10.*

Navigaci EF Core bez vlastnosti cizího klíče dává EF Core stínový sloupec jména `<navigace><klíč protistrany>` (`BuyerCustomerId`). Čtečka EF Core ho jako sloupec vztahu nečte, takže vztah zůstane bez párů a dotaz po něm do Dapperu a MyBatisu závisí na katalogu: s jediným cizím klíčem mezi tabulkami ho rozh. 262 doplní, se dvěma (kupující a plátce téže objednávky) či bez katalogu se join vypustí nebo dotaz odmítne. Konvenční jméno by oba případy rozhodlo ze zdroje. Je třeba změřit, jaké jméno EF Core 10 stínovému sloupci dá (včetně složeného klíče a navigace jen na straně kolekce), a rozhodnout, zda ho čtečka odvodí jako fakt zdroje, nebo zůstane u katalogu.

#### Soudce SEDE drží texty, které své řádky neurčují, a katalog dává jednomu dotazu za řadicí klíč celý řádek
*Práce. Zjištění [běhu SEDE 2026-12-19](./runs/2026-12-19-sede.md); pravidlo vynechání je rozh. [257](./decisions/257-the-sede-judge-holds-the-queries-two-documented-runs-of-the-text-agree-on-and-names-the-others-as-left-out.md), srovnání remíz rozh. [170](./decisions/170-rows-tied-on-the-ordering-key-compare-as-a-set-and-a-fiben-slice-gets-a-deciding-key.md). Požadavek T3.*

Tři texty vrátily jiné řádky, než drží `database/sede/judge.tsv`: `s435670` čte čas běhu, `s376556` seskupuje podle jména, jehož zápis kolace nerozliší, `s551084` řeže `TOP` na remíze. Podle rozh. 257 dostanou řádek „left out" s během, který rozdíl ukázal. Dotazu `s211745` dává `SampleData/Sede/queries.json` za řadicí klíč celý řádek, ačkoli text řadí podle `ViewCount`, takže sada srovnává i pořadí uvnitř remízy a hlásí rozdíl tří cílů; odvození klíče v `SedeImport` zřejmě nespojí nekvalifikovaný sloupec řazení s kvalifikovanou projekcí bez aliasu. Opravuje se v importu, ne v generovaném souboru, a týká se každého dotazu téhož tvaru.

#### Nárok o čtení dotazů stojí vedle tichých míst katalogu
*Rozhodnutí. Nárok je v sekci *Guarantees* kořenového [`README.md`](../README.md#guarantees) a v [`architecture.md`](./architecture.md) §9, tichá místa v [`subset.md`](./subset.md#213-tichá-místa) 2.13; že fakt má zaznít, ukládají rozh. [004](./decisions/004-unexpressible-facts-as-warnings.md) a [048](./decisions/048-a-fact-with-no-place-in-the-model-is-a-loss.md). Požadavky F7–F11, F13.*

Kanonický nárok říká, že žádný dotazový parser nevynechá konstrukci, kterou zná, beze slova, že dotaz, který by vrátil jinou množinu řádků, nevyjde, a že se nic neztratí tiše. Část 2.13 katalogu přitom vede místa, kde dotaz projde a záznam chybí nebo neřekne, že se liší řádky. Jedno z nich je čtení dotazu: `QueryFirstOrDefault` čte `DapperSqlQueryParser` jako `Query` ([položka níž](#dotaz-z-queryfirstordefault-vrátí-všechny-řádky)). [`traceability.md`](./traceability.md) to u dokladu říká, README a §9 ne.

Je třeba rozhodnout, zda nárok výjimku vysloví odkazem na část 2.13, nebo zůstane v dnešním znění a platit začne opravou tichých míst. Oprava mění nástroj, který složka [`experiments/`](../experiments/README.md) měří jako jednoho z producentů, takže běhy po ní nejsou srovnatelné s dosavadními.

#### Typ řádku, na který MyBatis výběr mapuje, dotaz nenese
*Rozhodnutí. Mez v [`subset.md`](./subset.md#23-jednotka-a-předání-dotazu) 2.3; netypovaný řádek projekce je rozh. [104](./decisions/104-a-projection-into-a-sql-target-materializes-as-an-untyped-row.md). Vstup [`jpetstore-MyBatis`](../experiments/inputs/external/jpetstore-MyBatis/), cíle Dapper, NHibernate, Hibernate a EclipseLink. Požadavky F8, F10, T1.*

`resultType` a `resultMap` příkazu parser zahodí se záznamem `Loss` a projekce vyjde jako netypovaný řádek. Hodnoty jsou všechny, tvar ne: sloupec `int` nad vlastností `boolean` vrátí `1` místo `true` (`getAccountByUsername`, `getAccountByUsernameAndPassword`) a tečkované aliasy (`"product.productId"`) přidají sloupce místo vnořeného objektu (`getItem`, `getItemListByProduct`). Zdroj řádek mapuje na třídu, konzument překladu dostane `Object[]`, v Dapperu `dynamic` z `Query` bez typu. Hodnotu `1` místo `true` vrací všechny čtyři cíle; sloupce navíc Hibernate, NHibernate a EclipseLink, řádek Dapperu se s referenčním shoduje.

Je třeba rozhodnout, zda dotaz typ řádku ponese a cíl podle něj řádek naplní, nebo aspoň převede hodnotu na typ vlastnosti, a zda záznam `Loss`, který slibuje tytéž řádky, na změnu typu hodnoty stačí. Předtím změřit volání `Query<T>` Dapperu. Do EF Core se tyto čtyři dotazy nedostanou, třída řádku je odmítne ([položka níž](#vlastnost-bez-nalezeného-sloupce-jde-do-mapování-pod-svým-jménem)).

#### Vlastnost bez nalezeného sloupce jde do mapování pod svým jménem
*Rozhodnutí. Které aliasy MyBatisu sloupec tvrdí, určuje rozh. [181](./decisions/181-an-alias-in-a-mybatis-select-with-a-result-type-states-the-column-of-the-property.md), mez je v [`subset.md`](./subset.md#22-mapování) 2.2; doplnění z katalogu v [`architecture.md`](./architecture.md) §5.2. Vstup [`jpetstore-MyBatis`](../experiments/inputs/external/jpetstore-MyBatis/), cíle Hibernate a NHibernate. Požadavky F6, F8, F11.*

`SUPPLIER AS supplierId` a `ATTR1 AS attribute1` stojí nad nekvalifikovaným sloupcem dvou a více tabulek, `QTY AS quantity` nad sloupcem jiné tabulky, takže alias sloupec netvrdí a katalog ho podle jména nenajde. Vlastnost pak vyjde nad sloupcem svého jména (`supplierId`, `attribute1`, `quantity`), který tabulka nemá. Nástroj to hlásí jako `Incompleteness` a framework mapování přijme, ale načtení entity `Item` skončí na serveru chybou „Invalid column name". Sloupec výsledku pod takovým aliasem nemá typ, takže do EF Core dotaz nevyjde: třída řádku `SqlQuery` ho odmítne s `Failure` ([`subset.md`](./subset.md#211-úniková-cesta-a-nativní-sql) 2.11) — `getItem`, `getItemListByProduct`, `getOrder` a `getOrdersByUsername`; z téhož důvodu a podle téže meze `getAccountByUsername`, `getAccountByUsernameAndPassword` a `getInventoryQuantity`, které čtou sloupec tabulky bez entity (`SIGNON`, `INVENTORY`).

Je třeba rozhodnout dvě věci: zda nekvalifikovaný sloupec pod aliasem přiřadí tabulce katalog, když ho má jediná z tabulek `FROM`, a co s vlastností, jejíž sloupec katalog v tabulce prokazatelně nenašel — nechat ji namapovanou, nebo ji z mapování vypustit se záznamem.

#### Cíl joinu HQL téhož jména jako alias dotazu kolem vyjde bez jmenného prostoru
*Práce; nejdřív změřit. Pravidlo zápisu jmen HQL je v [`architecture.md`](./architecture.md) §5 (*Jména entit, ne tabulky*), mez v [`subset.md`](./subset.md#211-úniková-cesta-a-nativní-sql) 2.11, fakt providera drží `NHibernate/NHibernateHqlProviderTest`. Vstup [`sede-s1083024-Dapper`](../experiments/inputs/benchmark/sede-s1083024-Dapper/), cíl NHibernate. Požadavky F10, F11.*

Dotaz, který čte tutéž tabulku bez aliasu v dotazu i v jeho poddotazu (`FROM Posts, PostTags, Tags WHERE Posts.Id IN (SELECT Posts.Id FROM Posts, PostTags, Tags …)`), vyjde do HQL s `cross join PostTags PostTags` v obou. V poddotazu je alias `PostTags` dotazu kolem v rozsahu, NHibernate 5.7.0 čte cíl joinu jako cestu z něj a dotaz odmítne („Path expected for join!"). Nástroj žádný záznam nevydá a artefakt neprojde třetí úrovní. `NHibernateHqlQueryVisitor` kvalifikuje cíl joinu jmenným prostorem jen proti aliasu jiného klíče, než má join sám, a alias dotazu kolem má klíč týž.

Je třeba změřit testem providera, zda NHibernate odmítá jen join poddotazu, nebo i join, jehož vlastní alias se hláskuje jako entita, a cíl kvalifikovat i tam (bez jmenného prostoru nativní SQL s `Fallback`, jako u ostatních poloh).

#### Kolekce téhož jména na dvou entitách spojí dotaz přes klíč té druhé
*Práce; nejdřív najít příčinu. Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Vstup [`chinook-EFCore`](../experiments/inputs/external/chinook-EFCore/) (`Track.GetByInvoiceId`), všechny cíle. Požadavky F4, F10.*

`Track` i `Invoice` mají kolekci `InvoiceLines` a každá jde přes jiný cizí klíč entity `InvoiceLine`. Dotaz `Tracks.Where(c => c.InvoiceLines.Any(o => o.InvoiceId == id))` vyjde s korelací `o.InvoiceId = c.Id` místo `o.TrackId = c.Id`: vrátí jiné skladby a žádný záznam to neříká.

Je třeba zjistit, zda klíče zamění už čtení konfigurace (`HasOne(…).WithMany(p => p.InvoiceLines)` dvakrát v jedné entitě), nebo až odvození párů v `LinqQueryParser`, opravit to a přidat test se dvěma kolekcemi téhož jména nad jednou entitou.

#### Reference nad nulovatelným cizím klíčem vyjde z EF Core jako povinná
*Práce; nejdřív změřit. Čtení nullability v [`architecture.md`](./architecture.md) §5. Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Vstup [`chinook-EFCore`](../experiments/inputs/external/chinook-EFCore/), cíl Hibernate. Požadavky F4, F9.*

`Employee.ReportsTo` je `int?`, navigace `Employee ReportsToNavigation` nemá otazník. Čtečka EF Core bere nullabilitu navigace z jejího typu, takže Hibernate dostane `@ManyToOne(optional = false)` a `@JoinColumn(nullable = false)`, připojí nadřízeného vnitřním joinem a načtení zaměstnance bez nadřízeného skončí `EntityNotFoundException`. Záznam o tom není. EF Core určuje povinnost vztahu podle vlastnosti cizího klíče a otazník čte jen tam, kde jsou nulovatelné reference zapnuté.

Je třeba změřit, co EF Core 10 tvrdí o vztahu s `int?` a navigací bez otazníku, se zapnutými i vypnutými nulovatelnými referencemi, a číst povinnost podle toho.

#### NHibernate dostane typ sloupce, který nesedí na typ vlastnosti
*Rozhodnutí. Doplnění z katalogu v [`architecture.md`](./architecture.md) §5.2; volba typu je v `DatabaseTypeConvertor`. Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Vstupy [`ambari-EclipseLink`](../experiments/inputs/external/ambari-EclipseLink/) a [`cofoundry-EFCore`](../experiments/inputs/external/cofoundry-EFCore/), cíl NHibernate. Požadavky F6, F9.*

Vlastnost `int` nad sloupcem `smallint` dostane `type="Int16"`, vlastnost `string` nad `char(1)` dostane `type="AnsiChar"`. NHibernate mapování přijme, ale první načtený řádek skončí `PropertyAccessException`, takže nad prázdnou tabulkou se chyba neukáže. Záznam říká jen, že typ dodal katalog.

Je třeba rozhodnout, co platí, když se typ sloupce a typ vlastnosti rozejdou: typ NHibernatu podle vlastnosti a typ sloupce v `sql-type`, nebo odmítnutí se záznamem. Test má načíst řádek, ne jen postavit továrnu.

#### EF Core bez schématu nepřečte sloupec užší než vlastnost
*Rozhodnutí. Doplnění z katalogu v [`architecture.md`](./architecture.md) §5.2; opačný případ, kdy katalog typ dodá, nese [položka o typu NHibernatu](#nhibernate-dostane-typ-sloupce-který-nesedí-na-typ-vlastnosti). Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Vstup [`ambari-EclipseLink`](../experiments/inputs/external/ambari-EclipseLink/) bez schématu, cíl EF Core. Požadavky F6, F9.*

Zdroj má `Integer enabled` nad sloupcem `smallint` a typ sloupce nikde neuvádí; EclipseLink číslo převede. Bez katalogu nástroj typ sloupce nezná a napíše `int` bez typu sloupce. EF Core model přijme, ale první načtený řádek skončí `InvalidCastException` („Unable to cast object of type 'System.Int16' to type 'System.Int32'“). Se schématem je překlad správný. Záznam říká jen obecně, že bez připojení chybějící fakta doplní konvence.

Je třeba rozhodnout, zda číselná vlastnost bez známého typu sloupce dostane do cíle, který typy nepřevádí, vlastní záznam, a změřit, které cíle to jsou.

#### Ze zdroje EF Core bez schématu EclipseLink uřízne mezery `char(n)` beze slova
*Práce. Mez podle rozh. [169](./decisions/169-a-fixed-width-value-is-the-value-sql-returns-in-every-target.md) ([`subset.md`](./subset.md#22-mapování) 2.2): pevnou šířku sloupce bez katalogu nástroj zná, jen když ji řekne zdroj. Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Vstup [`cofoundry-EFCore`](../experiments/inputs/external/cofoundry-EFCore/) bez schématu, cíl EclipseLink. Požadavky F6, F9.*

Hodnota se vrátí bez koncových mezer, tedy jiná než ve zdroji, a dotaz neskončí chybou. Ze zdroje Dapper a MyBatis to předem řekne `Incompleteness` se jmény textových sloupců bez typu (`ReportUntypedText`). Ze zdroje EF Core ne, ačkoli typ stejně chybí: šířku říká vlastní metoda projektu `IsCharType(3)`, jejíž definici vstup nemá, nebo ji neříká nic (`HasMaxLength(6)` nad `char(6)`, cizí klíč bez konfigurace). U `IsCharType` stojí jen `Loss`, že volání vypadlo.

Je třeba, aby stejný `Incompleteness` dostaly i textové sloupce EF Core, jejichž volání určující typ vypadlo, a zvážit ho u sloupců, kde typ dává jen konvence.

#### Dotaz do Dapperu nechá prázdné vlastnosti, které se jmenují jinak než sloupec
*Rozhodnutí. Alias ve volání čte rozh. [131](./decisions/131-a-column-alias-in-a-typed-dapper-call-states-the-column-of-the-property.md). Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Vstupy [`keycloak-Hibernate`](../experiments/inputs/external/keycloak-Hibernate/) a [`ambari-EclipseLink`](../experiments/inputs/external/ambari-EclipseLink/), cíl Dapper. Požadavky F7, F10.*

Dotaz na celou entitu vyjde jako `SELECT *` do třídy, jejíž vlastnosti se jmenují jinak než sloupce (`clientId` nad `CLIENT_ID`). Dapper je ve výchozím nastavení nespojí a vlastnost zůstane na `null`, `false` nebo `0`, bez chyby. Záznam `Loss` u vlastnosti říká, že cíl jméno sloupce nevyjádří; že hodnota nepřijde, neříká a u dotazu nestojí nic.

Je třeba rozhodnout, zda dotaz takové entity vypíše sloupce s aliasy podle vlastností (tvar, který nástroj ze zdroje Dapper sám čte), nebo zůstane u `*` se záznamem u dotazu.

#### Dotaz z `QueryFirstOrDefault` vrátí všechny řádky
*Práce. Metody LINQ na jeden řádek čte rozh. [103](./decisions/103-a-query-expression-is-read-as-its-rewrite-and-a-single-row-terminal-as-a-slice.md) jako výřez ([`subset.md`](./subset.md#27-poddotazy-množinové-operace-a-stránkování) 2.7). Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Vstup [`chinook-Dapper`](../experiments/inputs/external/chinook-Dapper/) (`Employee.GetReportsTo`), všechny cíle. Požadavek F10.*

`First` a `FirstOrDefault` z LINQ nástroj čte jako výřez jednoho řádku a hlásí `Convention`. `QueryFirst`, `QueryFirstOrDefault` a jejich asynchronní podoby čte `DapperSqlQueryParser` stejně jako `Query`: překlad vrátí všechny řádky a nic neřekne.

Je třeba číst je jako výřez jednoho řádku i se záznamem; text se `TOP` nebo `OFFSET` svůj výřez už má. U `QuerySingle` platí totéž co u `Single`: druhý řádek překlad nekontroluje.

#### Prázdný seznam v parametru skončí v MyBatisu a v HQL NHibernatu chybou
*Rozhodnutí. Prázdný výčet v textu dotazu nástroj odmítá ([`subset.md`](./subset.md#25-like-distinct-a-výčet-hodnot) 2.5), prázdná hodnota parametru je věc běhu. Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Vstupy [`ambari-EclipseLink`](../experiments/inputs/external/ambari-EclipseLink/), [`keycloak-Hibernate`](../experiments/inputs/external/keycloak-Hibernate/) a [`cofoundry-EFCore`](../experiments/inputs/external/cofoundry-EFCore/). Požadavky F10, F11.*

Zdroj v EF Core, Hibernatu a EclipseLinku vrátí nad prázdným seznamem žádný řádek. `<foreach>` MyBatisu z něj napíše `IN` bez závorky a NHibernate 5.7.0 hlásí „An empty parameter-list generates wrong SQL“. Druhý tvar NHibernatu (LINQ) prázdný seznam zvládne. Záznam o tom není.

Je třeba rozhodnout, zda MyBatis dostane větev pro prázdný seznam a HQL podmínku v metodě, nebo zda to bude vyslovená mez se záznamem.

#### Parametr s hodnotou `null` najde v LINQ řádky, které zdroj nenajde
*Rozhodnutí. Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Vstupy [`keycloak-Hibernate`](../experiments/inputs/external/keycloak-Hibernate/) a [`ambari-EclipseLink`](../experiments/inputs/external/ambari-EclipseLink/), cíle EF Core a NHibernate (LINQ). Požadavky F10, F11.*

Porovnání `sloupec = :parametr` s hodnotou `null` nenajde v SQL, HQL ani JPQL nic. V cíli LINQ se z něj stane `IS NULL` a dotaz vrátí řádky, které ve sloupci hodnotu nemají. Parametr metody je přitom deklarovaný jako nenulovatelný, takže `null` do ní pošle jen ten, kdo přehlédne varování. Oba tvary NHibernatu (HQL a LINQ) pak vracejí různé řádky. Záznam o tom není.

Je třeba rozhodnout, zda porovnání nad nulovatelným sloupcem dostane test parametru (`p != null && x.Sloupec == p`), nebo zda nenulovatelná deklarace stačí a rozdíl bude vyslovená mez.

#### Schéma z katalogu se do textu SQL nedostane
*Rozhodnutí. Zjištění [kontroly obsahu externích projektů](../experiments/analyses/2026-12-28-content/findings.md). Cíle Dapper a MyBatis u každého vstupu, který schéma nepíše; nativní SQL do Hibernatu, vstup [`chinook-Dapper`](../experiments/inputs/external/chinook-Dapper/). Požadavky F6, F7.*

Když zdroj schéma tabulky nejmenuje a dodá ho katalog, do mapování EF Core, NHibernatu, Hibernatu a EclipseLinku se zapíše. Text SQL v Dapperu, v MyBatisu a v nativním dotazu nese jméno tabulky tak, jak ho má zdroj. Pod přihlášením s jiným výchozím schématem končí dotaz chybou „Invalid object name“. Záznam o tom není.

Je třeba rozhodnout, zda text dostane schéma z katalogu (pak platí i tam, kde si zdroj schéma záměrně nechal na připojení), nebo zůstane, jak stál, se záznamem u dotazu.

#### Drobné nesrovnalosti v dokumentaci, v záznamech a ve složce experimentů
*Práce, u označených řádků rozhodnutí. Řádky spolu nesouvisejí a každý se škrtá sám; řádky složky [`experiments/`](../experiments/README.md) zapíše po změně její changelog.*

| Místo | Stav | Co udělat |
|---|---|---|
| [`README.md`](../README.md#guarantees), *Guarantees*, F10 | chybí mez, kterou říká [`architecture.md`](./architecture.md) §9 a [`traceability.md`](./traceability.md): Dapper → Hibernate a EclipseLink a MyBatis → NHibernate předají bez katalogu jen dotaz | doplnit do kanonického znění |
| [*Mimo rozsah*](#mimo-rozsah), poslední odrážka | srovnání nástroje s LLM v parsování ORM z většího kódu je psané jako úkol a necituje rozhodnutí | rozhodnutí: vymezení mimo rozsah, nebo položka s popisem |
| anotace poslední značky | jeden řádek; [`README.md`](../README.md#versioning-and-releases) slibuje, že anotace říká změny tvaru artefaktu a kontraktu REST, a nepovinné pole `wholeFiles` požadavku v ní jménem není (rozh. [267](./decisions/267-a-query-leaves-as-a-bare-method-and-as-a-whole-source-file-when-the-request-asks-for-one.md)) | značka se nehýbe; rozhodnutí, zda větu README zúžit |
| [`runs/`](./runs/README.md#popsané-běhy) | poslední popsané běhy SEDE, FIBEN a experimentální běh stojí nad staršími verzemi než poslední značka; metodika je žádá za verzi nebo zásadní změnu | spustit je jménem, nebo v přehledu říct, na kterém běhu poslední značka stojí |
| [`decisions/README.md`](./decisions/README.md) | rejstřík u části rozhodnutí zkracuje stav nebo titulek proti hlavičce souboru; u rozh. 257 má titulek delší než soubor | sjednotit, plné znění nese rejstřík i hlavička |
| [`architecture.md`](./architecture.md) | délka několikanásobně přes stav po zkrácení živých dokumentů | zkrátit na tabulky a odkazy na rozhodnutí, bez přečíslování oddílů |
| `experiments/producers/*.json`, pole `note` | zastaralé poznámky: že souborem neodešel požadavek, že `measuredContext` je prázdný, že 30 W je odhad | ověřit, že `note` nevstupuje do porovnání požadavku s nastavením producenta, a opravit |
| [`experiments/drivers/README.md`](../experiments/drivers/README.md), *What the runs cost* | naměřené běhy jsou dlouhé odrážky a nesou jediný záznam podílů oken využití | převést na tabulku běh × producent |
| [`experiments/REPRODUCING.md`](../experiments/REPRODUCING.md), kontrola 1 | posouzení běhu protokolu 1 jeho vlastním stromem soudce nad složkou běhu z nejnovějšího commitu nebylo vyzkoušeno | vyzkoušet, nebo to v textu říct |
| `findings.md` běhů `2027-01-01-batch-headline`, `2026-12-31-batch-tools` a `2027-01-01-batch-tools-attempts` | čtyři částky jsou zaokrouhlené o cent jinak, než dává součet účtu (4.96, 3.44, 7.90 a 10.21 USD) | opravit podle `attempts.tsv` |
| `deviations` běhů `2026-12-27-subscription-effort` a `2026-12-27-subscription-caution` | „no person read" nazývají odchylkou od 6.3, kterou podle dnešního znění není | rozhodnutí, zda záznam přepsat, nebo ho nechat ve znění dne běhu |
| `exp rate export` | vypíše i položky pod 3. stupněm, které se podle 6.3 nehodnotí | zúžit na položky se stavem `differs` |
| `experiments/drivers/` | nemá `global.json`, takže se sestaví nejnovějším SDK stroje, zatímco nástroj je připnutý na .NET 10 | připnout SDK, nebo to říct v *Setting up a machine* |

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
- **Klíč `sede:` v cestě cizího artefaktu** — katalog SEDE zůstává mírou nástroje; cesta cizího artefaktu ani experimentální běh jeho klíč nedostávají (rozh. [257](./decisions/257-the-sede-judge-holds-the-queries-two-documented-runs-of-the-text-agree-on-and-names-the-others-as-left-out.md)).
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
- **Porovnání nástroje s LLM v parsování ORM z většího kódu** — nástroj z kódu parsuje jen části týkající se ORM. LLM umí zpracovat celý kód. Porovnat, jestli LLM vybere stejné části jako nástroj.
