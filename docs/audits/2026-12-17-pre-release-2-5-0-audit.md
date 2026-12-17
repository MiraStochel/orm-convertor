# Revize celého repozitáře před vydáním 2.5.0, 2026-12-17

Revize jedné otázky: **je strom, který má nést značku `2.5.0` a který změří experimenty, soudržný — okolí nástroje, rejstříky a záznamy, živé dokumenty proti kódu, složka `experiments/` a obě sady?** Postup je týž jako u revize [2026-11-13](2026-11-13-pre-release-2-4-1-audit.md): mechanické kontroly skriptem nad celým repozitářem (relativní odkazy a kotvy všech sledovaných souborů Markdown, hlavičky rozhodnutí proti rejstříku) a pět řezů čtených proti kódu, každý nález ověřený na citovaných řádcích, než byl zapsán.

Nálezy jsou číslované po kapitolách a označené závažností — **závažné**, **drobné**. Kritický nález revize nemá. U každého stojí, co se s ním stalo: *opraveno* v téže změně, *ponecháno* s důvodem, nebo *položka* v [`open-items.md`](../open-items.md).

## Zafixované verze a stav, ke kterému revize platí

Pracovní kopie na MIS3, commit **`46ace7b`** s nezapsanou prací téhož dne: rozh. [260](../decisions/260-jpql-writes-a-decimal-literal-as-its-conversion-into-the-decimal-t-sql-types-it-as.md)–263, producenti a doplnění metodiky ve složce `experiments/`, opravy z této revize a příprava vydání `2.5.0` (číslo verze, rozsahy verzí vlastních projektů v zámcích, snímek `openapi.json`). Poslední značka je `2.4.2`. Připnuté verze frameworků v [`architecture.md`](../architecture.md) §1 souhlasí s `Directory.Packages.props`, `global.json`, `JavaTests/pom.xml`, s obrazy obou Dockerfilů a compose a s připnutými verzemi soudců ve složce `experiments/`.

---

## 1. Okolí nástroje: README, stránky, sestavení

### 1.1 Srovnání s jazykovým modelem popsané jako běžící postup sady — závažné

`ORMConvertor/README.md` (tři oddíly o jazykovém modelu), [`architecture.md`](../architecture.md) §6.2, řádky T4 a T5 v [`traceability.md`](../traceability.md) a druh běhu *srovnání s jazykovým modelem* v [`runs/README.md`](../runs/README.md) popisovaly kanály sady jako platný postup srovnání, se „silným modelem T4", s čtyřmi záznamy `*-llm.md` jako stojícími výsledky a s odkazem na otevřenou položku, která neexistuje. Srovnání vede složka `experiments/` a ty čtyři běhy tam platí za předběžné. *Opraveno* na všech čtyřech místech: kanály jsou ovladače této sady, srovnání samo je ve složce `experiments/`, běhy jsou předběžné; §9, oblast 6, říká totéž.

### 1.2 Prezentace ve sledovaných souborech — závažné

`docs/prezentace.pdf` byl sledovaný od commitu, který přidal složku `experiments/`, bez řádku v [`docs/README.md`](../README.md) a bez jediného odkazu; prezentace do repozitáře nepatří. *Opraveno:* soubor je ze sledovaných vyjmut.

### 1.3 Věty, kterým kód či jiný dokument odporuje — drobné

Všechny *opraveno*:

