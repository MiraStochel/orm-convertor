# 248 — Pevná šířka, kterou zdroj NHibernate uvádí v `sql-type`, je pevná šířka sloupce

Datum: 2026-12-15
Stav: platí; nahrazuje rozh. 019 v tom, že `sql-type` jde jen doslova únikovou cestou, pro `char(n)` a `nchar(n)`
Požadavky: F5, F9, F11
Podklad: rozhodnutí [010](010-diagnostics-as-returned-data.md), [015](015-mapping-fact-completion-from-the-catalog.md), [017](017-source-precedence-for-mapping-facts.md), [019](019-neutral-database-type-vocabulary.md), [086](086-target-database-dialect-declared-by-the-descriptor.md), [088](088-a-declared-foreign-source-dialect-is-not-read.md), [169](169-a-fixed-width-value-is-the-value-sql-returns-in-every-target.md), [224](224-against-a-variable-text-type-of-the-source-the-fixed-width-of-the-catalog-column-stands.md); měření: NHibernate 5.7.0 předá text sloupce `CHAR(n)` s doplněním, ať ho váže kterýkoli textový typ (`NHibernate/NHibernateHqlProviderTest`, *AVariableTextTypeHandsThePaddingOver*), EclipseLink 5.0.0 hodnotu sloupce `CHAR` ořeže (`CharTrimmingClaimsTest`)

## Kontext

Rozhodnutí 169 drží všechny cíle u hodnoty, kterou SQL vrací: sloupec pevné šířky ji doplní mezerami. Pevnou šířku nástroj pozná z rodiny `Char` mapy. Rozhodnutí 224 ji vzalo z katalogu i proti typu proměnné délky ve zdroji. Katalog `subset.md` pak o zbylém případu říkal, že nástroj o pevné šířce neví, když „chybí katalog a zdroj typ nevysloví".

Zdroj NHibernate ale typ vyslovit umí a nástroj ho přesto neznal:

```xml
<id name="Code" type="AnsiString">
  <column name="Code" sql-type="char(5)" />
</id>
```

`type` říká, jak NHibernate hodnotu váže, `sql-type` jaký je sloupec (rozh. 086). Čtečka mapování četla rodinu jen z `type` a `sql-type` nesla doslova únikovou cestou (rozh. 019), takže mapa měla `VarChar` a doslovný typ `char(5)` vedle něj. Cíl EclipseLink napsal `columnDefinition = "char(5)"` — typ znal — a o ořezu klíče mlčel; bez `type` neměla mapa rodinu vůbec. S katalogem navíc vznikal `Conflict` zdroje s katalogem, ač zdroj říkal totéž co katalog.

Atributy EF Core (`[Column(TypeName)]`) a JPA (`columnDefinition`) se do rodiny čtou týmž čtením doslovného typu (`SqlTypeSpelling.Read`); `sql-type` byl jediný doslovný typ, který rodinu nedával.

## Zvažované varianty

1. **Číst `sql-type` do rodiny vždy,** jako `columnDefinition`. Kde stojí `type` i `sql-type`, vznikly by dvě rodiny jedné vlastnosti a pravidlo, která platí, pro každou dvojici (`Int32` nad `bigint`, `String` nad `text`). `type` je přitom tvrzení o mapování, které cíl NHibernate i ostatní čtou právem. Zamítáme jako širší, než co vada žádá.

2. **Ponechat a doplnit řádek katalogu** („zdroj NHibernate šířku uvádí jen v `sql-type`, které se nečte"). Hodnota by se v cíli EclipseLink lišila od zdroje beze slova, ač zdroj fakt říká. Zamítáme.

3. **Číst z `sql-type` pevnou šířku.** Jediný fakt doslovného typu, na kterém podle rozhodnutí 169 stojí hodnota, a proti typu proměnné délky v `type` táž úvaha jako v rozhodnutí 224: typ vazby nevypovídá o tom, co sloupec s hodnotou udělá.

## Rozhodnutí

**Volíme variantu 3. Uvádí-li `sql-type` vnořeného `<column>` typ `char(n)` nebo `nchar(n)` a atribut `type` chybí nebo váže text proměnné délky, je rodina vlastnosti `Char` se šířkou z doslovného typu; unicode říká `type`, chybí-li, doslovný typ. Doslovný typ jde dál únikovou cestou beze změny.**

- **Bez záznamu.** `type` a `sql-type` jednoho prvku nejsou dva zdroje převodu (rozh. 017) a nerozcházejí se: jeden říká vazbu, druhý sloupec. Čtení nic nerozhoduje, jen čte fakt, který zdroj uvedl.
- **S katalogem** už `Conflict` rozhodnutí 224 nevzniká, kde zdroj šířku uvádí sám; vzniká dál, kde ji uvádí jen katalog.
- **Deklarace cizího dialektu** (rozh. 088) čtení zastaví dřív: `sql-type` se tam nečte vůbec.
- **`type` mimo slovník** a každá jiná rodina v `sql-type` zůstávají podle rozhodnutí 019.

Záznam `Conflict` rozhodnutí 224 zároveň přestává končit větou, že platí hodnota zdroje — říká, že platí šířka katalogu.

## Důsledky

- **Změna chování.** Zdroj NHibernate s `sql-type="char(n)"` dává mapu `Char`: cíl EclipseLink u klíče hlásí `Loss` ořezu a u neklíčového sloupce píše převodník doplnění, cíle s rodinou píší pevnou šířku. Dřív `VarChar` nebo žádná rodina.
- **Kód.** `NHibernateXMLMappingParser.ApplyTypeFacts`; `CatalogCompletion.ReportConflict` (znění). Model, `AbstractWrappers` ani orchestrace se nemění.
- **Testy.** `Catalog/FixedWidthOverAVariableTextTypeTest` (šířka ze `sql-type` bez katalogu, shoda s katalogem bez konfliktu, doslovný typ proměnné délky, znění konfliktu).
- **Dokumentace.** `architecture.md` §5 (čtení mapování NHibernate), `subset.md` 2.2.
