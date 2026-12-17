# 263 — `id` příkazu, které deklarují dva jmenné prostory MyBatisu, dá každému z dotazů jméno kvalifikované posledními segmenty jeho jmenného prostoru

Datum: 2026-12-17
Stav: platí; nahrazuje větu rozh. 258, že jméno, které dal framework zdroje, se nemění a jeho jedinečnost je věcí zdroje, pro jména, která framework drží jedinečná jen ve jmenném prostoru
Požadavky: F8, F10, F11, F14, S2, S6
Podklad: rozhodnutí [028](028-assembly-name-is-not-ours-to-invent.md), [040](040-boundary-of-the-handed-over-artifact.md), [068](068-source-framework-precedence-orders-the-reading.md), [081](081-a-unit-may-be-a-mapping-and-a-query-at-once.md), [084](084-mybatis-wrapper-over-the-shared-sql-reading.md) a [258](258-a-generated-query-takes-the-name-of-the-method-it-is-handed-over-in-and-a-bare-query-unit-the-name-of-its-file.md); měření 2026-12-17 proti MyBatisu 3.5.19 nad SQL Serverem sad (javový `mybatis/StatementNamespaceClaimsTest`) a překlad zdroje se dvěma mappery do všech šesti cílů

## Kontext

Rozhodnutí 258 dává dotazu jméno, které mu dal framework zdroje, beze změny a jeho jedinečnost nechává zdroji: v NHibernatu i JPA je jméno pojmenovaného dotazu jedinečné v celé konfiguraci, takže v platném zdroji se dvě stejná nepotkají. MyBatis je jiný. Příkaz v něm není `id`, ale dvojice *jmenný prostor mapperu* a `id`, a zdroj, ve kterém `shop.orders.OrderMapper` i `shop.customers.CustomerMapper` deklarují `<select id="findAll">`, je běžný a platný. Převod takového zdroje dnes dává oběma dotazům totéž jméno `findAll`:

| Cíl | Výstup dvou příkazů `findAll` | Co s ním cíl udělá |
|---|---|---|
| Dapper, EF Core, NHibernate | dvě metody `FindAll(IDbConnection)`, `FindAll(DbContext)`, `FindAll(ISession)` | do jedné třídy je konzument nevloží: C# nedovolí dvě metody téhož jména a parametrů (CS0111) |
| Hibernate, EclipseLink | dvě metody `findAll(EntityManager)` | totéž v Javě (`already defined`) |
| MyBatis | dva dokumenty mapperu jmenného prostoru `<balík>.FindAllMapper`, oba s `<select id="findAll">`, a dvě deklarace `findAll()` do jednoho rozhraní | MyBatis stavbu továrny odmítne, rozhraní se nezkompiluje |

Záznamy obou dotazů nesou v poli `Query` totéž `findAll`, rozliší je jen jednotka. Srovnání s jazykovými modely, jehož soudce hledá dotaz výstupu jménem dotazu ve zdroji (rozh. 258), by mezi dvěma `findAll` nevybral.

Co MyBatis s jmenným prostorem dělá, jsme změřili, protože rozhodnutí 084 o tom psalo, že to neměřilo:

| Situace | MyBatis 3.5.19 |
|---|---|
| totéž `id` ve dvou jmenných prostorech | dva příkazy; každý se najde plným jménem i přes rozhraní, které jmenný prostor jmenuje; holé `findAll` je nejednoznačné (`findAll is ambiguous`) |
| dvě rozhraní téhož jednoduchého jména ve dvou balících (`shop.a.FindAllMapper`, `shop.b.FindAllMapper`) | dva mappery, každý se váže svým jmenným prostorem |
| dva dokumenty jednoho jmenného prostoru s týmž `id` | stavba továrny selže: kolekce příkazů už klíč `shop.model.FindAllMapper.findAll` obsahuje |
| dva dokumenty jednoho jmenného prostoru s různými `id` | oba se přečtou, jmenný prostor smí sahat přes víc dokumentů |
| jedno rozhraní se dvěma metodami `findAll()` | `javac` ho odmítne (`already defined`); se dvěma různými jmény projde |

Jmenný prostor je tedy částí totožnosti příkazu a výstup, který ho zahodí, slévá dva různé dotazy v jeden.

## Zvažované varianty

### 1 — Ponechat jméno a vyslovit mez