- kořenové README, *Guarantees*, a §9: „jednotka data mimo rok až sekundu se nečte" — čtou se i čtvrtletí, týden a milisekunda (rozh. 247);
- kořenové README a §9: testovací sadou T1 byly katalogy LDBC a FIBEN, ač rozh. 208 a `traceability.md` jmenují i SEDE;
- §9, oblast 2, nejmenovala vlastnost nad `formula` a dotaz nad entitou mapovanou na dotaz (rozh. 230), které README jmenuje;
- kořenové README: tabulka struktury bez složky `experiments/`; javová sada „odmítne sestavení", ač `SuiteSizeTest` selže v běhu; sestavení stahuje datové sady „od vydavatelů", ač se ptá nejdřív vydání `data_sets`; výčet čtyř položek oblasti *Useful, not required* proti delšímu seznamu;
- `ORMConvertor/README.md`: „Last verified against the code: 2026-10-18"; načtení `LdbcSnb` „asi za 40 s" proti „asi 5 minutám" o sedm řádků výš; soudce SEDE „jakmile ho doložený běh vyrobí", ač ho rozh. 257 má; totéž v komentáři `database.Dockerfile` a v řádku stránky `sede.html` v §6.3;
- stránky: `fiben.html` „tři databáze" (jsou čtyři), `sede.html` datum běhu 2026-11-09 proti záznamu 2026-11-08, `ldbc.html` s historií dřívějšího přehrání, `index.html` a `advisor.html` se slovem „today";
- [`docs/README.md`](../README.md): „jediný živý dokument mimo `docs/`" a výčet zmraženého bez zprávy o projektu;
- komentář pracovního postupu CI s větou o tom, jak se pokrytí četlo dřív; katalog SEDE bez řádků původu pro `database/sede/*`.

### 1.4 Spustitelný příznak a řádkování — drobné

`ORMConvertor/foreign-run.sh` neměl v gitu spustitelný příznak, ač ho manuál spouští jako `./foreign-run.sh`. *Opraveno.* Pracovní kopie měla část sledovaných souborů s LF místo CRLF (git ukládá LF, v repozitáři chyba není); *opraveno* znormalizováním změněných souborů.

### 1.5 Ponecháno

- `benchmarks/Dockerfile` má obraz bez digestu: zděděné benchmarky stojí mimo rozh. 186 a v CI neběží.
- Dvě věty stránky `fiben.html` vysvětlují, čím se dnešní překlad liší od čísel doloženého běhu; bez nich by čísla běhu odporovala nástroji.

---

## 2. Rozhodnutí, rejstřík, otevřené položky a záznamy

### 2.1 Odkaz na neexistující soubor ve zmraženém rozhodnutí — drobné

Rozh. 240 odkazovalo v poli *Podklad* na neexistující soubor rozhodnutí 112. *Opraveno* jen cílem odkazu; oprava je zapsaná v [`README`](README.md) auditů, *Opravy zmražených souborů*.

### 2.2 Rejstřík — drobné

Řádek rozh. 239 neměl sloupec požadavků. *Opraveno.* Sedm titulků rejstříku (107, 121, 122, 129, 133, 177, 257) říká víc než hlavička souboru; *ponecháno* — hlavičky jsou zmražené a rejstřík nic neříká jinak, jen šířeji. Ostatní rozdíly, které skript hlásí, jsou záměrná zkrácení stavu s číslem nahrazující části.

### 2.3 `open-items.md` s plánem a termíny — drobné

Tři věty říkaly, co přijde na řadu po čem a co „až na konci vývoje", a jedna jmenovala první záznam experimentálního běhu jako poslední. *Opraveno:* úvod Advisoru cituje rozh. 171, věty o pořadí jsou pryč, odstavec experimentů odkazuje na přehled běhů.

### 2.4 Přehled auditů — drobné

Řádek revize 2026-10-18 jmenoval položky, které v `open-items.md` už nejsou. *Opraveno.*

### 2.5 Nová rozhodnutí 260–262 — drobné

Hlavičky, stavba, délka jmen souborů, řádky rejstříku a citované testy souhlasí. Tři nálezy:

- rozh. 262 říkalo „žádný wrapper se nemění", ač čtečka HQL ve wrapperu NHibernatu dostala volání poptávky — *opraveno* ve znění;
- rozh. 260 jmenuje mezi změřenými variantami příponu `bd` Hibernatu, kterou žádný test nedržel — *opraveno* testem v `hibernate/DecimalLiteralClaimsTest`;
- rozh. 261 tvrdí, že cizí klíč jiné tabulky se s dodaným identifikátorem páruje jako s primárním klíčem, a žádný test to nedržel — *opraveno* případem v `Catalog/UniqueKeyIdentifierTest`.

---

## 3. Živé dokumenty proti kódu

### 3.1 `architecture.md` mimo §5

Všechny *opraveno*, není-li řečeno jinak:

