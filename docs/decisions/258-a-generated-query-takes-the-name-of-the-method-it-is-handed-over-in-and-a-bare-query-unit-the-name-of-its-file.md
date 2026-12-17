# 258 — Vygenerovaný dotaz nese jméno metody, ve které ho kód předává, a dotaz holé dotazové jednotky jméno jejího souboru; jméno, které dal nástroj, je ve výstupu jedinečné

Datum: 2026-12-16
Stav: platí; nahrazuje jméno dotazu v kódu rozh. 109, jméno dotazů holé jednotky rozh. 108 a větu, že ze jména jednotky se nic neodvozuje, rozh. 066 a 111; větu, že jméno frameworku se nemění a jeho jedinečnost je věcí zdroje, u jména, které framework drží jedinečné jen ve jmenném prostoru, nahrazuje 263
Požadavky: F7–F10, F11, F14, S2, S6, S7
Podklad: rozhodnutí [028](028-assembly-name-is-not-ours-to-invent.md), [040](040-boundary-of-the-handed-over-artifact.md), [066](066-records-attributed-to-the-input-unit.md), [081](081-a-unit-may-be-a-mapping-and-a-query-at-once.md), [108](108-a-sql-unit-carries-a-query-per-select-numbered-by-position.md), [109](109-a-code-unit-carries-every-query-it-hands-over.md), [111](111-a-unit-is-a-whole-source-file-that-declares-only-its-language.md) a [003](003-one-shot-migration.md); srovnání nástroje s jazykovými modely z 2026-12-16, jehož soudce hledá dotaz výstupu podle jména dotazu ve zdroji

## Kontext

Jméno vygenerované metody dnes určují tři pravidla. Dotaz, který pojmenoval framework zdroje (`<select id>`, `@NamedQuery(name)`, `<query name>`), nese jeho jméno (rozh. 081). Jednotka, jejíž dotazy nepojmenoval nikdo — holý skript SQL, holé HQL a JPQL, kód, který dotaz předává —, dává jedinému dotazu pevné jméno `Query` (`query` v Javě) a několika dotazům pořadí v textu, `Query01`, `Query02` (rozh. 108 a 109). Rozhodnutí 109 jméno metody, ve které kód dotaz předává, výslovně zamítlo (varianta 3) a rozhodnutí 066 a 111 řekla o jménu jednotky, že je to popisek, ze kterého server nic neodvozuje.

V praxi to znamená, že výstup převodu projektu nejmenuje dotazy tak, jak je zná uživatel. Repozitář s metodami `FindCheapProducts`, `FindRichCustomers` a dalšími čtyřmi vydá metody `Query01` až `Query06`; tři soubory `FindA.jpql`, `FindB.jpql` a `FindC.jpql` vydají tři metody `query`. Kdo výstup vkládá do projektu, musí každou metodu otevřít, poznat dotaz podle textu a přejmenovat ji ručně — u šesti dotazů otravné, u stovky (S3 počítá s projektem o sto dotazech) práce na hodinu. Srovnání nástroje s jazykovými modely, které soudí výstup po dotazech, nenašlo v artefaktu nástroje ani jeden dotaz, protože jeho soudce dotaz hledá jménem ze zdroje — stejně jako ho hledá konzument.

Tři důvody, kterými 109 jméno metody zamítlo, jsme proto znovu zvážili:

| Důvod rozh. 109 | Jak ho vidíme dnes |
|---|---|
| jméno metody není jméno dotazu, je to fakt aplikace, a vygenerovaná metoda by tvrdila, že metodu uživatele nahrazuje | jméno je identifikátor, který uživatel napsal do vstupu, a podle kritéria rozh. 040 je faktem zdroje: s projektem, který výstup přeloží, se nemění. Vygenerovaná metoda jím netvrdí, že nahrazuje tělo metody uživatele, ale říká, *odkud* dotaz pochází — tutéž informaci, kterou dnes nese jen pořadové číslo, jen ve tvaru, v jakém ji uživatel hledá |
| jméno není vždy k mání, takže vedle něj musí stát druhé pravidlo | druhé pravidlo stojí i dnes — jména frameworku vedle pořadí — a pořadí zůstává tam, kde metoda není: jedno schéma s jasnou předností, ne dvě soupeřící |
| buď se přejmenuje každý dnešní artefakt, nebo jméno závisí na sousedovi | přejmenujeme každý — je to jednorázový přepis bez přechodného období (rozh. 003); jméno pak na sousedovi nezávisí |

