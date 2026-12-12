# 231 — Vlastnost typu výčet vychází skalárem, který její sloupec drží, a stejně typ mimo převod nad celočíselným či textovým sloupcem; výčet se nenese, ani jeho deklarace v témže jazyce

Datum: 2026-12-12
Stav: platí
Požadavky: F11, F10, F13, S1
Podklad: zadání ([`requirements.md`](../requirements.md), F11: „syntaktickou správnost generovaných souborů“, F10: překlad mezi ekosystémy); rozhodnutí [014](014-language-type-model.md), [015](015-mapping-fact-completion-from-the-catalog.md), [019](019-neutral-database-type-vocabulary.md), [048](048-a-fact-with-no-place-in-the-model-is-a-loss.md), [075](075-unknown-language-type-is-a-reported-incompleteness.md), [083](083-parameter-as-the-fifth-operand-shape.md), [177](177-a-property-of-an-excluded-construct-leaves-the-model-and-ef-core-does-not-map-a-navigation-without-a-principal-key.md), [223](223-a-value-conversion-of-a-property-is-a-fact-of-its-map-and-a-query-that-reads-the-property-is-refused.md); spuštění překladů nástroje nad daty při srovnání s jazykovými modely z 2026-12-08 a znovu 2026-12-12; otevřená položka *Entita si nechá typ výčtu, který výstup nedeklaruje*

## Kontext

Slovník jazykových typů je uzavřený (rozh. 014) a výčet projektu v něm není. Vlastnost typu výčet proto dostávala `Incompleteness` neznámého typu a výstup opakoval jméno, jak je napsal zdroj (rozh. 075). Deklarace výčtu se do výstupu nepřenášela, ani když ji zdrojová jednotka nesla. Změřeno spuštěním překladů:

| Směr | Co vyšlo | Výsledek |
|---|---|---|
| NHibernate → EF Core, Dapper (`EnumStringType<CustomerTier>`) | `CustomerTier Tier` bez deklarace; u EF Core `TypeName` se jménem typu NHibernatu | celý výstup se nezkompiluje (CS0246), i dotazy, které výčet nečtou |
| Hibernate → EF Core (`@Enumerated(STRING)`) | `Status status` v C# | totéž |
| EF Core → Hibernate (výčet C# s kódy) | `ShipmentStatus Status` v Javě | javac odmítne |
| kterýkoli | parametr porovnaný s vlastností | `Failure` (`QueryParameter`): skalár parametru nevyplývá |

Katalog podmnožiny uváděl jen cíl v druhém ekosystému; nezkompiluje se ale i cíl v témže jazyce. Jeden nedeklarovaný typ tak shodí každý artefakt převodu a nástroj přichází o všechny dotazy, které přeložil správně.

Za jménem výčtu stojí dva fakty, které model nenese: deklarace (členy a jejich čísla) a způsob uložení. Ten druhý se mezi frameworky liší a mapování ho říká různě: číslo členu je výchozí v NHibernatu, EF Core i Dapperu, pořadí členu v JPA (`ORDINAL`), jméno členu říká `EnumStringType`, `@Enumerated(STRING)`, `HasConversion<string>()` a u EF Core i sám textový typ sloupce.

## Zvažované varianty

1. **Ponechat jméno typu (stav rozh. 075).** V projektu konzumenta, který výčet deklaruje jinde, se výstup téhož jazyka zkompiluje; samotný výstup nikdy a v druhém ekosystému nikde. Co do uložení je to tvrzení, které nástroj neověřil: jméno typu říká cíli „ulož po svém“, a to se se zdrojem shodne jen u čísla v témže ekosystému. Zamítáme.

2. **Přenést deklaraci výčtu v témže jazyce.** Výstup by se zkompiloval a typ vlastnosti by zůstal. Deklarace ale není mapovací fakt ani dotaz: model by dostal nový druh obsahu a výstup nový druh artefaktu, a platilo by to jen tam, kde deklaraci nese jednotka převodu — výčet z jiného sestavení by zůstal, jak je. Uložení by cíl potřeboval vyslovit vlastním prostředkem (NHibernate `EnumStringType` s úplným jménem typu a sestavení, které nástroj nezná; Dapper parametr výčtu váže číslem, ať je sloupec jakýkoli). A druhý ekosystém by dál potřeboval jinou odpověď: překlad deklarace mezi jazyky a konvertor hodnot (`AttributeConverter`, `HasConversion`), tedy oblast, kterou rozhodnutí 223 pro tuto verzi nenese. Dva mechanismy na jednu otázku, z nichž první pokrývá polovinu směrů. Zamítáme pro tuto verzi.

3. **Odmítat dotazy nad vlastností jako u převodu hodnoty (rozh. 223).** Výčet je převod mezi sloupcem a objektem. U převodu rozhodnutí 223 ale vlastnost drží typ objektu nad sloupcem jiného typu (`bool` nad `CHAR(1)`), a proto dotaz porovnává nesouměřitelné. Dostane-li vlastnost typ sloupce, rozpor mizí: dotaz pracuje s uloženou hodnotou na obou stranách. Odmítání by navíc vzalo každé čtení celé entity s výčtem, tedy většinu dotazů reálných projektů. Zamítáme.

4. **Skalár podle sloupce se záznamem.** Vlastnost typu výčet dostane skalár hodnoty, kterou sloupec drží, a záznam `Loss` říká, že výčet se nenese a čím je nahrazen.

## Rozhodnutí

**Volíme variantu 4. Vlastnost, o jejímž typu převod ví, že je výčet, vychází v každém cíli skalárem uložené hodnoty; výčet, jeho deklarace ani jeho převod se nenesou. Jeden mechanismus platí pro všech šest cílů a oba ekosystémy.**

**Co je výčet.** Jméno, které některá jednotka převodu deklaruje jako výčet (`enum` v C# i v Javě, na kterékoli úrovni vnoření), a vlastnost, kterou mapování za výčet prohlásí (`@Enumerated`, `EnumStringType` NHibernatu).

**Typ, který nedeklaruje žádná jednotka.** Deklarace výčtu obvykle mapovací jednotkou není a ve vstupu chybí. Vlastnost typu mimo slovník, která není navigací a jejíž typ není entitou převodu, vychází skalárem také, stojí-li nad sloupcem, jehož databázový typ uvádí mapování nebo dodal katalog a je celočíselný nebo textový: tak frameworky ukládají právě výčet (a hodnotu s převodem, kterou vede rozh. 223). Že jde o výčet, převod ověřit neumí, a záznam proto říká, co ví: typ nedeklaruje žádná jednotka a sloupec drží číslo nebo text. Bez databázového typu, nad jinou rodinou a u navigace se nepředpokládá nic a typ zůstává neznámým typem rozhodnutí 075. Cíl, který databázový typ nevyjadřuje (Dapper, MyBatis), katalog o žádný fakt nežádá; tabulky entit s takovou vlastností se proto čtou jen kvůli typu sloupce, který se do modelu nezapisuje — jmenuje ho záznam vlastnosti.

**Který skalár.** V tomto pořadí: text, říká-li mapování, že se ukládá jméno členu (`@Enumerated(STRING)`, `EnumStringType`); jinak rodina databázového typu sloupce, uvádí-li ji mapování nebo ji dodal katalog (rozh. 015) — textové rodiny `String`, celočíselné skalár své šířky; jinak `Int`, protože číslem ukládá výčet každý zdrojový framework, neřekne-li mapování jinak. Skalár se přiřazuje po fázi doplnění z katalogu a před rozresolvováním jmen, takže ho vidí vše, co typ čte potom.

**Záznam.** Jedna ztráta (`Loss`) na vlastnost: jmenuje výčet, skalár a z čeho skalár vyplynul, a říká, že výčet a jeho převod deklaruje konzument prostředky cíle. Záznam neznámého typu (075) a záznam o typu NHibernatu bez rodiny u `EnumStringType` nevznikají; jméno typu frameworku se nenese ani jako doslovný databázový typ.

**Dotazy.** Parametr porovnaný s vlastností dostává její skalár a dotaz se vydává; volající předává uloženou hodnotu, což říká ztráta u mapování. Konstanta výčtu v LINQ (`ShipmentStatus.Shipped`) je zachycené jméno a jeho člen, tedy parametr (rozh. 083), typovaný týmž skalárem. Literál výčtu v JPQL (`pkg.Status.OPEN`) se nečte a dotaz se odmítá jako dosud. Převod hodnoty rozhodnutí 223 (`HasConversion`, `@Convert`) nad vlastností výčtu platí dál a dotaz, který ji čte, se odmítá.

**Jednotka, která nese jen výčet,** převodu něco dala, typuje-li výčet některou vlastnost, a záznam o jednotce bez výtěžku pak nevzniká.

## Důsledky

- **Změna chování, kterou je fér vyslovit.** Výstup v témže jazyce ztrácí typ výčtu u vlastnosti: konzumentský kód, který s ní pracuje jako s výčtem, se nezkompiluje a záznam řekne proč — místo aby se zkompiloval nad uložením, které nikdo neověřil, nebo se nezkompiloval vůbec. Výstup se zkompiluje sám o sobě v obou ekosystémech a dotazy s parametrem nad výčtem se překládají.
- **Kód.** `AbstractEntityBuilder.DeclareEnumeration`, `MarkEnumeration`, `NoteColumnType` (typ sloupce z katalogu vedle modelu, `CatalogCompletion.NoteColumnTypes`) a fáze `PlaceEnumerations` v `Build()`; čtení deklarací ve sdíleném čtení tříd C# (`CSharpEntityParser`) a Javy (`JavaClassReader`, `JavaEntityParser`), `@Enumerated` v `JpaAnnotationReader` a `JpaMappingWriter`, `EnumStringType` v `NHibernateXMLMappingParser`. Orchestrace se ptá, zda výčet jednotky typoval vlastnost; nový framework nic neplatí (S1).
- **Testy.** `Combined/EnumerationPropertyTest`: skalár podle mapování, podle katalogu a výchozí, parametr dotazu, typ mimo převod nad sloupcem známého typu a bez něj, jednotka jen s výčtem; kompilace výstupu v C#.
- **Dokumentace.** `architecture.md` §4 a §5, `subset.md` 2.2 a 2.4, `open-items.md` (výčet jako typ modelu jako možné rozšíření).

## Co rozhodnutí nerozhoduje

Výčet jako typ modelu — deklarace přenesená či přeložená mezi jazyky a uložení vyslovené prostředkem cíle — je rozšíření podmnožiny a vede ho otevřená položka. Kolekce výčtů je kolekce hodnot a odchází jako člen vyňaté konstrukce (rozh. 177).