- §9 nesla větu „Poslední vydání je `2.4.2`", ač §1 říká, že číslo nese jen `Directory.Build.props` — věta je pryč (drobné);
- §4.1 neměla `PropertyMap.ValueConversion` (rozh. 223) ani `EntityMap.RowFilter` (rozh. 222, 225) a výčet funkcí v §4.4 neměl `IsNull` (rozh. 252) (drobné);
- §2: `OrmConvertor` závisí i na `JakartaPersistence`; §6.5: typ obsahu na vstupu má šest jazykových hodnot, ne dvě (drobné);
- §7: vývojový diagram `Build()` bez `ReportTrimmedReads`, tabulka plnění bez pěti metod; §6.3: rozh. 137 v jedné buňce dvakrát; §1: věta o `System.Security.Cryptography.Pkcs` vedle každé reference `Microsoft.Data.SqlClient` (drobné);
- počty, které další změna posune: počet projektů řešení slovy, stavy dotazů katalogu LDBC, a historie šablon promptů, které žádný běh nepoužil (drobné).

*Ponecháno:* diagram fází v §4.3 je pojmový a kroky `PlaceEnumerations` a `ReportStated*` nese diagram §7; věty §9 o tom, že čísla oblastí 3 a 4 se znovu nepoužijí, vysvětlují mezeru v číslování.

### 3.2 `architecture.md` §5 a `subset.md`

Všechny *opraveno*:

- §5.2: čtečka katalogu „čtyřmi dotazy" a o pár slov dál „každý z pěti dotazů" — jsou čtyři a sonda spojovacích tabulek (drobné);
- `subset.md` 2.13 neznala dvě tichá místa desetinné aritmetiky, která vedou nové otevřené položky (závažné: hodnota se liší beze slova);
- `subset.md` 2.6 neříkala, že LINQ nerozresolvovanou cestu v projekci vypustí s `Loss`; řádek o převodech neznal převody, které zapisovač JPQL sám píše a čtečka čte zpět (rozh. 161, 260) (drobné);
- „jako dosud" na třech místech §5 (drobné).

*Ponecháno:* „`QueryFeature` má 18 hodnot" a „(Dapper 13, MyBatis 9)" — obě čísla dnes souhlasí s kódem a stojí u výčtu, který odstavec hned vypisuje.

### 3.3 Kód — drobné

`Relation.Name` byl veřejný člen, který nikdo neplnil ani nečetl; komentář v `Advisor/ilp.c` jmenoval jiný rozměr pole, než jaký pole má; komentář v `QueryFunction.cs` vyprávěl historii. *Opraveno.*

---

## 4. Složka `experiments/`

### 4.1 Vstupy bez data zveřejnění a běh bez hranice trénovacích dat — závažné

Metodika (3.4) dělí výsledky podle toho, zda byl vstup veřejný před hranicí trénovacích dat modelu. Žádný z ručně psaných vstupů tří záludných populací datum zveřejnění nenesl, ač všechny jsou ve veřejném repozitáři, a hranici modelu nenesl žádný soubor producenta, manifest běhu ani souhrn. *Opraveno:* vstupy nesou datum commitu, který je zveřejnil, producent nese `trainingCutoff`, běh ho přebírá a souhrn má tabulku správnosti před hranicí a po ní.

### 4.2 Lokální model proti pravidlu nastavení — závažné

Soubor producenta lokálního modelu vypínal uvažování, ač metodika (9) žádá výchozí nastavení a přehled předběžných běhů totéž vede jako slabinu pilotu. *Opraveno:* model běží s výchozím nastavením.

### 4.3 Buňky, které se do kontextu modelu nevejdou — závažné

Metodika slibuje lokálnímu modelu jen buňky, které jeho kontext pojme, ale nic je nevylučovalo: požadavky by selhaly a ovladač by se po třech selháních zastavil. *Opraveno:* producent může uvést nejdelší prompt, který bere; delší buňky nedostanou řádek a manifest běhu je jmenuje — totéž pravidlo jako u varianty `tools`.

### 4.4 Tři vstupy bez špatného překladu — závažné