## Zvažované varianty

### 1 — Ponechat `Query` a pořadí

Nic nestojí a S2 drží. Zamítáme: výstup, ve kterém uživatel nenajde svůj dotaz bez čtení každého textu, je proti S7 (základní scénář bez ručních mezikroků) a F14 (dávkový vstup, výstup po souborech) a záznamy, které dotaz jmenují pořadím, jsou proti S6 hůř dohledatelné. Soudce srovnání, který výstup čte jako konzument, ukázal, že to není kosmetika.

### 2 — Ponechat jména a vedle artefaktů vrátit mapu jmen

Odpověď by vedle artefaktů nesla tabulku *vygenerovaná metoda → jednotka, metoda zdroje, pořadí*. Artefakty se nemění, nic se nepřejmenovává, informace je strojově čitelná. Zamítáme: rozšiřuje kontrakt API o druhý kanál, který konzument musí znát, aby artefakt použil, a vkládá do projektu dál `Query01` — přejmenování zůstává na něm. Hranice předávaného artefaktu (rozh. 040) mluví proti: fakt zdroje patří do artefaktu, ne vedle něj. Záznamy navíc dotaz jmenují polem `Query` už dnes; mapa by jen opakovala, co může nést jméno samo.

### 3 — Jméno metody jen tam, kde jednotka nese víc dotazů

Jediný dotaz by zůstal `Query`, ostatní by dostaly jméno své metody. Méně změněných artefaktů. Zamítáme z důvodu, který uvedlo už 109: jméno, které zdroj nese, by se u jediného dotazu zahazovalo a objevilo by se, jakmile uživatel připíše druhý dotaz — jméno by záviselo na sousedovi.

### 4 — Jméno ze zdroje všude, kde ho zdroj nese, pořadí jen tam, kde ho nenese

Dotaz v kódu nese jméno metody, ve které ho kód předává; holá dotazová jednotka jméno svého souboru; pořadí a pevné jméno zůstávají tam, kde zdroj nic nepojmenovává. Jména, která dal nástroj, jsou ve výstupu jedinečná.

## Rozhodnutí

**Volíme variantu 4.** Jméno dotazu se určuje v tomto pořadí:

1. **Jméno, které dal framework zdroje** (rozh. 081: `<select id>`, metoda mapperu MyBatisu s anotací, `@NamedQuery(name)`, `<named-query name>`, `<query name>`, `<sql-query name>`), se nemění. Je to fakt mapování, který cíl vyjadřuje znovu; jeho jedinečnost je věcí zdroje a jeho jmenného prostoru.
2. **Dotaz, který kód předává uvnitř pojmenované metody**, nese jméno nejvnitřnější takové metody — v C# metody nebo lokální funkce, v Javě metody nebo konstruktoru. Předává-li jedna metoda víc dotazů (počet a stránka téhož výběru), dostane každý jméno metody s pořadím v metodě na dvě číslice (`FindOrders01`, `FindOrders02`). Týká se to všech míst předání podle rozh. 109: volání Dapperu, řetězu LINQ (EF Core i NHibernate), `createQuery` a příbuzných v JPA.
3. **Dotaz holé dotazové jednotky** (`SqlQuery`, `HqlQuery`, `JpqlQuery`) nese jméno jednotky, které poslal klient: bez složky a od první tečky dál (`reports/FindRich.sql` → `FindRich`), je-li to identifikátor. Nese-li skript víc dotazů, dostane každý jméno jednotky s pořadím (`Report01`). Jednotka bez jména nebo se jménem, které identifikátorem není, žádné jméno nedá — nástroj jméno nevymýšlí (rozh. 028).
4. **Jinak platí rozhodnutí 108 a 109:** dotaz mimo metodu a dotaz jednotky bez použitelného jména je `Query`, s pořadím v jednotce tam, kde jednotka nese víc dotazů.