Nic se nemění, `subset.md` by řekl, že takový zdroj dává kolidující artefakty. Zamítáme: výstup, který žádný cíl nepřijme, je pro F8 a F10 horší než odmítnutí, a vstup je platný a běžný — repozitář se dvěma mappery, z nichž každý má `findAll` nebo `selectById`, je spíš pravidlo než výjimka. Mez by navíc neplatila jen pro MyBatis jako cíl: kolize vzniká v každém z šesti cílů.

### 2 — Číslovat kolidující jména jako jména, která dává nástroj

Druhý `findAll` by dostal `findAll02` podle pravidla rozh. 258 pro jména nástroje. Mechanismus už existuje a jméno ze zdroje by se změnilo co nejméně. Zamítáme: pořadové číslo nese pořadí jednotek v požadavku, ne fakt zdroje. Který z dotazů dostane číslo, by záviselo na tom, v jakém pořadí klient soubory poslal, a číslo uživateli neřekne, který mapper je který — přesně to, co rozh. 258 vytklo jménům `Query01`. Jmenný prostor, podle kterého MyBatis oba příkazy rozlišuje, by přitom výstup měl v ruce.

### 3 — Kvalifikovat jménem jmenného prostoru vždy

Každý dotaz ze zdroje MyBatis by nesl jmenný prostor ve jméně (`OrderMapperFindAll`), ať koliduje, nebo ne. Jméno by nezáviselo na sousedovi. Zamítáme: přejmenovalo by každý převod z MyBatisu, včetně těch, kde je `id` jedinečné a uživatel hledá svůj dotaz pod ním (rozh. 258, S7), a jméno by kvůli vzácnému případu ztratilo tvar, pod kterým ho zná konzument i soudce srovnání.

### 4 — Do cíle MyBatis přenést jmenný prostor zdroje

Cíl MyBatis jmenné prostory má, takže by dotaz mohl vyjít v dokumentu jmenného prostoru zdroje (`shop.orders.OrderMapper`) s nezměněným `id`; dva dokumenty jednoho jmenného prostoru MyBatis přečte. Zamítáme jako řešení položky: pomáhá jen jednomu ze šesti cílů a ostatní pět kolizi ponechává, takže by vedle stálo druhé pravidlo; mění jmenný prostor každého dotazu MyBatis → MyBatis, i bez kolize, proti rozh. 084, podle kterého dokument dotazu leží pod balíkem entit; a výstup by psal do jmenného prostoru rozhraní, které patří zdrojovému projektu — dokument zdroje téhož jmenného prostoru s týmž `id` by vedle výstupu MyBatis odmítl (změřeno).

### 5 — Kvalifikovat jen kolidující jména, nejmenším počtem posledních segmentů jmenného prostoru

Jméno, které framework drží jedinečné jen v rozsahu užším, než je převod, se nemění, dokud je v pravopisu cíle jedinečné mezi rozsahy. Deklaruje-li totéž jméno víc rozsahů, dostane každý z dotazů před své `id` tolik posledních segmentů svého jmenného prostoru, kolik jich jmenné prostory skupiny rozliší.

## Rozhodnutí

**Volíme variantu 5.**

- **Rozsah jména.** Parser, který jméno četl, k němu poznamená rozsah, ve kterém ho framework drží jedinečné, je-li užší než převod: u MyBatisu jmenný prostor mapperu — atribut `namespace` dokumentu, u anotovaného příkazu plné jméno rozhraní (`AbstractQueryBuilder.QueryNameScope`). NHibernate a JPA rozsah nepoznamenají, jejich jména jsou globální a rozh. 258 pro ně platí beze změny. Rozsah dostane každé místo, odmítnuté také, jako jméno samo (rozh. 258).
- **Kdy se kvalifikuje.** Orchestrace seskupí jména frameworku s rozsahem podle pravopisu cíle bez ohledu na velikost písmen, jak jména porovnává rozh. 258. Skupina, ve které stojí víc než jeden rozsah, se kvalifikuje celá; jméno, které deklaruje jediný jmenný prostor, zůstává, jak ho zdroj napsal. Totéž `id` dvakrát v jednom jmenném prostoru je vstup, který MyBatis odmítne (rozh. 068), a tohle rozhodnutí ho neřeší.
- **Čím se kvalifikuje.** Nejmenším počtem posledních segmentů jmenného prostoru, při němž mají všechny jmenné prostory skupiny různý pravopis: `shop.orders.OrderMapper` a `shop.customers.CustomerMapper` jedním (`OrderMapper.findAll`, `CustomerMapper.findAll`), `shop.a.CustomerMapper` a `shop.b.CustomerMapper` dvěma (`a.CustomerMapper.findAll`, `b.CustomerMapper.findAll`). Hloubka je jedna pro celou skupinu, takže jméno nezávisí na pořadí jednotek, jen na tom, které jmenné prostory totéž `id` deklarují. Cíl jméno vysloví svým pravopisem jako každé jiné (`OrderMapperFindAll`, `orderMapperFindAll`); MyBatis z něj odvodí i jmenný prostor dokumentu dotazu (`<balík>.OrderMapperFindAllMapper`), takže dva dokumenty jednoho jmenného prostoru a `id` už nevzniknou.
- **Jedinečnost.** Kvalifikované jméno zůstává jménem frameworku a mezi jmény nástroje se zařadí před ně: nese-li ho výstup už jinak (dva jmenné prostory, které se liší jen velikostí písmen), dostane nejnižší volné číslo od `02` jako jméno nástroje (rozh. 258).
- **Záznam.** Každý přejmenovaný dotaz nese `Convention`, který jmenuje `id`, svůj jmenný prostor a jmenné prostory, které totéž `id` deklarují, a jméno, které dostal. Na rozdíl od pořadového čísla nástroje mění jméno, které vyslovil zdroj, a to výstup tvrdí jinak, než zdroj řekl (S6, F11). Pole `Query` záznamů nese kvalifikované jméno (`OrderMapper.findAll`), takže záznamy obou dotazů jsou rozlišitelné i bez jednotky.