Tři vstupy populace `adversarial-tool` neměly odpověď, která by ukázala, že data rozliší správný překlad od typického špatného (metodika 3.2). *Opraveno:* odpovědi jsou napsané a souzené; každá vrací jiné řádky nebo selže tam, kde to popis vstupu říká.

### 4.5 Drobnosti — drobné

Všechny *opraveno*: `PACKAGE.md` za kódem (sloupce ledgeru, složka `driver/`, kterou nic nepíše); import balíčku bral kanál z ledgeru obsluhy místo z producenta; ceník neuměl druhé pásmo ceny podle délky promptu; odkazy na oddíl 10 tam, kde jde o 10.1; čtyři nepopsané volby příkazů; seznamy buněk a balíčky psané do míst, která git nedrží ani neignoruje; český řetězec v testu; projekty ovladačů bez zámku balíčků.

*Ponecháno:* záznam changelogu z 2026-12-15 jmenuje jiný commit než pozdější záznam o téže věci — je to zapsaná historie.

### 4.6 Co vynesla kontrola členství populace `adversarial-tool` — závažné

Nástroj ze stromu této revize prošel všechny buňky tří záludných populací v obou variantách. Dvě položky, které nově překládá v obou variantách, přešly do populace `adversarial-model`. Javový soudce přitom odpovědi MyBatisu s více holými metodami, z nichž každá má mapper dokument se jmenným prostorem vlastního rozhraní, po normalizaci neuznal: metodu balil do rozhraní pojmenovaného po souboru, takže příkaz zůstal nenavázaný a nespustil se. *Opraveno:* oprava obálky bere rozhraní z mapper dokumentu odpovědi; uložené stavy všech vstupů s javovým cílem drží.

---

## 5. Obě sady — bez nálezu

Každý přeskočený test říká důvod, žádný test není bez tvrzení, žádný zakomentovaný; žádný pracovní ani ladicí soubor není sledovaný; každá tabulka vytvořená ve sdíleném schématu se ruší; každá třída, kterou dokumentace jmenuje, existuje, a každé číslo rozhodnutí citované v kódu existuje.

## 6. Co drželo — bez nálezu

- Stav každého požadavku F1–F15, S1–S7, T1–T7 je týž v README (*Guarantees*), v §9 a v `traceability.md`.
- Seznam projektů v kroku obnovy Dockerfilu odpovídá řešení; služby, profily a proměnné compose odpovídají manuálu; úlohy CI odpovídají popisu.
- Koncové body v `Endpoints.cs`, cesty `openapi.json`, tabulka manuálu a `js/api.js` souhlasí.
- S1 drží: žádný wrapper neodkazuje na `DatabaseCatalog`, orchestrace zná wrappery jen přes rozhraní; `Relation` je jen na `EntityMap`; `Build()` běží v pořadí §7.
- Každý soubor záznamu běhu má řádek přehledu se souhlasným commitem; přehled auditů jmenuje každý audit.
- Ve složce `experiments/`: počty vstupů a položek proti složkám, připnuté verze napříč soudci, žádné jméno nástroje v šabloně, žádný přístupový údaj, cesta uživatele ani adresa v souborech producentů.
- Relativní odkazy a kotvy sledovaných souborů Markdown: jediný chybný odkaz je 2.1.

## 7. Co bylo ověřeno spuštěním

Viz řádek vydání `2.5.0` v přehledu běhů ([`runs/README.md`](../runs/README.md#velikost-sady-a-pokrytí)): obě sady v zafixovaném prostředí nad stromem této revize. Testy ovladačů a obou soudců složky `experiments/` a kontrola uložených stavů jejích vstupů běžely na hostiteli.

## 8. Co z revize plyne

### Opravy, provedené v téže změně

Vše označené *opraveno* výš.

### Potřebná rozhodnutí a práce

Do [`open-items.md`](../open-items.md) vzešly položky o konstantě se zlomkem mezi JPA a SQL, o měřítku průměru nad výrazem a o jménu sloupce stínového cizího klíče EF Core; žádnou z nich nenašla revize čtením, všechny vynesla měření rozh. 260–262.