Jméno se píše pravopisem cíle jako dosud (`QueryMethodNaming`: PascalCase v .NET, camelCase v Javě, slova dělená znaky mimo identifikátor). Přiděluje se před čtením každému místu, odmítnutému také, takže odmítnutý dotaz nepřejmenuje sousedy (S2, pravidlo 108).

**Jméno, které dal nástroj, je ve výstupu jedinečné.** Jména podle bodů 2–4 se porovnají v pravopisu cíle bez ohledu na velikost písmen se jmény všech dotazů převodu — nejdřív se zaberou jména frameworku, potom jména nástroje v pořadí jednotek požadavku a dotazů v nich. Jméno, které výstup už nese, dostane nejnižší volné pořadové číslo od dvojky (`Find`, `Find02`; tři holé jednotky bez jména `Query`, `Query02`, `Query03`). Pořadí jednotek i dotazů je fakt požadavku, takže jméno zůstává deterministické (S2).

**Pole `Query` záznamu nese totéž jméno.** Záznamy o dotazu ho tak jmenují stejně jako metodu (rozh. 081), a protože jméno přidělí orchestrace před poptávkou katalogu a stavbou, nese ho i záznam katalogu a vady.

**Kde jméno vzniká.** Jméno metody kódu dá parser zdrojového frameworku, který místo předání zná (S1): sdílené čtení LINQ a čtení Dapperu přes `CSharpUnit.EnclosingMethod` nad stromem Roslynu, čtení JPQL v Javě nad tokeny lexeru (tělo je složená závorka za seznamem parametrů deklarace). Jméno jednotky a jedinečnost dá orchestrace, která jediná zná jméno jednotky i všechny dotazy převodu (`ConversionHandler.NameQueries`); pozná jméno frameworku podle `AbstractQueryBuilder.QueryNameStated`, které nastaví parser, jenž jméno četl.

## Důsledky

- **Změna výstupu.** Dotaz v kódu, který dnes vychází jako `Query`, `Query01` …, vychází pod jménem své metody; dotaz holé jednotky se jménem pod jménem jednotky. Mapper MyBatisu nese jméno metody i ve jménu rozhraní (`FindRichMapper`). Převod bez jmen — vložený text bez jména souboru, dotaz mimo metodu — se nemění.
- **Rozhodnutí 108 a 109 platí dál** pro to, co je jeden dotaz, a pro pořadí tam, kde jméno není; **066 a 111** pro to, že jméno jednotky je nepovinné a záznamy ho vracejí — nově se z něj odvozuje jméno dotazu holé jednotky, nic jiného.
- **Kód.** `QueryMethodNaming.Positional(string, int)` a `InCode`, `CSharpUnit.EnclosingMethod`, `AbstractQueryBuilder.QueryNameStated`, `ConversionHandler.NameQueries` a `UnitStem`; parsery `LinqQueryParser`, `DapperSqlQueryParser`, `JpqlQueryParser` (jméno metody), `MyBatisQueryParser`, `NHibernateXmlQueryParser` a pojmenované dotazy `JpqlQueryParser` (příznak jména frameworku). Rozhraní parserů ani orchestrace jiného frameworku se nemění (S1).
- **Testy.** `Combined/QueryMethodNameTest`: jméno metody v každém jazyce kódu a ve všech šesti cílech, číslování v metodě, jméno jednotky a záložní jméno, jedinečnost, jméno frameworku beze změny. Očekávání testů, která jmenují vygenerovanou metodu, se mechanicky přepisují tam, kde nové pravidlo jméno dává.
- **Dokumentace.** `architecture.md` §5 (*Jméno metody*), stránka příkladů (`examples.html`, odstavec o dotazech v kódu).