**Proč tahle varianta.** Rozhodnutí 258 postavilo jméno dotazu na tom, aby uživatel našel ve výstupu svůj dotaz pod jménem, které napsal. U jména, které framework drží jedinečné jen ve jmenném prostoru, napsal uživatel dvojici, ne samotné `id`, a výstup, jehož dotazy sdílejí jeden rozsah — třídu konzumenta, rozhraní mapperu —, musí tu dvojici vyslovit jedním identifikátorem. Kvalifikace posledními segmenty to dělá tím, co zdroj sám říká (rozh. 028: nástroj nic nevymýšlí), deterministicky z faktů vstupu (S2) a jen tam, kde je to nutné, takže převod bez kolize dává tatáž jména jako dosud a nic, co se o jméno opírá — záznamy, soudce srovnání, uživatel —, se nemění. Platí jedním mechanismem pro všech šest cílů a pro oba tvary příkazu MyBatisu, XML i anotaci (F8, F10). Dva dotazy, které zdroj rozlišuje, výstup rozliší také, a cíl, který je dřív odmítal nebo nepřeložil, je přijme (F14: dávkový vstup celého projektu).

## Důsledky

- **Změna výstupu.** Zdroj MyBatis, ve kterém dva jmenné prostory deklarují totéž `id`, dává oběma dotazům jméno kvalifikované jmenným prostorem a do cíle MyBatis dva dokumenty dvou jmenných prostorů. Převod, ve kterém je každé `id` jedinečné mezi jmennými prostory, se nemění; jména dotazů vstupů srovnání s jazykovými modely zůstávají, žádný z nich `id` ve dvou jmenných prostorech nemá.
- **Rozhodnutí 258** platí dál pro jména frameworků s globálním rozsahem a pro všechno ostatní; nahrazuje se jen věta, že jméno frameworku se nemění, pro jména s užším rozsahem. **Rozhodnutí 084** se nemění: dokument dotazu leží pod balíkem entit a jeho jmenný prostor je jedinečný, protože je jedinečné jméno dotazu; že MyBatis dva dokumenty jednoho jmenného prostoru s různými `id` přečte a s týmž `id` odmítne, je teď změřené.
- **Kód.** `AbstractQueryBuilder.QueryNameScope`; `MyBatisQueryParser.Named` a `RefuseWritingStatement` s jmenným prostorem (XML i anotace); `ConversionHandler.QualifyAcrossScopes` volané z `NameQueries`. Rozhraní parserů ani buildery se nemění (S1).
- **Testy.** Fakty: javový `mybatis/StatementNamespaceClaimsTest`. Chování: `Combined/QueryMethodNameTest` (jména ve všech šesti cílech, dva segmenty, jméno bez kolize beze změny a bez záznamu, anotovaný příkaz, dvě metody v jedné třídě proti CS0111), javový `mybatis/GeneratedArtifactTest` (dva mappery z jednoho `id` dvou jmenných prostorů v jedné továrně, každý se svými řádky).
- **Dokumentace.** `architecture.md` §5 (*Jméno metody*), `subset.md` 2.3, `traceability.md` (F8), `open-items.md` (položka odchází).
